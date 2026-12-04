namespace MuangThai.Web.Middleware;

/// <summary>Security headers + กันคำขอเปลี่ยนข้อมูลจากต่าง Origin (ชั้นเสริมของ SameSite และ Anti-forgery token)</summary>
public sealed class SecurityMiddleware
{
    private readonly RequestDelegate _next;
    public SecurityMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx)
    {
        var h = ctx.Response.Headers;
        h["X-Content-Type-Options"] = "nosniff";
        h["X-Frame-Options"] = "SAMEORIGIN";
        h["Referrer-Policy"] = "strict-origin-when-cross-origin";
        h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

        var m = ctx.Request.Method;
        if (!(HttpMethods.IsGet(m) || HttpMethods.IsHead(m) || HttpMethods.IsOptions(m)) && ctx.Request.Headers.TryGetValue("Origin", out var origin))
        {
            if (!Uri.TryCreate(origin.ToString(), UriKind.Absolute, out var o) || !string.Equals(o.Authority, ctx.Request.Host.Value, StringComparison.OrdinalIgnoreCase))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                await ctx.Response.WriteAsync("Cross-origin request blocked");
                return;
            }
        }
        await _next(ctx);
    }
}
