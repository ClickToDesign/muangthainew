using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Quotation
{
    public int QuotID { get; set; }
    public int PolID { get; set; }
    public int PolTypeID { get; set; }
    public string? PolTypeCode { get; set; }
    public string? PolTypeName { get; set; }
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
    public int BodilyDrivCount { get; set; }
    public decimal BodilyDrivCover { get; set; }
    public int BodilyPassCount { get; set; }
    public decimal BodilyPassCover { get; set; }
    public int TempDrivPers { get; set; }
    public decimal TempDrivBaht { get; set; }
    public int TempPassPers { get; set; }
    public decimal TempPassBaht { get; set; }
    public int MedicalPers { get; set; }
    public decimal MedicalBaht { get; set; }
    public int MedicalPassPers { get; set; }
    public decimal MedicalPassBaht { get; set; }
    public decimal BailBondIns { get; set; }
    public string? RenovType { get; set; }
    public decimal SumInsure { get; set; }
    public decimal OwnDamage { get; set; }
    public decimal OwnAmtDeduc { get; set; }
    public decimal FireTheft { get; set; }
    public decimal ThirdBodilyPers { get; set; }
    public decimal ThirdBodilyAccid { get; set; }
    public decimal ThirdCtpl { get; set; }
    public decimal ThirdAmtDeduc { get; set; }
    public decimal MotPremNet { get; set; }
    public decimal MotPremDty { get; set; }
    public decimal MotPremWTax { get; set; }
    public decimal MotPremTax { get; set; }
    public decimal MotPremStm { get; set; }
    public decimal MotDiscStmPerc { get; set; }
    public decimal MotDiscStmBath { get; set; }
    public decimal MotDiscPremStm { get; set; }
    public decimal CompPremNet { get; set; }
    public decimal CompPremDty { get; set; }
    public decimal CompPremWTax { get; set; }
    public decimal CompPremTax { get; set; }
    public decimal CompPremStm { get; set; }
    public decimal CompDiscStmPerc { get; set; }
    public decimal CompDiscStmBath { get; set; }
    public decimal CompDiscPremStm { get; set; }
    public decimal MotCompPremStm { get; set; }
    public string? Beneficiary { get; set; }
    public decimal CompAgentExcRateBath { get; set; }
    public decimal CompAgentExcRatePerc { get; set; }
    public decimal CompAgentRateBath { get; set; }
    public decimal CompAgentRatePerc { get; set; }
    public decimal CompTaxCommBath { get; set; }
    public decimal CompTaxCommPerc { get; set; }
    public decimal MoAgentExcRateBath { get; set; }
    public decimal MoAgentExcRatePerc { get; set; }
    public decimal MoAgentRateBath { get; set; }
    public decimal MoAgentRatePerc { get; set; }
    public decimal MoTaxCommBath { get; set; }
    public decimal MoTaxCommPerc { get; set; }
    public virtual Policy? Policy { get; set; }
}
