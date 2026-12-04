using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PayDetail
{
    public int RowID { get; set; }
    public string DocCode { get; set; } = string.Empty;
    public int BrokerID { get; set; }
    public char DocPay { get; set; }
    public char DocType { get; set; }
    public char? DocStatus { get; set; }
    public DateTime? DocDate { get; set; }
    public string? BookNo { get; set; }
    public string? DocNo { get; set; }
    public string? PayNo { get; set; }
    public string? PayNoType { get; set; }
    public string? PayNoCode { get; set; }
    public string? PayFrom { get; set; }
    public DateTime? PayDate { get; set; }
    public string? BankName { get; set; }
    public string? BankBranch { get; set; }
    public string? PayName { get; set; }
    public string? PayAddress { get; set; }
    public string? PayTaxNo { get; set; }
    public string? PayIDCard { get; set; }
    public char? PayStatus { get; set; }
    public string? PayName1 { get; set; }
    public string? PayAddress1 { get; set; }
    public string? PayTaxNo1 { get; set; }
    public string? PayIDCard1 { get; set; }
    public decimal PayPerc { get; set; }
    public decimal PayAmount { get; set; }
    public decimal Amount { get; set; }
    public decimal Fees { get; set; }
    public decimal Lack { get; set; }
    public decimal Excess { get; set; }
    public decimal TotalCross { get; set; }
    public char? PayToType { get; set; }
    public string? PayToName { get; set; }
    public string? DocCite { get; set; }
    public string? DocCiteFrom { get; set; }
    public string? PayFromName { get; set; }
    public string? NameMoney { get; set; }
    public string? Remark { get; set; }
    public string? CodePayName1 { get; set; }
    public char? PersTypePayName1 { get; set; }
    public char? StatusPayName1 { get; set; }
    public string? IncomeTaxType { get; set; }
    public string? HTaxInvCode { get; set; }
    public string? HTaxInvDesc { get; set; }
    public string? DTaxInvCode { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
}
