using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DebCardFollow
{
    public int DebFollowID { get; set; }
    public int DebCardID { get; set; }
    public DateTime FollowDate { get; set; }
    public string? FollowTime { get; set; }
    public string? FollowDetail { get; set; }
    public virtual DebtorCard? DebtorCard { get; set; }
}
