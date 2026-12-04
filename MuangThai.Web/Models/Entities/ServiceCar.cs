using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class ServiceCar
{
    public int DocID { get; set; }
    public int ServID { get; set; }
    public string? Licno { get; set; }
    public decimal CostAmount { get; set; }
    public decimal PriceAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal BalanceAmount { get; set; }
}
