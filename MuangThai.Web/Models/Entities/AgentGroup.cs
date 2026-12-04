using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AgentGroup
{
    public int AgentGroupID { get; set; }
    public string AgentGroupCode { get; set; } = string.Empty;
    public string? AgentGroupName { get; set; }
    public string? RCCodeBranch { get; set; }
    public string? AgentRefCode { get; set; }
    public string? Region { get; set; }
    public string? Zone { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
}
