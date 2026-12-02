using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Infrastructure;

namespace MuangThai.Web.Reports.Dx
{
    public partial class RpOrder : DevExpress.XtraReports.UI.XtraReport
    {
        int _polOrderID;
        public RpOrder(string id)
        {
            InitializeComponent();
            _polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
        }

        private void RpOrder_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            var data = from c in db.PolicyOrderMTIs
                       join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                       where c.PolOrderID == _polOrderID
                       select new { c, m };

            foreach (var item in data)
            {
                pmCampaignCode.Value = "( " + item.c.CampaignCode + " )";
                pmJobType.Value = item.c.JobType == '2' ? "Car to cash" : "Non Car to cash";
                pmLoanNumber.Value = item.c.LoanNumber;
                pmPropId.Value = item.c.PropId;
                pmCreateDate.Value = string.Format("{0} {1}, โดย{2}", item.c.ContractDt.ToString("dd/MM/yyyy"), item.c.ContractTime, item.c.InsuredBranchName );
                pmSaleCode.Value = item.c.SaleCode;
                pmAgentNo.Value = string.Format("{0} ({1})", item.c.AgentNo, item.c.InsuredBranchCd);
                pmCampaignName.Value = item.c.CampaignName;
                pmApplicationCode.Value = item.m.BuyCompulsory ? item.c.PropId : item.m.MTPropId;
                pmSumInsure.Value = item.m.SumInsured.ToString("#,##0");
                pmWrittenAmt.Value = item.c.WrittenAmt.ToString("#,##0.00");
                pmRevenueStampAmt.Value = item.c.RevenueStampAmt.ToString("#,##0.00");
                pmVatAmt.Value = item.c.VatAmt.ToString("#,##0.00");
                pmCurrentTermAmt.Value = item.c.CurrentTermAmt.ToString("#,##0.00");
                pmCoverDate.Value = string.Format("{0} - {1}", Convert.ToDateTime(item.c.EffectiveDt).ToString("dd/MM/yyyy"), Convert.ToDateTime(item.c.ExpirationDt).ToString("dd/MM/yyyy"));
                pmInsuredName.Value = string.Format("{0} {1} {2}", item.c.InsuredTitle, item.c.InsuredName, item.c.InsuredSurname);
                switch (item.c.InsuredType)
                {
                    case "1":
                        pmInsuredType.Value = "บุคคลธรรมดา";
                        pmInsuredUniqueID.Value = string.Format("ประเภทบัตร: บัตรประชาชน , เลขที่: {0}", item.c.InsuredUniqueID);
                        //pmInsuredUniqueIDstr.Value = "ประเภทบัตร :    บัตรประชาชน  ,  เลขที่  :";
                        //pmInsuredUniqueID.Value = item.c.InsuredUniqueID;
                        break;
                    case "2":
                        pmInsuredType.Value = "นิติบุคคล";
                        pmInsuredUniqueID.Value = string.Format("ประเภทบัตร: เลขที่นิติบุคคล , เลขที่: {0}", item.c.InsuredUniqueID);
                        //pmInsuredUniqueID.Value = "ประเภทบัตร :    เลขที่นิติบุคคล  ,  เลขที่  :";
                        //pmInsuredUniqueID.Value = item.c.InsuredUniqueID;
                        break;
                    case "3":
                        pmInsuredType.Value = "ชาวต่างชาติ";
                        pmInsuredUniqueID.Value = string.Format("ประเภทบัตร: Passport , เลขที่: {0}", item.c.InsuredUniqueID);
                        //pmInsuredUniqueID.Value = "ประเภทบัตร :    Passport , เลขที่  :";
                        //pmInsuredUniqueID.Value = item.c.InsuredUniqueID;
                        break;
                }
                pmGender.Value = item.c.Gender == "F" ? "หญิง" : "ชาย";
                pmBirthDt.Value = item.c.BirthDt != null ? Convert.ToDateTime(item.c.BirthDt).ToString("dd/MM/yyyy") : "";
                pmAge.Value = item.c.Age;
                pmNationalityName.Value = item.c.NationalityName;
                pmOccupationName.Value = item.c.OccupationName;
                pmOccupationDesc.Value = item.c.OccupationDesc;
                pmMobilePhoneNumber.Value = item.c.Cont_MobilePhone;
                pmPhoneNumber.Value = item.c.Cont_PhoneNumber;
                pmOfficePhoneNumber.Value = item.c.Cont_OfficePhone;
                pmEmailAddr.Value = item.c.Cont_EmailAddr;
                pmCont_HouseNo.Value = item.c.Cont_HouseNo;
                pmCont_VillageName.Value = item.c.Cont_VillageName;
                pmCont_VillageNo.Value = item.c.Cont_VillageNo;
                pmCont_Lane.Value = item.c.Cont_Lane;
                pmCont_Road.Value = item.c.Cont_Road;
                pmCont_SubDistrict.Value = item.c.Cont_SubDistrict;
                pmCont_District.Value = item.c.Cont_District;
                pmCont_Province.Value = item.c.Cont_Province;
                pmCont_PostalCode.Value = item.c.Cont_PostalCode;
                pmManufacturer.Value = item.m.Manufacturer;
                pmModel.Value = item.m.Model;
                pmRegisteredProvCd.Value = item.m.RegisteredProvCd;
                pmRegistration.Value = item.m.Registration;
                pmRegisteredYear.Value = item.m.RegisteredYear;
                pmSeatingCapacity.Value = item.m.SeatingCapacity;
                pmDisplacement.Value = item.m.Displacement;
                pmGrossVehOrCombinedWeight.Value = item.m.GrossVehOrCombinedWeight;
                pmChassisSerialNumber.Value = item.m.ChassisSerialNumber;
                pmEngineSerialNumber.Value = item.m.EngineSerialNumber;
                pmNationalityID.Value = item.c.NationalityID;
                pmRateGroup.Value = item.m.RateGroup;
                pmOrderStatus.Value = AppConfig.OrderStatusText(item.c.OrderStatus);
                pmOrderRemark.Value = item.c.CancelRemark;
            }
        }
    }
}
