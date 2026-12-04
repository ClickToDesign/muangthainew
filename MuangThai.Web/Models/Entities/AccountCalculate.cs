using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountCalculate
{
    public string BrokerCode { get; set; } = string.Empty;
    public string? RECDocNo { get; set; }
    public string? PAYDocNo { get; set; }
    public string? RECJournalCode { get; set; }
    public string? PAYJournalCode { get; set; }
    public string? RECDepartCode { get; set; }
    public string? PAYDepartCode { get; set; }
    public string? RECProjectCode { get; set; }
    public string? PAYProjectCode { get; set; }
    public string? RECAccountMotor { get; set; }
    public string? PAYAccountMotor { get; set; }
}
