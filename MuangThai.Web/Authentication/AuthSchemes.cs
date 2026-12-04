namespace MuangThai.Web.Authentication;

/// <summary>Member กับ Admin ล็อกอินพร้อมกันใน browser เดียวได้ (เหมือน Session เดิมที่แยก key) จึงแยก cookie 2 scheme</summary>
public static class AuthSchemes
{
    public const string Member = "MtiMember";
    public const string Admin = "MtiAdmin";
    public static readonly string[] All = [Member, Admin];
}
