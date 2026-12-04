using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Customer
{
    public int CustID { get; set; }
    public int BrokerID { get; set; }
    public int AgentID { get; set; }
    public string? CustCode { get; set; }
    public int CentID { get; set; }
    public string? Alias { get; set; }
    public string? Prefix { get; set; }
    public string? Name { get; set; }
    public string? Mobile { get; set; }
    public string? Fax { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? IDCard { get; set; }
    public string? TaxNo { get; set; }
    public char PersType { get; set; }
    public int CustGroupID { get; set; }
    public string? Remark { get; set; }
    public string? LogoPath { get; set; }
    public string? BillAddress { get; set; }
    public string? BillSubDist { get; set; }
    public string? BillDistrict { get; set; }
    public string? BillProvince { get; set; }
    public string? BillZipCode { get; set; }
    public string? BillMobile { get; set; }
    public string? BillFax { get; set; }
    public string? BillPhone { get; set; }
    public string? ContactName { get; set; }
    public string? ContactMobile { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactFax { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactRemark { get; set; }
    public string? ReceiveName { get; set; }
    public string? ReceiveMobile { get; set; }
    public string? ReceivePhone { get; set; }
    public string? ReceiveFax { get; set; }
    public string? ReceiveEmail { get; set; }
    public string? ReceiveRemark { get; set; }
    public string? AccountName { get; set; }
    public string? AccountMobile { get; set; }
    public string? AccountPhone { get; set; }
    public string? AccountFax { get; set; }
    public string? AccountEmail { get; set; }
    public string? AccountRemark { get; set; }
    public bool Status { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CustomerAddress> CustomerAddresses { get; set; } = new List<CustomerAddress>();
    public virtual Broker? Broker { get; set; }
}
