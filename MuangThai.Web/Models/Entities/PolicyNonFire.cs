using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonFire
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public char? PossessType { get; set; }
    public decimal PremRate { get; set; }
    public decimal PremSurcharge { get; set; }
    public decimal PremAmount { get; set; }
    public decimal FEDiscRate { get; set; }
    public decimal AddPremRate { get; set; }
    public decimal AddPremAmount { get; set; }
    public string? NoOfStoreys { get; set; }
    public string? ExternalWall { get; set; }
    public string? UpperFloor { get; set; }
    public string? RoofBeam { get; set; }
    public string? Roof { get; set; }
    public string? NoOfBuild { get; set; }
    public string? TotalInterArea { get; set; }
    public string? WallCode { get; set; }
    public string? PoleCode { get; set; }
    public string? BeamCode { get; set; }
    public string? FloorCode { get; set; }
    public string? Occupancy { get; set; }
    public string? RiskExpCode { get; set; }
    public string? RiskExtCode { get; set; }
    public string? ClassOfConst { get; set; }
    public virtual Policy? Policy { get; set; }
}
