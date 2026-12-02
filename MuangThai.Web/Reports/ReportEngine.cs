using DevExpress.XtraReports.UI;
using MuangThai.Web.Infrastructure;

namespace MuangThai.Web.Reports
{
    /// <summary>
    /// เลือกเครื่องมือสร้าง PDF ตามค่า Reports:Engine ใน config
    ///   "DevExpress" (ค่าเริ่มต้น) = รายงานเดิม (XtraReports 25.1 ย้ายจาก 17.2) หน้าตาเหมือนต้นฉบับ
    ///   "QuestPDF"                  = รุ่นที่เขียนใหม่ (ไม่ต้องใช้ license DevExpress)
    /// </summary>
    public static class ReportEngine
    {
        public static bool UseDevExpress => !string.Equals(AppHttp.Config["Reports:Engine"], "QuestPDF", StringComparison.OrdinalIgnoreCase);

        public static byte[] ToPdf(XtraReport report)
        {
            using var ms = new MemoryStream();
            report.CreateDocument();
            report.ExportToPdf(ms);
            return ms.ToArray();
        }

        public static byte[] Quotation(string carBrand, string carBrandName, string carModel, string carModelName, string carYear, string quotationNo)
            => UseDevExpress
                ? ToPdf(new Dx.RpQuotation(carBrand, carBrandName, carModel, carModelName, carYear, new string[0], quotationNo))
                : new Files.RpQuotation(carBrand, carBrandName, carModel, carModelName, carYear, new string[0], quotationNo).ToPdfBytes();

        public static byte[] ApplicationKCar(string id)
            => UseDevExpress ? ToPdf(new Dx.RpApplicationKCar(id)) : new Files.RpApplicationKCar(id).ToPdfBytes();

        /// <summary>ใบคำขอ jobtype=1: เลือกแบบตามประเภทประกัน (เดียวกับ Reports/Preview.aspx เดิม)</summary>
        public static byte[] Application(string id, string className, bool hasClass)
        {
            XtraReport report = !hasClass ? new Dx.RpApplication(id)
                : (className ?? "").Contains('+') ? new Dx.RpApplication_2(id) : new Dx.RpApplication_1(id);
            return ToPdf(report);
        }

        public static byte[] Order(string id) => ToPdf(new Dx.RpOrder(id) { Name = "ข้อมูลกรมธรรม์" });
    }
}
