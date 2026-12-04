using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CarCodeMT
{
    public int MotorMtID { get; set; }
    public string MotorMtCode { get; set; } = string.Empty;
    public int BrokerID { get; set; }
    public int CarBodyID { get; set; }
    public string? CarType { get; set; }
    public string? CarUse { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CarBrandModel> CarBrandModels { get; set; } = new List<CarBrandModel>();
    public virtual ICollection<PackageMotor> PackageMotors { get; set; } = new List<PackageMotor>();
    public virtual Broker? Broker { get; set; }
    public virtual CarBody? CarBody { get; set; }
}
