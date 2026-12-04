using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PayOther
{
    public int RowID { get; set; }
    public string OtherCode { get; set; } = string.Empty;
    public string? OtherName { get; set; }
}
