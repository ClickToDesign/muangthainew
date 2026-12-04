using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonAR
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? ArAddress { get; set; }
    public string? ArTumbol { get; set; }
    public string? ArAmphoe { get; set; }
    public string? ArProvince { get; set; }
    public string? ArPostCode { get; set; }
}
