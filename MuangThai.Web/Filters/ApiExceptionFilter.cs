using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MuangThai.Web.Filters;

/// <summary>แปลง exception ที่ไม่ได้จัดการเป็น JSON มาตรฐาน (ไม่ส่ง stack/ข้อมูลภายใน/PII) พร้อม correlationId ให้ไล่ log ได้</summary>
public sealed class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _log;
    public ApiExceptionFilter(ILogger<ApiExceptionFilter> log) => _log = log;

    public void OnException(ExceptionContext c)
    {
        var id = c.HttpContext.TraceIdentifier;
        if (c.Exception is Microsoft.AspNetCore.Antiforgery.AntiforgeryValidationException)
        {
            c.Result = new ObjectResult(new { message = "CSRF token ไม่ถูกต้องหรือหมดอายุ", correlationId = id }) { StatusCode = 400 };
        }
        else if (c.Exception is UnauthorizedAccessException)
        {
            c.Result = new ObjectResult(new { message = "ไม่มีสิทธิ์ดำเนินการ", correlationId = id }) { StatusCode = 403 };
        }
        else
        {
            _log.LogError(c.Exception, "Unhandled exception {CorrelationId} {Path}", id, c.HttpContext.Request.Path.Value);
            c.Result = new ObjectResult(new { message = "เกิดข้อผิดพลาดในระบบ", correlationId = id }) { StatusCode = 500 };
        }
        c.ExceptionHandled = true;
    }
}
