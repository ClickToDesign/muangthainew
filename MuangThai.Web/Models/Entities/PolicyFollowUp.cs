using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyFollowUp
{
    public int FollowID { get; set; }
    public int PolID { get; set; }
    public DateTime FollowDate { get; set; }
    public string? FollowName { get; set; }
    public string? FollowDetail { get; set; }
    public virtual Policy? Policy { get; set; }
}
