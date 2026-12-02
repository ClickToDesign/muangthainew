using System;
using System.Collections.Generic;

namespace MuangThai.Web.Data.Entities;

public partial class Fuel
{
    public int RowID { get; set; }
    public int BrokerID { get; set; }
    public string FuelTH { get; set; } = string.Empty;
    public string? FuelEN { get; set; }
}
