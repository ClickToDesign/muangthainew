using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using MuangThai.Web.Authentication;

namespace MuangThai.Web.Middleware;

/// <summary>
/// รวมตัวตนจาก cookie ทั้ง Member และ Admin เข้าเป็น HttpContext.User เดียว (ล็อกอินพร้อมกันได้เหมือน Session เดิม)
/// และลงทะเบียนให้ออก/ต่ออายุ cookie จากค่าที่พักไว้ก่อน response ส่ง (ดู IdentityIssuer)
/// </summary>
public sealed class PrincipalMergeMiddleware
{
    private readonly RequestDelegate _next;
    public PrincipalMergeMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx)
    {
        var identities = new List<ClaimsIdentity>();
        foreach (var scheme in AuthSchemes.All)
        {
            var r = await ctx.AuthenticateAsync(scheme);
            if (r.Succeeded && r.Principal?.Identity is ClaimsIdentity id) identities.Add(id);
        }
        if (identities.Count > 0) ctx.User = new ClaimsPrincipal(identities);
        ctx.Response.OnStarting(() => IdentityIssuer.FlushAsync(ctx));
        await _next(ctx);
    }
}
