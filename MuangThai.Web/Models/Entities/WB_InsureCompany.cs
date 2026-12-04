using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class WB_InsureCompany
{
    public int RowID { get; set; }
    public string? LogoPath { get; set; }
    public string? CompName { get; set; }
    public string? Url { get; set; }
}
