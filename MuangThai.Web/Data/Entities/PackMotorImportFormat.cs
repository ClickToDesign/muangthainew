using System;
using System.Collections.Generic;

namespace MuangThai.Web.Data.Entities;

public partial class PackMotorImportFormat
{
    public int RowID { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
    public string ColumnCode { get; set; } = string.Empty;
}
