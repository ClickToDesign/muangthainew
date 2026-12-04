using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class WB_WhyMakeCT
{
    public int RowID { get; set; }
    public string? TextHeader { get; set; }
    public string? TextContent { get; set; }
    public string? Picture { get; set; }
}
