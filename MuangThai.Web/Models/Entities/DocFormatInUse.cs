using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DocFormatInUse
{
    public int BrokerID { get; set; }
    public string DocTable { get; set; } = string.Empty;
    public string? DocFormat { get; set; }
    public int StartValue { get; set; }
    public string? NumMonth { get; set; }
    public string? NumYear { get; set; }
    public string? YearType { get; set; }
    public bool FixAuto { get; set; }
    public virtual Broker? Broker { get; set; }
}
