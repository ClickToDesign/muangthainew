using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountCalType
{
    public int RowID { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public char CalculateType { get; set; }
    public string? CalculateAction { get; set; }
    public string? DocNoType { get; set; }
    public string? AccountType { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
}
