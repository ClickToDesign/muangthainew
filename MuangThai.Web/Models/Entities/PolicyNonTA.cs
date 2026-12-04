using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonTA
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? PlanName { get; set; }
    public decimal LossOfLifeSum { get; set; }
    public decimal MedicalSum { get; set; }
    public decimal TripCancelSum { get; set; }
    public decimal CurtailSum { get; set; }
    public decimal HijeckingSum { get; set; }
    public decimal TravelDelaySum { get; set; }
    public decimal LossDemageSum { get; set; }
    public decimal BaggageDelaySum { get; set; }
    public decimal PersLegalSum { get; set; }
    public decimal LossOfPassSum { get; set; }
    public decimal OtherSum { get; set; }
    public virtual Policy? Policy { get; set; }
}
