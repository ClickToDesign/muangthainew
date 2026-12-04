namespace MuangThai.Web.Services.FileStorage;

/// <summary>
/// ไฟล์ที่อัปโหลดแล้วพักไว้ในดิสก์ชั่วคราว (เก็บเฉพาะ metadata ใน cache — ไม่เก็บ IFormFile ข้าม request)
/// API ตั้งใจให้เหมือน IFormFile เดิมเท่าที่โค้ดย้ายมาใช้ (FileName, Length, SaveAs)
/// </summary>
public sealed class TempUploadedFile
{
    public required string FileName { get; init; }
    public required string TempPath { get; init; }
    public long Length { get; init; }
    public string Extension => Path.GetExtension(FileName).ToLowerInvariant();
    public Stream OpenReadStream() => File.OpenRead(TempPath);
    public void SaveAs(string destinationPath) => File.Copy(TempPath, destinationPath, overwrite: true);
}
