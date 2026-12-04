using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Prefix
{
    public int PrefixID { get; set; }
    public string? PrefixName { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
}
