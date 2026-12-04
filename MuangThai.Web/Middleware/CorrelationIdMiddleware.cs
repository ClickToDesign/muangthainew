namespace MuangThai.Web.Middleware;

/// <summary>แนบ Correlation ID กับทุกคำขอ (header X-Correlation-ID) ใส่ใน log scope/log4net เพื่อไล่ปัญหาข้าม log โดยไม่ต้อง log ข้อมูลส่วนบุคคล</summary>
public sealed class CorrelationIdMiddleware
{
    public const string Header = "X-Correlation-ID";
    private readonly RequestDelegate _next; private readonly ILogger<CorrelationIdMiddleware> _log;
    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> log) { _next = next; _log = log; }

    public async Task Invoke(HttpContext ctx)
    {
        var id = ctx.Request.Headers[Header].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(id) || id.Length > 64 || !id.All(c => char.IsLetterOrDigit(c) || c == '-')) id = Guid.NewGuid().ToString("N");
        ctx.TraceIdentifier = id;
        ctx.Response.Headers[Header] = id;
        log4net.ThreadContext.Properties["cid"] = id;
        using (_log.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = id }))
        {
            try { await _next(ctx); }
            finally { log4net.ThreadContext.Properties.Remove("cid"); }
        }
    }
}
