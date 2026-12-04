using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class EndDor
{
    public int PolID { get; set; }
    public string? EndDorsCode { get; set; }
    public DateTime? EndDorsDate { get; set; }
    public string? EndDorsName { get; set; }
    public string? NotisCode { get; set; }
    public DateTime? NotisDate { get; set; }
    public string? NotisName { get; set; }
    public string? NotisRecCode { get; set; }
    public DateTime? NotisRecDate { get; set; }
    public string? NotisRecName { get; set; }
    public decimal CancelCost { get; set; }
    public decimal TaxReturn { get; set; }
    public virtual Policy? Policy { get; set; }
}
