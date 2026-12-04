using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MuangThai.Web.Authentication;
using MuangThai.Web.Authentication.Policies;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.Requests;
using MuangThai.Web.Models.Responses;
using MuangThai.Web.Services.Authentication;

namespace MuangThai.Web.Controllers;

/// <summary>
/// ยืนยันตัวตนด้วย Cookie (HttpOnly) แบบ same origin — แทน Session["MemID"/"UserID"] เดิม
///   POST /api/auth/login | /api/auth/admin/login | /api/auth/logout   GET /api/auth/me | /api/auth/permissions | /api/auth/csrf
/// </summary>
[Route("api/auth")]
public class AuthController : Controller
{
    private readonly IAuthService _auth; private readonly IAntiforgery _af;
    public AuthController(IAuthService auth, IAntiforgery af) { _auth = auth; _af = af; }

    /// <summary>ออก CSRF token: ตั้ง cookie XSRF-TOKEN (อ่านได้ด้วย JS) ให้ Angular ส่งกลับเป็น header X-XSRF-TOKEN อัตโนมัติ — เรียกใหม่หลังล็อกอิน/ล็อกเอาท์</summary>
    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult Csrf()
    {
        var t = _af.GetAndStoreTokens(HttpContext);
        Response.Cookies.Append("XSRF-TOKEN", t.RequestToken!, new CookieOptions { HttpOnly = false, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps, Path = "/" });
        return Ok(new { ok = true });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public IActionResult Login([FromBody] MemberLoginRequest r)
    {
        var (ok, msg) = _auth.LoginMember(r.Email ?? "", r.Password ?? "");
        return Json(new AuthResult(ok, msg));        // cookie ถูกออกโดย IdentityIssuer ก่อนส่ง response
    }

    [HttpPost("admin/login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public IActionResult AdminLogin([FromBody] AdminLoginRequest r)
    {
        var (ok, msg) = _auth.LoginAdmin(r.Username ?? "", r.Password ?? "");
        return Json(new AuthResult(ok, msg));
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? r)
    {
        var scope = (r?.Scope ?? "all").ToLowerInvariant();
        if (scope is "all" or "member") await HttpContext.SignOutAsync(AuthSchemes.Member);
        if (scope is "all" or "admin") await HttpContext.SignOutAsync(AuthSchemes.Admin);
        if (scope is "all" or "member") HttpContext.Session.Clear();
        return Json(new AuthResult(true, ""));
    }

    [HttpGet("me")]
    [AllowAnonymous]
    public IActionResult Me() => Json(Build());

    [HttpGet("permissions")]
    [AllowAnonymous]
    public IActionResult Permissions() => Json(Build().Permissions);

    private CurrentUser Build()
    {
        var p = new List<string>();
        if (AppConfig.IsMember) p.Add(MtiPolicies.Member);
        if (AppConfig.IsAgent) p.Add(MtiPolicies.Agent);
        if (AppConfig.IsWebAdmin) p.Add(MtiPolicies.Admin);
        if (AppConfig.IsWebAdmin || (AppConfig.IsMember && AppConfig.UserStatus == '1')) p.Add(MtiPolicies.ViewAll);
        return new CurrentUser(AppConfig.IsMember, AppConfig.IsWebAdmin, AppConfig.FullName, AppConfig.UserType.ToString(), AppConfig.UserStatus.ToString(),
            AppConfig.AgentID, AppConfig.AppVersion, p.ToArray());
    }
}
