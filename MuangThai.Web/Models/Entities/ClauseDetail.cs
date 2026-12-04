using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class ClauseDetail
{
    public int RowID { get; set; }
    public string ClauseCode { get; set; } = string.Empty;
    public string? ClauseName { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public virtual ClauseGroup? ClauseGroup { get; set; }
}
