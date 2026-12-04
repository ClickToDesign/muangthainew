using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PacketPolType
{
    public int RowID { get; set; }
    public string PackCode { get; set; } = string.Empty;
    public string? BrokerCode { get; set; }
    public string? PolTypeCode { get; set; }
    public string? InsuerCode { get; set; }
    public string? MotCode { get; set; }
    public string? PlanName { get; set; }
    public decimal PrmNet { get; set; }
    public decimal PrmDty { get; set; }
    public double WTax { get; set; }
    public decimal PrmTax { get; set; }
    public decimal PrmStm { get; set; }
    public virtual ICollection<PacketAccident> PacketAccident { get; set; } = new List<PacketAccident>();
    public virtual ICollection<PacketGolf> PacketGolf { get; set; } = new List<PacketGolf>();
    public virtual ICollection<PacketHealth> PacketHealth { get; set; } = new List<PacketHealth>();
    public virtual ICollection<PacketTA> PacketTA { get; set; } = new List<PacketTA>();
}
