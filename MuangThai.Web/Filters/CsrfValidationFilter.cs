using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MuangThai.Web.Filters;

/// <summary>ตรวจ Anti-forgery token (header X-XSRF-TOKEN) ทุกคำขอที่เปลี่ยนข้อมูล (POST/PUT/PATCH/DELETE)</summary>
public sealed class CsrfValidationFilter : IAsyncAuthorizationFilter
{
    private readonly IAntiforgery _af;
    public CsrfValidationFilter(IAntiforgery af) => _af = af;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext c)
    {
        if (c.ActionDescriptor.EndpointMetadata.OfType<IgnoreAntiforgeryTokenAttribute>().Any()) return;
        var m = c.HttpContext.Request.Method;
        if (HttpMethods.IsGet(m) || HttpMethods.IsHead(m) || HttpMethods.IsOptions(m) || HttpMethods.IsTrace(m)) return;
        try { await _af.ValidateRequestAsync(c.HttpContext); }
        catch (AntiforgeryValidationException)
        {
            c.Result = new ObjectResult(new { message = "CSRF token ไม่ถูกต้องหรือหมดอายุ", correlationId = c.HttpContext.TraceIdentifier }) { StatusCode = 400 };
        }
    }
}
