using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class QuotDebtorCard
{
    public int PolID { get; set; }
    public string? InsureCode { get; set; }
    public string? PolTypeCode { get; set; }
    public short PaymCountMot { get; set; }
    public short PaymCountComp { get; set; }
    public short PaymDayMot { get; set; }
    public short PaymDayComp { get; set; }
    public decimal FeePrec { get; set; }
    public decimal FeeBaht { get; set; }
}
