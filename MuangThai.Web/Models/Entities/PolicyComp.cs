using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyComp
{
    public int PolID { get; set; }
    public string? MotCode { get; set; }
    public string? CarBrand { get; set; }
    public string? CarModel { get; set; }
    public string? Licno { get; set; }
    public int CarProvID { get; set; }
    public string? CarLicno { get; set; }
    public string? ChsNo { get; set; }
    public string? EgnNo { get; set; }
    public string? NumCC { get; set; }
    public string? NumGvw { get; set; }
    public string? NumSea { get; set; }
    public string? ModelYearEn { get; set; }
    public string? ModelYearTh { get; set; }
    public string? ModelYearCount { get; set; }
    public string? Fuel { get; set; }
    public string? GasNo { get; set; }
    public string? CarColor { get; set; }
    public int DrivNum { get; set; }
    public decimal DrivLow { get; set; }
    public decimal DrivHigh { get; set; }
    public int PassNum { get; set; }
    public decimal PassLow { get; set; }
    public decimal PassHigh { get; set; }
    public decimal DeathOver { get; set; }
    public decimal CarTaxPrem { get; set; }
    public DateTime? ExpDateTax { get; set; }
    public decimal InspectionPrem { get; set; }
    public char TypeVat { get; set; }
    public decimal PrmInspection { get; set; }
    public decimal VatRate { get; set; }
    public decimal VatBaht { get; set; }
    public decimal PrmNetInspection { get; set; }
    public decimal ServiceChartInspection { get; set; }
    public decimal OtherInspection { get; set; }
    public decimal PrmTotalInspection { get; set; }
    public DateTime? CarRegisDate { get; set; }
    public DateTime? CarTaxLastDate { get; set; }
}
