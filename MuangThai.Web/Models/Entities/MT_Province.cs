using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class MT_Province
{
    public int ProvID { get; set; }
    public string? ProvNameTH { get; set; }
    public string? ProvNameEN { get; set; }
    public int BrokerID { get; set; }
}
