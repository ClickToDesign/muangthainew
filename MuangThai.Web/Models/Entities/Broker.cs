using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Broker
{
    public int BrokerID { get; set; }
    public string? BrokerCode { get; set; }
    public int CentID { get; set; }
    public string? Prefix { get; set; }
    public string? Alias { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? SubDistrict { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string? ZipCode { get; set; }
    public string? PrefixEN { get; set; }
    public string? NameEN { get; set; }
    public string? AddressEN { get; set; }
    public string? SubDistrictEN { get; set; }
    public string? DistrictEN { get; set; }
    public string? ProvinceEN { get; set; }
    public string? ZipCodeEN { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Email { get; set; }
    public char PersType { get; set; }
    public string? IDCard { get; set; }
    public string? TaxNo { get; set; }
    public string? OwnerName { get; set; }
    public string? LicenseNo { get; set; }
    public string? PayPhone { get; set; }
    public string? PayFax { get; set; }
    public string? PayEmail { get; set; }
    public string? LineID { get; set; }
    public int UserCount { get; set; }
    public int UserStock { get; set; }
    public bool FinaDocFormat { get; set; }
    public string? Remark { get; set; }
    public string? LogoPath { get; set; }
    public bool Status { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<AuthenRole> AuthenRoles { get; set; } = new List<AuthenRole>();
    public virtual ICollection<Bank> Banks { get; set; } = new List<Bank>();
    public virtual ICollection<BrokerBank> BrokerBanks { get; set; } = new List<BrokerBank>();
    public virtual ICollection<BrokerPay> BrokerPays { get; set; } = new List<BrokerPay>();
    public virtual ICollection<CarCodeCP> CarCodeCPs { get; set; } = new List<CarCodeCP>();
    public virtual ICollection<CarCodeMT> CarCodeMTs { get; set; } = new List<CarCodeMT>();
    public virtual ICollection<CarProvince> CarProvinces { get; set; } = new List<CarProvince>();
    public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public virtual ICollection<CustomerGroup> CustomerGroups { get; set; } = new List<CustomerGroup>();
    public virtual ICollection<District> Districts { get; set; } = new List<District>();
    public virtual ICollection<District> Districts1 { get; set; } = new List<District>();
    public virtual ICollection<DocFormatInUse> DocFormatInUses { get; set; } = new List<DocFormatInUse>();
    public virtual ICollection<Finance> Finances { get; set; } = new List<Finance>();
    public virtual ICollection<Insure> Insures { get; set; } = new List<Insure>();
    public virtual ICollection<PackagePolType> PackagePolTypes { get; set; } = new List<PackagePolType>();
    public virtual ICollection<PayDetail> PayDetails { get; set; } = new List<PayDetail>();
    public virtual ICollection<PolicyOrder> PolicyOrders { get; set; } = new List<PolicyOrder>();
    public virtual ICollection<PolicyType> PolicyTypes { get; set; } = new List<PolicyType>();
    public virtual ICollection<PolTypeGroup> PolTypeGroups { get; set; } = new List<PolTypeGroup>();
    public virtual ICollection<Prefix> Prefixes { get; set; } = new List<Prefix>();
    public virtual ICollection<Province> Provinces { get; set; } = new List<Province>();
    public virtual ICollection<SubDistrict> SubDistricts { get; set; } = new List<SubDistrict>();
    public virtual ICollection<Agent> Agents { get; set; } = new List<Agent>();
    public virtual ICollection<AgentGroup> AgentGroups { get; set; } = new List<AgentGroup>();
}
