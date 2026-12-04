using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CustomerGroup
{
    public int CustGroupID { get; set; }
    public string CustGroupCode { get; set; } = string.Empty;
    public string? CustGroupName { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CustomerGroup> CustomerGroup2 { get; set; } = new List<CustomerGroup>();
    public virtual Broker? Broker { get; set; }
    public virtual CustomerGroup? CustomerGroup1 { get; set; }
}
