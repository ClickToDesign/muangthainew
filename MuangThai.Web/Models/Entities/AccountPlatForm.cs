using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AccountPlatForm
{
    public int RowID { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CodeGL { get; set; } = string.Empty;
    public string BrokerCode { get; set; } = string.Empty;
}
