namespace MuangThai.Web.Configuration;

/// <summary>ที่เก็บไฟล์ (path สัมพัทธ์จะอิง ContentRoot) — ไฟล์เอกสารส่วนบุคคลต้องอยู่นอก wwwroot และไม่ถูกแทนที่ตอน deploy</summary>
public sealed class StorageOptions
{
    public const string Section = "Storage";
    /// <summary>เนื้อหาเว็บสาธารณะที่ผู้ดูแลอัปโหลด (สไลด์/ทำไมต้องเรา/โลโก้บริษัท) เสิร์ฟที่ /FileResource</summary>
    public string PublicRoot { get; set; } = "Storage/Public";
    /// <summary>เอกสารส่วนบุคคล (ไฟล์แนบใบคำขอ) ดาวน์โหลดผ่าน API ที่ตรวจสิทธิ์เท่านั้น</summary>
    public string PrivateRoot { get; set; } = "Storage/Private";
    /// <summary>ไฟล์ชั่วคราวระหว่างอัปโหลดก่อนบันทึกใบคำขอ</summary>
    public string TempRoot { get; set; } = "Storage/Temp";
    /// <summary>Data Protection keys (ควรอยู่นอกโฟลเดอร์ publish)</summary>
    public string DataProtectionKeys { get; set; } = "Storage/Keys";
    public int TempTtlHours { get; set; } = 6;
    /// <summary>นามสกุลไฟล์ที่ยอมรับ</summary>
    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".pdf"];
    public long MaxFileBytes { get; set; } = 25L * 1024 * 1024;
}
