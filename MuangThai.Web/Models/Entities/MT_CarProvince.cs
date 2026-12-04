using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class MT_CarProvince
{
    public int CarProvID { get; set; }
    public string? CarProvAlias { get; set; }
    public string? CarProvName { get; set; }
}
