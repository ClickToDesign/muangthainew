using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PackageMotor
{
    public int PackageID { get; set; }
    public int MotorMtID { get; set; }
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public string? CCMin { get; set; }
    public string? CCMax { get; set; }
    public short BodilyDrivCount { get; set; }
    public decimal BodilyDrivCover { get; set; }
    public short BodilyPassCount { get; set; }
    public decimal BodilyPassCover { get; set; }
    public short TempDrivPers { get; set; }
    public decimal TempDrivCover { get; set; }
    public short TempPassPers { get; set; }
    public decimal TempPassCover { get; set; }
    public short MedicalPers { get; set; }
    public decimal MedicalBaht { get; set; }
    public short MedicalPassPers { get; set; }
    public decimal MedicalPassBaht { get; set; }
    public decimal BailBondIns { get; set; }
    public char RenovType { get; set; }
    public string OwnDamage { get; set; } = string.Empty;
    public string OwnAmtDeduc { get; set; } = string.Empty;
    public string FireTheft { get; set; } = string.Empty;
    public string Flood { get; set; } = string.Empty;
    public string Terrorism { get; set; } = string.Empty;
    public string Accessories { get; set; } = string.Empty;
    public decimal ThirdBodilyPers { get; set; }
    public decimal ThirdBodilyAccid { get; set; }
    public decimal ThirdCtpl { get; set; }
    public decimal ThirdAmtDeduc { get; set; }
    public virtual CarCodeMT? CarCodeMT { get; set; }
    public virtual PackagePolType? PackagePolType { get; set; }
}
