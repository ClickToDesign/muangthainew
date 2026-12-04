using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using MuangThai.Web.Authentication.Claims;

namespace MuangThai.Web.Authentication;

/// <summary>
/// ตัวกลางเข้าถึงตัวตนผู้ใช้ (แทน Session["MemID"] ... ของเดิม): อ่านจาก claims ของ cookie
/// ส่วนการเขียน (Set) จะ "พัก" ไว้ในคำขอปัจจุบัน แล้ว IdentityIssuer ออก/ต่ออายุ cookie ให้ก่อนส่ง response
/// </summary>
public static class MtiIdentity
{
    private const string StageKey = "mti.identity.stage";

    public static Dictionary<string, string> Staged(HttpContext ctx)
        => (Dictionary<string, string>)(ctx.Items[StageKey] ??= new Dictionary<string, string>());

    public static string? Get(HttpContext? ctx, string type)
    {
        if (ctx == null) return null;
        if (ctx.Items.TryGetValue(StageKey, out var o) && o is Dictionary<string, string> st && st.TryGetValue(type, out var v)) return v;
        foreach (var id in ctx.User.Identities)
            if (id.IsAuthenticated && id.FindFirst(type) is { } c) return c.Value;
        return null;
    }

    public static void Set(HttpContext ctx, string type, string value) => Staged(ctx)[type] = value;
}

/// <summary>ออก cookie จากค่าที่พักไว้ (ล็อกอินใหม่) หรือต่ออายุเมื่อมีการแก้ค่า (เช่น แก้โปรไฟล์) — เรียกก่อน response เริ่มส่ง</summary>
public static class IdentityIssuer
{
    public static async Task FlushAsync(HttpContext ctx)
    {
        if (!ctx.Items.TryGetValue("mti.identity.stage", out var o) || o is not Dictionary<string, string> staged || staged.Count == 0) return;
        foreach (var (scheme, isAdmin) in new[] { (AuthSchemes.Member, false), (AuthSchemes.Admin, true) })
        {
            var keys = isAdmin ? MtiClaimTypes.AdminKeys : staged.Keys.Except(MtiClaimTypes.AdminKeys).ToArray();
            var mine = staged.Where(kv => keys.Contains(kv.Key)).ToDictionary(kv => kv.Key, kv => kv.Value);
            if (mine.Count == 0) continue;

            var existing = await ctx.AuthenticateAsync(scheme);
            var isNewLogin = isAdmin ? mine.ContainsKey(MtiClaimTypes.UserID) : mine.ContainsKey(MtiClaimTypes.MemID);
            if (!isNewLogin && !existing.Succeeded) continue;          // แก้ค่า แต่ยังไม่ได้ล็อกอิน scheme นี้

            var claims = new Dictionary<string, string>();
            if (!isNewLogin && existing.Principal != null)
                foreach (var c in existing.Principal.Claims) claims[c.Type] = c.Value;
            foreach (var kv in mine) claims[kv.Key] = kv.Value;

            var identity = new ClaimsIdentity(claims.Select(kv => new System.Security.Claims.Claim(kv.Key, kv.Value)), scheme);
            var props = new AuthenticationProperties { IsPersistent = false, AllowRefresh = true };
            if (!isNewLogin && existing.Properties != null)
                foreach (var kv in existing.Properties.Items) props.Items[kv.Key] = kv.Value;
            else
                props.Items["abs"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();   // เวลาเริ่มล็อกอิน (Absolute lifetime)
            await ctx.SignInAsync(scheme, new ClaimsPrincipal(identity), props);
        }
    }
}
