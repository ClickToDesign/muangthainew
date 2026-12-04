using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Finance
{
    public int FNID { get; set; }
    public int BrokerID { get; set; }
    public char DocType { get; set; }
    public string BillCode { get; set; } = string.Empty;
    public string RecCode { get; set; } = string.Empty;
    public string AppCode { get; set; } = string.Empty;
    public string PayCode { get; set; } = string.Empty;
    public string? DocRef { get; set; }
    public string? DocTax { get; set; }
    public string? TypeStatus { get; set; }
    public DateTime TranDate { get; set; }
    public short CreditDay { get; set; }
    public DateTime? DueDate { get; set; }
    public int JournalID { get; set; }
    public string? Prefix { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? BillName { get; set; }
    public string? Address { get; set; }
    public string? SubDist { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string? ZipCode { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Mobile { get; set; }
    public decimal PremNet { get; set; }
    public decimal PremDty { get; set; }
    public decimal PremTax { get; set; }
    public decimal PremStm { get; set; }
    public decimal WHTBaht { get; set; }
    public decimal CustRateBaht { get; set; }
    public decimal AgentRateBaht { get; set; }
    public decimal AgentRateAmount { get; set; }
    public decimal AgentWHTBaht { get; set; }
    public decimal AgentWHTAmount { get; set; }
    public decimal AgentExcessBaht { get; set; }
    public decimal AgentExcessAmount { get; set; }
    public decimal AgentExcWHTBaht { get; set; }
    public decimal AgentExcWHTAmount { get; set; }
    public decimal OtherPayBaht { get; set; }
    public decimal PayRateBaht { get; set; }
    public decimal PayRateAmount { get; set; }
    public decimal PayWHTBaht { get; set; }
    public decimal PayWHTAmount { get; set; }
    public decimal PayWHTDisBaht { get; set; }
    public decimal PayWHTDisAmount { get; set; }
    public decimal PayExcessBaht { get; set; }
    public decimal PayExcessAmount { get; set; }
    public decimal PayExcWHTBaht { get; set; }
    public decimal PayExcWHTAmount { get; set; }
    public decimal PayExcWHTDisBaht { get; set; }
    public decimal PayExcWHTDisAmount { get; set; }
    public decimal OtherRecBaht { get; set; }
    public decimal PremStmAmount { get; set; }
    public decimal PayCheque { get; set; }
    public decimal PayCreditCard { get; set; }
    public decimal PayTransfer { get; set; }
    public decimal PayCash { get; set; }
    public decimal PayCounter { get; set; }
    public decimal PayDuty { get; set; }
    public decimal PayFees { get; set; }
    public decimal PayLack { get; set; }
    public decimal PayExcess { get; set; }
    public decimal PayOther { get; set; }
    public decimal FineRateBaht { get; set; }
    public decimal PayAmount { get; set; }
    public decimal ReceiptAmount { get; set; }
    public decimal WHTAmount { get; set; }
    public decimal SumBalance { get; set; }
    public decimal ReceiptBalance { get; set; }
    public decimal WHTBalance { get; set; }
    public decimal DutyBalance { get; set; }
    public string? Remark { get; set; }
    public char? Status { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CreateName { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? UpdateName { get; set; }
    public virtual ICollection<FinanceDetail> FinanceDetails { get; set; } = new List<FinanceDetail>();
    public virtual Broker? Broker { get; set; }
}
