using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class FinanceDetailDT
{
    public int RowID { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public DateTime? TranDate { get; set; }
    public string? RefNo { get; set; }
    public string? Description { get; set; }
    public string? Count { get; set; }
    public decimal? Amount { get; set; }
    public decimal? Vat { get; set; }
    public decimal? VatBaht { get; set; }
    public decimal? Tax { get; set; }
    public decimal? TaxBaht { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? OldAmount { get; set; }
    public decimal? NewAmount { get; set; }
    public string? Remark { get; set; }
    public string? BrokerCode { get; set; }
    public char? Status { get; set; }
}
