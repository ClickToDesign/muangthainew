using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class BrokerBank
{
    public int BrokBankID { get; set; }
    public int BrokerID { get; set; }
    public string? AccountNo { get; set; }
    public string? AccountName { get; set; }
    public string? BankName { get; set; }
    public string? BankBranch { get; set; }
    public string? LogoPath { get; set; }
    public virtual Broker? Broker { get; set; }
}
