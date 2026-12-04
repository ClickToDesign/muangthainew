using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonClause
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? ClauseName { get; set; }
}
