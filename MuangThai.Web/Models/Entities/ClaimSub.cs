using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class ClaimSub
{
    public int RowID { get; set; }
    public int ClaimID { get; set; }
    public decimal Share { get; set; }
    public decimal Reserve { get; set; }
    public decimal Deduct { get; set; }
    public decimal SettleClaim { get; set; }
    public string? CoinsNo { get; set; }
    public virtual Claim? Claim { get; set; }
}
