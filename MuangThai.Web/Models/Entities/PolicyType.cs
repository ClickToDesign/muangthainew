using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyType
{
    public int PolTypeID { get; set; }
    public string PolTypeDocNo { get; set; } = string.Empty;
    public string? PolTypeAlias { get; set; }
    public string? PolTypeName { get; set; }
    public string PolGroupID { get; set; } = string.Empty;
    public string PolTypeCode { get; set; } = string.Empty;
    public int PolTypeGroupID { get; set; }
    public int PolTypeGroupSub { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CommSetting> CommSettings { get; set; } = new List<CommSetting>();
    public virtual ICollection<PackagePolType> PackagePolTypes { get; set; } = new List<PackagePolType>();
    public virtual ICollection<PolicyMotorRenew> PolicyMotorRenews { get; set; } = new List<PolicyMotorRenew>();
    public virtual ICollection<PolicyNonRenew> PolicyNonRenews { get; set; } = new List<PolicyNonRenew>();
    public virtual ICollection<PolicyOrder> PolicyOrders { get; set; } = new List<PolicyOrder>();
    public virtual Broker? Broker { get; set; }
}
