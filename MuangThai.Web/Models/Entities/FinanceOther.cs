using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class FinanceOther
{
    public int RowID { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public char DocType { get; set; }
    public DateTime PaymentDate { get; set; }
    public DateTime? AppointDate { get; set; }
    public string? Journal { get; set; }
    public string? Prefix { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Tambon { get; set; }
    public string? Amphur { get; set; }
    public string? Provin { get; set; }
    public string? ZipCode { get; set; }
    public string? PayDetail { get; set; }
    public string? PayType { get; set; }
    public int ProductsCount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal PriceBeforeTax { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal VATPerc { get; set; }
    public decimal VATBaht { get; set; }
    public decimal DiscPerc { get; set; }
    public decimal DiscBaht { get; set; }
    public decimal TaxPerc { get; set; }
    public decimal TaxBaht { get; set; }
    public decimal NetPrice { get; set; }
    public string? Remark { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
    public string? UserAddCode { get; set; }
    public DateTime? UserAddDate { get; set; }
    public string? UserEditCode { get; set; }
    public DateTime? UserEditDate { get; set; }
}
