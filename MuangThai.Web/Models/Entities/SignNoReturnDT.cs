using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class SignNoReturnDT
{
    public string? DocNo { get; set; }
    public string? SignNo { get; set; }
    public string? PolicyNo { get; set; }
    public string? InsureCode { get; set; }
    public string? ReturnFlag { get; set; }
    public decimal Costs { get; set; }
    public string? FlagCode { get; set; }
    public string? FlagDoc { get; set; }
    public string? Remark { get; set; }
}
