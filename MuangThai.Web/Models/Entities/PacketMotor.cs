using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PacketMotor
{
    public int RowID { get; set; }
    public string? PackCode { get; set; }
    public int? BodilyDrivCount { get; set; }
    public decimal? BodilyDrivCover { get; set; }
    public int? BodilyPassCount { get; set; }
    public decimal? BodilyPassCover { get; set; }
    public int? TempDrivPers { get; set; }
    public decimal? TempDrivBaht { get; set; }
    public int? TempPassPers { get; set; }
    public decimal? TempPassBaht { get; set; }
    public int? MedicalPers { get; set; }
    public decimal? MedicalBaht { get; set; }
    public int? MedicalPassPers { get; set; }
    public decimal? MedicalPassBaht { get; set; }
    public decimal? BailBondIns { get; set; }
    public string? RenovType { get; set; }
    public decimal? SumInsure { get; set; }
    public decimal? OwnDamage { get; set; }
    public decimal? OwnAmtDeduc { get; set; }
    public decimal? FireTheft { get; set; }
    public decimal? ThirdBodilyPers { get; set; }
    public decimal? ThirdBodilyAccid { get; set; }
    public decimal? ThirdCtpl { get; set; }
    public decimal? ThirdAmtDeduc { get; set; }
    public decimal? AgeDiscBaht { get; set; }
    public string? CarBrand { get; set; }
    public string? CarModel { get; set; }
    public string? DriverAge { get; set; }
    public char? DriverSpecify { get; set; }
    public decimal? FleetDiscBaht { get; set; }
    public string? Fuel { get; set; }
    public string? ModelYearCount { get; set; }
    public string? ModelYearEn { get; set; }
    public string? ModelYearTh { get; set; }
    public decimal? NCBDiscBaht { get; set; }
    public int? NumCC { get; set; }
    public int? NumGvw { get; set; }
    public int? NumSea { get; set; }
    public decimal? OtherDiscBaht { get; set; }
    public string? PMMotCode { get; set; }
    public string? Rate { get; set; }
    public string? Remark { get; set; }
    public decimal? SumInsureMax { get; set; }
    public decimal? SumInsureMin { get; set; }
    public decimal? SurchAmtBaht { get; set; }
    public decimal? Flood { get; set; }
}
