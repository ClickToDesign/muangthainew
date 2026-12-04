using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyImportFollowUp
{
    public int RowID { get; set; }
    public string PolDocNo { get; set; } = string.Empty;
    public DateTime FollowDate { get; set; }
    public string? FollowName { get; set; }
    public string? FollowDetail { get; set; }
    public virtual PolicyImport? PolicyImport { get; set; }
}
