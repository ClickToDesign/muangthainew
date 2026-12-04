using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyMotor
{
    public int PolID { get; set; }
    public char PolCarType { get; set; }
    public decimal DeductDiscPerc { get; set; }
    public decimal DeductDiscBaht { get; set; }
    public decimal FleetDiscPerc { get; set; }
    public decimal FleetDiscBaht { get; set; }
    public decimal AgeDiscPerc { get; set; }
    public decimal AgeDiscBaht { get; set; }
    public decimal NCBDiscPerc { get; set; }
    public decimal NCBDiscBaht { get; set; }
    public decimal OtherDiscPerc { get; set; }
    public decimal OtherDiscBaht { get; set; }
    public decimal SurchAmtPerc { get; set; }
    public decimal SurchAmtBaht { get; set; }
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
    public char RenovType { get; set; }
    public decimal SumInsure { get; set; }
    public decimal OwnDamage { get; set; }
    public decimal OwnAmtDeduc { get; set; }
    public decimal FireTheft { get; set; }
    public decimal ThirdBodilyPers { get; set; }
    public decimal ThirdBodilyAccid { get; set; }
    public decimal ThirdCtpl { get; set; }
    public decimal ThirdAmtDeduc { get; set; }
    public decimal Flood { get; set; }
    public decimal Terrorism { get; set; }
    public decimal Accessories { get; set; }
    public string? Beneficiary { get; set; }
    public virtual Policy? Policy { get; set; }
}
