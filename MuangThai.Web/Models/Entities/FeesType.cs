using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class FeesType
{
    public int RowID { get; set; }
    public string FeesCode { get; set; } = string.Empty;
    public string? FeesName { get; set; }
}
