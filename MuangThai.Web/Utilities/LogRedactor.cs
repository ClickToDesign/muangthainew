using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace MuangThai.Web.Utilities;

/// <summary>
/// ปิดบังข้อมูลส่วนบุคคลก่อนเขียน log (ชื่อ นามสกุล เลขบัตร เบอร์โทร อีเมล ที่อยู่ วันเกิด รหัสผ่าน เนื้อหาอีเมล)
/// ใช้กับ payload JSON ที่ส่ง/รับกับ MTI — ค่าอื่น (รหัสเอกสาร ราคา สถานะ) ยังอยู่เพื่อไล่ปัญหาได้
/// </summary>
public static class LogRedactor
{
    private const string Mask = "***";
    private static readonly Regex SensitiveKey = new(
        @"(name|surname|fname|lname|title|idcard|citizen|taxid|passport|birth|dob|email|mail|phone|mobile|tel|fax|address|addr|district|province|postcode|zip|password|passwd|pwd|secret|token|body|subject|license|plate|owner|insured|beneficiar|remark|contact|nickname|gender|sex)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex SensitiveExact = new(@"^(form|from|to|cc|bcc|sender|receiver|recipient)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Email = new(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}", RegexOptions.Compiled);
    private static readonly Regex LongDigits = new(@"\b\d{9,}\b", RegexOptions.Compiled);   // เลขบัตร/เบอร์โทร ที่หลุดอยู่ในข้อความอิสระ

    public static string Redact(object? payload)
    {
        if (payload == null) return "";
        var text = payload as string ?? Newtonsoft.Json.JsonConvert.SerializeObject(payload);
        try
        {
            var token = JToken.Parse(text);
            Walk(token);
            return Scrub(token.ToString(Newtonsoft.Json.Formatting.None));
        }
        catch (Newtonsoft.Json.JsonException) { return Scrub(text); }    // ไม่ใช่ JSON (เช่น XML/ข้อความ) → ล้างเฉพาะรูปแบบที่รู้จัก
    }

    private static void Walk(JToken t)
    {
        if (t is JObject o)
            foreach (var p in o.Properties().ToList())
            {
                if ((SensitiveKey.IsMatch(p.Name) || SensitiveExact.IsMatch(p.Name)) && p.Value.Type != JTokenType.Null) p.Value = Mask;
                else Walk(p.Value);
            }
        else if (t is JArray a) foreach (var i in a) Walk(i);
        else if (t is JValue v && v.Type == JTokenType.String)
        {
            // payload ของ MTI บางชนิดซ้อน JSON เป็นสตริง
            var s = (string?)v.Value;
            if (!string.IsNullOrEmpty(s) && (s.TrimStart().StartsWith("{") || s.TrimStart().StartsWith("[")))
            {
                try { var inner = JToken.Parse(s); Walk(inner); v.Value = inner.ToString(Newtonsoft.Json.Formatting.None); } catch { }
            }
        }
    }

    private static string Scrub(string s) => LongDigits.Replace(Email.Replace(s, Mask), Mask);
}
