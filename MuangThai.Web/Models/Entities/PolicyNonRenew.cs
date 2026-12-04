using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonRenew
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
    public decimal RwCoPrmNet { get; set; }
    public decimal RwCoPrmDty { get; set; }
    public decimal RwCoWTax { get; set; }
    public decimal RwCoPrmTax { get; set; }
    public decimal RwCoPrmStm { get; set; }
    public decimal RwCustRatePerc { get; set; }
    public decimal RwCustRateBaht { get; set; }
    public decimal RwCustReceipt { get; set; }
    public decimal RwAgentRatePerc { get; set; }
    public decimal RwAgentRateBaht { get; set; }
    public decimal RwAgentExcessPerc { get; set; }
    public decimal RwAgentExcessBaht { get; set; }
    public decimal RwAgentReceipt { get; set; }
    public decimal RwPayRatePerc { get; set; }
    public decimal RwPayRateBaht { get; set; }
    public decimal RwPayExcessPerc { get; set; }
    public decimal RwPayExcessBaht { get; set; }
    public decimal RwPayReceipt { get; set; }
    public decimal RwCommRecProf { get; set; }
    public decimal RwCoSumInsure { get; set; }
    public decimal RwCoProportion { get; set; }
    public decimal RwCoSumTotal { get; set; }
    public virtual Insure? Insure { get; set; }
    public virtual Policy? Policy { get; set; }
    public virtual PolicyType? PolicyType { get; set; }
}
