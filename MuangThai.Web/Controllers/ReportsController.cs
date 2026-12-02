using Microsoft.AspNetCore.Mvc;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Reports;

namespace MuangThai.Web.Controllers
{
    /// <summary>แทน Reports/Preview.aspx เดิม (DevExpress Document Viewer): คืนไฟล์ PDF ให้เปิดในแท็บใหม่</summary>
    public class ReportsController : LegacyController
    {
        /// <summary>/Reports/Preview?report=application&amp;jobtype=1|2&amp;id=...   หรือ  ?report=rp_order&amp;id=...</summary>
        [HttpGet]
        public ActionResult Preview(string report, string jobtype, string id)
        {
            if (!AppConfig.IsMember) return Unauthorized();
            if (string.IsNullOrEmpty(id)) return BadRequest();
            try
            {
                if (report == "rp_order") return Pdf(ReportEngine.Order(id), "order.pdf");
                if (report == "application" && jobtype == "2") return Pdf(ReportEngine.ApplicationKCar(id), "application-kcar.pdf");
                if (report == "application" && jobtype == "1")
                {
                    int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
                    using var db = new LinqDataClassesDataContext();
                    var data = (from c in db.PolicyOrderMTIs
                                join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                                where c.PolOrderID == polOrderID
                                select new { m.ClassId, m.ClassNo, m.ClassName }).FirstOrDefault();
                    if (data == null) return NotFound();
                    bool hasClass = !string.IsNullOrEmpty(data.ClassName);
                    return Pdf(ReportEngine.Application(id, data.ClassName, hasClass), "application.pdf");
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "สร้างรายงานไม่สำเร็จ: " + ex.Message);
            }
        }

        private FileContentResult Pdf(byte[] bytes, string name) => File(bytes, "application/pdf", name);
    }
}
