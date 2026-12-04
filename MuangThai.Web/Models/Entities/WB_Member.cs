using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class WB_Member
{
    public string MemEmail { get; set; } = string.Empty;
    public string MemPassw { get; set; } = string.Empty;
    public string? MemName { get; set; }
}
