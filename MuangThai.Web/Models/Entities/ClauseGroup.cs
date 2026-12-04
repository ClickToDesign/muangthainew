using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class ClauseGroup
{
    public int RowID { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string? GroupName { get; set; }
    public virtual ICollection<ClauseDetail> ClauseDetails { get; set; } = new List<ClauseDetail>();
}
