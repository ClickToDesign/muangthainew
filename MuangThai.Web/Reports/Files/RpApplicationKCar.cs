using MuangThai.Web.Infrastructure;
using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Reports.Files
{
    /// <summary>
    /// ใบคำขอเอาประกันภัยรถยนต์ (K-Car) — เขียนใหม่ด้วย QuestPDF แทน DevExpress XtraReports เดิม
    /// ตรรกะข้อมูล/การออกเลขที่ใบเสนอราคา/เรียก MTIService ยกมาจากรายงานเดิมทั้งหมด
    /// </summary>
    public class RpApplicationKCar
    {
        private readonly int _polOrderID;

        public RpApplicationKCar(string id)
        {
            _polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
        }

        public void ExportToPdf(string filePath) => File.WriteAllBytes(filePath, ToPdfBytes());

        private sealed class Form
        {
            public string CampaignCode = "", ReportDate = "", CustName = "", AgencyEmployee = "", QNumPremium = "", RateGroup = "",
                Manufacturer = "", Registration = "", Displacement = "", RegisteredYear = "", PropId = "", SaleType = "", PolTypeAlias = "",
                SumInsured = "", CurrentTermAmt = "", WorkShop = "", CPNetPrem = "", PremTotal = "", EffectiveDt = "", ExpirationDt = "",
                InsuredName = "", InsuredUniqueID = "", BirthDt = "", Address1 = "", Address2 = "", Address3 = "", MobilePhone = "",
                ChassisSerialNumber = "", EngineSerialNumber = "", SaleCode = "", InsuredBranchCd = "", InsuredBranchName = "",
                AgentEmail = "", PermitNo = "", ConsentName = "", ConsentSurname = "", ConsentPhone = "";
            public bool ShowConsent;
            public List<(string Label, string Value)> Coverage = new();
        }

        private Form Load()
        {
            var f = new Form();
            var db = new LinqDataClassesDataContext();

            var data = (from c in db.PolicyOrderMTIs
                        join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                        join a in db.Agents on c.AgentID equals a.AgentID into leftjoin1
                        from lj1 in leftjoin1.DefaultIfEmpty()
                        where c.PolOrderID == _polOrderID
                        select new { c, m, AgentEmail = lj1.Email, AgentPermitNo = lj1.PermitNo }).ToList();

            foreach (var item in data)
            {
                if (string.IsNullOrEmpty(item.c.QNumPremium))
                {
                    item.c.QNumPremium = DocFormatClass.GetDocFormat(DocFormatClass.TableName.Quotation);
                    DocFormatClass.SetDocFormatUpdate(db, DocFormatClass.TableName.Quotation);
                }

                f.CampaignCode = item.c.CampaignCode;
                f.ReportDate = item.c.ContractDt.ToString("dd/MM/yyyy");
                f.CustName = item.c.InsuredTitle + item.c.InsuredName + " " + item.c.InsuredSurname;
                f.AgencyEmployee = item.c.AgencyEmployee;
                f.QNumPremium = item.c.QNumPremium;
                f.RateGroup = item.m.RateGroup;
                f.Manufacturer = item.m.Manufacturer + "/" + item.m.Model;
                f.Registration = item.m.Registration;
                f.Displacement = Convert.ToString(item.m.Displacement);
                f.RegisteredYear = Convert.ToString(item.m.RegisteredYear);
                f.PropId = item.m.BuyCompulsory ? item.c.PropId : item.m.MTPropId;
                f.SaleType = item.c.SaleType == "2" ? "นอกสถานที่ของธนาคาร" : item.c.SaleType == "1" ? "สาขาธนาคาร" : "";

                string polTypeAlias = AppConfig.PolicyTypeList().Where(c => c.ItemID.Contains(item.c.CampaignCode)).Select(c => c.ItemAlias).FirstOrDefault();
                f.PolTypeAlias = !string.IsNullOrEmpty(polTypeAlias) ? polTypeAlias : item.m.PolicyTypeCd;

                if (db.QuotationHeadMTIs.Count(c => c.QuotationNo == item.c.QNumPremium) == 0)
                {
                    var json = new JavaScriptSerializer();
                    var mtiService = new MuangThai.Web.MTIService.Service();
                    var cov = json.Deserialize<MTI_CoverageByCode>(Convert.ToString(mtiService.GetCoverageByCampaignCodeAndPackageCode(
                        AppConfig.MTIUsername, AppConfig.MTIPassword, item.m.VehicleKey, item.c.CampaignCode, item.c.PackageCode)));
                    AppConfig.ApplyCampaignTitleOverrides(cov);

                    db.QuotationHeadMTIs.InsertOnSubmit(new QuotationHeadMTI
                    {
                        BrokerID = AppConfig.BrokerID, AgentID = AppConfig.AgentID, AgentNo = AppConfig.AgentRefCode,
                        QuotationNo = item.c.QNumPremium, QuotationDate = DateTime.Today, CarBrand = "", CarBrandName = item.m.Manufacturer,
                        CarModel = "", CarModelName = item.m.Model, CarYear = item.m.RegisteredYear, EngineSize = item.m.Displacement, JobType = '2'
                    });
                    db.SubmitChanges();
                    int quotID = db.QuotationHeadMTIs.Max(c => c.QuotID);

                    db.QuotationDetailMTIs.InsertOnSubmit(new QuotationDetailMTI
                    {
                        QuotID = quotID, ClassId = cov.ClassId, ClassNo = cov.ClassNo, ClassName = cov.ClassName, CampaignCode = cov.CampaignCode,
                        CampaignTitle = cov.CampaignTitle, CampaignDescription = cov.CampaignDescription, PackageCode = cov.PackageCode,
                        VehicleCode = cov.VehicleCode, VehicleKey = cov.VehicleKey, PackageDescription = cov.PackageDescription, WorkShop = cov.WorkShop,
                        CanAssignDriver = cov.CanAssignDriver, TPBI_PerPerson = cov.TPBI_PerPerson, TPBI_PerTime = cov.TPBI_PerTime, TPPD = cov.TPPD,
                        Excess = cov.Excess, FTSI = cov.FTSI, ODSI_PerTime = cov.ODSI_PerTime, Deduct_Schuldig = cov.Deduct_Schuldig, Seat = cov.Seat,
                        DriverCount = cov.DriverCount, RohYoh1 = cov.RohYoh1, PassengerCount = cov.PassengerCount, RohYoh1_PerPerson = cov.RohYoh1_PerPerson,
                        RohYoh2_PerPerson = cov.RohYoh2_PerPerson, RohYoh3_PerTime = cov.RohYoh3_PerTime, RohYoh1Premium = cov.RohYoh1Premium,
                        RohYoh2Premium = cov.RohYoh2Premium, RohYoh3Premium = cov.RohYoh3Premium, Burglary = cov.Burglary,
                        NameChangePremium = cov.NameChangePremium, UnNameChangePremium = cov.UnNameChangePremium,
                        SumBasePremAndAllRohYoh = cov.SumBasePremAndAllRohYoh, Deduct = cov.Deduct, Fleet = cov.Fleet, NCBType = "",
                        NCBLoad = cov.NCBLoad, OtherDisc = cov.OtherDisc, TotalLoadDisc = cov.TotalLoadDisc, PrevRateCalc = "", Gross = cov.Gross,
                        Stamp = cov.Stamp, Vat = cov.Vat, NetPremium = cov.NetPremium, CoverageDetail = cov.CoverageDetail
                    });
                    db.SubmitChanges();
                }

                var quo = (from d in db.QuotationDetailMTIs
                           join h in db.QuotationHeadMTIs on d.QuotID equals h.QuotID
                           where h.QuotationNo == item.c.QNumPremium
                           select d).ToList();
                foreach (var q in quo)
                {
                    f.Coverage.Clear();
                    f.Coverage.Add(("ความรับผิดต่อบุคคลภายนอก บาดเจ็บ/เสียชีวิต/ครั้ง", q.TPBI_PerTime.ToString("#,##0")));
                    f.Coverage.Add(("ความรับผิดต่อบุคคลภายนอก ทรัพย์สิน/ครั้ง", q.TPPD.ToString("#,##0")));
                    f.Coverage.Add(("ความเสียหายต่อรถยนต์/ครั้ง", q.CampaignCode != "KL2" ? q.ODSI_PerTime.ToString("#,##0") : "0.00"));
                    f.Coverage.Add(("สูญหาย/ไฟไหม้/ครั้ง", q.FTSI.ToString("#,##0")));
                    f.Coverage.Add(("ผู้ขับขี่และผู้โดยสาร (จำนวนคน)", (q.DriverCount + q.PassengerCount).ToString()));
                    f.Coverage.Add(("อุบัติเหตุส่วนบุคคล/คน", q.RohYoh1_PerPerson.ToString("#,##0")));
                    f.Coverage.Add(("ค่ารักษาพยาบาล/คน", q.RohYoh2_PerPerson.ToString("#,##0")));
                    f.Coverage.Add(("ประกันตัวผู้ขับขี่/ครั้ง", q.RohYoh3_PerTime.ToString("#,##0")));
                }

                f.SumInsured = item.m.SumInsured.ToString("#,##0.00");
                f.CurrentTermAmt = item.c.CurrentTermAmt.ToString("#,##0.00");
                f.WorkShop = item.m.WorkShop;
                f.CPNetPrem = item.m.BuyCompulsory ? item.m.CPNetPrem.ToString("#,##0.00") : "-";
                f.PremTotal = (item.c.CurrentTermAmt + item.m.CPNetPrem).ToString("#,##0.00");
                f.EffectiveDt = Convert.ToDateTime(item.c.EffectiveDt).ToString("dd/MM/yyyy");
                f.ExpirationDt = Convert.ToDateTime(item.c.ExpirationDt).ToString("dd/MM/yyyy");
                f.InsuredName = f.CustName;
                f.InsuredUniqueID = item.c.InsuredUniqueID;
                f.BirthDt = item.c.BirthDt != null ? Convert.ToDateTime(item.c.BirthDt).ToString("dd/MM/yyyy") : "";

                f.Address1 = string.Format("{0} {1} {2}",
                    !string.IsNullOrEmpty(item.c.Cont_HouseNo) ? "เลขที่ " + item.c.Cont_HouseNo : "",
                    !string.IsNullOrEmpty(item.c.Cont_VillageNo) ? "หมู่ " + item.c.Cont_VillageNo : "",
                    !string.IsNullOrEmpty(item.c.Cont_VillageName) ? "หมู่บ้าน " + item.c.Cont_VillageName : "");
                f.Address2 = string.Format("{0} {1} {2}",
                    !string.IsNullOrEmpty(item.c.Cont_Lane) ? "ซอย " + item.c.Cont_Lane : "",
                    !string.IsNullOrEmpty(item.c.Cont_Road) ? "ถนน " + item.c.Cont_Road : "",
                    !string.IsNullOrEmpty(item.c.Cont_SubDistrict) ? "แขวง/ตำบล " + item.c.Cont_SubDistrict : "");
                f.Address3 = string.Format("{0} {1} {2}",
                    !string.IsNullOrEmpty(item.c.Cont_District) ? "เขต/อำเภอ " + item.c.Cont_District : "",
                    !string.IsNullOrEmpty(item.c.Cont_Province) ? (item.c.Cont_Province.IndexOf("กรุงเทพ", StringComparison.Ordinal) >= 0 ? "" : "จังหวัด") + item.c.Cont_Province : "",
                    item.c.Cont_PostalCode);

                f.MobilePhone = item.c.Cont_MobilePhone;
                f.ChassisSerialNumber = item.m.ChassisSerialNumber;
                f.EngineSerialNumber = item.m.EngineSerialNumber;
                f.SaleCode = item.c.SaleCode;
                f.InsuredBranchCd = item.c.InsuredBranchCd;
                f.InsuredBranchName = item.c.InsuredBranchName;
                f.AgentEmail = item.AgentEmail;
                f.PermitNo = item.AgentPermitNo;

                // หนังสือยินยอม แสดงเฉพาะการขายนอกสถานที่ของธนาคาร (ตามรายงานเดิม)
                f.ShowConsent = item.c.SaleType == "2";
                if (f.ShowConsent && item.c.InsuredType != "2")
                {
                    f.ConsentName = item.c.InsuredName;
                    f.ConsentSurname = item.c.InsuredSurname;
                    f.ConsentPhone = item.c.Cont_MobilePhone;
                }
            }
            return f;
        }

        public byte[] ToPdfBytes()
        {
            PdfFonts.Ensure();
            var f = Load();
            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(t => t.FontFamily(PdfFonts.Family).FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(r =>
                        {
                            var logo = AppHttp.MapPath("~/Content/images/mti-logo96.png");
                            if (File.Exists(logo)) r.ConstantItem(60).Image(logo);
                            r.RelativeItem().PaddingLeft(10).AlignMiddle().Text("ใบคำขอเอาประกันภัยรถยนต์").Bold().FontSize(16);
                            r.ConstantItem(170).AlignRight().Column(c =>
                            {
                                c.Item().Text("วันที่ " + f.ReportDate);
                                c.Item().Text("เลขที่ข้อเสนอ " + f.QNumPremium);
                            });
                        });
                    });

                    page.Content().PaddingTop(8).Column(col =>
                    {
                        col.Spacing(8);
                        col.Item().Element(c => Section(c, "ข้อมูลผู้เอาประกันภัย", new[]
                        {
                            ("ชื่อ-นามสกุล", f.InsuredName), ("เลขบัตรประชาชน/เลขประจำตัวผู้เสียภาษี", f.InsuredUniqueID), ("วันเกิด", f.BirthDt),
                            ("ที่อยู่", (f.Address1 + " " + f.Address2 + " " + f.Address3).Trim()), ("โทรศัพท์มือถือ", f.MobilePhone)
                        }));
                        col.Item().Element(c => Section(c, "ข้อมูลรถยนต์", new[]
                        {
                            ("ยี่ห้อ/รุ่น", f.Manufacturer), ("ปีรถ", f.RegisteredYear), ("ขนาดเครื่องยนต์", f.Displacement), ("ทะเบียน", f.Registration),
                            ("เลขตัวถัง", f.ChassisSerialNumber), ("เลขเครื่องยนต์", f.EngineSerialNumber), ("กลุ่มอัตราเบี้ย", f.RateGroup), ("ประเภทการซ่อม", f.WorkShop)
                        }));
                        col.Item().Element(c => Section(c, "ข้อมูลกรมธรรม์", new[]
                        {
                            ("รหัสแคมเปญ", f.CampaignCode), ("ประเภทกรมธรรม์", f.PolTypeAlias), ("เลขที่รับแจ้ง", f.PropId),
                            ("วันที่เริ่มคุ้มครอง", f.EffectiveDt), ("วันที่สิ้นสุด", f.ExpirationDt), ("ทุนประกันภัย", f.SumInsured),
                            ("เบี้ยประกันภัย (ภาคสมัครใจ)", f.CurrentTermAmt), ("เบี้ยประกันภัย พ.ร.บ.", f.CPNetPrem), ("เบี้ยประกันภัยรวม", f.PremTotal)
                        }));
                        col.Item().Element(c => Section(c, "ความคุ้มครอง (บาท)", f.Coverage.Select(x => (x.Label, x.Value)).ToArray()));
                        col.Item().Element(c => Section(c, "ข้อมูลการขาย", new[]
                        {
                            ("ช่องทางขาย", f.SaleType), ("รหัสพนักงานขาย", f.SaleCode), ("สาขา", (f.InsuredBranchCd + " " + f.InsuredBranchName).Trim()),
                            ("ผู้ดูแล/ตัวแทน", f.AgencyEmployee), ("อีเมลตัวแทน", f.AgentEmail), ("เลขที่ใบอนุญาตตัวแทน", f.PermitNo)
                        }));
                    });

                    page.Footer().Row(r =>
                    {
                        r.RelativeItem().Text("รับประกันภัยโดย : บริษัท เมืองไทยประกันภัย จำกัด (มหาชน)").FontSize(8);
                        r.ConstantItem(120).AlignRight().Text(t => { t.Span("หน้า ").FontSize(8); t.CurrentPageNumber().FontSize(8); });
                    });
                });

                if (f.ShowConsent)
                    doc.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(28);
                        page.DefaultTextStyle(t => t.FontFamily(PdfFonts.Family).FontSize(11));
                        page.Content().Column(col =>
                        {
                            col.Spacing(10);
                            col.Item().AlignCenter().Text("หนังสือให้ความยินยอม").Bold().FontSize(16);
                            col.Item().Element(c => Section(c, "ผู้ให้ความยินยอม", new[]
                            {
                                ("ชื่อ", f.ConsentName), ("นามสกุล", f.ConsentSurname), ("โทรศัพท์", f.ConsentPhone)
                            }));
                            col.Item().PaddingTop(60).AlignRight().Text("ลงชื่อ ................................................. ผู้ให้ความยินยอม");
                        });
                    });
            }).GeneratePdf();
        }

        private static void Section(IContainer c, string title, (string Label, string Value)[] rows)
        {
            c.Border(0.5f).Column(col =>
            {
                col.Item().Background(Colors.Grey.Lighten3).Padding(4).Text(title).Bold();
                foreach (var (label, value) in rows)
                    col.Item().BorderTop(0.25f).BorderColor(Colors.Grey.Lighten1).Padding(3).Row(r =>
                    {
                        r.ConstantItem(210).Text(label);
                        r.RelativeItem().Text(value ?? "");
                    });
            });
        }
    }
}
