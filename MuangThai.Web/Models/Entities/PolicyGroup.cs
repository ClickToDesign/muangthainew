using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyGroup
{
    public int RowID { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string? GroupName { get; set; }
}
