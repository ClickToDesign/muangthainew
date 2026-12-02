using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Infrastructure;
using MuangThai.Web.Models;
using System.Collections.Generic;
using MuangThai.Web.Models.AppClass;

namespace MuangThai.Web.Reports.Dx
{
    public partial class RpQuotation : DevExpress.XtraReports.UI.XtraReport
    {
        string _quotationNo;
        string _carBrand;
        string _carBrandName;
        string _carModel;
        string _carModelName;
        string _carYear;
        string[] _packageID;
        public string returnQuotationNo;
        public RpQuotation(string carBrand, string carBrandName, string carModel, string carModelName, string carYear, string[] packageID, string quotationNo)
        {
            _quotationNo = quotationNo;
            _carBrand = carBrand;
            _carBrandName = carBrandName;
            _carModel = carModel;
            _carModelName = carModelName;
            _carYear = carYear;
            _packageID = packageID;
            InitializeComponent();
        }

        private void RpQuotation_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            List<MTI_Coverage> coverageList = new List<MTI_Coverage>();
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            RpQuotation_Sub reportSub = new RpQuotation_Sub();
            RpQuotation_Sub reportSub2 = new RpQuotation_Sub();

            var broker = from c in db.Brokers where c.BrokerID == AppConfig.BrokerID select c;
            foreach (var item in broker)
            {
                reportSub.Parameters["pmBrokerName"].Value = item.Prefix + " " + item.Name;
                reportSub.Parameters["pmBrokerAddress"].Value = string.Format("{0} แขวง{1} เขต{2} {3} {4}", item.Address, item.SubDistrict, item.District, item.Province, item.ZipCode);
                reportSub.Parameters["pmBrokerPhone"].Value = string.Format("โทรศัพท์ 02-665-4000 แฟกซ์ {1}", item.Phone, item.Fax);

                reportSub2.Parameters["pmBrokerName"].Value = reportSub.Parameters["pmBrokerName"].Value;
                reportSub2.Parameters["pmBrokerAddress"].Value = reportSub.Parameters["pmBrokerAddress"].Value;
                reportSub2.Parameters["pmBrokerPhone"].Value = reportSub.Parameters["pmBrokerPhone"].Value;

                if (!string.IsNullOrEmpty(item.LogoPath))
                {
                    //reportSub.Parameters["pmLogoPath"].Value = AppConfig.AdminURL + item.LogoPath;
                    //reportSub.Parameters["pmLogoPath"].Value = "../Content/images/MTI.jpg"; // AppHttp.MapPath(@"/Content/images/MTI.jpg"); // "../../../Content/images/MTI.jpg";
                    //reportSub2.Parameters["pmLogoPath"].Value = reportSub.Parameters["pmLogoPath"].Value;
                }
            }

            if (!string.IsNullOrEmpty(_quotationNo))
            {
                var headData = (from c in db.QuotationHeadMTIs where c.QuotationNo == _quotationNo  select new { c.QuotID, c.QuotationDate }).FirstOrDefault();
                coverageList = (from m in db.QuotationDetailMTIs
                                where m.QuotID == headData.QuotID
                                select new MTI_Coverage
                                {
                                    ClassId = m.ClassId,
                                    ClassNo = m.ClassNo,
                                    ClassName = m.ClassName,
                                    CampaignCode = m.CampaignCode,
                                    //CampaignTitle = m.CampaignTitle,
                                    CampaignTitle = string.Format("ประกันภัยรถยนต์ประเภท {0}{1}", m.ClassNo, m.ClassName.IndexOf('+') >= 0 ? "+" : ""),
                                    CampaignDescription = m.CampaignDescription,
                                    PackageCode = m.PackageCode,
                                    //PackageBeginDate = "",
                                    //PackageExpireDate = "",                                    
                                    VehicleCode = m.VehicleCode,
                                    VehicleKey = m.VehicleKey,
                                    PackageDescription = m.PackageDescription,
                                    WorkShop = m.WorkShop,
                                    CameraVerification = false,
                                    InstallCamera = false,
                                    CanAssignDriver = m.CanAssignDriver,
                                    LowestPremium = false,
                                    TPBI_PerPerson = m.TPBI_PerPerson,
                                    TPBI_PerTime = m.TPBI_PerTime,
                                    TPPD = m.TPPD,
                                    Excess = m.Excess,
                                    FTSI = m.FTSI,
                                    ODSI_PerTime = m.ODSI_PerTime,
                                    Deduct_Schuldig = m.Deduct_Schuldig,
                                    Seat = m.Seat,
                                    DriverCount = m.DriverCount,
                                    RohYoh1 = Convert.ToInt32(m.RohYoh1),
                                    PassengerCount = m.PassengerCount,
                                    RohYoh1_PerPerson = m.RohYoh1_PerPerson,
                                    RohYoh2_PerPerson = m.RohYoh2_PerPerson,
                                    RohYoh3_PerTime = m.RohYoh3_PerTime,
                                    RohYoh1Premium = m.RohYoh1Premium,
                                    RohYoh2Premium = m.RohYoh2Premium,
                                    RohYoh3Premium = m.RohYoh3Premium,
                                    NameChangePremium = m.NameChangePremium,
                                    UnNameChangePremium = m.UnNameChangePremium,
                                    SumBasePremAndAllRohYoh = m.SumBasePremAndAllRohYoh,
                                    Deduct = m.Deduct,
                                    DiscountGroupPCT = 0,
                                    DiscountHistoryPCT = 0,
                                    DiscountOtherPCT = 0,
                                    Fleet = m.Fleet,
                                    NCBType = m.NCBType,
                                    NCBLoad = m.NCBLoad,
                                    OtherDisc = m.OtherDisc,
                                    TotalLoadDisc = m.TotalLoadDisc,
                                    PrevRateCalc = 0,
                                    Gross = m.Gross,
                                    Stamp = m.Stamp,
                                    Vat = m.Vat,
                                    NetPremium = m.NetPremium,
                                    Burglary = m.Burglary,
                                    CoverageDetail = m.CoverageDetail
                                }).ToList();

                reportSub.DataSource = coverageList;
                reportSub.Parameters["pmQuotation"].Value = string.Format("ข้อเสนอเลขที่ {0}", _quotationNo);
                reportSub.Parameters["pmQuotationDate"].Value = string.Format("ข้อเสนอวันที่ {0}", headData.QuotationDate.ToString("d MMMM yyyy"));
                
                reportSub2.DataSource = coverageList;
                reportSub2.Parameters["pmQuotation"].Value = reportSub.Parameters["pmQuotation"].Value;
                reportSub2.Parameters["pmQuotationDate"].Value = reportSub.Parameters["pmQuotationDate"].Value;

                reportSub.Parameters["pmCarDetail"].Value = string.Format("รายละเอียดรถ {0} {1} ปี {2} ({3})", _carBrandName, _carModelName, _carYear, AppConfig.RateGroupName(coverageList.Select(c=>c.VehicleCode).FirstOrDefault()) );
                reportSub2.Parameters["pmCarDetail"].Value = reportSub.Parameters["pmCarDetail"].Value;
            }

            reportSub.Parameters["pmReportForName"].Value = "(สำหรับลูกค้า)";
            reportSub2.Parameters["pmReportForName"].Value = "(สำหรับธนาคาร)";

            xrSubreport1.ReportSource = reportSub;
            xrSubreport3.ReportSource = new RpQuotation_Sub1();
            xrSubreport2.ReportSource = reportSub2;

            this.returnQuotationNo = _quotationNo;
            //xrSubreport2.ReportSource = new RpQuotation_Sub(_carBrand, _carBrandName, _carModel, _carModelName, _carYear, _packageID, _quotationNo);
        }
    }
}
