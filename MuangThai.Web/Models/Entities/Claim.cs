using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Claim
{
    public int ClaimID { get; set; }
    public string ClaimDocNo { get; set; } = string.Empty;
    public string? ClaimCode { get; set; }
    public int PolID { get; set; }
    public string PolCode { get; set; } = string.Empty;
    public int PolTypeID { get; set; }
    public string PolTypeCode { get; set; } = string.Empty;
    public string PolTypeName { get; set; } = string.Empty;
    public char PolGroupID { get; set; }
    public string? CoCode { get; set; }
    public int CustID { get; set; }
    public string CustCode { get; set; } = string.Empty;
    public string CustName { get; set; } = string.Empty;
    public int InsureID { get; set; }
    public string InsureCode { get; set; } = string.Empty;
    public string InsureName { get; set; } = string.Empty;
    public DateTime TranDate { get; set; }
    public DateTime DteEff { get; set; }
    public DateTime DteExr { get; set; }
    public DateTime DteNotified { get; set; }
    public DateTime DteAcciden { get; set; }
    public DateTime? DteChqReceive { get; set; }
    public DateTime? DteChqPay { get; set; }
    public decimal Appraisal { get; set; }
    public decimal RealPrice { get; set; }
    public decimal Reserve { get; set; }
    public decimal Deductible { get; set; }
    public decimal SettleClaim { get; set; }
    public string? CoinsNo { get; set; }
    public string? Remark { get; set; }
    public string? Accidence { get; set; }
    public string? Loss { get; set; }
    public string? Asset { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CreateName { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? UpdateName { get; set; }
    public virtual ICollection<ClaimSub> ClaimSubs { get; set; } = new List<ClaimSub>();
    public virtual Broker? Broker { get; set; }
}
