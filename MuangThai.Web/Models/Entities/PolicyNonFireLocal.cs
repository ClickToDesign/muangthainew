using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonFireLocal
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? FireAddress { get; set; }
    public string? FireTumbol { get; set; }
    public string? FireAmphoe { get; set; }
    public string? FireProvince { get; set; }
    public string? FirePostCode { get; set; }
    public virtual Policy? Policy { get; set; }
}
