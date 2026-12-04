using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CarBrandModel
{
    public int CarModelID { get; set; }
    public int CarBrandID { get; set; }
    public string CarModelCode { get; set; } = string.Empty;
    public string CarModelName { get; set; } = string.Empty;
    public int MotorCpID { get; set; }
    public int MotorMtID { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<PackageCar> PackageCars { get; set; } = new List<PackageCar>();
    public virtual ICollection<PolOrderMotor> PolOrderMotors { get; set; } = new List<PolOrderMotor>();
    public virtual CarBrand? CarBrand { get; set; }
    public virtual CarCodeCP? CarCodeCP { get; set; }
    public virtual CarCodeMT? CarCodeMT { get; set; }
}
