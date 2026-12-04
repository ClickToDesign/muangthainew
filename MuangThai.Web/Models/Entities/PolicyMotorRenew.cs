using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyMotorRenew
{
    public int RowID { get; set; }
    public int PolID { get; set; }
    public int RwInsureID { get; set; }
    public string? RwInsureName { get; set; }
    public int RwPolTypeID { get; set; }
    public string? RwPolTypeName { get; set; }
    public decimal RwPrmNet { get; set; }
    public decimal RwPrmDty { get; set; }
    public decimal RwWTax { get; set; }
    public decimal RwPrmTax { get; set; }
    public decimal RwPrmStm { get; set; }
    public decimal RwCustRatePerc { get; set; }
    public decimal RwCustRateBaht { get; set; }
    public decimal RwCustReceipt { get; set; }
    public decimal RwAgentRatePerc { get; set; }
    public decimal RwAgentRateBaht { get; set; }
    public decimal RwAgentExcessPerc { get; set; }
    public decimal RwAgentExcessBaht { get; set; }
    public decimal RwAgentIssuePerc { get; set; }
    public decimal RwAgentIssueBaht { get; set; }
    public decimal RwAgentOnlinePrec { get; set; }
    public decimal RwAgentOnlineBaht { get; set; }
    public decimal RwAgentReceipt { get; set; }
    public decimal RwPayRatePerc { get; set; }
    public decimal RwPayRateBaht { get; set; }
    public decimal RwPayExcessPerc { get; set; }
    public decimal RwPayExcessBaht { get; set; }
    public decimal RwPayIssuePerc { get; set; }
    public decimal RwPayIssueBaht { get; set; }
    public decimal RwPayOnlinePrec { get; set; }
    public decimal RwPayOnlineBaht { get; set; }
    public decimal RwPayReceipt { get; set; }
    public decimal RwCommRecProf { get; set; }
    public string? RwRenovType { get; set; }
    public decimal RwSumInsure { get; set; }
    public decimal RwBailBondIns { get; set; }
    public decimal RwThirdAmtDeduc { get; set; }
    public decimal RwPremComp { get; set; }
    public DateTime? RwExpDateComp { get; set; }
    public decimal RwCarTaxPrem { get; set; }
    public DateTime? RwExpDateTax { get; set; }
    public decimal RwInspection { get; set; }
    public string? RwClameFaultCount { get; set; }
    public decimal? RwClameFaultBaht { get; set; }
    public string? RwClameInfallibCount { get; set; }
    public decimal? RwClameInfallibBaht { get; set; }
    public virtual Insure? Insure { get; set; }
    public virtual Policy? Policy { get; set; }
    public virtual PolicyType? PolicyType { get; set; }
}
