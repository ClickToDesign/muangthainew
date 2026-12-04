using System.Web.Script.Serialization;
using log4net;
using MuangThai.Web.Data;
using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Services.Quotation;

public interface IQuotationService
{
    /// <summary>สร้างใบเสนอราคาจากแบบประกันที่เลือก (coverage = BuyKey เข้ารหัสคั่นด้วย ,) คืนเลขที่ข้อเสนอ</summary>
    (bool Success, string Message, string QuotationNo) Create(string coverage, string carBrand, string carBrandName, string carModel, string carModelName,
        string carYear, string engineSize, string carProv, string doorSize, string transmission, string fuelType);
}

/// <summary>ตรรกะสร้างใบเสนอราคา (ย้ายจาก Reports/Quotation.aspx.cs เดิม)</summary>
public sealed class QuotationService : IQuotationService
{
    private static readonly ILog log = LogManager.GetLogger(typeof(QuotationService));

    public (bool Success, string Message, string QuotationNo) Create(string coverage, string carBrand, string carBrandName, string carModel, string carModelName,
        string carYear, string engineSize, string carProv, string doorSize, string transmission, string fuelType)
    {

            
            try
            {
                var coverageList = new List<MTI_Coverage>();
                var json = new JavaScriptSerializer();
                var mtiService = new MuangThai.Web.MTIService.Service();
                foreach (var key in (coverage ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    string response = mtiService.GetAllCoverageFromRateOnWebServiceByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, AppConfig.SetDecrypt(key));
                    var list = json.Deserialize<List<MTI_Coverage>>(response);
                    AppConfig.ApplyCampaignTitleOverrides(list);
                    if (list != null && list.Count > 0) coverageList.Add(list[0]);
                }
                if (coverageList.Count == 0) return (false, "ไม่พบแบบประกันที่เลือก", "");

                using (var db = MtiDb.Create())
                {
                    string quotationNo = DocFormatClass.GetDocFormat(DocFormatClass.TableName.Quotation);
                    DocFormatClass.SetDocFormatUpdate(db, DocFormatClass.TableName.Quotation);
                    var head = new QuotationHeadMTI
                    {
                        BrokerID = AppConfig.BrokerID, AgentID = AppConfig.AgentID, AgentNo = AppConfig.AgentRefCode, QuotationNo = quotationNo,
                        QuotationDate = DateTime.Today, CarBrand = carBrand, CarBrandName = carBrandName, CarModel = carModel, CarModelName = carModelName,
                        CarYear = carYear, EngineSize = engineSize, JobType = '1', CarProv = carProv, FuelType = fuelType, DoorSize = doorSize, Transmission = transmission
                    };
                    db.QuotationHeadMTIs.Add(head);
                    db.SaveChanges();
                    foreach (var item in coverageList)
                    {
                        db.QuotationDetailMTIs.Add(new QuotationDetailMTI
                        {
                            QuotID = head.QuotID, ClassId = item.ClassId, ClassNo = item.ClassNo, ClassName = item.ClassName, CampaignCode = item.CampaignCode,
                            CampaignTitle = item.CampaignTitle, CampaignDescription = item.CampaignDescription, PackageCode = item.PackageCode,
                            VehicleCode = item.VehicleCode, VehicleKey = item.VehicleKey, PackageDescription = item.PackageDescription, WorkShop = item.WorkShop,
                            CanAssignDriver = item.CanAssignDriver, TPBI_PerPerson = item.TPBI_PerPerson, TPBI_PerTime = item.TPBI_PerTime, TPPD = item.TPPD,
                            Excess = item.Excess, FTSI = item.FTSI, ODSI_PerTime = item.ODSI_PerTime, Deduct_Schuldig = item.Deduct_Schuldig, Seat = item.Seat,
                            DriverCount = item.DriverCount, RohYoh1 = item.RohYoh1, PassengerCount = item.PassengerCount, RohYoh1_PerPerson = item.RohYoh1_PerPerson,
                            RohYoh2_PerPerson = item.RohYoh2_PerPerson, RohYoh3_PerTime = item.RohYoh3_PerTime, RohYoh1Premium = item.RohYoh1Premium,
                            RohYoh2Premium = item.RohYoh2Premium, RohYoh3Premium = item.RohYoh3Premium, Burglary = item.Burglary,
                            NameChangePremium = item.NameChangePremium, UnNameChangePremium = item.UnNameChangePremium,
                            SumBasePremAndAllRohYoh = item.SumBasePremAndAllRohYoh, Deduct = item.Deduct, Fleet = item.Fleet, NCBType = "",
                            NCBLoad = item.NCBLoad, OtherDisc = item.OtherDisc, TotalLoadDisc = item.TotalLoadDisc, PrevRateCalc = "", Gross = item.Gross,
                            Stamp = item.Stamp, Vat = item.Vat, NetPremium = item.NetPremium, CoverageDetail = item.CoverageDetail
                        });
                    }
                    db.SaveChanges();
                    return (true, "", quotationNo);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message, ex);
                return (false, ex.Message, "");
            }
    }
}
