using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Service
{
    public int RowID { get; set; }
    public int ServID { get; set; }
    public int PolID { get; set; }
    public string ServDocNo { get; set; } = string.Empty;
    public DateTime ServDate { get; set; }
    public char CustType { get; set; }
    public string? CustCode { get; set; }
    public string? Prefix { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Tambon { get; set; }
    public string? Amphur { get; set; }
    public string? Provin { get; set; }
    public string? ZipCode { get; set; }
    public string? Remark { get; set; }
    public decimal CostAmount { get; set; }
    public decimal PriceAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string BrokerCode { get; set; } = string.Empty;
    public string? UserAddCode { get; set; }
    public DateTime? UserAddDate { get; set; }
    public string? UserEditCode { get; set; }
    public DateTime? UserEditDate { get; set; }
    public DateTime? DateExpTaxCar { get; set; }
}
