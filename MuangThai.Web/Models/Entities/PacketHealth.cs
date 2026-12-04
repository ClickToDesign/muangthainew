using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PacketHealth
{
    public int RowID { get; set; }
    public string PackCode { get; set; } = string.Empty;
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
    public virtual PacketPolType? PacketPolType { get; set; }
}
