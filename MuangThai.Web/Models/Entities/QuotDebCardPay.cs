using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class QuotDebCardPay
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public char PolType { get; set; }
    public int PaymItem { get; set; }
    public DateTime? PaymDate { get; set; }
    public DateTime? RecDate { get; set; }
    public decimal PaymAmount { get; set; }
    public decimal RecAmount { get; set; }
    public decimal AccAmount { get; set; }
    public decimal BalAmount { get; set; }
    public char PaymStatus { get; set; }
    public string? RefDoc { get; set; }
}
