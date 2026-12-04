namespace MuangThai.Web.Configuration;

public sealed class AuthOptions
{
    public const string Section = "Auth";
    /// <summary>Idle timeout (sliding) — เสนอ 30 นาที ปรับตาม Security Policy ลูกค้า</summary>
    public int IdleMinutes { get; set; } = 30;
    /// <summary>Absolute lifetime ของการล็อกอิน</summary>
    public int AbsoluteHours { get; set; } = 8;
    /// <summary>true = cookie ส่งได้เฉพาะ HTTPS (ค่าเริ่มต้นสำหรับ production) ปิดเฉพาะตอนรัน local ผ่าน http</summary>
    public bool SecureCookies { get; set; } = true;
    public int LoginPermitPerMinute { get; set; } = 10;
}
