using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountCalSetting
{
    public int RowID { get; set; }
    public string CalculateCode { get; set; } = string.Empty;
    public string? CalculateSetting { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
}
