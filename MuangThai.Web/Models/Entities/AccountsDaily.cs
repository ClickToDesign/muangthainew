using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountsDaily
{
    public int DocID { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public DateTime DocDate { get; set; }
    public string? JournalCode { get; set; }
    public string? Description { get; set; }
    public string? DepartCode { get; set; }
    public string? ProjectCode { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public int? PolID { get; set; }
    public int? FDocID { get; set; }
    public string? RefDocNo { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
    public string? UserAddCode { get; set; }
    public DateTime? UserAddDate { get; set; }
    public string? UserEditCode { get; set; }
    public DateTime? UserEditDate { get; set; }
    public virtual ICollection<AccountsDailyDetail> AccountsDailyDetails { get; set; } = new List<AccountsDailyDetail>();
}
