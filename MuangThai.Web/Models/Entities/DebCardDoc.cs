using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DebCardDoc
{
    public int DebDocID { get; set; }
    public int DebCardID { get; set; }
    public DateTime SendDate { get; set; }
    public string? DocDetail { get; set; }
    public string? SendName { get; set; }
    public string? RecName { get; set; }
    public string? Remark { get; set; }
    public string? Refdoc { get; set; }
}
