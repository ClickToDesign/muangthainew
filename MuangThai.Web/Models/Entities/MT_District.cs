using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class MT_District
{
    public int DistID { get; set; }
    public string? DistNameTH { get; set; }
    public string? DistNameEN { get; set; }
    public int AmpID { get; set; }
    public int ProvID { get; set; }
    public int BrokerID { get; set; }
}
