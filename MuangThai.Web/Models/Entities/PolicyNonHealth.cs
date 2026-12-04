using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonHealth
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public string? PlanName { get; set; }
    public decimal DailyRoom { get; set; }
    public decimal GeneralExp { get; set; }
    public decimal SurgicalFee { get; set; }
    public decimal DoctorVisit { get; set; }
    public decimal ConsultFee { get; set; }
    public decimal DueAccident { get; set; }
    public decimal DueSickness { get; set; }
    public decimal DentalCare { get; set; }
    public decimal Additional1 { get; set; }
    public decimal Additional2 { get; set; }
    public virtual Policy? Policy { get; set; }
}
