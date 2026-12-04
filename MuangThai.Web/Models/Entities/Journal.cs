using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Journal
{
    public int JournalID { get; set; }
    public int BrokerID { get; set; }
    public string JournalCode { get; set; } = string.Empty;
    public string? JournalNameTH { get; set; }
    public string? JournalNameEN { get; set; }
    public string? FinanceMenu { get; set; }
}
