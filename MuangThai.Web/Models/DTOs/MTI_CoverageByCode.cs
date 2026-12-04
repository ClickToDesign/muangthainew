using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class MTI_CoverageByCode
    {

        public int ClassId { get; set; }
        public int ClassNo { get; set; }
        public string ClassName { get; set; }
        public string CampaignCode { get; set; }
        public string CampaignTitle { get; set; }
        public string CampaignDescription { get; set; }
        public string PackageCode { get; set; }
        public string PackageBeginDate { get; set; }
        public string PackageExpireDate { get; set; }
        public string VehicleCode { get; set; }
        public string VehicleKey { get; set; }
        public string PackageDescription { get; set; }
        public string WorkShop { get; set; }
        public bool CameraVerification { get; set; }
        public bool InstallCamera { get; set; }
        public bool CanAssignDriver { get; set; }
        public bool LowestPremium { get; set; }
        public decimal TPBI_PerPerson { get; set; }
        public decimal TPBI_PerTime { get; set; }
        public decimal TPPD { get; set; }
        public decimal Excess { get; set; }
        public decimal FTSI { get; set; }
        public decimal ODSI_PerTime { get; set; }
        public decimal Deduct_Schuldig { get; set; }
        public int Seat { get; set; }
        public int DriverCount { get; set; }
        public decimal RohYoh1 { get; set; }
        public int PassengerCount { get; set; }
        public decimal RohYoh1_PerPerson { get; set; }
        public decimal RohYoh2_PerPerson { get; set; }
        public decimal RohYoh3_PerTime { get; set; }
        public decimal RohYoh1Premium { get; set; }
        public decimal RohYoh2Premium { get; set; }
        public decimal RohYoh3Premium { get; set; }
        public decimal Burglary { get; set; }
        public decimal NameChangePremium { get; set; }
        public decimal UnNameChangePremium { get; set; }
        public decimal SumBasePremAndAllRohYoh { get; set; }
        public decimal Deduct { get; set; }
        public decimal DiscountGroupPCT { get; set; }
        public decimal DiscountHistoryPCT { get; set; }
        public decimal DiscountOtherPCT { get; set; }
        public decimal Fleet { get; set; }
        public string NCBType { get; set; }
        public decimal NCBLoad { get; set; }
        public decimal OtherDisc { get; set; }
        public decimal TotalLoadDisc { get; set; }
        public decimal PrevRateCalc { get; set; }
        public decimal Gross { get; set; }
        public decimal Stamp { get; set; }
        public decimal Vat { get; set; }
        public decimal NetPremium { get; set; }
        public string CoverageDetail { get; set; }
    }
}