using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PayFrom
{
    public int RowID { get; set; }
    public string PayFromName { get; set; } = string.Empty;
    public string BrokerCode { get; set; } = string.Empty;
}
