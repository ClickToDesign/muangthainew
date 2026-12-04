using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolOrderMotor
{
    public int PolOrderID { get; set; }
    public int CarModelID { get; set; }
    public int CarYear { get; set; }
    public string? ChsNo { get; set; }
    public string? EgnNo { get; set; }
    public string? Licno { get; set; }
    public int CarProvID { get; set; }
    public string? CarLicno { get; set; }
    public bool PolicyCTP { get; set; }
    public decimal Mt_PremNet { get; set; }
    public decimal Mt_PremDty { get; set; }
    public decimal Mt_PremWtax { get; set; }
    public decimal Mt_PremTax { get; set; }
    public decimal Mt_PremStm { get; set; }
    public short Mt_BodilyDrivCount { get; set; }
    public decimal Mt_BodilyDrivCover { get; set; }
    public short Mt_BodilyPassCount { get; set; }
    public decimal Mt_BodilyPassCover { get; set; }
    public short Mt_TempDrivPers { get; set; }
    public decimal Mt_TempDrivCover { get; set; }
    public short Mt_TempPassPers { get; set; }
    public decimal Mt_TempPassCover { get; set; }
    public short Mt_MedicalPers { get; set; }
    public decimal Mt_MedicalBaht { get; set; }
    public short Mt_MedicalPassPers { get; set; }
    public decimal Mt_MedicalPassBaht { get; set; }
    public decimal Mt_BailBondIns { get; set; }
    public char Mt_RenovType { get; set; }
    public string Mt_OwnDamage { get; set; } = string.Empty;
    public string Mt_OwnAmtDeduc { get; set; } = string.Empty;
    public string Mt_FireTheft { get; set; } = string.Empty;
    public string Mt_Flood { get; set; } = string.Empty;
    public string Mt_Terrorism { get; set; } = string.Empty;
    public string Mt_Accessories { get; set; } = string.Empty;
    public decimal Mt_ThirdBodilyPers { get; set; }
    public decimal Mt_ThirdBodilyAccid { get; set; }
    public decimal Mt_ThirdCtpl { get; set; }
    public decimal Mt_ThirdAmtDeduc { get; set; }
    public decimal Cp_PremNet { get; set; }
    public decimal Cp_PremDty { get; set; }
    public decimal Cp_PremWtax { get; set; }
    public decimal Cp_PremTax { get; set; }
    public decimal Cp_PremStm { get; set; }
    public short Cp_DriverNum { get; set; }
    public decimal Cp_DriverLow { get; set; }
    public decimal Cp_DriverHigh { get; set; }
    public short Cp_PassNum { get; set; }
    public decimal Cp_PassLow { get; set; }
    public decimal Cp_PassHigh { get; set; }
    public decimal Cp_DeathOver { get; set; }
    public string? CarCC { get; set; }
    public string? CarColor { get; set; }
    public string? CarGvw { get; set; }
    public string? CarFuel { get; set; }
    public string? CarSea { get; set; }
    public char DriverSpecify { get; set; }
    public string? DriverName1 { get; set; }
    public string? DriverLiceno1 { get; set; }
    public DateTime? DriverBirthday1 { get; set; }
    public DateTime? DriverLiceRecDate1 { get; set; }
    public DateTime? DriverLiceExpDate1 { get; set; }
    public string? DriverName2 { get; set; }
    public string? DriverLiceno2 { get; set; }
    public DateTime? DriverBirthday2 { get; set; }
    public DateTime? DriverLiceRecDate2 { get; set; }
    public DateTime? DriverLiceExpDate2 { get; set; }
    public virtual CarBrandModel? CarBrandModel { get; set; }
}
