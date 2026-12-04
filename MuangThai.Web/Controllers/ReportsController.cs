using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuangThai.Web.Authentication.Policies;
using MuangThai.Web.Reports.DataProviders;
using MuangThai.Web.Reports.Factories;

namespace MuangThai.Web.Controllers;

/// <summary>
/// ส่งออกรายงาน PDF (แทน Reports/Preview.aspx และ Quotation.aspx เดิม) — ตรวจสิทธิ์ Resource-level ทุกครั้ง
///   GET /api/reports/application/{id}/pdf | /api/reports/quotation/{no}/pdf | /api/reports/policy-order/{id}/pdf
/// </summary>
[Route("api/reports")]
[Authorize(Policy = MtiPolicies.Member)]
public class ReportsController : Controller
{
    private readonly IReportAccessProvider _access;
    public ReportsController(IReportAccessProvider access) => _access = access;

    [HttpGet("application/{id}/pdf")]
    public async Task<IActionResult> Application(string id)
    {
        var o = await _access.CheckOrderAsync(User, id);
        if (!o.Found) return NotFound();
        if (!o.Allowed) return Forbid();
        var bytes = o.JobType == "2" ? ReportFactory.ApplicationKCar(id) : ReportFactory.Application(id, o.ClassName, o.HasClass);
        return Pdf(bytes, o.JobType == "2" ? "application-kcar.pdf" : "application.pdf");
    }

    [HttpGet("policy-order/{id}/pdf")]
    public async Task<IActionResult> PolicyOrder(string id)
    {
        var o = await _access.CheckOrderAsync(User, id);
        if (!o.Found) return NotFound();
        if (!o.Allowed) return Forbid();
        return Pdf(ReportFactory.PolicyOrder(id), "policy-order.pdf");
    }

    [HttpGet("quotation/{no}/pdf")]
    public async Task<IActionResult> Quotation(string no)
    {
        var q = await _access.CheckQuotationAsync(User, no);
        if (!q.Found) return NotFound();
        if (!q.Allowed) return Forbid();
        return Pdf(ReportFactory.Quotation(q.CarBrand, q.CarBrandName, q.CarModel, q.CarModelName, q.CarYear, no), no + ".pdf");
    }

    private FileContentResult Pdf(byte[] b, string name)
    {
        Response.Headers["Cache-Control"] = "no-store";   // เอกสารมีข้อมูลส่วนบุคคล ไม่ให้แคชที่ browser/proxy
        return File(b, "application/pdf", name);
    }
}
