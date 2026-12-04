using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class SignNoPayDT
{
    public string DocNo { get; set; } = string.Empty;
    public string? SignNo { get; set; }
    public string? PolicyNo { get; set; }
    public string? InsureCode { get; set; }
    public string? FlagCode { get; set; }
    public string? FlagDoc { get; set; }
    public string? Remark { get; set; }
}
