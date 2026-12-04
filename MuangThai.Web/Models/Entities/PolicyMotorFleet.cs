using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyMotorFleet
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? MotCode { get; set; }
    public string? CarBrand { get; set; }
    public string? CarModel { get; set; }
    public string? Licno { get; set; }
    public int CarProvID { get; set; }
    public string? CarLicno { get; set; }
    public string? ModelYearEn { get; set; }
    public string? ModelYearTh { get; set; }
    public string? ModelYearCount { get; set; }
    public string? ChsNo { get; set; }
    public string? EgnNo { get; set; }
    public string? NumCC { get; set; }
    public string? NumGvw { get; set; }
    public string? NumSea { get; set; }
    public string? Fuel { get; set; }
    public string? GasNo { get; set; }
    public string? CarColor { get; set; }
    public char DriverSpecify { get; set; }
    public string? DriverName1 { get; set; }
    public string? DriverAge1 { get; set; }
    public DateTime? DriverBirthDay1 { get; set; }
    public string? DriverIDCard1 { get; set; }
    public string? DriverLiceNo1 { get; set; }
    public string? DriverWork1 { get; set; }
    public DateTime? DriverIssueDate1 { get; set; }
    public DateTime? DriverExpireDate1 { get; set; }
    public string? DriverName2 { get; set; }
    public string? DriverAge2 { get; set; }
    public DateTime? DriverBirthDay2 { get; set; }
    public string? DriverIDCard2 { get; set; }
    public string? DriverLiceNo2 { get; set; }
    public string? DriverWork2 { get; set; }
    public DateTime? DriverIssueDate2 { get; set; }
    public DateTime? DriverExpireDate2 { get; set; }
    public decimal PrmNet { get; set; }
    public decimal PrmDty { get; set; }
    public decimal WTax { get; set; }
    public decimal PrmTax { get; set; }
    public decimal PrmStm { get; set; }
    public char? InspectStation { get; set; }
    public char? InspectStatus { get; set; }
    public DateTime? CarRegisDate { get; set; }
    public DateTime? CarTaxLastDate { get; set; }
    public decimal CarPrice { get; set; }
}
