using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CarProvince
{
    public int CarProvID { get; set; }
    public string? CarProvAlias { get; set; }
    public string? CarProvName { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
}
