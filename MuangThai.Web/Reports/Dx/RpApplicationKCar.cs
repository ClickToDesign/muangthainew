using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Infrastructure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Reports.Dx
{
    public partial class RpApplicationKCar : DevExpress.XtraReports.UI.XtraReport
    {
        int _polOrderID;

        public RpApplicationKCar(string id)
        {
            InitializeComponent();
            _polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
        }

        private void RpApplicationKCar_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            xrPictureBox1.ImageSource = DevExpress.XtraPrinting.Drawing.ImageSource.FromFile(AppHttp.MapPath(@"/Content/images/mti-address-logo.png"));
            xrPictureBox2.ImageSource = DevExpress.XtraPrinting.Drawing.ImageSource.FromFile(AppHttp.MapPath(@"/Content/images/mti-logo96.png"));
            //this.xrPanel1.SizeF = new System.Drawing.SizeF(785.5257F, 270.7456F);

            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            var data = (from c in db.PolicyOrderMTIs
                        join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                        //join b in db.Benefits on c.Beneficiaries equals b.ClientNo into leftjoin
                        //from lj in leftjoin.DefaultIfEmpty()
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

                // --

                if (item.c.CampaignCode == "2PCARE")
                {

                }
                else if (item.c.CampaignCode == "KB2PG")
                {
                    xrLabel125.Text = "      2. การันตีคืนเงิน 30% กรณีไม่มีเคลมหรือเคลมเป็นฝ่ายถูก";
                    xrLabel127.Text = " ";
                    xrLabel126.Text = " ";
                }
                else
                {
                    xrLabel115.Text = " ";
                    xrLabel124.Text = " ";
                    xrLabel125.Text = " ";
                    xrLabel128.Text = " ";
                    xrLabel129.Text = " ";
                    xrLabel127.Text = " ";
                    xrLabel126.Text = " ";
                }

                pmCampaignCode.Value = item.c.CampaignCode;
                pmReportDate.Value = item.c.ContractDt.ToString("dd/MM/yyyy");
                pmCustName.Value = item.c.InsuredTitle + item.c.InsuredName + " " + item.c.InsuredSurname;
                pmAgencyEmployee.Value = item.c.AgencyEmployee;
                pmQNumPremium.Value = item.c.QNumPremium;
                pmRateGroup.Value = item.m.RateGroup;
                pmManufacturer.Value = item.m.Manufacturer + "/" + item.m.Model;
                pmRegistration.Value = item.m.Registration;
                pmDisplacement.Value = item.m.Displacement;
                pmRegisteredYear.Value = item.m.RegisteredYear;
                pmPropId.Value = item.m.BuyCompulsory ? item.c.PropId : item.m.MTPropId;
                pmSaleType.Value = item.c.SaleType == "2" ? "นอกสถานที่ของธนาคาร" : item.c.SaleType == "1" ? "สาขาธนาคาร" : "";

                string polTypeAlias = AppConfig.PolicyTypeList().Where(c => c.ItemID.Contains(item.c.CampaignCode)).Select(c => c.ItemAlias).FirstOrDefault();
                polTypeAlias = !string.IsNullOrEmpty(polTypeAlias) ? polTypeAlias : item.m.PolicyTypeCd;
                pmPolTypeAlias.Value = polTypeAlias;

                if (polTypeAlias == "2")
                {
                    // xrLabel18.Text = xrLabel18.Text + " กรณีชนยานพาหนะทางบก (รยภ.10)";
                }

                // --
                if (db.QuotationHeadMTIs.Where(c => c.QuotationNo == item.c.QNumPremium).Count() == 0)
                {
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                    MTI_CoverageByCode coverageData = json_serializer.Deserialize<MTI_CoverageByCode>(Convert.ToString(mtiService.GetCoverageByCampaignCodeAndPackageCode(AppConfig.MTIUsername, AppConfig.MTIPassword, item.m.VehicleKey, item.c.CampaignCode, item.c.PackageCode)));
                    AppConfig.ApplyCampaignTitleOverrides(coverageData);

                    db.QuotationHeadMTIs.InsertOnSubmit(new QuotationHeadMTI
                    {
                        BrokerID = AppConfig.BrokerID,
                        AgentID = AppConfig.AgentID,
                        AgentNo = AppConfig.AgentRefCode,
                        QuotationNo = item.c.QNumPremium,
                        QuotationDate = DateTime.Today,
                        CarBrand = "",
                        CarBrandName = item.m.Manufacturer,
                        CarModel = "",
                        CarModelName = item.m.Model,
                        CarYear = item.m.RegisteredYear,
                        EngineSize = item.m.Displacement,
                        JobType = '2'
                    });
                    db.SubmitChanges();
                    int quotID = db.QuotationHeadMTIs.Max(c => c.QuotID);

                    db.QuotationDetailMTIs.InsertOnSubmit(new QuotationDetailMTI
                    {
                        QuotID = quotID,
                        ClassId = coverageData.ClassId,
                        ClassNo = coverageData.ClassNo,
                        ClassName = coverageData.ClassName,
                        CampaignCode = coverageData.CampaignCode,
                        CampaignTitle = coverageData.CampaignTitle,
                        CampaignDescription = coverageData.CampaignDescription,
                        PackageCode = coverageData.PackageCode,
                        VehicleCode = coverageData.VehicleCode,
                        VehicleKey = coverageData.VehicleKey,
                        PackageDescription = coverageData.PackageDescription,
                        WorkShop = coverageData.WorkShop,
                        CanAssignDriver = coverageData.CanAssignDriver,
                        TPBI_PerPerson = coverageData.TPBI_PerPerson,
                        TPBI_PerTime = coverageData.TPBI_PerTime,
                        TPPD = coverageData.TPPD,
                        Excess = coverageData.Excess,
                        FTSI = coverageData.FTSI,
                        ODSI_PerTime = coverageData.ODSI_PerTime,
                        Deduct_Schuldig = coverageData.Deduct_Schuldig,
                        Seat = coverageData.Seat,
                        DriverCount = coverageData.DriverCount,
                        RohYoh1 = coverageData.RohYoh1,
                        PassengerCount = coverageData.PassengerCount,
                        RohYoh1_PerPerson = coverageData.RohYoh1_PerPerson,
                        RohYoh2_PerPerson = coverageData.RohYoh2_PerPerson,
                        RohYoh3_PerTime = coverageData.RohYoh3_PerTime,
                        RohYoh1Premium = coverageData.RohYoh1Premium,
                        RohYoh2Premium = coverageData.RohYoh2Premium,
                        RohYoh3Premium = coverageData.RohYoh3Premium,
                        Burglary = coverageData.Burglary,
                        NameChangePremium = coverageData.NameChangePremium,
                        UnNameChangePremium = coverageData.UnNameChangePremium,
                        SumBasePremAndAllRohYoh = coverageData.SumBasePremAndAllRohYoh,
                        Deduct = coverageData.Deduct,
                        Fleet = coverageData.Fleet,
                        NCBType = "",
                        NCBLoad = coverageData.NCBLoad,
                        OtherDisc = coverageData.OtherDisc,
                        TotalLoadDisc = coverageData.TotalLoadDisc,
                        PrevRateCalc = "",
                        Gross = coverageData.Gross,
                        Stamp = coverageData.Stamp,
                        Vat = coverageData.Vat,
                        NetPremium = coverageData.NetPremium,
                        CoverageDetail = coverageData.CoverageDetail
                    });
                    db.SubmitChanges();
                }

                var dataQuotat = (from d in db.QuotationDetailMTIs
                                  join h in db.QuotationHeadMTIs on d.QuotID equals h.QuotID
                                  where h.QuotationNo == item.c.QNumPremium
                                  select d).ToList();

                foreach (var itemQuo in dataQuotat)
                {
                    // xrLabel27.Text = itemQuo.TPBI_PerPerson.ToString("#,##0");
                    // xrLabel129.Text = itemQuo.Burglary.ToString("#,##0");
                    xrLabel30.Text = itemQuo.TPBI_PerTime.ToString("#,##0");
                    xrLabel32.Text = itemQuo.TPPD.ToString("#,##0");
                    xrLabel34.Text = itemQuo.CampaignCode != "KL2" ? itemQuo.ODSI_PerTime.ToString("#,##0") : "0.00";
                    xrLabel36.Text = itemQuo.FTSI.ToString("#,##0");
                    xrLabel43.Text = (itemQuo.DriverCount + itemQuo.PassengerCount).ToString();
                    xrLabel45.Text = (itemQuo.DriverCount + itemQuo.PassengerCount).ToString();
                    xrLabel38.Text = itemQuo.RohYoh1_PerPerson.ToString("#,##0");
                    xrLabel40.Text = itemQuo.RohYoh2_PerPerson.ToString("#,##0");
                    xrLabel42.Text = itemQuo.RohYoh3_PerTime.ToString("#,##0");
                }

                // --
                pmSumInsured.Value = item.m.SumInsured.ToString("#,##0.00");
                pmCurrentTermAmt.Value = item.c.CurrentTermAmt.ToString("#,##0.00");
                pmWorkShop.Value = item.m.WorkShop;
                pmCPNetPrem.Value = item.m.BuyCompulsory ? item.m.CPNetPrem.ToString("#,##0.00") : "-";
                pmPremTotal.Value = (item.c.CurrentTermAmt + item.m.CPNetPrem).ToString("#,##0.00");

                pmEffectiveDt.Value = Convert.ToDateTime(item.c.EffectiveDt).ToString("dd/MM/yyyy");
                pmExpirationDt.Value = Convert.ToDateTime(item.c.ExpirationDt).ToString("dd/MM/yyyy");

                pmInsuredName.Value = item.c.InsuredTitle + item.c.InsuredName + " " + item.c.InsuredSurname;
                pmInsuredUniqueID.Value = item.c.InsuredUniqueID;
                pmBirthDt.Value = item.c.BirthDt != null ? Convert.ToDateTime(item.c.BirthDt).ToString("dd/MM/yyyy") : "";

                pmAddress1.Value = string.Format("{0} {1} {2}",
                    !string.IsNullOrEmpty(item.c.Cont_HouseNo) ? "เลขที่ " + item.c.Cont_HouseNo : "",
                    !string.IsNullOrEmpty(item.c.Cont_VillageNo) ? "หมู่ " + item.c.Cont_VillageNo : "",
                    !string.IsNullOrEmpty(item.c.Cont_VillageName) ? "หมู่บ้าน " + item.c.Cont_VillageName : ""
                    );
                pmAddress2.Value = string.Format("{0} {1} {2}",
                    !string.IsNullOrEmpty(item.c.Cont_Lane) ? "ซอย " + item.c.Cont_Lane : "",
                    !string.IsNullOrEmpty(item.c.Cont_Road) ? "ถนน " + item.c.Cont_Road : "",
                !string.IsNullOrEmpty(item.c.Cont_SubDistrict) ? "แขวง/ตำบล " + item.c.Cont_SubDistrict : ""
                    );
                pmAddress3.Value = string.Format("{0} {1} {2}",
                    !string.IsNullOrEmpty(item.c.Cont_District) ? "เขต/อำเภอ " + item.c.Cont_District : "",
                    !string.IsNullOrEmpty(item.c.Cont_Province) ? (item.c.Cont_Province.IndexOf("กรุงเทพ") >= 0 ? "" : "จังหวัด") + item.c.Cont_Province : "",
                    item.c.Cont_PostalCode
                    );

                pmMobilePhone.Value = item.c.Cont_MobilePhone;
                pmChassisSerialNumber.Value = item.m.ChassisSerialNumber;
                pmEngineSerialNumber.Value = item.m.EngineSerialNumber;
                pmSaleCode.Value = item.c.SaleCode;
                pmInsuredBranchCd.Value = item.c.InsuredBranchCd;
                pmInsuredBranchName.Value = item.c.InsuredBranchName;
                pmAgentEmail.Value = item.AgentEmail;
                pmPermitNo.Value = item.AgentPermitNo;
                //xrLabel98.Text += " (เฉพาะประเภท 1" + polTypeAlias + ")";

                // --
                DetailReport.Visible = false;
                lbConsentName.Text = "";
                lbConsentSurname.Text = "";
                lbConsentPhone.Text = "";
                lbConsentCompName.Text = "";
                lbConsentTaxNo.Text = "";
                lbConsentCompPhone.Text = "";

                if (item.c.SaleType == "2")
                {
                    DetailReport.Visible = true;
                    if (item.c.InsuredType == "2")
                    {
                        lbConsentCompName.Text = "";
                        lbConsentTaxNo.Text = "";
                        lbConsentCompPhone.Text = "";
                    }
                    else
                    {
                        lbConsentName.Text = item.c.InsuredName;
                        lbConsentSurname.Text = item.c.InsuredSurname;
                        lbConsentPhone.Text = item.c.Cont_MobilePhone;
                    }
                }
            }

        }
    }
}
