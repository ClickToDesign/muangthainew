using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class SubDistrict
{
    public int SubDistID { get; set; }
    public string SubDistName { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public int DistID { get; set; }
    public int ProvID { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
    public virtual District? District { get; set; }
    public virtual Province? Province { get; set; }
}
