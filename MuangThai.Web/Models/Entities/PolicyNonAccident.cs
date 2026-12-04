using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonAccident
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public decimal LossOfLife1 { get; set; }
    public decimal LossOfLife2 { get; set; }
    public decimal TotalDisMax { get; set; }
    public decimal TotalDisSum { get; set; }
    public decimal PartialDisMax { get; set; }
    public decimal PartialDisSum { get; set; }
    public decimal MedicalSum { get; set; }
    public decimal DrivingSum { get; set; }
    public decimal TravelingSum { get; set; }
    public decimal PlayingSum { get; set; }
    public decimal StrikeSum { get; set; }
    public decimal WarSum { get; set; }
}
