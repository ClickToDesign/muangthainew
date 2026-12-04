using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Bank
{
    public int BankID { get; set; }
    public int BrokerID { get; set; }
    public string? BankAlias { get; set; }
    public string? BankName { get; set; }
    public virtual ICollection<BankBranch> BankBranches { get; set; } = new List<BankBranch>();
    public virtual Broker? Broker { get; set; }
}
