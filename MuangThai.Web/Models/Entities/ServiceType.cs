using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class ServiceType
{
    public int RowID { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Name { get; set; }
    public decimal CostRate { get; set; }
    public decimal PriceRate { get; set; }
    public string? BrokerCode { get; set; }
    public string? UserAddCode { get; set; }
    public DateTime? UserAddDate { get; set; }
    public string? UserEditCode { get; set; }
    public DateTime? UserEditDate { get; set; }
}
