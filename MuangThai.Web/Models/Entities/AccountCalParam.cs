using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountCalParam
{
    public string ParameterCode { get; set; } = string.Empty;
    public string? ParameterName { get; set; }
}
