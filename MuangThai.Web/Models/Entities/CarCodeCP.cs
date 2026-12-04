using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CarCodeCP
{
    public int MotorCpID { get; set; }
    public string MotorCpCode { get; set; } = string.Empty;
    public int BrokerID { get; set; }
    public int CarBodyID { get; set; }
    public string? CarType { get; set; }
    public string? CarUse { get; set; }
    public decimal PremNet { get; set; }
    public decimal PremDty { get; set; }
    public decimal PremWtax { get; set; }
    public decimal PremTax { get; set; }
    public decimal PremStm { get; set; }
    public short DriverNum { get; set; }
    public decimal DriverLow { get; set; }
    public decimal DriverHigh { get; set; }
    public short PassNum { get; set; }
    public decimal PassLow { get; set; }
    public decimal PassHigh { get; set; }
    public decimal DeathOver { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CarBrandModel> CarBrandModels { get; set; } = new List<CarBrandModel>();
    public virtual Broker? Broker { get; set; }
    public virtual CarBody? CarBody { get; set; }
}
