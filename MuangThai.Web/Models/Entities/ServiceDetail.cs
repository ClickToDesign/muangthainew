using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class ServiceDetail
{
    public int RowID { get; set; }
    public int DocID { get; set; }
    public string ServCode { get; set; } = string.Empty;
    public string? ServName { get; set; }
    public decimal CostRate { get; set; }
    public decimal PriceRate { get; set; }
}
