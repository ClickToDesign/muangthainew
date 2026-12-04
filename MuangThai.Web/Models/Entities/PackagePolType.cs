using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PackagePolType
{
    public int PackageID { get; set; }
    public int BrokerID { get; set; }
    public string? DocNo { get; set; }
    public string? PackageName { get; set; }
    public char PremType { get; set; }
    public int InsureID { get; set; }
    public int PolTypeID { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal SumInsureMin { get; set; }
    public decimal SumInsureMax { get; set; }
    public decimal PremNet { get; set; }
    public decimal PremDty { get; set; }
    public decimal PremWtax { get; set; }
    public decimal PremTax { get; set; }
    public decimal PremStm { get; set; }
    public decimal Discount { get; set; }
    public char DiscType { get; set; }
    public string? DiscDetail { get; set; }
    public string? Giveaway { get; set; }
    public int Year { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public int AgentID { get; set; }
    public virtual ICollection<PackageCar> PackageCars { get; set; } = new List<PackageCar>();
    public virtual ICollection<PackageMotor> PackageMotor { get; set; } = new List<PackageMotor>();
    public virtual Broker? Broker { get; set; }
    public virtual Insure? Insure { get; set; }
    public virtual PolicyType? PolicyType { get; set; }
}
