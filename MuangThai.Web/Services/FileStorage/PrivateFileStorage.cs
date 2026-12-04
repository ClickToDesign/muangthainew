using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MuangThai.Web.Configuration;
using MuangThai.Web.Services.Interfaces;

namespace MuangThai.Web.Services.FileStorage;

public sealed class PrivateFileStorage : IFileStorage
{
    private readonly StorageOptions _o;
    public string PublicRoot { get; }
    public string PrivateRoot { get; }
    private readonly string _tempRoot;

    public PrivateFileStorage(IOptions<StorageOptions> options, IWebHostEnvironment env)
    {
        _o = options.Value;
        string R(string p) => Path.GetFullPath(Path.IsPathRooted(p) ? p : Path.Combine(env.ContentRootPath, p));
        PublicRoot = R(_o.PublicRoot); PrivateRoot = R(_o.PrivateRoot); _tempRoot = R(_o.TempRoot);
        Directory.CreateDirectory(PublicRoot); Directory.CreateDirectory(PrivateRoot); Directory.CreateDirectory(_tempRoot);
    }

    private static readonly (string Ext, byte[] Magic)[] Signatures =
    {
        (".jpg", new byte[] { 0xFF, 0xD8, 0xFF }), (".jpeg", new byte[] { 0xFF, 0xD8, 0xFF }),
        (".png", new byte[] { 0x89, 0x50, 0x4E, 0x47 }), (".pdf", new byte[] { 0x25, 0x50, 0x44, 0x46 }),
    };

    /// <summary>ตรวจนามสกุลที่อนุญาต ขนาด และลายเซ็นไฟล์ (กันเปลี่ยนนามสกุลหลอก) — ชื่อไฟล์จากผู้ใช้ไม่เคยถูกใช้เป็น path</summary>
    private async Task<string> ValidateAsync(IFormFile f, CancellationToken ct)
    {
        var ext = Path.GetExtension(f.FileName ?? "").ToLowerInvariant();
        if (!_o.AllowedExtensions.Contains(ext)) throw new InvalidOperationException("ชนิดไฟล์ไม่ได้รับอนุญาต");
        if (f.Length <= 0 || f.Length > _o.MaxFileBytes) throw new InvalidOperationException("ขนาดไฟล์ไม่ถูกต้อง");
        var sig = Signatures.First(s => s.Ext == ext).Magic;
        var head = new byte[sig.Length];
        await using var s = f.OpenReadStream();
        if (await s.ReadAsync(head, ct) < sig.Length || !head.AsSpan().SequenceEqual(sig)) throw new InvalidOperationException("เนื้อหาไฟล์ไม่ตรงกับนามสกุล");
        return ext;
    }

    private static string SafeSegment(string s)
        => new string((s ?? "").Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray()) is { Length: > 0 } t ? t : "x";

    public async Task<TempUploadedFile> SaveTempAsync(string uploadKey, IFormFile file, CancellationToken ct = default)
    {
        var ext = await ValidateAsync(file, ct);
        var dir = Path.Combine(_tempRoot, SafeSegment(uploadKey)); Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, Guid.NewGuid().ToString("N") + ext);
        await using (var fs = File.Create(path)) await file.CopyToAsync(fs, ct);
        return new TempUploadedFile { FileName = Path.GetFileName(file.FileName ?? "file" + ext), TempPath = path, Length = file.Length };
    }

    public void DeleteTemp(string uploadKey)
    {
        var dir = Path.Combine(_tempRoot, SafeSegment(uploadKey));
        if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
    }

    private string Combine(string relativeFolder, string fileName)
    {
        var segs = relativeFolder.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries).Select(SafeSegment);
        var rel = string.Join('/', segs) + "/" + fileName;
        var full = Path.GetFullPath(Path.Combine(PrivateRoot, rel));
        if (!full.StartsWith(PrivateRoot + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw new InvalidOperationException("path ไม่ถูกต้อง");
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return rel;
    }

    public async Task<string> SavePrivateAsync(IFormFile file, string relativeFolder, CancellationToken ct = default)
    {
        var ext = await ValidateAsync(file, ct);
        var rel = Combine(relativeFolder, Guid.NewGuid().ToString("N") + ext);
        await using var fs = File.Create(Path.Combine(PrivateRoot, rel));
        await file.CopyToAsync(fs, ct);
        return rel;
    }

    public string CommitTemp(TempUploadedFile temp, string relativeFolder)
    {
        var rel = Combine(relativeFolder, Guid.NewGuid().ToString("N") + temp.Extension);
        File.Copy(temp.TempPath, Path.Combine(PrivateRoot, rel));
        return rel;
    }

    /// <summary>แปลง path ที่เก็บในฐานข้อมูล (รวมรูปแบบเก่า) เป็นพาธจริงภายใต้ PrivateRoot ถ้าปลอดภัย</summary>
    private string? Resolve(string storedPath)
    {
        if (string.IsNullOrWhiteSpace(storedPath)) return null;
        var p = storedPath.Replace('\\', '/').TrimStart('/');
        if (p.StartsWith("mqadocuments/", StringComparison.OrdinalIgnoreCase)) p = p["mqadocuments/".Length..];
        else if (p.StartsWith("FileResource/", StringComparison.OrdinalIgnoreCase)) p = p["FileResource/".Length..];
        var full = Path.GetFullPath(Path.Combine(PrivateRoot, p));
        return full.StartsWith(PrivateRoot + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? full : null;
    }

    public FileStream? OpenPrivate(string storedPath)
        => Resolve(storedPath) is { } f && File.Exists(f) ? new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read) : null;

    public bool DeletePrivate(string storedPath)
    {
        if (Resolve(storedPath) is not { } f || !File.Exists(f)) return false;
        File.Delete(f);
        return true;
    }
}

/// <summary>ลบไฟล์ชั่วคราวที่ค้างเกิน TTL (ผู้ใช้ปิดหน้าก่อนกดบันทึก)</summary>
public sealed class TempUploadCleanupService : BackgroundService
{
    private readonly IFileStorage _storage; private readonly StorageOptions _o; private readonly ILogger<TempUploadCleanupService> _log; private readonly string _temp;
    public TempUploadCleanupService(IFileStorage storage, IOptions<StorageOptions> o, IWebHostEnvironment env, ILogger<TempUploadCleanupService> log)
    {
        _storage = storage; _o = o.Value; _log = log;
        _temp = Path.GetFullPath(Path.IsPathRooted(_o.TempRoot) ? _o.TempRoot : Path.Combine(env.ContentRootPath, _o.TempRoot));
    }
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var limit = DateTime.UtcNow.AddHours(-Math.Max(1, _o.TempTtlHours));
                if (Directory.Exists(_temp))
                    foreach (var d in Directory.GetDirectories(_temp).Where(d => Directory.GetLastWriteTimeUtc(d) < limit))
                    { Directory.Delete(d, true); _log.LogInformation("ลบไฟล์ชั่วคราวที่หมดอายุ {Dir}", Path.GetFileName(d)); }
            }
            catch (Exception ex) { _log.LogWarning(ex, "ล้างไฟล์ชั่วคราวไม่สำเร็จ"); }
            await Task.Delay(TimeSpan.FromMinutes(30), ct);
        }
    }
}
