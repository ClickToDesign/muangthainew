using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Insure
{
    public int InsureID { get; set; }
    public int BrokerID { get; set; }
    public string? InsureCode { get; set; }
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
    public string? Website { get; set; }
    public string? Email { get; set; }
    public char PersType { get; set; }
    public string? IDCard { get; set; }
    public string? TaxNo { get; set; }
    public string? AccidentPhone { get; set; }
    public char TypePremCP { get; set; }
    public string? FireDocFormat { get; set; }
    public string FireDocMonth { get; set; } = string.Empty;
    public string FireDocYear { get; set; } = string.Empty;
    public int FireDocNum { get; set; }
    public string? MarineDocFormat { get; set; }
    public string MarineDocMonth { get; set; } = string.Empty;
    public string MarineDocYear { get; set; } = string.Empty;
    public int MarineDocNum { get; set; }
    public string? MotorDocFormat { get; set; }
    public string MotorDocMonth { get; set; } = string.Empty;
    public string MotorDocYear { get; set; } = string.Empty;
    public int MotorDocNum { get; set; }
    public string? MiscDocFormat { get; set; }
    public string MiscDocMonth { get; set; } = string.Empty;
    public string MiscDocYear { get; set; } = string.Empty;
    public int MiscDocNum { get; set; }
    public string? PolPicture { get; set; }
    public short PolCalStart { get; set; }
    public short PolCalEnd { get; set; }
    public string? Remark { get; set; }
    public string? LogoPath { get; set; }
    public bool Status { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CommSetting> CommSettings { get; set; } = new List<CommSetting>();
    public virtual ICollection<PackagePolType> PackagePolTypes { get; set; } = new List<PackagePolType>();
    public virtual ICollection<PolicyMotorRenew> PolicyMotorRenews { get; set; } = new List<PolicyMotorRenew>();
    public virtual ICollection<PolicyNonRenew> PolicyNonRenews { get; set; } = new List<PolicyNonRenew>();
    public virtual ICollection<PolicyOrder> PolicyOrders { get; set; } = new List<PolicyOrder>();
    public virtual Broker? Broker { get; set; }
}
