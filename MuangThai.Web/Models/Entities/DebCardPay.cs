using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DebCardPay
{
    public int DebPayID { get; set; }
    public int DebDocID { get; set; }
    public int PaymItem { get; set; }
    public DateTime PaymDate { get; set; }
    public DateTime? RecDate { get; set; }
    public decimal PaymAmount { get; set; }
    public decimal RecAmount { get; set; }
    public decimal AccAmount { get; set; }
    public decimal BalAmount { get; set; }
    public char PaymStatus { get; set; }
    public int PaymPolID { get; set; }
    public string? RefDoc { get; set; }
    public virtual DebCardPolicy? DebCardPolicy { get; set; }
}
