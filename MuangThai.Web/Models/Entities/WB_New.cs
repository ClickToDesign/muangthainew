using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class WB_New
{
    public int NewsID { get; set; }
    public string? NewsHeader { get; set; }
    public string? NewsDetail { get; set; }
    public string? NewsPic { get; set; }
    public DateTime CreateDate { get; set; }
}
