using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountsDailyDetail
{
    public int RowID { get; set; }
    public int DocID { get; set; }
    public string? AccountCode { get; set; }
    public string? Description { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public int? PolID { get; set; }
    public string? RefDocNo { get; set; }
    public string? PolCode { get; set; }
    public char? PolTypeGroup { get; set; }
    public virtual AccountsDaily? AccountsDaily { get; set; }
}
