using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuangThai.Web.Authentication.Policies;

namespace MuangThai.Web.Controllers;

/// <summary>
/// จุดรับคำขอของ Angular Document Viewer (DevExpress) — ต้องล็อกอินสมาชิก และตรวจสิทธิ์รายงานใน MtiReportResolver
/// ไม่ใช้ CSRF header (ไลบรารีส่งคำขอเอง) แต่ถูกคุ้มครองด้วย SameSite=Lax + ตรวจ Origin ใน SecurityMiddleware และเป็นการอ่านรายงานเท่านั้น
/// </summary>
[Authorize(Policy = MtiPolicies.Member)]
[IgnoreAntiforgeryToken]
[Route("api/reporting/viewer")]
public class ReportViewerController : WebDocumentViewerController
{
    public ReportViewerController(IWebDocumentViewerMvcControllerService service) : base(service) { }

    [HttpGet, HttpPost]
    public override Task<IActionResult> Invoke() => base.Invoke();
}
