using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Benefit
{
    public string ClientNo { get; set; } = string.Empty;
    public string? BenefitName { get; set; }
}
