using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyOrderMTI
{
    public int PolOrderID { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? PropId { get; set; }
    public string? CompanyCode { get; set; }
    public int AgentID { get; set; }
    public string? AgentNo { get; set; }
    public string PolicyStatus { get; set; } = string.Empty;
    public string? PolicyNo { get; set; }
    public string? PreviousPolicyNumber { get; set; }
    public string? Renewyr { get; set; }
    public bool ImageSended { get; set; }
    public bool InstallCamera { get; set; }
    public string? CameraBrandName { get; set; }
    public string CameraYear { get; set; } = string.Empty;
    public decimal CameraPrice { get; set; }
    public string? ContractNumber { get; set; }
    public DateTime ContractDt { get; set; }
    public string ContractTime { get; set; } = string.Empty;
    public string? SaleCode { get; set; }
    public string? AgencyEmployee { get; set; }
    public string? RemarkText { get; set; }
    public string InsuredType { get; set; } = string.Empty;
    public string? InsuredBranchCd { get; set; }
    public string? InsuredBranchName { get; set; }
    public string? InsuredUniqueID { get; set; }
    public DateTime? InsuredUniqueExpDate { get; set; }
    public DateTime? BirthDt { get; set; }
    public string? Age { get; set; }
    public string? NationalityID { get; set; }
    public string? NationalityName { get; set; }
    public string? Gender { get; set; }
    public string? InsuredTitle { get; set; }
    public string? InsuredName { get; set; }
    public string? InsuredSurname { get; set; }
    public string? Addr { get; set; }
    public string? HouseNo { get; set; }
    public string? VillageName { get; set; }
    public string? VillageNo { get; set; }
    public string? Lane { get; set; }
    public string? Road { get; set; }
    public string? SubDistrict { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string? PostalCode { get; set; }
    public string? MobilePhoneNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? OfficePhoneNumber { get; set; }
    public string? EmailAddr { get; set; }
    public string? Cont_HouseNo { get; set; }
    public string? Cont_VillageName { get; set; }
    public string? Cont_VillageNo { get; set; }
    public string? Cont_Lane { get; set; }
    public string? Cont_Road { get; set; }
    public string? Cont_SubDistrict { get; set; }
    public string? Cont_District { get; set; }
    public string? Cont_Province { get; set; }
    public string? Cont_PostalCode { get; set; }
    public string? Cont_MobilePhone { get; set; }
    public string? Cont_PhoneNumber { get; set; }
    public string? Cont_OfficePhone { get; set; }
    public string? Cont_EmailAddr { get; set; }
    public string? Work_CompName { get; set; }
    public string? Work_HouseNo { get; set; }
    public string? Work_Floor { get; set; }
    public string? Work_Building { get; set; }
    public string? Work_Lane { get; set; }
    public string? Work_Road { get; set; }
    public string? Work_SubDistrict { get; set; }
    public string? Work_District { get; set; }
    public string? Work_Province { get; set; }
    public string? Work_PostalCode { get; set; }
    public string? OccupationID { get; set; }
    public string? OccupationName { get; set; }
    public string? OccupationDesc { get; set; }
    public string? IncomePerMonth { get; set; }
    public string? ReceiptName { get; set; }
    public string? ReceiptAddr { get; set; }
    public string? Beneficiaries { get; set; }
    public DateTime? EffectiveDt { get; set; }
    public DateTime? ExpirationDt { get; set; }
    public decimal WrittenAmt { get; set; }
    public decimal RevenueStampAmt { get; set; }
    public decimal VatAmt { get; set; }
    public decimal CurrentTermAmt { get; set; }
    public string? QNumPremium { get; set; }
    public string? CampaignCode { get; set; }
    public string? CampaignName { get; set; }
    public string? PackageCode { get; set; }
    public string? TypeSendImage { get; set; }
    public DateTime? SendImageDate { get; set; }
    public string? ContactTime { get; set; }
    public string? CarInspectionName { get; set; }
    public string? CarInspectionContract { get; set; }
    public short OrderStatus { get; set; }
    public string? CancelRemark { get; set; }
    public char JobType { get; set; }
    public string? LoanNumber { get; set; }
    public string? FilePath { get; set; }
    public bool IsAccept { get; set; }
    public string? SaleType { get; set; }
    public virtual ICollection<PolOrderMotorMTI> PolOrderMotorMTI { get; set; } = new List<PolOrderMotorMTI>();
}
