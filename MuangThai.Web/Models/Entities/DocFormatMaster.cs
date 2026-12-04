using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class DocFormatMaster
{
    public string DocTable { get; set; } = string.Empty;
    public string? DocName { get; set; }
    public string? DocFormat { get; set; }
    public int StartValue { get; set; }
    public string? NumMonth { get; set; }
    public string? NumYear { get; set; }
    public string? YearType { get; set; }
    public bool FixAuto { get; set; }
}
