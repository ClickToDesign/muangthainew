using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class OrderFormModel
    {
        public string PackageKey { get; set; }
        public string PackageName { get; set; }
        public string DocNo { get; set; }
        public string NotifNo { get; set; }
        public string InsureID { get; set; }
        public string InsureName { get; set; }
        public string InsureLogo { get; set; }
        public string AgentID { get; set; }
        public string PolTypeID { get; set; }
        public string PolTypeName { get; set; }
        public int CustID { get; set; }
        public string Prefix { get; set; }
        public string PrefixNew { get; set; }
        public string CustName { get; set; }
        public string Address { get; set; }
        public string HouseNo { get; set; }
        public string Building { get; set; }
        public string VillageNo { get; set; }
        public string VillageName { get; set; }
        public string Lane { get; set; }
        public string Road { get; set; }
        public string SubDistrict { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string ZipCode { get; set; }
        public string IDCard { get; set; }
        public string TaxNo { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Remark { get; set; }
        public string SumInsureMin { get; set; }
        public string SumInsureMax { get; set; }
        public string OrderPrice { get; set; }
        public string OrderStatusCode { get; set; }
        public string Discount { get; set; }
        public string DiscType { get; set; }
        public string Giveaway { get; set; }
        public string Year { get; set; }
        public string ViewBy { get; set; }
        public string ViewDate { get; set; }

        // -- Motor --

        public string CarBrandID { get; set; }
        public string CarModelID { get; set; }
        public string MotorCpCode { get; set; }
        public string MotorMtCode { get; set; }
        public string CarYear { get; set; }
        public string EgnNo { get; set; }
        public string ChsNo { get; set; }
        public string Licno { get; set; }
        public string CarProvID { get; set; }
        public string CarCC { get; set; }
        public string CarColor { get; set; }
        public string CarGvw { get; set; }
        public string CarFuel { get; set; }
        public string CarSea { get; set; }
        public bool PolicyCTP { get; set; }
        public string Mt_PremNet { get; set; }
        public string Mt_PremDty { get; set; }
        public string Mt_PremWtax { get; set; }
        public string Mt_PremTax { get; set; }
        public string Mt_PremStm { get; set; }
        public string Mt_BodilyDrivCount { get; set; }
        public string Mt_BodilyDrivCover { get; set; }
        public string Mt_BodilyPassCount { get; set; }
        public string Mt_BodilyPassCover { get; set; }
        public string Mt_TempDrivPers { get; set; }
        public string Mt_TempDrivCover { get; set; }
        public string Mt_TempPassPers { get; set; }
        public string Mt_TempPassCover { get; set; }
        public string Mt_MedicalPers { get; set; }
        public string Mt_MedicalBaht { get; set; }
        public string Mt_MedicalPassPers { get; set; }
        public string Mt_MedicalPassBaht { get; set; }
        public string Mt_BailBondIns { get; set; }
        public string Mt_RenovType { get; set; }
        public string Mt_RenovTypeName { get; set; }
        public string Mt_OwnDamage { get; set; }
        public string Mt_OwnAmtDeduc { get; set; }
        public string Mt_FireTheft { get; set; }
        public string Mt_Flood { get; set; }
        public string Mt_Terrorism { get; set; }
        public string Mt_Accessories { get; set; }
        public string Mt_ThirdBodilyPers { get; set; }
        public string Mt_ThirdBodilyAccid { get; set; }
        public string Mt_ThirdCtpl { get; set; }
        public string Mt_ThirdAmtDeduc { get; set; }
        public string Cp_PremNet { get; set; }
        public string Cp_PremDty { get; set; }
        public string Cp_PremWtax { get; set; }
        public string Cp_PremTax { get; set; }
        public string Cp_PremStm { get; set; }
        public string Cp_DriverNum { get; set; }
        public string Cp_DriverLow { get; set; }
        public string Cp_DriverHigh { get; set; }
        public string Cp_PassNum { get; set; }
        public string Cp_PassLow { get; set; }
        public string Cp_PassHigh { get; set; }
        public string Cp_DeathOver { get; set; }
        public char DriverSpecify { get; set; }
        public string DriverName1 { get; set; }
        public string DriverLiceno1 { get; set; }
        public string DriverBirthday1 { get; set; }
        public string DriverLiceRecDate1 { get; set; }
        public string DriverLiceExpDate1 { get; set; }
        public string DriverName2 { get; set; }
        public string DriverLiceno2 { get; set; }
        public string DriverBirthday2 { get; set; }
        public string DriverLiceRecDate2 { get; set; }
        public string DriverLiceExpDate2 { get; set; }

        public List<FileResourceModel> FileResource { get; set; }
    }
}