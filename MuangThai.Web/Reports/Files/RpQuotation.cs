using MuangThai.Web.Infrastructure;
using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MuangThai.Web.Reports.Files
{
    /// <summary>
    /// ใบเสนอราคาประกันภัยรถยนต์ (PDF) — เขียนใหม่ด้วย QuestPDF แทน DevExpress XtraReports เดิม
    /// ใช้ API เดิม: new RpQuotation(...).ExportToPdf(path)
    /// สร้าง 2 ชุดต่อหนึ่งข้อเสนอ: "(สำหรับลูกค้า)" และ "(สำหรับธนาคาร)" ตามรายงานเดิม
    /// </summary>
    public class RpQuotation
    {
        private readonly string _quotationNo, _carBrandName, _carModelName, _carYear;
        public string returnQuotationNo;

        public RpQuotation(string carBrand, string carBrandName, string carModel, string carModelName, string carYear, string[] packageID, string quotationNo)
        {
            _quotationNo = quotationNo;
            _carBrandName = carBrandName;
            _carModelName = carModelName;
            _carYear = carYear;
            returnQuotationNo = quotationNo;
        }

        public void ExportToPdf(string filePath) => File.WriteAllBytes(filePath, ToPdfBytes());

        public byte[] ToPdfBytes()
        {
            PdfFonts.Ensure();
            var data = LoadData();
            return Document.Create(doc =>
            {
                foreach (var copyFor in new[] { "(สำหรับลูกค้า)", "(สำหรับธนาคาร)" })
                    doc.Page(page => Compose(page, data, copyFor));
            }).GeneratePdf();
        }

        private sealed record QuotData(string BrokerName, string BrokerAddress, string BrokerPhone, string QuotationText, string DateText, string CarDetail, List<MTI_Coverage> Items);

        private QuotData LoadData()
        {
            var db = new LinqDataClassesDataContext();
            string brokerName = "", brokerAddress = "", brokerPhone = "";
            var item = db.Brokers.FirstOrDefault(c => c.BrokerID == AppConfig.BrokerID);
            if (item != null)
            {
                brokerName = item.Prefix + " " + item.Name;
                brokerAddress = string.Format("{0} แขวง{1} เขต{2} {3} {4}", item.Address, item.SubDistrict, item.District, item.Province, item.ZipCode);
                brokerPhone = string.Format("โทรศัพท์ 02-665-4000 แฟกซ์ {0}", item.Fax);
            }

            var list = new List<MTI_Coverage>();
            string quotText = "", dateText = "", carDetail = "";
            if (!string.IsNullOrEmpty(_quotationNo))
            {
                var head = db.QuotationHeadMTIs.Where(c => c.QuotationNo == _quotationNo).Select(c => new { c.QuotID, c.QuotationDate }).FirstOrDefault();
                if (head != null)
                {
                    list = db.QuotationDetailMTIs.Where(m => m.QuotID == head.QuotID).AsEnumerable().Select(m => new MTI_Coverage
                    {
                        ClassNo = m.ClassNo,
                        ClassName = m.ClassName,
                        CampaignCode = m.CampaignCode,
                        CampaignTitle = string.Format("ประกันภัยรถยนต์ประเภท {0}{1}", m.ClassNo, m.ClassName.IndexOf('+') >= 0 ? "+" : ""),
                        VehicleCode = m.VehicleCode,
                        WorkShop = m.WorkShop,
                        TPBI_PerPerson = m.TPBI_PerPerson, TPBI_PerTime = m.TPBI_PerTime, TPPD = m.TPPD,
                        Excess = m.Excess, FTSI = m.FTSI, ODSI_PerTime = m.ODSI_PerTime,
                        RohYoh1_PerPerson = m.RohYoh1_PerPerson, RohYoh2_PerPerson = m.RohYoh2_PerPerson, RohYoh3_PerTime = m.RohYoh3_PerTime,
                        Burglary = m.Burglary, Gross = m.Gross, NetPremium = m.NetPremium
                    }).ToList();
                    quotText = string.Format("ข้อเสนอเลขที่ {0}", _quotationNo);
                    dateText = string.Format("ข้อเสนอวันที่ {0}", head.QuotationDate.ToString("d MMMM yyyy"));
                    carDetail = string.Format("รายละเอียดรถ {0} {1} ปี {2} ({3})", _carBrandName, _carModelName, _carYear,
                        AppConfig.RateGroupName(list.Select(c => c.VehicleCode).FirstOrDefault()));
                }
            }
            return new QuotData(brokerName, brokerAddress, brokerPhone, quotText, dateText, carDetail, list);
        }

        private static string N(decimal v) => v.ToString("#,##0.00");

        private static void Compose(PageDescriptor page, QuotData d, string copyFor)
        {
            page.Size(PageSizes.A4.Landscape());
            page.Margin(28);
            page.DefaultTextStyle(t => t.FontFamily(PdfFonts.Family).FontSize(10));

            page.Header().Column(col =>
            {
                col.Item().Row(row =>
                {
                    var logo = AppHttp.MapPath("~/Content/images/mti-logo96.png");
                    if (File.Exists(logo)) row.ConstantItem(70).Image(logo);
                    row.RelativeItem().PaddingLeft(10).Column(c =>
                    {
                        c.Item().Text(d.BrokerName).Bold().FontSize(12);
                        c.Item().Text(d.BrokerAddress);
                        c.Item().Text(d.BrokerPhone);
                    });
                    row.ConstantItem(200).AlignRight().Column(c =>
                    {
                        c.Item().Text(d.QuotationText).Bold();
                        c.Item().Text(d.DateText);
                    });
                });
                col.Item().PaddingVertical(6).AlignCenter().Text("ใบเสนอราคาประกันภัยรถยนต์ " + copyFor).Bold().FontSize(14);
                col.Item().PaddingBottom(6).Text(d.CarDetail);
            });

            page.Content().Table(t =>
            {
                t.ColumnsDefinition(c =>
                {
                    c.RelativeColumn(2.4f);                  // ประเภทกรมธรรม์
                    for (int i = 0; i < 10; i++) c.RelativeColumn(1.3f);
                });
                string[] heads =
                {
                    "ประเภทกรมธรรม์รถยนต์", "บาดเจ็บ/เสียชีวิต/คน", "บาดเจ็บ/เสียชีวิต/ครั้ง", "ทรัพย์สิน/ครั้ง",
                    "รถยนต์เสียหาย/ครั้ง", "สูญหาย/ไฟไหม้/ครั้ง", "อุบัติเหตุส่วนบุคคล/คน", "ค่ารักษาพยาบาล/คน",
                    "ประกันตัวผู้ขับขี่/ครั้ง", "โจรกรรมทรัพย์สินส่วนบุคคล", "เบี้ยประกันภัยรวม (บาท) (ไม่รวม พรบ.)"
                };
                IContainer HeadCell(IContainer c) => c.Border(0.5f).Background(Colors.Grey.Lighten3).Padding(3).AlignCenter().AlignMiddle();
                IContainer BodyCell(IContainer c) => c.Border(0.5f).Padding(3).AlignMiddle();

                t.Header(h => { foreach (var x in heads) h.Cell().Element(HeadCell).Text(x).Bold().FontSize(8.5f); });
                foreach (var m in d.Items)
                {
                    t.Cell().Element(BodyCell).Text(m.CampaignTitle + (string.IsNullOrEmpty(m.WorkShop) ? "" : " " + m.WorkShop) + " (" + m.CampaignCode + ")");
                    foreach (var v in new[]
                    {
                        m.TPBI_PerPerson, m.TPBI_PerTime, m.TPPD, m.ODSI_PerTime,
                        m.CampaignCode != "KMTP5" ? m.FTSI : 0m,
                        m.RohYoh1_PerPerson, m.RohYoh2_PerPerson, m.RohYoh3_PerTime, m.Burglary
                    })
                        t.Cell().Element(BodyCell).AlignRight().Text(N(v)).FontSize(8.5f);
                    t.Cell().Element(BodyCell).AlignRight().Text(N(m.NetPremium)).Bold().FontSize(9);
                }
            });

            page.Footer().Column(col =>
            {
                col.Item().Text("หมายเหตุ : ข้อเสนอนี้เป็นเพียงการเสนอราคาเบื้องต้น เบี้ยประกันภัยอาจเปลี่ยนแปลงตามเงื่อนไขของบริษัท").FontSize(9);
                col.Item().Text("รับประกันภัยโดย : บริษัท เมืองไทยประกันภัย จำกัด (มหาชน)").FontSize(9);
            });
        }
    }
}
