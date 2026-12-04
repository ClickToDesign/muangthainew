using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DebCardPolicy
{
    public int DebPolID { get; set; }
    public int DebCardID { get; set; }
    public string? CustCode { get; set; }
    public string? CustName { get; set; }
    public decimal PrmNet { get; set; }
    public decimal PrmStm { get; set; }
    public short PaymCount { get; set; }
    public short PaymDay { get; set; }
    public char PolType { get; set; }
    public int? PolID { get; set; }
    public virtual ICollection<DebCardPay> DebCardPays { get; set; } = new List<DebCardPay>();
}
