using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class MT_Amphur
{
    public int AmpID { get; set; }
    public string? AmpNameTH { get; set; }
    public string? AmpNameEN { get; set; }
    public int ProvID { get; set; }
    public int BrokerID { get; set; }
}
