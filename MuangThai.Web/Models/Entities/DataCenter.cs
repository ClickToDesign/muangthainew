using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DataCenter
{
    public int CentID { get; set; }
    public string? CentName { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
}
