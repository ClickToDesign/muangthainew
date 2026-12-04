using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyTRD
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public char DocType { get; set; }
    public char Passed { get; set; }
    public string? Count { get; set; }
    public string? Description { get; set; }
    public string? ItemDescription { get; set; }
    public decimal NetInspection { get; set; }
    public char TypeVat { get; set; }
    public decimal PrmInspection { get; set; }
    public decimal VatRate { get; set; }
    public decimal VatBaht { get; set; }
    public decimal PrmNetInspection { get; set; }
    public decimal ServiceChartInspection { get; set; }
    public decimal CarPrmTax { get; set; }
    public decimal AdjustTax { get; set; }
    public decimal TotalAmount { get; set; }
    public string? TypeCar { get; set; }
    public string? SizeCar { get; set; }
    public DateTime? DateExpTax { get; set; }
    public decimal TrDuty { get; set; }
    public decimal TrTranferDuty { get; set; }
    public decimal TrContribute { get; set; }
    public virtual Policy? Policy { get; set; }
}
