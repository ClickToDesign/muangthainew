using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonGolf
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? PlanName { get; set; }
    public decimal HoleGroup { get; set; }
    public decimal HoleOther { get; set; }
    public decimal GolfPiece { get; set; }
    public decimal GolfAccident { get; set; }
    public decimal Third { get; set; }
    public decimal Personal { get; set; }
    public virtual Policy? Policy { get; set; }
}
