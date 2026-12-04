using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using MuangThai.Web.Reports.Factories;

namespace MuangThai.Web.Reports.DataProviders;

/// <summary>
/// แปลงรหัสรายงานจาก Document Viewer เป็นรายงานจริง — ตรวจสิทธิ์ Resource-level ทุกครั้งก่อนสร้าง (ไม่ไว้ใจรหัสที่ client ส่งมา)
/// รูปแบบรหัส: application:{id เข้ารหัส} | policy-order:{id เข้ารหัส} | quotation:{เลขที่ใบเสนอราคา}
/// </summary>
public sealed class MtiReportResolver : IWebDocumentViewerReportResolver
{
    private readonly IReportAccessProvider _access; private readonly IHttpContextAccessor _http;
    public MtiReportResolver(IReportAccessProvider access, IHttpContextAccessor http) { _access = access; _http = http; }

    public XtraReport Resolve(string reportEntry)
    {
        var user = _http.HttpContext?.User ?? throw new UnauthorizedAccessException();
        if (user.Identity?.IsAuthenticated != true) throw new UnauthorizedAccessException();
        var i = (reportEntry ?? "").IndexOf(':');
        if (i <= 0) throw new ArgumentException("รหัสรายงานไม่ถูกต้อง");
        string kind = reportEntry[..i], key = reportEntry[(i + 1)..];

        switch (kind)
        {
            case "application":
            case "policy-order":
            {
                var o = _access.CheckOrderAsync(user, key).GetAwaiter().GetResult();
                if (!o.Found || !o.Allowed) throw new UnauthorizedAccessException("ไม่มีสิทธิ์เข้าถึงเอกสาร");
                return kind == "application" ? ReportFactory.CreateApplication(key, o.JobType, o.ClassName, o.HasClass) : ReportFactory.CreatePolicyOrder(key);
            }
            case "quotation":
            {
                var q = _access.CheckQuotationAsync(user, key).GetAwaiter().GetResult();
                if (!q.Found || !q.Allowed) throw new UnauthorizedAccessException("ไม่มีสิทธิ์เข้าถึงเอกสาร");
                return ReportFactory.CreateQuotation(q.CarBrand, q.CarBrandName, q.CarModel, q.CarModelName, q.CarYear, key);
            }
            default: throw new ArgumentException("ชนิดรายงานไม่รองรับ");
        }
    }
}
