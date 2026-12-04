using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountsChart
{
    public int RowID { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string? AccountName1 { get; set; }
    public string? AccountName2 { get; set; }
    public string? AccountParent { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
}
