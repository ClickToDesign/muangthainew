using DevExpress.XtraReports.UI;
using MuangThai.Web.Reports.Applications;
using MuangThai.Web.Reports.PolicyOrders;
using MuangThai.Web.Reports.Quotations;

namespace MuangThai.Web.Reports.Factories;

/// <summary>สร้างรายงาน DevExpress (ประกอบ Report + ส่งออก PDF) — แยกจาก Controller/Authorization</summary>
public static class ReportFactory
{
    public static byte[] ToPdf(XtraReport report)
    {
        using var ms = new MemoryStream();
        report.CreateDocument();
        report.ExportToPdf(ms);
        return ms.ToArray();
    }

    // ---- สร้าง XtraReport (ใช้ทั้งส่งออก PDF โดยตรง และ Document Viewer) ----
    public static XtraReport CreateQuotation(string carBrand, string carBrandName, string carModel, string carModelName, string carYear, string quotationNo)
        => new RpQuotation(carBrand, carBrandName, carModel, carModelName, carYear, new string[0], quotationNo);

    /// <summary>ใบคำขอ: jobType 2 = K-Car; อื่น ๆ เลือกแบบตามประเภทประกัน (ClassName มี "+" → RpApplication_2)</summary>
    public static XtraReport CreateApplication(string id, string jobType, string? className, bool hasClass)
        => jobType == "2" ? new RpApplicationKCar(id)
         : !hasClass ? new RpApplication(id)
         : (className ?? "").Contains('+') ? new RpApplication_2(id) : new RpApplication_1(id);

    public static XtraReport CreatePolicyOrder(string id) => new RpOrder(id) { Name = "ข้อมูลกรมธรรม์" };

    public static byte[] Quotation(string carBrand, string carBrandName, string carModel, string carModelName, string carYear, string quotationNo)
        => ToPdf(CreateQuotation(carBrand, carBrandName, carModel, carModelName, carYear, quotationNo));

    public static byte[] ApplicationKCar(string id) => ToPdf(CreateApplication(id, "2", null, false));

    public static byte[] Application(string id, string? className, bool hasClass) => ToPdf(CreateApplication(id, "1", className, hasClass));

    public static byte[] PolicyOrder(string id) => ToPdf(CreatePolicyOrder(id));
}
