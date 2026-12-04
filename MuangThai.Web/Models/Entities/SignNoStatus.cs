using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class SignNoStatus
{
    public string SignNo { get; set; } = string.Empty;
    public string PolicyNo { get; set; } = string.Empty;
    public string? Status { get; set; }
    public string? DocNo { get; set; }
    public DateTime? TranDate { get; set; }
    public string? BrokerCode { get; set; }
}
