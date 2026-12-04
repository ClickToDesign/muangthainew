using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolTypeGroupSub
{
    public int GroupSubID { get; set; }
    public string GroupSubCode { get; set; } = string.Empty;
    public string? GroupSubName { get; set; }
    public int GroupID { get; set; }
    public bool SumInsureStatus { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual PolTypeGroup? PolTypeGroup { get; set; }
}
