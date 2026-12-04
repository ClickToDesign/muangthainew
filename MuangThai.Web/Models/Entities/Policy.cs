using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Policy
{
    public int PolID { get; set; }
    public string PolDocNo { get; set; } = string.Empty;
    public string? FDetailDocNo { get; set; }
    public string? FDetailDoc { get; set; }
    public string? PaymentDocNo { get; set; }
    public string? DebitNoteDocNo { get; set; }
    public string? InvoiceBookNo { get; set; }
    public string? InvoiceNo { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public int PolOrderID { get; set; }
    public string? PolOrderNo { get; set; }
    public string? PolicyType { get; set; }
    public string? PolAccount { get; set; }
    public string? PolStatus { get; set; }
    public short PolYearCount { get; set; }
    public string? PolCode { get; set; }
    public string? PolRenew { get; set; }
    public int PolIDRenew { get; set; }
    public string? AppDocNo { get; set; }
    public int QuotPolID { get; set; }
    public int DebPayDocID { get; set; }
    public int DebPayItem { get; set; }
    public string? DebRefDoc { get; set; }
    public string? SignNo { get; set; }
    public DateTime TranDate { get; set; }
    public DateTime DteEff { get; set; }
    public DateTime DteExr { get; set; }
    public int CountDay { get; set; }
    public string? ProjectCode { get; set; }
    public string? ProjectDetail { get; set; }
    public DateTime? NotifDate { get; set; }
    public string? NotifNo { get; set; }
    public char? FollowStatus { get; set; }
    public int CustID { get; set; }
    public string? CustCode { get; set; }
    public string? CustPrefix { get; set; }
    public string? CustName { get; set; }
    public string? CustHouseNo { get; set; }
    public string? CustBuilding { get; set; }
    public string? CustVillageNo { get; set; }
    public string? CustVillageName { get; set; }
    public string? CustLane { get; set; }
    public string? CustRoad { get; set; }
    public string? CustSubDist { get; set; }
    public string? CustDistrict { get; set; }
    public string? CustProvince { get; set; }
    public string? CustZipCode { get; set; }
    public string? CustPhone { get; set; }
    public string? CustFax { get; set; }
    public string? CustMobile { get; set; }
    public string? CustEmail { get; set; }
    public string? CustIDCard { get; set; }
    public int InsureID { get; set; }
    public string? InsureCode { get; set; }
    public string? InsureName { get; set; }
    public int BrokerPayID { get; set; }
    public string? BrokerPayCode { get; set; }
    public string? BrokerPayName { get; set; }
    public int BrokerID { get; set; }
    public int AgentID { get; set; }
    public string? AgentCode { get; set; }
    public string? AgentName { get; set; }
    public int PolTypeID { get; set; }
    public string? PolTypeCode { get; set; }
    public string? PolTypeName { get; set; }
    public string PolGroupID { get; set; } = string.Empty;
    public decimal PrmNet { get; set; }
    public decimal PrmDty { get; set; }
    public decimal WTax { get; set; }
    public decimal PrmTax { get; set; }
    public decimal PrmStm { get; set; }
    public decimal CustRatePerc { get; set; }
    public decimal CustRateBaht { get; set; }
    public decimal CustReceipt { get; set; }
    public decimal AgentRatePerc { get; set; }
    public decimal AgentRateBaht { get; set; }
    public decimal AgentExcessPerc { get; set; }
    public decimal AgentExcessBaht { get; set; }
    public decimal AgentIssuePerc { get; set; }
    public decimal AgentIssueBaht { get; set; }
    public decimal AgentOnlinePrec { get; set; }
    public decimal AgentOnlineBaht { get; set; }
    public decimal AgentReceipt { get; set; }
    public decimal PayRatePerc { get; set; }
    public decimal PayRateBaht { get; set; }
    public decimal PayExcessPerc { get; set; }
    public decimal PayExcessBaht { get; set; }
    public decimal PayIssuePerc { get; set; }
    public decimal PayIssueBaht { get; set; }
    public decimal PayOnlinePrec { get; set; }
    public decimal PayOnlineBaht { get; set; }
    public decimal PayReceipt { get; set; }
    public decimal CommRecProf { get; set; }
    public DateTime? CreditStartDate { get; set; }
    public DateTime? CreditRecDate { get; set; }
    public short CreditRecDay { get; set; }
    public DateTime? CreditPayDate { get; set; }
    public short CreditPayDay { get; set; }
    public string? CoCode { get; set; }
    public decimal CoPrmNet { get; set; }
    public decimal CoPrmDty { get; set; }
    public decimal CoWTax { get; set; }
    public decimal CoPrmTax { get; set; }
    public decimal CoPrmStm { get; set; }
    public decimal CoSumInsure { get; set; }
    public decimal CoSumTotal { get; set; }
    public decimal CoSumPrem { get; set; }
    public decimal CoProportAmt { get; set; }
    public decimal CoProportBal { get; set; }
    public string? AssetDateil { get; set; }
    public string? ProtectDetail { get; set; }
    public string? Remark { get; set; }
    public string? ContactName { get; set; }
    public string? RefPolDocNo { get; set; }
    public string? QueueNo { get; set; }
    public char PayFlag { get; set; }
    public string? PolFlag { get; set; }
    public string? NoticReceipt { get; set; }
    public string? RecNo { get; set; }
    public string? Book { get; set; }
    public string? BookNo { get; set; }
    public string? Sheet { get; set; }
    public string? SheetNo { get; set; }
    public string? RefImport { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CreateName { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? UpdateName { get; set; }
    public virtual ICollection<EndDor> EndDor { get; set; } = new List<EndDor>();
    public virtual ICollection<PolicyFollowUp> PolicyFollowUps { get; set; } = new List<PolicyFollowUp>();
    public virtual ICollection<PolicyMotor> PolicyMotor { get; set; } = new List<PolicyMotor>();
    public virtual ICollection<PolicyMotorRenew> PolicyMotorRenews { get; set; } = new List<PolicyMotorRenew>();
    public virtual ICollection<PolicyNonFire> PolicyNonFire { get; set; } = new List<PolicyNonFire>();
    public virtual ICollection<PolicyNonFireLocal> PolicyNonFireLocals { get; set; } = new List<PolicyNonFireLocal>();
    public virtual ICollection<PolicyNonGolf> PolicyNonGolf { get; set; } = new List<PolicyNonGolf>();
    public virtual ICollection<PolicyNonHealth> PolicyNonHealth { get; set; } = new List<PolicyNonHealth>();
    public virtual ICollection<PolicyNonMar> PolicyNonMar { get; set; } = new List<PolicyNonMar>();
    public virtual ICollection<PolicyNonRenew> PolicyNonRenews { get; set; } = new List<PolicyNonRenew>();
    public virtual ICollection<PolicyNonTA> PolicyNonTA { get; set; } = new List<PolicyNonTA>();
    public virtual ICollection<PolicyTRD> PolicyTRDs { get; set; } = new List<PolicyTRD>();
    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
}
