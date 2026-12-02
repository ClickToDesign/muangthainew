using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using DevExpress.XtraReports.UI;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Infrastructure;
using DevExpress.XtraPrinting.Drawing;
using System.Web.Script.Serialization;
using MuangThai.Web.Models;
using System.Collections.Generic;
using DevExpress.XtraPrinting.BarCode;

namespace MuangThai.Web.Reports.Dx
{
    public partial class RpApplication : DevExpress.XtraReports.UI.XtraReport
    {
        int _polOrderID;
        DevExpress.XtraPrinting.Drawing.ImageSource _iconChecked = DevExpress.XtraPrinting.Drawing.ImageSource.FromFile(AppHttp.MapPath(@"/Content/images/checked-symbol.png"));

        public RpApplication(string id)
        {
            InitializeComponent();
            _polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
        }

        private void RpApplication_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            var data = from c in db.PolicyOrderMTIs
                       join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                       join b in db.Benefits on c.Beneficiaries equals b.ClientNo into leftjoin
                       from lj in leftjoin.DefaultIfEmpty()
                       where c.PolOrderID == _polOrderID
                       select new { c, m, lj.BenefitName, PropId = m.BuyCompulsory ? c.PropId : m.MTPropId };

            foreach (var item in data)
            {
                picBuyCompulsory.ImageSource = item.m.BuyCompulsory ? _iconChecked : null;
                picBroker.ImageSource = _iconChecked;
                picLicenseNo.ImageSource = _iconChecked;
                pmCurrentTermAmt.Value = item.m.BuyCompulsory ? (item.c.CurrentTermAmt + item.m.CPNetPrem).ToString("#,##0.00") : item.c.CurrentTermAmt.ToString("#,##0.00");
                pmPropId.Value = item.PropId;
                pmLicenseNo.Value = "2/2547"; //item.PermitNo;
                // --
                pmPropID_1.Value = " ";
                pmPropID_2.Value = " ";
                pmPropID_3.Value = " ";
                pmPropID_4.Value = " ";
                pmPropID_5.Value = " ";
                pmPropID_6.Value = " ";
                pmPropID_7.Value = " ";
                pmPropID_8.Value = " ";
                pmPropID_9.Value = " ";
                pmPropID_10.Value = " ";
                if (item.PropId.Length > 0)
                {
                    char[] array = item.PropId.ToCharArray();
                    try { pmPropID_1.Value = array[0]; } catch { }
                    try { pmPropID_2.Value = array[1]; } catch { }
                    try { pmPropID_3.Value = array[2]; } catch { }
                    try { pmPropID_4.Value = array[3]; } catch { }
                    try { pmPropID_5.Value = array[4]; } catch { }
                    try { pmPropID_6.Value = array[5]; } catch { }
                    try { pmPropID_7.Value = array[6]; } catch { }
                    try { pmPropID_8.Value = array[7]; } catch { }
                    try { pmPropID_9.Value = array[8]; } catch { }
                    try { pmPropID_10.Value = array[9]; } catch { }
                }


                pmEmpCode_1.Value = " ";
                pmEmpCode_2.Value = " ";
                pmEmpCode_3.Value = " ";
                pmEmpCode_4.Value = " ";
                pmEmpCode_5.Value = " ";
                pmEmpCode_6.Value = " ";

                if (item.c.SaleCode.Length > 0)
                {
                    //char[] array = AppConfig.EmployeeCode.ToCharArray();
                    char[] array = item.c.SaleCode.ToCharArray();
                    try { pmEmpCode_1.Value = array[0]; } catch { }
                    try { pmEmpCode_2.Value = array[1]; } catch { }
                    try { pmEmpCode_3.Value = array[2]; } catch { }
                    try { pmEmpCode_4.Value = array[3]; } catch { }
                    try { pmEmpCode_5.Value = array[4]; } catch { }
                    try { pmEmpCode_6.Value = array[5]; } catch { }
                }

                pmAgentRef_1.Value = " ";
                pmAgentRef_2.Value = " ";
                pmAgentRef_3.Value = " ";
                pmAgentRef_4.Value = " ";
                pmAgentRef_5.Value = " ";
                pmAgentRef_6.Value = " ";
                pmAgentRef_7.Value = " ";
                pmAgentRef_8.Value = " ";

                if (item.c.AgentNo.Length > 0)
                {
                    //char[] array = AppConfig.AgentRefCode.ToCharArray();
                    char[] array = item.c.AgentNo.ToCharArray();
                    try { pmAgentRef_1.Value = array[0]; } catch { }
                    try { pmAgentRef_2.Value = array[1]; } catch { }
                    try { pmAgentRef_3.Value = array[2]; } catch { }
                    try { pmAgentRef_4.Value = array[3]; } catch { }
                    try { pmAgentRef_5.Value = array[4]; } catch { }
                    try { pmAgentRef_6.Value = array[5]; } catch { }
                    try { pmAgentRef_7.Value = array[6]; } catch { }
                    try { pmAgentRef_8.Value = array[7]; } catch { }
                }

                pmInsuredName.Value = string.Format("{0}{1} {2}", item.c.InsuredTitle, item.c.InsuredName, item.c.InsuredSurname);
                if (item.c.InsuredUniqueID.Length > 0)
                {
                    char[] array = item.c.InsuredUniqueID.ToCharArray();
                    try { pmIDCard_01.Value = array[0]; } catch { }
                    try { pmIDCard_02.Value = array[1]; } catch { }
                    try { pmIDCard_03.Value = array[2]; } catch { }
                    try { pmIDCard_04.Value = array[3]; } catch { }
                    try { pmIDCard_05.Value = array[4]; } catch { }
                    try { pmIDCard_06.Value = array[5]; } catch { }
                    try { pmIDCard_07.Value = array[6]; } catch { }
                    try { pmIDCard_08.Value = array[7]; } catch { }
                    try { pmIDCard_09.Value = array[8]; } catch { }
                    try { pmIDCard_10.Value = array[9]; } catch { }
                    try { pmIDCard_11.Value = array[10]; } catch { }
                    try { pmIDCard_12.Value = array[11]; } catch { }
                    try { pmIDCard_13.Value = array[12]; } catch { }
                }

                if (item.c.InsuredUniqueExpDate != null)
                {
                    DateTime date = Convert.ToDateTime(item.c.InsuredUniqueExpDate);
                    pmInsuredUniqueExpDate.Value = string.Format("{0}          {1}          {2}", date.Day.ToString("0#"), date.Month.ToString("0#"), date.Year + 543);
                }

                if (item.c.BirthDt != null)
                {
                    DateTime date = Convert.ToDateTime(item.c.BirthDt);
                    pmBirthDt.Value = string.Format("{0}          {1}          {2}", date.Day.ToString("0#"), date.Month.ToString("0#"), date.Year + 543);
                }

                pmPolTypeNum.Value = "1";
                List<FilterItemModel> policyTypeList = AppConfig.PolicyTypeList();
                foreach (var poltype in policyTypeList)
                {
                    if (poltype.ItemID.Split('_')[1].ToUpper() == item.c.CampaignCode.ToUpper())
                    {
                        pmPolTypeNum.Value = poltype.ItemAlias;
                    }
                }

                //try
                //{
                //    pmPolTypeNum.Value = item.c.CampaignName.Split(' ')[1];
                //}
                //catch {
                //    pmPolTypeNum.Value = "";
                //}

                pmRateGroupName.Value = "(" + AppConfig.RateGroupName(item.m.RateGroup) + ") (" + item.c.CampaignCode + ")";

                pmIncomePerMonth.Value = SetData(item.c.IncomePerMonth);
                pmAge.Value = SetData(item.c.Age);
                chbNationalityThai.Checked = item.c.NationalityID == "THA";
                chbNationalityOther.Checked = item.c.NationalityID != "THA";
                pmNationalityName.Value = item.c.NationalityID != "THA" ? item.c.NationalityName : "";
                chbGenderM.Checked = item.c.Gender == "M";
                chbGenderF.Checked = item.c.Gender == "F";
                pmOccupationName.Value = SetData(item.c.OccupationName);
                pmOccupationDesc.Value = SetData(item.c.OccupationDesc);
                pmHouseNo.Value = SetData(item.c.HouseNo);
                pmVillageName.Value = SetData(item.c.VillageName);
                pmVillageNo.Value = SetData(item.c.VillageNo);
                pmLane.Value = SetData(item.c.Lane);
                pmRoad.Value = SetData(item.c.Road);
                pmSubDistrict.Value = SetData(item.c.SubDistrict);
                pmDistrict.Value = SetData(item.c.District);
                pmProvince.Value = SetData(item.c.Province);
                pmPostalCode.Value = SetData(item.c.PostalCode);
                pmMobilePhoneNumber.Value = SetData(item.c.MobilePhoneNumber);
                pmPhoneNumber.Value = SetData(item.c.PhoneNumber);
                pmOfficePhoneNumber.Value = SetData(item.c.OfficePhoneNumber);
                pmEmailAddr.Value = SetData(item.c.EmailAddr);
                pmCont_HouseNo.Value = SetData(item.c.Cont_HouseNo);
                pmCont_VillageName.Value = SetData(item.c.Cont_VillageName);
                pmCont_VillageNo.Value = SetData(item.c.Cont_VillageNo);
                pmCont_Lane.Value = SetData(item.c.Cont_Lane);
                pmCont_Road.Value = SetData(item.c.Cont_Road);
                pmCont_SubDistrict.Value = SetData(item.c.Cont_SubDistrict);
                pmCont_District.Value = SetData(item.c.Cont_District);
                pmCont_Province.Value = SetData(item.c.Cont_Province);
                pmCont_PostalCode.Value = SetData(item.c.Cont_PostalCode);
                pmCont_MobilePhone.Value = SetData(item.c.Cont_MobilePhone);
                pmCont_PhoneNumber.Value = SetData(item.c.Cont_PhoneNumber);
                pmCont_OfficePhone.Value = SetData(item.c.Cont_OfficePhone);
                pmCont_EmailAddr.Value = SetData(item.c.Cont_EmailAddr);
                pmWork_HouseNo.Value = SetData(item.c.Work_HouseNo);
                pmWork_Floor.Value = SetData(item.c.Work_Floor);
                pmWork_Building.Value = SetData(item.c.Work_Building);
                pmWork_Lane.Value = SetData(item.c.Work_Lane);
                pmWork_Road.Value = SetData(item.c.Work_Road);
                pmWork_SubDistrict.Value = SetData(item.c.Work_SubDistrict);
                pmWork_District.Value = SetData(item.c.Work_District);
                pmWork_Province.Value = SetData(item.c.Work_Province);
                pmWork_PostalCode.Value = SetData(item.c.Work_PostalCode);
                pmBeneficiaries.Value = SetData(item.BenefitName ?? "");

                if (item.c.EffectiveDt != null)
                {
                    DateTime date = Convert.ToDateTime(item.c.EffectiveDt);
                    pmEffectiveDt.Value = string.Format("{0}          {1}          {2}", date.Day.ToString("0#"), date.Month.ToString("0#"), date.Year + 543);
                }

                if (item.c.ExpirationDt != null)
                {
                    DateTime date = Convert.ToDateTime(item.c.ExpirationDt);
                    pmExpirationDt.Value = string.Format("{0}          {1}          {2}", date.Day.ToString("0#"), date.Month.ToString("0#"), date.Year + 543);
                }

                pmManufacturer.Value = SetData(item.m.Manufacturer);
                pmCarModel.Value = SetData(item.m.Model);
                pmSeatingCapacity.Value = SetData(item.m.SeatingCapacity);
                pmDisplacement.Value = SetData(item.m.Displacement);
                pmGrossVehOrCombinedWeight.Value = SetData(item.m.GrossVehOrCombinedWeight);
                pmChassisSerialNumber.Value = SetData(item.m.ChassisSerialNumber);
                pmEngineSerialNumber.Value = SetData(item.m.EngineSerialNumber);
                pmRegistration.Value = SetData(item.m.Registration);
                pmRegisteredYear.Value = SetData(item.m.RegisteredYear);
                chbWorkShop1.Checked = item.m.WorkShop == "ซ่อมอู่";
                chbWorkShop2.Checked = item.m.WorkShop == "ซ่อมห้าง";
                pmSumInsured.Value = item.m.SumInsured.ToString("#,##0");

                if (item.m.RateGroup == "110" || item.m.RateGroup == "320" || item.m.RateGroup == "210") {
                    chbRateGroup1.Checked = true;
                }
                else if (item.m.RateGroup == "120" || item.m.RateGroup == "340" || item.m.RateGroup == "220")
                {
                    chbRateGroup2.Checked = true;
                }

                // --
                if (item.m.RegisteredProvCd == "99")
                {
                    pmRegisteredProvCd.Value = "ป้ายแดง";
                }
                else
                {
                    MTIService.Service mtiService = new MTIService.Service();
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    List<MTI_GetProvince> model = json_serializer.Deserialize<List<MTI_GetProvince>>(Convert.ToString(mtiService.GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword)));
                    pmRegisteredProvCd.Value = model.Where(c => c.PrvShort == item.m.RegisteredProvCd).Select(c => c.PrvName).FirstOrDefault();
                }

                // --
                string amount = item.m.BuyCompulsory ? (item.c.CurrentTermAmt + item.m.CPNetPrem).ToString("0.00").Replace(".", "") : item.c.CurrentTermAmt.ToString("0.00").Replace(".","");
                string sBarcode = string.Format("|010755100015104\r{0}\r{1}\r{2}", item.c.SaleCode, item.PropId, amount);
                xrBarCode1.Symbology = new Code128Generator();
                xrBarCode1.Text = sBarcode;
                ((Code128Generator)xrBarCode1.Symbology).CharacterSet = Code128Charset.CharsetAuto;

            }

        }

        private string SetData(string data) {
            return !string.IsNullOrEmpty(data) ? data : " ";
        }


        private XRBarCode CreateCode128BarCode(string BarCodeText)
        {
            XRBarCode barCode = new XRBarCode();
            barCode.Symbology = new Code128Generator();
            barCode.Text = BarCodeText;
            ((Code128Generator)barCode.Symbology).CharacterSet = Code128Charset.CharsetAuto;
            return barCode;
        }


    }
}
