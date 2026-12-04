using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;

namespace MuangThai.Web.Utilities;

/// <summary>
/// ตัวแทน HttpContext.Current / Session / Server.MapPath ของ ASP.NET (System.Web) เดิม
/// เพื่อให้โค้ด Model/Controller ที่ย้ายมาใช้งานได้ใกล้เคียงเดิมบน ASP.NET Core
/// </summary>
public static class AppHttp
{
    private static IHttpContextAccessor? _accessor;
    private static IWebHostEnvironment? _env;
    private static IConfiguration? _config;

    public static void Configure(IHttpContextAccessor accessor, IWebHostEnvironment env, IConfiguration config)
    {
        _accessor = accessor;
        _env = env;
        _config = config;
    }

    public static HttpContext Context => _accessor?.HttpContext
        ?? throw new InvalidOperationException("ไม่มี HttpContext ในขอบเขตปัจจุบัน");

    public static HttpContext? ContextOrNull => _accessor?.HttpContext;

    public static SessionBag Session => new(Context.Session);

    /// <summary>ตัวแทน HttpContext.Cache / HttpRuntime.Cache (ASP.NET) เดิม</summary>
    public static LegacyCache Cache { get; } = new();

    public static IConfiguration Config => _config ?? throw new InvalidOperationException("AppHttp ยังไม่ถูกตั้งค่า");

    /// <summary>ค่า appSettings เดิม (Web.config) ที่ย้ายมาอยู่ใน section "AppSettings"</summary>
    public static string? Setting(string key) => Config["AppSettings:" + key];

    /// <summary>พาธใต้ ContentRoot (ไม่เปิดเป็นไฟล์สาธารณะ) เช่น Scripts/Migrations</summary>
    public static string MapContentPath(string relative) =>
        Path.Combine(_env?.ContentRootPath ?? Directory.GetCurrentDirectory(), relative.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar));

    /// <summary>
    /// แทน Server.MapPath("~/x/y"): FileResource/... คือเนื้อหาเว็บสาธารณะ (Storage:PublicRoot) ส่วนอื่นอิง ContentRoot
    /// (wwwroot เป็นผลลัพธ์ build ของ Angular เท่านั้น ไม่ใช้เก็บไฟล์)
    /// </summary>
    public static string MapPath(string path)
    {
        var contentRoot = _env?.ContentRootPath ?? Directory.GetCurrentDirectory();
        if (string.IsNullOrEmpty(path) || path == "~") return contentRoot;
        path = path.TrimStart('~').TrimStart('/', '\\')
                   .Replace('\\', Path.DirectorySeparatorChar)
                   .Replace('/', Path.DirectorySeparatorChar);
        if (path.StartsWith("FileResource", StringComparison.OrdinalIgnoreCase))
        {
            var pub = Config["Storage:PublicRoot"] ?? "Storage/Public";
            return Path.Combine(Path.IsPathRooted(pub) ? pub : Path.Combine(contentRoot, pub), path);
        }
        return Path.Combine(contentRoot, path);
    }
}

/// <summary>Session แบบ object indexer เหมือน HttpSessionState เดิม (เก็บเป็น JSON พร้อมชนิดข้อมูล)</summary>
public sealed class SessionBag
{
    private readonly ISession _session;
    public SessionBag(ISession session) => _session = session;

    public object? this[string key]
    {
        get
        {
            var raw = _session.GetString(key);
            if (raw == null) return null;
            var i = raw.IndexOf('|');
            var type = Type.GetType(raw[..i])!;
            return JsonConvert.DeserializeObject(raw[(i + 1)..], type);
        }
        set
        {
            if (value == null) { _session.Remove(key); return; }
            _session.SetString(key, value.GetType().AssemblyQualifiedName + "|" + JsonConvert.SerializeObject(value));
        }
    }

    public void Add(string key, object? value) => this[key] = value;
    public void Remove(string key) => _session.Remove(key);
    public void Clear() => _session.Clear();
    public void Abandon() => _session.Clear();
}


/// <summary>แคชในหน่วยความจำแบบ indexer เหมือน System.Web.Caching.Cache เดิม</summary>
public sealed class LegacyCache
{
    private readonly ConcurrentDictionary<string, object?> _items = new();
    public object? this[string key]
    {
        get => _items.TryGetValue(key, out var v) ? v : null;
        set { if (value == null) _items.TryRemove(key, out _); else _items[key] = value; }
    }
    public object? Get(string key) => this[key];
    public void Insert(string key, object value) => _items[key] = value;
    public object? Remove(string key) => _items.TryRemove(key, out var v) ? v : null;
}

/// <summary>เมธอดช่วยให้ IFormFile ใช้งานคล้าย HttpPostedFileBase เดิม</summary>
public static class FormFileExtensions
{
    /// <summary>แทน Request["name"] เดิม: อ่านจาก Form ก่อน แล้วค่อย Query</summary>
    public static string? Param(this HttpRequest r, string name)
    {
        if (r.HasFormContentType && r.Form.TryGetValue(name, out var f)) return f.ToString();
        return r.Query.TryGetValue(name, out var q) ? q.ToString() : null;
    }

    public static void Write(this HttpResponse r, string text) => r.WriteAsync(text).GetAwaiter().GetResult();

    public static int ContentLength(this IFormFile f) => (int)f.Length;
    public static Stream InputStream(this IFormFile f) => f.OpenReadStream();
    public static void SaveAs(this IFormFile f, string path)
    {
        using var fs = File.Create(path);
        f.CopyTo(fs);
    }
}
