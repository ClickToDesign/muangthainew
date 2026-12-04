using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class BrokerPay
{
    public int BrokerPayID { get; set; }
    public int BrokerID { get; set; }
    public string? BrokerPayCode { get; set; }
    public int CentID { get; set; }
    public string? Prefix { get; set; }
    public string? Alias { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? SubDistrict { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string? ZipCode { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? BillPrefix { get; set; }
    public string? BillName { get; set; }
    public string? BillAddress { get; set; }
    public string? BillSubDistrict { get; set; }
    public string? BillDistrict { get; set; }
    public string? BillProvince { get; set; }
    public string? BillZipCode { get; set; }
    public string? BillPhone { get; set; }
    public string? BillFax { get; set; }
    public string? Email { get; set; }
    public char PersType { get; set; }
    public string? IDCard { get; set; }
    public string? TaxNo { get; set; }
    public string? LogoPath { get; set; }
    public bool Status { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual Broker? Broker { get; set; }
}
