using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolTypeGroup
{
    public int GroupID { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<PolTypeGroupSub> PolTypeGroupSubs { get; set; } = new List<PolTypeGroupSub>();
    public virtual Broker? Broker { get; set; }
}
