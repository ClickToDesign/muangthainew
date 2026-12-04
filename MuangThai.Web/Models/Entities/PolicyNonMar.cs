using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonMar
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? FirstProtect { get; set; }
    public string? LastProtect { get; set; }
    public string? Currency { get; set; }
    public decimal InValue { get; set; }
    public decimal CurrExch { get; set; }
    public decimal RateExchange { get; set; }
    public decimal InsuredValue { get; set; }
    public decimal Rate { get; set; }
    public virtual Policy? Policy { get; set; }
}
