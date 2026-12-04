using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyOrder
{
    public int PolOrderID { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public string? NotifNo { get; set; }
    public int BrokerID { get; set; }
    public int InsureID { get; set; }
    public int AgentID { get; set; }
    public int PolTypeID { get; set; }
    public int CustID { get; set; }
    public string? Prefix { get; set; }
    public string? CustName { get; set; }
    public string? Address { get; set; }
    public string? HouseNo { get; set; }
    public string? Building { get; set; }
    public string? VillageNo { get; set; }
    public string? VillageName { get; set; }
    public string? Lane { get; set; }
    public string? Road { get; set; }
    public string? SubDistrict { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string? ZipCode { get; set; }
    public string? IDCard { get; set; }
    public string? TaxNo { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Email { get; set; }
    public string? Remark { get; set; }
    public decimal SumInsureMin { get; set; }
    public decimal SumInsureMax { get; set; }
    public decimal OrderPrice { get; set; }
    public char OrderStatusCode { get; set; }
    public decimal Discount { get; set; }
    public char DiscType { get; set; }
    public string? DiscDetail { get; set; }
    public string? Giveaway { get; set; }
    public int Year { get; set; }
    public int? ViewBy { get; set; }
    public DateTime? ViewDate { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
    public virtual Insure? Insure { get; set; }
    public virtual PolicyType? PolicyType { get; set; }
}
