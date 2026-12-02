using log4net;
using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Reports.Files;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Controllers
{
    public class CheckCarController : LegacyController
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public List<MTI_Coverage> _coverageList;

        private sealed class PolicyCoverageGroupResult
        {
            public string PolicyTypeId { get; set; }
            public string PolicyTypeName { get; set; }
            public string PolicyTypeAlias { get; set; }
            public int Order { get; set; }
            public decimal? SumInsure { get; set; }
            public decimal? TargetSumInsure70 { get; set; }
            public List<MTI_Coverage> Items { get; set; }
        }


        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Search_GetData(CheckPremModel model)
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    List<Task> waitCallback = new List<Task>();
                    _coverageList = new List<MTI_Coverage>();

                    List<string> classNoList = new List<string>();

                    decimal sumInsure = !string.IsNullOrEmpty(model.SumInsure) ? Convert.ToDecimal(model.SumInsure) : (decimal)0;
                    List<string> selectedPolicyTypeIds = model.PolTypeList.Where(c => c.ItemChecked == true).Select(c => c.ItemID).ToList();
                    List<string> renovTypeList = model.RenovTypeList.Where(c => c.ItemChecked == true).Select(c => c.ItemID).ToList();

                    List<FilterItemModel> policyTypeList = AppConfig.PolicyTypeList();
                    List<FilterItemModel> selectedPolicyTypes = policyTypeList.Where(c => selectedPolicyTypeIds.Contains(c.ItemID)).ToList();
                    List<string> polTypeChecked = new List<string>(selectedPolicyTypeIds);

                    if (polTypeChecked.Contains("2_2PCARE"))
                    {
                        if (model.JobType == "1")
                        {
                            //campaign2PList.AddRange(policyTypeList.Where(c => c.ItemAlias == "2+" && c.ItemID != "2_KB2PG").Select(c => c.ItemID.Split('_')[1]));
                            polTypeChecked.AddRange(policyTypeList.Where(c => c.ItemAlias == "2+" && c.ItemID != "2_2PCARE").Select(c => c.ItemID));
                        }
                        else
                        {
                            //polTypeChecked.AddRange(policyTypeList.Where(c => c.ItemAlias == "2+" && c.ItemID != "2_TFPLUS" && c.ItemID != "2_KB2PG").Select(c => c.ItemID));
                            polTypeChecked.AddRange(policyTypeList.Where(c => c.ItemAlias == "2+" && c.ItemID != "2_2PCARE").Select(c => c.ItemID));
                        }
                    }
                   
                    if (polTypeChecked.Contains("3_KMTP5"))
                    {
                        //campaign3PList.AddRange(policyTypeList.Where(c => c.ItemAlias == "3+").Select(c => c.ItemID.Split('_')[1]));
                        polTypeChecked.AddRange(policyTypeList.Where(c => c.ItemAlias == "3+" && c.ItemID != "3_KMTP5").Select(c => c.ItemID));
                    }

                    polTypeChecked = polTypeChecked.Distinct().ToList();

                    

                    MTI_JsonModel jsonModel = new MTI_JsonModel
                    {
                        ClassNo = "0", // itemData[0],
                        ClassId = AppConfig.GetClassId(polTypeChecked),
                        CampaignCode = "", //campaign,
                        PackageCode = "",
                        VehicleKey = "",
                        MakeCode = model.CarBrand,
                        Family = model.CarModel,
                        YearGroupId = model.CarYear,
                        EngineSize = model.EngineSize,
                        DoorNum = !string.IsNullOrEmpty(model.DoorSize) ? model.DoorSize : "0",
                        Transmission = model.Transmission ?? "",
                        FuelType = model.FuelType ?? "",
                        PrvId = model.CarProv,
                        VehCode = AppConfig.VehicleCode(model.CarBody, model.CarUse),
                        Wrkshop = renovTypeList.Count == 1 ? (renovTypeList[0] == "1" ? "ซ่อมอู่" : "ซ่อมห้าง") : "",
                        DvrAge1 = "0",
                        DvrAge2 = "0",
                        Deduct = "0",
                        Fund = !string.IsNullOrEmpty(model.SumInsure) ? model.SumInsure : "-1",
                        Camera = "N",
                        Note = model.JobType == "2" ? "K-CAR" : "Non K-CAR",
                    };
                    // --
                    // Task<bool> take = Task<bool>.Factory.StartNew(() => Search_GetCoverageOnThead(jsonModel, sumInsure, campaign2PList, campaign3PList, polTypeChecked));
                    Task<bool> take = Task<bool>.Factory.StartNew(() => Search_GetCoverageOnThead(jsonModel, sumInsure, polTypeChecked));
                    take.Wait(60000);
                    waitCallback.Add(take);

                    List<PolicyCoverageGroupResult> policyCoverageGroups = new List<PolicyCoverageGroupResult>();
                    try
                    {
                        Task.WaitAll(waitCallback.ToArray());

                        // วิเคราะห์เฉพาะ Campaign ที่ใช้ได้กับจังหวัดที่เลือก
                        string provinceRegion = ResolveProvinceRegionByPrvId(model.CarProv);
                        this._coverageList = AppConfig.FilterCampaignByProvinceRegion(this._coverageList, provinceRegion);

                        for (int policyIndex = 0; policyIndex < selectedPolicyTypes.Count; policyIndex++)
                        {
                            FilterItemModel selectedPolicyType = selectedPolicyTypes[policyIndex];
                            HashSet<int> policyClassIds = GetPolicyClassIds(selectedPolicyType.ItemID);
                            string[] policyTypeParts = selectedPolicyType.ItemID.Split('_');
                            string selectedCampaignCode = policyTypeParts.Length > 1 ? policyTypeParts[1] : "";
                            bool useClassGroup = string.IsNullOrEmpty(selectedCampaignCode)
                                || selectedPolicyType.ItemID == "2_2PCARE"
                                || selectedPolicyType.ItemID == "3_KMTP5";

                            var policyCandidates = this._coverageList
                                .Where(c => useClassGroup
                                    ? policyClassIds.Contains(c.ClassId) || string.Equals(c.ClassName, selectedPolicyType.ItemAlias, StringComparison.OrdinalIgnoreCase)
                                    : string.Equals(c.CampaignCode, selectedCampaignCode, StringComparison.OrdinalIgnoreCase))
                                .GroupBy(c => new { c.CampaignCode, c.SumInsure })
                                .Select(g => g.OrderBy(c => c.NetPremium).First())
                                .ToList();

                            List<MTI_Coverage> selectedCoverage;
                            decimal? targetSumInsure70 = null;
                            if (sumInsure > 0)
                            {
                                selectedCoverage = policyCandidates
                                    .Where(c => c.SumInsure == sumInsure)
                                    .OrderBy(c => c.NetPremium)
                                    .ToList();
                            }
                            else
                            {
                                // SumInsure = 0 is not part of the 70% range calculation,
                                // but it must remain in the response when no specific SumInsure
                                // was requested. Keep one lowest-premium item per campaign,
                                // consistent with policyCandidates.
                                var zeroSumInsureCoverage = policyCandidates
                                    .Where(c => c.SumInsure == 0)
                                    .OrderBy(c => c.NetPremium)
                                    .ToList();

                                var sumInsureGroups = policyCandidates
                                    .Where(c => c.SumInsure > 0)
                                    .GroupBy(c => c.SumInsure)
                                    .Select(g => new
                                    {
                                        CampaignCount = g.Select(c => c.CampaignCode).Distinct().Count(),
                                        AverageNetPremium = g.Average(c => c.NetPremium),
                                        SumInsure = g.Key,
                                        Items = g.OrderBy(c => c.NetPremium).ToList()
                                    })
                                    .ToList();

                                if (sumInsureGroups.Count > 0)
                                {
                                    decimal minSumInsure = sumInsureGroups.Min(g => g.SumInsure);
                                    decimal maxSumInsure = sumInsureGroups.Max(g => g.SumInsure);
                                    targetSumInsure70 = minSumInsure + ((maxSumInsure - minSumInsure) * 0.70m);

                                    // เลือกทุนจริงที่ใกล้ตำแหน่ง 70% ของช่วงทุนในประเภทนี้ที่สุด
                                    // หากระยะห่างเท่ากัน ให้พิจารณาจำนวน Campaign, ค่าเฉลี่ยเบี้ย และทุนที่สูงกว่าตามลำดับ
                                    selectedCoverage = sumInsureGroups
                                        .OrderBy(g => Math.Abs(g.SumInsure - targetSumInsure70.Value))
                                        .ThenByDescending(g => g.CampaignCount)
                                        .ThenBy(g => g.AverageNetPremium)
                                        .ThenByDescending(g => g.SumInsure)
                                        .Select(g => g.Items)
                                        .First();

                                    selectedCoverage.AddRange(zeroSumInsureCoverage);
                                }
                                else
                                {
                                    // If this policy type has only zero-sum records, return them
                                    // instead of producing an empty policy group.
                                    selectedCoverage = zeroSumInsureCoverage;
                                }
                            }

                            policyCoverageGroups.Add(new PolicyCoverageGroupResult
                            {
                                PolicyTypeId = selectedPolicyType.ItemID,
                                PolicyTypeName = selectedPolicyType.ItemName,
                                PolicyTypeAlias = selectedPolicyType.ItemAlias,
                                Order = policyIndex,
                                SumInsure = selectedCoverage.Count > 0 ? (decimal?)selectedCoverage[0].SumInsure : null,
                                TargetSumInsure70 = targetSumInsure70,
                                Items = selectedCoverage
                            });
                        }

                        this._coverageList.Clear();
                        this._coverageList.AddRange(policyCoverageGroups.SelectMany(c => c.Items));
                    }
                    catch (Exception e)
                    {
                        log.Error(e.Message);
                    }

                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();

                    var data = (from policyGroup in policyCoverageGroups
                                from c in policyGroup.Items
                                orderby policyGroup.Order ascending, c.NetPremium ascending
                                select new
                                {
                                    policyGroup.PolicyTypeId,
                                    policyGroup.PolicyTypeName,
                                    policyGroup.PolicyTypeAlias,
                                    PolicyTypeOrder = policyGroup.Order,
                                    c.ClassNo,
                                    c.CampaignCode,
                                    PackageKey = AppConfig.SetEncrypt(string.Format("{0}_{1}_{2}", c.VehicleKey, c.CampaignCode, c.PackageCode)),
                                    // PolTypeName = AppConfig.PolicyTypeName(string.Format("{0}_{1}", c.ClassNo, c.CampaignCode)),
                                    PolTypeName = c.CampaignTitle,
                                    PremStm = c.NetPremium.ToString("#,##0.00"),
                                    RenovType = c.WorkShop,
                                    SumInsure = c.SumInsure.ToString(),
                                    //SumInsure = c.ODSI_PerTime.ToString(),
                                    FTSI = c.CampaignCode != "KMTP5" ? c.FTSI.ToString("#,##0") : "0",
                                    TPBI_PerPerson = c.TPBI_PerPerson.ToString("#,##0"),
                                    TPBI_PerTime = c.TPBI_PerTime.ToString("#,##0"),
                                    TPPD = c.TPPD.ToString("#,##0"),
                                    Excess = c.Excess.ToString("#,##0"),
                                    Deduct_Schuldig = c.Deduct_Schuldig.ToString("#,##0"),
                                    Burglary = c.Burglary,
                                    c.SumInsureList,
                                    Coverage = c,
                                    BuyKey = AppConfig.SetEncrypt(jsonSerializer.Serialize(new MTI_JsonModel
                                    {
                                        ClassNo = c.ClassNo.ToString(),
                                        ClassId = c.ClassId.ToString(),
                                        CampaignCode = c.CampaignCode,
                                        PackageCode = c.PackageCode,
                                        VehicleKey = c.VehicleKey,
                                        MakeCode = model.CarBrand,
                                        Family = model.CarModel,
                                        YearGroupId = model.CarYear,
                                        EngineSize = model.EngineSize,
                                        DoorNum = !string.IsNullOrEmpty(model.DoorSize) ? model.DoorSize : "0",
                                        Transmission = model.Transmission ?? "",
                                        FuelType = model.FuelType ?? "",
                                        PrvId = model.CarProv,
                                        VehCode = c.VehicleCode,
                                        Wrkshop = c.WorkShop,
                                        DvrAge1 = "0",
                                        DvrAge2 = "0",
                                        Deduct = "0",
                                        Fund = c.FTSI.ToString(),
                                        Camera = "N",
                                        Note = model.JobType == "2" ? "K-CAR" : "Non K-CAR"
                                     }))
                                 }).ToList();

                    var dataGroups = policyCoverageGroups.Select(g => new
                    {
                        g.PolicyTypeId,
                        g.PolicyTypeName,
                        g.PolicyTypeAlias,
                        PolicyTypeOrder = g.Order,
                        g.SumInsure,
                        g.TargetSumInsure70,
                        Count = g.Items.Count
                    }).ToList();

                    return Json(new { InSession = AppConfig.IsMember, Data = data, DataGroups = dataGroups, RateGroupName = AppConfig.RateGroupName(_coverageList.Select(c => c.VehicleCode).FirstOrDefault()) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { InSession = AppConfig.IsMember, Data = new List<dynamic>(), DataGroups = new List<dynamic>() }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                log.Error(e.Message);
                return Json(new { InSession = AppConfig.IsMember, Data = new List<dynamic>(), DataGroups = new List<dynamic>() }, JsonRequestBehavior.AllowGet);
            }
        }

        private HashSet<int> GetPolicyClassIds(string policyTypeId)
        {
            HashSet<int> classIds = new HashSet<int>();
            string classIdValue = AppConfig.GetClassId(new List<string> { policyTypeId });
            foreach (string value in classIdValue.Split(','))
            {
                int classId;
                if (int.TryParse(value.Trim(), out classId))
                {
                    classIds.Add(classId);
                }
            }
            return classIds;
        }

        // private bool Search_GetCoverageOnThead(MTI_JsonModel jsonModel, decimal suminsure, List<string> campaign2PList, List<string> campaign3PList, List<string> polTypeChecked)
        private string ResolveProvinceRegionByPrvId(string prvId)
        {
            if (string.IsNullOrEmpty(prvId))
            {
                return "";
            }
            try
            {
                int parsedPrvId;
                if (!int.TryParse(prvId, out parsedPrvId))
                {
                    return "";
                }
                MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                List<MTI_GetProvince> provinces = json_serializer.Deserialize<List<MTI_GetProvince>>(
                    Convert.ToString(mtiService.GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword)));
                string prvName = provinces.Where(c => c.PrvId == parsedPrvId).Select(c => c.PrvName).FirstOrDefault();
                return AppConfig.ResolveProvinceRegion(prvName);
            }
            catch (Exception e)
            {
                log.Error(e.Message);
                return "";
            }
        }

        private bool Search_GetCoverageOnThead(MTI_JsonModel jsonModel, decimal suminsure, List<string> polTypeChecked)
        {
            JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();
            string jsonData = jsonSerializer.Serialize(jsonModel);
            List<string> campaignList = new List<string>();
            if (polTypeChecked.Count > 0)
            {
                foreach (var item in polTypeChecked)
                {
                    string[] itemData = item.Split('_');
                    if (itemData.Length > 1)
                    {
                        campaignList.Add(itemData[1].ToUpper());
                    }
                }
            }
            // --
            MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_Coverage> coverageData = json_serializer.Deserialize<List<MTI_Coverage>>(Convert.ToString(mtiService.GetAllCoverageFromRateOnWebServiceByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, jsonData)));
            AppConfig.ApplyCampaignTitleOverrides(coverageData);

            if (campaignList.Count > 0)
            {
                coverageData = coverageData.Where(c => c.ClassId == 1 || campaignList.Contains(c.CampaignCode.ToUpper())).ToList();
            }

            if (suminsure > 0)
            {
                //coverageData = coverageData.Where(c => c.ODSI_PerTime == suminsure).ToList();
                coverageData = coverageData.Where(c => c.SumInsure == suminsure).ToList();
            }

            // เก็บรายการ NetPremium ต่ำสุดของแต่ละ ClassNo + CampaignCode + WorkShop + SumInsure
            // เพื่อไม่ให้ทุนประกันค่าอื่นถูกตัดออกก่อนวิเคราะห์กรณีที่ไม่ได้ระบุ SumInsure
            foreach (var group in coverageData.GroupBy(c => new { c.ClassNo, c.CampaignCode, c.WorkShop, c.SumInsure }))
            {
                var item = group.OrderBy(c => c.NetPremium).First();
                item.SumInsureList = new List<decimal> { group.Key.SumInsure };
                this._coverageList.Add(item);
            }

            return true;
        }

        [HttpGet]
        public JsonResult Search_GetDetail(string packid)
        {
            try
            {
                int packID = Convert.ToInt32(AppConfig.SetDecrypt(packid));
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                var packageList = from p1 in db.PackagePolTypes
                                  join p2 in db.PackageMotors on p1.PackageID equals p2.PackageID
                                  join m in db.CarCodeMTs on p2.MotorMtID equals m.MotorMtID
                                  where p1.BrokerID == AppConfig.BrokerID && p1.PackageID == packID

                                  select new
                                  {
                                      p1.PackageID,
                                      p1.PackageName,
                                      MoterCode = m.MotorMtCode + " " + m.CarType,
                                      InsureName = p1.Insure.Prefix + " " + p1.Insure.Name,
                                      InsureLogo = p1.Insure.LogoPath ?? "",
                                      PolTypeName = p1.PolicyType.PolTypeName,
                                      PolTypeAlias = p1.PolicyType.PolTypeAlias,
                                      p2.ThirdBodilyPers,
                                      p2.ThirdBodilyAccid,
                                      p2.ThirdCtpl,
                                      p2.ThirdAmtDeduc,
                                      p1.SumInsureMin,
                                      p1.SumInsureMax,
                                      p2.OwnDamage,
                                      p2.OwnAmtDeduc,
                                      p2.Flood,
                                      p2.FireTheft,
                                      p2.Terrorism,
                                      p2.Accessories,
                                      p2.RenovType,
                                      p2.BodilyDrivCount,
                                      p2.BodilyDrivCover,
                                      p2.BodilyPassCount,
                                      p2.BodilyPassCover,
                                      p2.TempDrivPers,
                                      p2.TempDrivCover,
                                      p2.TempPassPers,
                                      p2.TempPassCover,
                                      p2.MedicalPers,
                                      p2.MedicalBaht,
                                      p2.MedicalPassPers,
                                      p2.MedicalPassBaht,
                                      p2.BailBondIns,
                                      p1.PremNet,
                                      p1.PremStm,
                                      p1.Discount,
                                      p1.DiscType,
                                      p1.DiscDetail,
                                      p1.Giveaway
                                  };

                decimal decimalValue;
                var data = from p in packageList.ToList()
                           orderby p.PremStm ascending
                           select new
                           {
                               p.PackageID,
                               PackageKey = AppConfig.SetEncrypt(p.PackageID.ToString()),
                               p.PackageName,
                               p.InsureName,
                               p.MoterCode,
                               InsureLogo = p.InsureLogo != "" ? string.Format("{0}/{1}", AppConfig.AdminURL, p.InsureLogo) : "",
                               p.PolTypeAlias,
                               p.PolTypeName,
                               SumInsureMin = p.SumInsureMin.ToString("#,##0"),
                               SumInsureMax = p.SumInsureMax > 0 ? p.SumInsureMax.ToString("#,##0") : "",
                               ThirdAmtDeduc = p.ThirdAmtDeduc.ToString("#,##0"),
                               ThirdBodilyPers = p.ThirdBodilyPers.ToString("#,##0"),
                               ThirdBodilyAccid = p.ThirdBodilyAccid.ToString("#,##0"),
                               ThirdCtpl = p.ThirdCtpl.ToString("#,##0"),
                               OwnDamage = Decimal.TryParse(p.OwnDamage, out decimalValue) ? Convert.ToDecimal(p.OwnDamage).ToString("#,##0") : p.OwnDamage,
                               OwnAmtDeduc = Decimal.TryParse(p.OwnAmtDeduc, out decimalValue) ? Convert.ToDecimal(p.OwnAmtDeduc).ToString("#,##0") : p.OwnAmtDeduc,
                               Flood = Decimal.TryParse(p.Flood, out decimalValue) ? Convert.ToDecimal(p.Flood).ToString("#,##0") : p.Flood,
                               FireTheft = Decimal.TryParse(p.FireTheft, out decimalValue) ? Convert.ToDecimal(p.FireTheft).ToString("#,##0") : p.FireTheft,
                               Terrorism = Decimal.TryParse(p.Terrorism, out decimalValue) ? Convert.ToDecimal(p.Terrorism).ToString("#,##0") : p.Terrorism,
                               Accessories = Decimal.TryParse(p.Accessories, out decimalValue) ? Convert.ToDecimal(p.Accessories).ToString("#,##0") : p.Accessories,
                               BodilyDrivCount = p.BodilyDrivCount.ToString("#,##0"),
                               BodilyDrivCover = p.BodilyDrivCover.ToString("#,##0"),
                               BodilyPassCount = p.BodilyPassCount.ToString("#,##0"),
                               BodilyPassCover = p.BodilyPassCover.ToString("#,##0"),
                               TempDrivPers = p.TempDrivPers.ToString("#,##0"),
                               TempDrivCover = p.TempDrivCover.ToString("#,##0"),
                               TempPassPers = p.TempPassPers.ToString("#,##0"),
                               TempPassCover = p.TempPassCover.ToString("#,##0"),
                               MedicalPers = p.MedicalPers.ToString("#,##0"),
                               MedicalBaht = p.MedicalBaht.ToString("#,##0"),
                               MedicalPassPers = p.MedicalPassPers.ToString("#,##0"),
                               MedicalPassBaht = p.MedicalPassBaht.ToString("#,##0"),
                               BailBondIns = p.BailBondIns.ToString("#,##0"),
                               RenovType = p.RenovType == '2' ? "ห้าง" : "อู่",
                               PremStm = SetPremStm(p.DiscType, p.Discount, p.PremNet, p.PremStm),
                               Discount = p.DiscType != 'O' ? p.Discount.ToString("#,##0") : "0",
                               DiscType = p.DiscType == 'P' ? "%" : p.DiscType == 'B' ? "บาท" : "อื่นๆ",
                               DiscDetail = p.DiscType == 'O' ? p.DiscDetail : "",
                               Giveaway = string.IsNullOrEmpty(p.Giveaway) ? "" : "ของแถม " + p.Giveaway
                           };

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                log.Error(e.Message);
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Compare()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Compare_GetData(string compare = "", decimal sumInsure = 0, MTI_JsonModel model = null)
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    List<string> classIdList = new List<string>();
                    List<MTI_CoverageByCode> coverageList = new List<MTI_CoverageByCode>();
                    string[] compareData = compare.Split(',');

                    foreach (var item in compareData)
                    {
                        string[] compareVal = AppConfig.SetDecrypt(item).Split('_');
                        classIdList.Add(compareVal[2]);
                    }

                    // --
                    model.ClassId = AppConfig.GetClassId(classIdList);
                    string[] vehCode = model.VehCode.Split('|');
                    model.VehCode = AppConfig.VehicleCode(vehCode[0], vehCode[1]);

                    // --

                    //List<FilterItemModel> policyTypeList = AppConfig.PolicyTypeList();
                    //List<string> campaign2PList = policyTypeList.Where(c => c.ItemAlias == "2+").Select(c => c.ItemID.Split('_')[1]).ToList();
                    //List<string> campaign3PList = policyTypeList.Where(c => c.ItemAlias == "3+").Select(c => c.ItemID.Split('_')[1]).ToList();
                    //IEnumerable<string> campaign2PList = policyTypeList.Where(c => c.ItemAlias == "2+").Select(c => c.ItemID.Split('_')[1]);

                    // Search_GetCoverageOnThead(model, sumInsure, campaign2PList, campaign3PList, new List<string>());
                    Search_GetCoverageOnThead(model, sumInsure, new List<string>());


                    // กรองข้อมูล CampaignCode — เหลือรายการเดียวต่อ CampaignCode (NetPremium น้อยสุด ถ้าเท่ากันเลือก SumInsure มากสุด)
                    var uniqueCampaignData = this._coverageList
                        .GroupBy(c => c.CampaignCode)
                        .Select(g => g.OrderBy(c => c.NetPremium).ThenByDescending(c => c.SumInsure).First())
                        .OrderBy(c => c.NetPremium)
                        .ToList();

                    if (uniqueCampaignData.Count > 0)
                    {
                        // ลบข้อมูลเดิมทั้งหมด
                        this._coverageList.Clear();
                        // เพิ่มข้อมูลใหม่ที่กรองแล้ว
                        this._coverageList.AddRange(uniqueCampaignData);
                    }

                    // ESAN26 แสดงเฉพาะเมื่อจังหวัดที่เลือกอยู่ใน Region ESAN
                    string provinceRegion = ResolveProvinceRegionByPrvId(model != null ? model.PrvId : null);
                    this._coverageList = AppConfig.FilterCampaignByProvinceRegion(this._coverageList, provinceRegion);
                    
                    // ตรวจสอบและลบ ClassName == "2+" ที่ไม่ใช่ CampaignCode == "2PCARE"
                    //var has2PCare = this._coverageList.Any(c => c.ClassName == "2+" && c.CampaignCode == "2PCARE");
                    //if (has2PCare)
                    //{
                    //    // ลบ ClassName == "2+" ที่ไม่ใช่ CampaignCode == "2PCARE"
                    //    this._coverageList = this._coverageList.Where(c => !(c.ClassName == "2+" && c.CampaignCode != "2PCARE" && c.CampaignCode != "KB2PG" && c.CampaignCode != "2PBAO")).ToList();
                    //}

                    //var data2PCare = this._coverageList.Where(c => c.CampaignCode == "2PCARE").OrderBy(c => c.NetPremium).Take(1);
                    //if (data2PCare.Count() > 0)
                    //{
                    //   this._coverageList = this._coverageList.Where(c => campaign2PList.Contains(c.CampaignCode) == false).ToList();
                    //   this._coverageList.Add(data2PCare.First());
                    //}
                    //else
                    //{
                    //   var data2PMin = this._coverageList.Where(c => campaign2PList.Contains(c.CampaignCode)).OrderBy(c => c.NetPremium).Take(1);
                    //   if (data2PMin.Count() > 0)
                    //   {
                    //       this._coverageList = this._coverageList.Where(c => campaign2PList.Contains(c.CampaignCode) == false).ToList();
                    //       this._coverageList.Add(data2PMin.First());
                    //   }
                    //}


                    //foreach (var item in compareData)
                    //{
                    //    string[] compareVal = AppConfig.SetDecrypt(item).Split('_');
                    //    MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                    //    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    //    MTI_CoverageByCode coverageData = json_serializer.Deserialize<MTI_CoverageByCode>(Convert.ToString(mtiService.GetCoverageByCampaignCodeAndPackageCode(AppConfig.MTIUsername, AppConfig.MTIPassword, compareVal[0], compareVal[1], compareVal[2])));
                    //    coverageList.Add(coverageData);
                    //}

                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();

                    var data = from c in this._coverageList
                               orderby c.NetPremium ascending
                               select new
                               {
                                   PackageKey = AppConfig.SetEncrypt(string.Format("{0}_{1}_{2}", c.VehicleKey, c.CampaignCode, c.PackageCode)),
                                   //PolTypeName = AppConfig.PolicyTypeName(string.Format("{0}_{1}", c.ClassNo, c.CampaignCode)), //c.CampaignTitle,
                                   PolTypeName = c.CampaignTitle,
                                   c.CampaignCode,
                                   PremStm = c.NetPremium.ToString("#,##0.00"),
                                   RenovType = c.WorkShop,
                                   SumInsure = c.SumInsure.ToString("#,##0"),
                                   //SumInsure = c.ODSI_PerTime.ToString("#,##0"),
                                   FTSI = c.CampaignCode != "KMTP5" ? c.FTSI.ToString("#,##0") : "0",
                                   TPBI_PerPerson = c.TPBI_PerPerson.ToString("#,##0"),
                                   TPBI_PerTime = c.TPBI_PerTime.ToString("#,##0"),
                                   TPPD = c.TPPD.ToString("#,##0"),
                                   Excess = c.Excess.ToString("#,##0"),
                                   Deduct_Schuldig = c.Deduct_Schuldig.ToString("#,##0"),
                                   //Deduct_Schuldig = c.CampaignCode == "KMTP5" ? c.Deduct_Schuldig != 0 ? c.Deduct_Schuldig.ToString("#,##0") : "2,000" : c.Deduct_Schuldig.ToString("#,##0"),
                                   Special_1 = c.CampaignCode == "2PCARE" ? "10,000" : "-",
                                   Special_2 = c.CampaignCode == "2PCARE" ? "1,000" : "-",
                                   Application = new
                                   {
                                       ClassNo = c.ClassNo.ToString(),
                                       ClassId = c.ClassId.ToString(),
                                       CampaignCode = c.CampaignCode,
                                       PackageCode = c.PackageCode,
                                       VehicleKey = c.VehicleKey,
                                       MakeCode = model.MakeCode,
                                       Family = model.Family,
                                       YearGroupId = model.YearGroupId,
                                       EngineSize = model.EngineSize,
                                       DoorNum = model.DoorNum,
                                       Transmission = model.Transmission ?? "",
                                       FuelType = model.FuelType ?? "",
                                       PrvId = model.PrvId,
                                       VehCode = c.VehicleCode,
                                       Wrkshop = c.WorkShop,
                                       DvrAge1 = "0",
                                       DvrAge2 = "0",
                                       Deduct = "0",
                                       Fund = c.FTSI,
                                       Camera = "N",
                                       Note = model.Note
                                   }
                               };

                    return Json(new { InSession = AppConfig.IsMember, Data = data, RateGroupName = AppConfig.RateGroupName(coverageList.Select(c => c.VehicleCode).FirstOrDefault()) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult Compare_GetQuotation(string id = "")
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var coverageList = (from c in db.QuotationHeadMTIs
                                        join m in db.QuotationDetailMTIs on c.QuotID equals m.QuotID
                                        where c.QuotationNo == id && (AppConfig.UserStatus == '1' || (AppConfig.UserType != '1' && c.AgentID == AppConfig.AgentID))
                                        select new
                                        {
                                            ClassId = m.ClassId,
                                            ClassNo = m.ClassNo,
                                            ClassName = m.ClassName,
                                            CampaignCode = m.CampaignCode,
                                            CampaignTitle = m.CampaignTitle,
                                            CampaignDescription = m.CampaignDescription,
                                            PackageCode = m.PackageCode,
                                            PackageBeginDate = "",
                                            PackageExpireDate = "",
                                            VehicleCode = m.VehicleCode,
                                            VehicleKey = m.VehicleKey,
                                            PackageDescription = m.PackageDescription,
                                            WorkShop = m.WorkShop,
                                            CameraVerification = false,
                                            InstallCamera = false,
                                            CanAssignDriver = m.CanAssignDriver,
                                            LowestPremium = false,
                                            TPBI_PerPerson = m.TPBI_PerPerson,
                                            TPBI_PerTime = m.TPBI_PerTime,
                                            TPPD = m.TPPD,
                                            Excess = m.Excess,
                                            FTSI = m.FTSI,
                                            ODSI_PerTime = m.ODSI_PerTime,
                                            Deduct_Schuldig = m.Deduct_Schuldig,
                                            Seat = m.Seat,
                                            DriverCount = m.DriverCount,
                                            RohYoh1 = m.RohYoh1,
                                            PassengerCount = m.PassengerCount,
                                            RohYoh1_PerPerson = m.RohYoh1_PerPerson,
                                            RohYoh2_PerPerson = m.RohYoh2_PerPerson,
                                            RohYoh3_PerTime = m.RohYoh3_PerTime,
                                            RohYoh1Premium = m.RohYoh1Premium,
                                            RohYoh2Premium = m.RohYoh2Premium,
                                            RohYoh3Premium = m.RohYoh3Premium,
                                            NameChangePremium = m.NameChangePremium,
                                            UnNameChangePremium = m.UnNameChangePremium,
                                            SumBasePremAndAllRohYoh = m.SumBasePremAndAllRohYoh,
                                            Deduct = m.Deduct,
                                            DiscountGroupPCT = 0,
                                            DiscountHistoryPCT = 0,
                                            DiscountOtherPCT = 0,
                                            Fleet = m.Fleet,
                                            NCBType = m.NCBType,
                                            NCBLoad = m.NCBLoad,
                                            OtherDisc = m.OtherDisc,
                                            TotalLoadDisc = m.TotalLoadDisc,
                                            PrevRateCalc = 0,
                                            Gross = m.Gross,
                                            Stamp = m.Stamp,
                                            Vat = m.Vat,
                                            NetPremium = m.NetPremium,
                                            CoverageDetail = m.CoverageDetail,
                                            c.CarBrand,
                                            c.CarBrandName,
                                            c.CarModel,
                                            c.CarModelName,
                                            c.CarYear,
                                            c.EngineSize,
                                            c.JobType,
                                            c.CarProv,
                                            c.DoorSize,
                                            c.Transmission,
                                            c.FuelType
                                            //Coverage = m
                                        }).ToList();


                    //MTI_JsonModel jsonModel = new MTI_JsonModel
                    //{
                    //    ClassNo = "0", // itemData[0],
                    //    ClassId = string.Join(", ", coverageList.Select(c => c.ClassId).ToArray()),
                    //    CampaignCode = "", //campaign,
                    //    PackageCode = "",
                    //    VehicleKey = "",
                    //    MakeCode = coverageList[0].CarBrand,
                    //    Family = coverageList[0].CarModel,
                    //    YearGroupId = coverageList[0].CarYear,
                    //    EngineSize = coverageList[0].EngineSize,
                    //    DoorNum = "", // !string.IsNullOrEmpty(coverageList[0].DoorSize) ? coverageList[0].DoorSize : "0",
                    //    Transmission = "อัตโนมัติ", //model.Transmission ?? "",
                    //    FuelType = "เบนซิน", //model.FuelType ?? "",
                    //    PrvId = "10",  //model.CarProv,
                    //    VehCode = coverageList[0].VehicleCode,
                    //    Wrkshop = string.Join(", ", coverageList.Select(c => c.WorkShop).Distinct().ToArray()),
                    //    DvrAge1 = "0",
                    //    DvrAge2 = "0",
                    //    Deduct = "0",
                    //    Fund = "-1",
                    //    Camera = "N",
                    //    Note = coverageList[0].JobType == '2' ? "K-CAR" : "Non K-CAR",
                    //};

                    //IEnumerable<string> campaign2PList = coverageList.Where(c => c.ClassName == "2+").Select(c => c.CampaignCode).Distinct();

                    // Search_GetCoverageOnThead(jsonModel, 0, campaign2PList);

                    //var data2PCare = this._coverageList.Where(c => c.CampaignCode == "2PCARE").OrderBy(c => c.NetPremium).Take(1);
                    //if (data2PCare.Count() > 0)
                    //{
                    //    this._coverageList = this._coverageList.Where(c => campaign2PList.Contains(c.CampaignCode) == false).ToList();
                    //    this._coverageList.Add(data2PCare.First());
                    //}
                    //else
                    //{
                    //    var data2PMin = this._coverageList.Where(c => campaign2PList.Contains(c.CampaignCode)).OrderBy(c => c.NetPremium).Take(1);
                    //    if (data2PMin.Count() > 0)
                    //    {
                    //        this._coverageList = this._coverageList.Where(c => campaign2PList.Contains(c.CampaignCode) == false).ToList();
                    //        this._coverageList.Add(data2PMin.First());
                    //    }
                    //}

                    //JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();

                    //var data = (from c in _coverageList
                    //            orderby c.NetPremium descending
                    //            select new
                    //            {
                    //                c.ClassNo,
                    //                c.CampaignCode,
                    //                PackageKey = AppConfig.SetEncrypt(string.Format("{0}_{1}_{2}", c.VehicleKey, c.CampaignCode, c.PackageCode)),
                    //                PolTypeName = AppConfig.PolicyTypeName(string.Format("{0}_{1}", c.ClassNo, c.CampaignCode)),
                    //                PremStm = c.NetPremium.ToString("#,##0.00"),
                    //                RenovType = c.WorkShop,
                    //                SumInsure = c.ODSI_PerTime.ToString(),
                    //                FTSI = c.CampaignCode != "KMTP5" ? c.FTSI.ToString("#,##0") : "0",
                    //                TPBI_PerPerson = c.TPBI_PerPerson.ToString("#,##0"),
                    //                TPBI_PerTime = c.TPBI_PerTime.ToString("#,##0"),
                    //                TPPD = c.TPPD.ToString("#,##0"),
                    //                Excess = c.Excess.ToString("#,##0"),
                    //                Deduct_Schuldig = c.Deduct_Schuldig.ToString("#,##0"),
                    //                c.SumInsureList,
                    //                Coverage = c,
                    //                BuyKey = AppConfig.SetEncrypt(jsonSerializer.Serialize(new
                    //                {
                    //                    ClassNo = c.ClassNo.ToString(),
                    //                    ClassId = c.ClassId.ToString(),
                    //                    CampaignCode = c.CampaignCode,
                    //                    PackageCode = c.PackageCode,
                    //                    VehicleKey = c.VehicleKey,
                    //                    MakeCode = jsonModel.MakeCode,
                    //                    Family = jsonModel.Family,
                    //                    YearGroupId = jsonModel.YearGroupId,
                    //                    EngineSize = jsonModel.EngineSize,
                    //                    DoorNum = jsonModel.DoorNum,
                    //                    Transmission = jsonModel.Transmission,
                    //                    FuelType = jsonModel.FuelType,
                    //                    PrvId = jsonModel.PrvId,
                    //                    VehCode = c.VehicleCode,
                    //                    Wrkshop = c.WorkShop,
                    //                    DvrAge1 = "0",
                    //                    DvrAge2 = "0",
                    //                    Deduct = "0",
                    //                    Fund = c.FTSI,
                    //                    Camera = "N",
                    //                    Note = jsonModel.Note
                    //                }))
                    //            }).ToList();

                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();
                    var data = from c in coverageList
                               orderby c.NetPremium ascending
                               select new
                               {
                                   c.ClassNo,
                                   c.CampaignCode,
                                   PackageKey = AppConfig.SetEncrypt(string.Format("{0}_{1}_{2}", c.VehicleKey, c.CampaignCode, c.PackageCode)),
                                   // PolTypeName = AppConfig.PolicyTypeName(string.Format("{0}_{1}", c.ClassNo, c.CampaignCode)), //c.CampaignTitle,
                                   PolTypeName = c.CampaignTitle,
                                   PremStm = c.NetPremium.ToString("#,##0.00"),
                                   RenovType = c.WorkShop,
                                   SumInsure = c.ODSI_PerTime.ToString("#,##0"),
                                   FTSI = c.CampaignCode != "KMTP5" ? c.FTSI.ToString("#,##0") : "0",
                                   TPBI_PerPerson = c.TPBI_PerPerson.ToString("#,##0"),
                                   TPBI_PerTime = c.TPBI_PerTime.ToString("#,##0"),
                                   TPPD = c.TPPD.ToString("#,##0"),
                                   Excess = c.Excess.ToString("#,##0"),
                                   Deduct_Schuldig = c.Deduct_Schuldig.ToString("#,##0"),
                                   //Deduct_Schuldig = c.CampaignCode == "KMTP5" ? c.Deduct_Schuldig != 0 ? c.Deduct_Schuldig.ToString("#,##0") : "2,000" : c.Deduct_Schuldig.ToString("#,##0")
                                   //SumInsureList = null,
                                   //Coverage = c.Coverage,
                                   c.CarBrand,
                                   c.CarBrandName,
                                   c.CarModel,
                                   c.CarModelName,
                                   c.CarYear,
                                   c.EngineSize,
                                   c.JobType,
                                   BuyKey = AppConfig.SetEncrypt(jsonSerializer.Serialize(new
                                   {
                                       ClassNo = c.ClassNo.ToString(),
                                       ClassId = c.ClassId.ToString(),
                                       CampaignCode = c.CampaignCode,
                                       PackageCode = c.PackageCode,
                                       VehicleKey = c.VehicleKey,
                                       MakeCode = c.CarBrand,
                                       Family = c.CarModel,
                                       YearGroupId = c.CarYear,
                                       EngineSize = c.EngineSize,
                                       DoorNum = c.DoorSize,
                                       Transmission = c.Transmission,
                                       FuelType = c.FuelType,
                                       PrvId = c.CarProv,
                                       VehCode = c.VehicleCode,
                                       Wrkshop = c.WorkShop,
                                       DvrAge1 = "0",
                                       DvrAge2 = "0",
                                       Deduct = "0",
                                       Fund = c.FTSI,
                                       Camera = "N",
                                       Note = c.JobType == '2' ? "K-CAR" : "Non K-CAR"
                                   }))
                               };

                    return Json(new { InSession = AppConfig.IsMember, Data = data, RateGroupName = AppConfig.RateGroupName(coverageList.Select(c => c.VehicleCode).FirstOrDefault()) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { InSession = AppConfig.IsMember, ex = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>ขอ key สำหรับอัปโหลดไฟล์แนบ (แทน ViewData["UploadKey"] ของหน้า Razor เดิม ใช้กับ SPA)</summary>
        [HttpGet]
        public JsonResult BuyInsure_NewUploadKey()
        {
            string keyUpload = Guid.NewGuid().ToString();
            AppHttp.Cache[keyUpload] = new List<IFormFile>();
            Session["FileAttach"] = new List<FileAttachItems>();
            return Json(new { InSession = AppConfig.IsMember, Key = keyUpload }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// สร้างใบเสนอราคาจากแบบประกันที่เลือก (ย้ายมาจาก Reports/Quotation.aspx.cs เดิม — ส่วนที่บันทึก QuotationHead/Detail)
        /// coverage = รายการ BuyKey (เข้ารหัส) คั่นด้วย ,  คืนเลขที่ข้อเสนอ ใช้เปิด PDF ที่ /Member/Quotation_Pdf?no=
        /// </summary>
        [HttpPost]
        public JsonResult Quotation_Create(string coverage, string carBrand, string carBrandName, string carModel, string carModelName,
            string carYear, string engineSize, string carProv, string doorSize, string transmission, string fuelType)
        {
            if (!AppConfig.IsMember) return Json(new { InSession = false, Action = false, Message = "" }, JsonRequestBehavior.AllowGet);
            try
            {
                var coverageList = new List<MTI_Coverage>();
                var json = new JavaScriptSerializer();
                var mtiService = new MuangThai.Web.MTIService.Service();
                foreach (var key in (coverage ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    string response = mtiService.GetAllCoverageFromRateOnWebServiceByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, AppConfig.SetDecrypt(key));
                    var list = json.Deserialize<List<MTI_Coverage>>(response);
                    AppConfig.ApplyCampaignTitleOverrides(list);
                    if (list != null && list.Count > 0) coverageList.Add(list[0]);
                }
                if (coverageList.Count == 0) return Json(new { InSession = true, Action = false, Message = "ไม่พบแบบประกันที่เลือก" }, JsonRequestBehavior.AllowGet);

                using (var db = new LinqDataClassesDataContext())
                {
                    string quotationNo = DocFormatClass.GetDocFormat(DocFormatClass.TableName.Quotation);
                    DocFormatClass.SetDocFormatUpdate(db, DocFormatClass.TableName.Quotation);
                    var head = new QuotationHeadMTI
                    {
                        BrokerID = AppConfig.BrokerID, AgentID = AppConfig.AgentID, AgentNo = AppConfig.AgentRefCode, QuotationNo = quotationNo,
                        QuotationDate = DateTime.Today, CarBrand = carBrand, CarBrandName = carBrandName, CarModel = carModel, CarModelName = carModelName,
                        CarYear = carYear, EngineSize = engineSize, JobType = '1', CarProv = carProv, FuelType = fuelType, DoorSize = doorSize, Transmission = transmission
                    };
                    db.QuotationHeadMTIs.InsertOnSubmit(head);
                    db.SubmitChanges();
                    foreach (var item in coverageList)
                    {
                        db.QuotationDetailMTIs.InsertOnSubmit(new QuotationDetailMTI
                        {
                            QuotID = head.QuotID, ClassId = item.ClassId, ClassNo = item.ClassNo, ClassName = item.ClassName, CampaignCode = item.CampaignCode,
                            CampaignTitle = item.CampaignTitle, CampaignDescription = item.CampaignDescription, PackageCode = item.PackageCode,
                            VehicleCode = item.VehicleCode, VehicleKey = item.VehicleKey, PackageDescription = item.PackageDescription, WorkShop = item.WorkShop,
                            CanAssignDriver = item.CanAssignDriver, TPBI_PerPerson = item.TPBI_PerPerson, TPBI_PerTime = item.TPBI_PerTime, TPPD = item.TPPD,
                            Excess = item.Excess, FTSI = item.FTSI, ODSI_PerTime = item.ODSI_PerTime, Deduct_Schuldig = item.Deduct_Schuldig, Seat = item.Seat,
                            DriverCount = item.DriverCount, RohYoh1 = item.RohYoh1, PassengerCount = item.PassengerCount, RohYoh1_PerPerson = item.RohYoh1_PerPerson,
                            RohYoh2_PerPerson = item.RohYoh2_PerPerson, RohYoh3_PerTime = item.RohYoh3_PerTime, RohYoh1Premium = item.RohYoh1Premium,
                            RohYoh2Premium = item.RohYoh2Premium, RohYoh3Premium = item.RohYoh3Premium, Burglary = item.Burglary,
                            NameChangePremium = item.NameChangePremium, UnNameChangePremium = item.UnNameChangePremium,
                            SumBasePremAndAllRohYoh = item.SumBasePremAndAllRohYoh, Deduct = item.Deduct, Fleet = item.Fleet, NCBType = "",
                            NCBLoad = item.NCBLoad, OtherDisc = item.OtherDisc, TotalLoadDisc = item.TotalLoadDisc, PrevRateCalc = "", Gross = item.Gross,
                            Stamp = item.Stamp, Vat = item.Vat, NetPremium = item.NetPremium, CoverageDetail = item.CoverageDetail
                        });
                    }
                    db.SubmitChanges();
                    return Json(new { InSession = true, Action = true, Message = "", QuotationNo = quotationNo }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message, ex);
                return Json(new { InSession = true, Action = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult BuyInsure()
        {
            string keyUpload = Guid.NewGuid().ToString();
            AppHttp.Cache[keyUpload] = new List<IFormFile>();

            // --
            if (Session["FileAttach"] == null)
                Session.Add("FileAttach", new List<FileAttachItems>());
            else
                Session["FileAttach"] = new List<FileAttachItems>();

            // --
            ViewData["UploadKey"] = keyUpload;

            return View();
        }

        [HttpGet]
        public ActionResult BuyInsure_Upload(string uploadKey)
        {
            string message = "";
            List<string> repsponceFile = new List<string>();
            List<IFormFile> filesList = (List<IFormFile>)AppHttp.Cache[uploadKey];
            if (filesList.Count > 0)
            {
                if (filesList.Count > 0)
                {
                    DateTime dateNow = DateTime.Now;
                   
                    try
                    {
                        string virtualDirectoryPath = $"/mqadocuments/PolicyOrder/{dateNow.ToString("yyyy", new CultureInfo("en-US"))}/{dateNow.ToString("yyyy", new CultureInfo("en-US"))}/{dateNow.ToString("MM")}/{dateNow.ToString("dd")}";

                        string serverPath = AppHttp.MapPath(virtualDirectoryPath);
                        if (!Directory.Exists(virtualDirectoryPath))
                        {
                            Directory.CreateDirectory(serverPath);
                        }

                        foreach (var file in filesList)
                        {
                            string fileName = $"{Guid.NewGuid().ToString()}.{file.FileName.Split('.')[1]}";
                            string destinationPath = Path.Combine(serverPath, fileName);
                            file.SaveAs(destinationPath);
                            repsponceFile.Add($"{virtualDirectoryPath}/{fileName}");
                        }
                    }
                    catch (Exception ex)
                    {
                        message = $"Error uploading file: {ex.Message}";
                    }
                }

            }
            return Json(new { Path = repsponceFile, Message = message  }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult BuyInsure_GetData(char jobType, string carBrand = "", string carModel = "", string carYrar = "", string engineSize = "", string id = "", string quotationNo = "")
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    //string[] compareVal = AppConfig.SetDecrypt(id).Split('_');
                    MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    //MTI_CoverageByCode coverageData = new MTI_CoverageByCode();

                    string carBrandName = "";
                    string carModelName = "";
                    string carYear = "";

                    if (!string.IsNullOrEmpty(quotationNo))
                    {
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        var quotData = (from d in db.QuotationDetailMTIs
                                        join h in db.QuotationHeadMTIs on d.QuotID equals h.QuotID
                                        where (AppConfig.UserStatus == '1' || (AppConfig.UserStatus != '1' && h.AgentID == AppConfig.AgentID)) && h.QuotationNo == quotationNo
                                        select new { h.CarBrandName, h.CarModelName, h.CarYear }).Take(1).ToList();
                        foreach (var item in quotData)
                        {
                            carBrandName = item.CarBrandName;
                            carModelName = item.CarModelName;
                            carYear = item.CarYear;
                        }
                    }

                    //MTI_JsonModel model = json_serializer.Deserialize<MTI_JsonModel>(AppConfig.SetDecrypt(id));

                    string jsonData = AppConfig.SetDecrypt(id);
                    List<MTI_Coverage> coverageData = json_serializer.Deserialize<List<MTI_Coverage>>(Convert.ToString(mtiService.GetAllCoverageFromRateOnWebServiceByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, jsonData)));
                    AppConfig.ApplyCampaignTitleOverrides(coverageData);


                    DateTime dateNow = DateTime.Now;
                    DateTime defaultEff = dateNow.Date;
                    DateTime defaultExp = dateNow.Date.AddYears(1);
                    var defaultCpPremium = MTICompulsoryCoverageService.GetCompulsoryPremium(coverageData[0].VehicleCode, defaultEff, defaultExp);
                    decimal cpNetPrem = defaultCpPremium.Success ? defaultCpPremium.NetPremium : 0m;
                    if (jobType == '2')
                    {
                        quotationNo = DocFormatClass.GetDocFormat(DocFormatClass.TableName.Quotation);
                        DocFormatClass.SetDocFormatUpdate(new LinqDataClassesDataContext(), DocFormatClass.TableName.Quotation);
                    }

                    MTI_PolOrder model = new MTI_PolOrder
                    {
                        AgentNo = AppConfig.AgentRefCode,
                        PolicyStatus = "N",
                        PreviousPolicyNumber = "",
                        Renewyr = "",
                        SaleCode = AppConfig.EmployeeCode,
                        AgencyEmployee = AppConfig.EmployeeName,
                        RemarkText = "",
                        InsuredType = "1",
                        InsuredBranchCd = AppConfig.RCCodeBranch,
                        InsuredBranchName = AppConfig.AgentGroupName,
                        InsuredUniqueExpDate = "",
                        BirthDt = "",
                        Age = "",
                        NationalityID = "THA",
                        NationalityName = "",
                        Gender = "",
                        InsuredTitle = "",
                        InsuredName = "",
                        InsuredSurname = "",
                        InsuredUniqueID = "",
                        Addr = "",
                        HouseNo = "",
                        VillageName = "",
                        VillageNo = "",
                        Lane = "",
                        Road = "",
                        SubDistrict = "",
                        District = "",
                        Province = "",
                        PostalCode = "",
                        MobilePhoneNumber = "",
                        PhoneNumber = "",
                        OfficePhoneNumber = "",
                        EmailAddr = "",
                        Cont_HouseNo = "",
                        Cont_VillageName = "",
                        Cont_VillageNo = "",
                        Cont_Lane = "",
                        Cont_Road = "",
                        Cont_SubDistrict = "",
                        Cont_District = "",
                        Cont_Province = "",
                        Cont_PostalCode = "",
                        Cont_MobilePhone = "",
                        Cont_PhoneNumber = "",
                        Cont_OfficePhone = "",
                        Cont_EmailAddr = "",
                        Work_CompName = "",
                        Work_HouseNo = "",
                        Work_Floor = "",
                        Work_Building = "",
                        Work_Lane = "",
                        Work_Road = "",
                        Work_SubDistrict = "",
                        Work_District = "",
                        Work_Province = "",
                        Work_PostalCode = "",
                        OccupationID = "",
                        OccupationName = "",
                        OccupationDesc = "",
                        IncomePerMonth = "",
                        ReceiptName = "",
                        ReceiptAddr = "",
                        Beneficiaries = "",
                        Manufacturer = "",
                        Model = "",
                        SeatingCapacity = coverageData[0].Seat.ToString(),
                        Displacement = "",
                        GrossVehOrCombinedWeight = "",
                        ChassisSerialNumber = "",
                        EngineSerialNumber = "",
                        LicensePlateType = "general",
                        Registration = "",
                        PrvId = 0,
                        RegisteredProvCd = "",

                        EffectiveDt = dateNow.Date.ToString("dd/MM/yyyy"),
                        ExpirationDt = dateNow.Date.AddYears(1).ToString("dd/MM/yyyy"),
                        //EffectiveDt = jobType != '2' ? dateNow.Date.ToString("dd/MM/yyyy") : "",
                        //ExpirationDt = jobType != '2' ? dateNow.Date.AddYears(1).ToString("dd/MM/yyyy") : "",

                        OptionValueDesc = "",
                        QNumPremium = !string.IsNullOrEmpty(quotationNo) ? quotationNo : "",
                        Driver1_InsuredTitle = "",
                        Driver1_InsuredName = "",
                        Driver1_InsuredSurname = "",
                        Driver1_BirthDt = "",
                        Driver1_Age = "",
                        Driver1_InsuredUniqueID = "",
                        Driver1_LicenseNumber = "",
                        Driver1_Addr = "",
                        Driver1_SubDistrict = "",
                        Driver1_District = "",
                        Driver1_Province = "",
                        Driver1_PostalCode = "",
                        Driver1_OccupationID = "",
                        Driver1_OccupationName = "",
                        Driver1_MobilePhoneNumber = "",
                        Driver1_PhoneNumber = "",
                        Driver1_OfficePhoneNumber = "",
                        Driver1_Email = "",
                        Driver2_InsuredTitle = "",
                        Driver2_InsuredName = "",
                        Driver2_InsuredSurname = "",
                        Driver2_BirthDt = "",
                        Driver2_Age = "",
                        Driver2_InsuredUniqueID = "",
                        Driver2_LicenseNumber = "",
                        Driver2_Addr = "",
                        Driver2_SubDistrict = "",
                        Driver2_District = "",
                        Driver2_Province = "",
                        Driver2_PostalCode = "",
                        Driver2_OccupationID = "",
                        Driver2_OccupationName = "",
                        Driver2_MobilePhoneNumber = "",
                        Driver2_PhoneNumber = "",
                        Driver2_OfficePhoneNumber = "",
                        Driver2_Email = "",
                        TypeSendImage = coverageData[0].ClassNo == 1 && jobType != '2' ? "1" : "",
                        SendImageDate = "",
                        ContactTime = "",
                        CarInspectionName = "",
                        CarInspectionContract = "",
                        RateGroup = coverageData[0].VehicleCode,
                        BuyCompulsory = false,
                        CPNetPrem = defaultCpPremium.Success ? cpNetPrem.ToString(CultureInfo.InvariantCulture) : "",
                        CPEffectiveDt = dateNow.Date.ToString("dd/MM/yyyy"),
                        CPExpirationDt = dateNow.Date.AddYears(1).ToString("dd/MM/yyyy"),
                        NetPremTotal = coverageData[0].NetPremium + cpNetPrem,
                        JobType = jobType,
                        LoanNumber = "",
                        IsAccept = "N",
                        IsEsanCampaign = AppConfig.IsEsanCampaign(coverageData[0].CampaignCode)
                    };

                    //var result = new { Model = model, Package = package, IsMember = AppConfig.IsMember, IsAgent = AppConfig.IsAgent };
                    return Json(new { InSession = AppConfig.IsMember, Model = model, Package = coverageData[0], IsMember = AppConfig.IsMember, IsAgent = AppConfig.IsAgent, CarBrandName = carBrandName, CarModelName = carModelName, CarYear = carYear, RateGroupName = AppConfig.RateGroupName(coverageData[0].VehicleCode) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult BuyInsure_Submit(MTI_PolOrder model, string uploadKey, string carBrand = "", string carModel = "", string carYear = "", string engineSize = "", string id = "")
        {
            bool action = true;
            string message = "";
            string polOrderKey = "";

            try
            {
                if (AppConfig.IsMember)
                {
                    string phoneValidationMessage = GetPhoneValidationMessage(model);
                    string cpDateValidationMessage = GetCompulsoryCoverageDateValidationMessage(model);
                    if (!string.IsNullOrEmpty(phoneValidationMessage))
                    {
                        action = false;
                        message = phoneValidationMessage;
                    }
                    else if (!IsValidPhoneNumber(model.CarInspectionContract, 10))
                    {
                        action = false;
                        message = "โปรดระบุเบอร์โทรผู้ติดต่อให้ถูกต้อง";
                    }
                    else if (!string.IsNullOrEmpty(cpDateValidationMessage))
                    {
                        action = false;
                        message = cpDateValidationMessage;
                    }
                    else if (Regex.IsMatch(model.Registration, AppConfig.RegistrationPattern))
                    {
                        //string[] compareVal = AppConfig.SetDecrypt(id).Split('_');
                        MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                        JavaScriptSerializer json_serializer = new JavaScriptSerializer();

                        string jsonCoverageData = AppConfig.SetDecrypt(id);
                        List<MTI_Coverage> coverageDataList = json_serializer.Deserialize<List<MTI_Coverage>>(Convert.ToString(mtiService.GetAllCoverageFromRateOnWebServiceByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, jsonCoverageData)));
                        AppConfig.ApplyCampaignTitleOverrides(coverageDataList);
                        log.Info("Call MTIService.GetAllCoverageFromRateOnWebServiceByJSONFormat - " + jsonCoverageData);
                        // MTI_CoverageByCode coverageData = json_serializer.Deserialize<MTI_CoverageByCode>(Convert.ToString(mtiService.GetCoverageByCampaignCodeAndPackageCode(AppConfig.MTIUsername, AppConfig.MTIPassword, compareVal[0], compareVal[1], compareVal[2])));
                        if (coverageDataList.Count > 0)
                        {
                            //int loopCount = 0;
                            //foreach (var coverageData in coverageDataList)
                            //{
                            //loopCount++;
                            MTI_Coverage coverageData = coverageDataList[0];

                            DateTime dateNow = DateTime.Now;
                            List<Task> taskAppList = new List<Task>();

                            MuangThai.Web.MTISVRunning.svRunning mtiRunning = new MuangThai.Web.MTISVRunning.svRunning();
                            string reference_no = Convert.ToString(mtiRunning.GetRunning_RefNo("BROKERONLINE"));

                            DateTime? effectiveDt = !string.IsNullOrEmpty(model.EffectiveDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.EffectiveDt) : null;
                            DateTime? expirationDt = !string.IsNullOrEmpty(model.ExpirationDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.ExpirationDt) : null;
                            DateTime? cpEffectiveDt = null;
                            DateTime? cpExpirationDt = null;
                            decimal confirmedCpNetPrem = 0m;
                            if (model.BuyCompulsory)
                            {
                                cpEffectiveDt = !string.IsNullOrEmpty(model.CPEffectiveDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.CPEffectiveDt) : null;
                                cpExpirationDt = !string.IsNullOrEmpty(model.CPExpirationDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.CPExpirationDt) : null;
                                if (cpEffectiveDt == null || cpExpirationDt == null)
                                {
                                    action = false;
                                    message = "โปรดระบุวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ.";
                                }
                                else
                                {
                                    var cpPremiumResult = MTICompulsoryCoverageService.GetCompulsoryPremium(coverageData.VehicleCode, cpEffectiveDt.Value, cpExpirationDt.Value);
                                    if (!cpPremiumResult.Success)
                                    {
                                        action = false;
                                        message = cpPremiumResult.Message;
                                    }
                                    else
                                    {
                                        confirmedCpNetPrem = cpPremiumResult.NetPremium;
                                    }
                                }
                            }
                            DateTime? sendImageDate = !string.IsNullOrEmpty(model.SendImageDate) ? (Nullable<DateTime>)Convert.ToDateTime(model.SendImageDate) : null;
                            DateTime? birthDate1 = !string.IsNullOrEmpty(model.Driver1_BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.Driver1_BirthDt) : null;
                            DateTime? birthDate2 = !string.IsNullOrEmpty(model.Driver2_BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.Driver2_BirthDt) : null;

                            if (!action)
                            {
                                // skip MTI submit when compulsory premium validation failed
                            }
                            else
                            {
                            string jsonVoluntary = json_serializer.Serialize(new
                            {
                                AgentNo = AppConfig.AgentRefCode,
                                PolicyStatus = model.PolicyStatus,
                                PreviousPolicyNumber = model.PreviousPolicyNumber ?? "",
                                InsuredType = model.InsuredType,
                                InsuredUniqueId = model.InsuredUniqueID,
                                VehicleKey = coverageData.VehicleKey,
                                Manufacturer = carBrand,
                                Model = carModel,
                                GearSystem = "",
                                FuelType = "",
                                SeatingCapacity = !string.IsNullOrEmpty(model.SeatingCapacity) ? model.SeatingCapacity : "0",
                                // Displacement = !string.IsNullOrEmpty(model.Displacement) ? model.Displacement : "0",
                                Displacement = !string.IsNullOrEmpty(engineSize) ? engineSize : "0",
                                GrossVehOrCombinedWeight = !string.IsNullOrEmpty(model.GrossVehOrCombinedWeight) ? model.GrossVehOrCombinedWeight : "0",
                                ChassisSerialNumber = model.ChassisSerialNumber ?? "",
                                EngineSerialNumber = model.EngineSerialNumber ?? "",
                                LicensePlateType = model.LicensePlateType ?? "",
                                Registration = model.Registration ?? "",
                                PrvId = model.PrvId,
                                RegisteredProvCd = model.RegisteredProvCd ?? "",
                                RegisteredYear = carYear,
                                PolicyTypeCd = coverageData.ClassNo.ToString(),
                                RateGroup = coverageData.VehicleCode,
                                WorkShop = coverageData.WorkShop,
                                EffectiveDt = effectiveDt != null ? string.Format("{0}{1}", Convert.ToDateTime(effectiveDt).Year, Convert.ToDateTime(effectiveDt).ToString("MMdd")) : "",
                                ExpirationDt = expirationDt != null ? string.Format("{0}{1}", Convert.ToDateTime(expirationDt).Year, Convert.ToDateTime(expirationDt).ToString("MMdd")) : "",
                                CampaignCode = coverageData.CampaignCode,
                                PackageCode = coverageData.PackageCode,
                                SumInsured = coverageData.SumInsure.ToString(),
                                //SumInsured = coverageData.ODSI_PerTime.ToString(),
                                CarInspectionType = model.TypeSendImage,
                                CarInspectionContract = model.CarInspectionContract ?? "",
                                CarInspectionName = model.CarInspectionName ?? "",                                
                                CarInspectionDate = sendImageDate != null ? string.Format("{0}{1}", Convert.ToDateTime(sendImageDate).Year, Convert.ToDateTime(sendImageDate).ToString("MMdd")) : "",
                                CarInspectionTime = model.ContactTime ?? "",
                                Note = model.JobType == '2' ? "K-CAR" : "Non K-CAR",

                                DriverFlag = (!string.IsNullOrEmpty(model.Driver1_InsuredName) || !string.IsNullOrEmpty(model.Driver2_InsuredName)) ? "Y" : "N",
                                Driver1_TitleName = model.Driver1_InsuredTitle,
                                Driver1_Name = model.Driver1_InsuredName,
                                Driver1_Surname = model.Driver1_InsuredSurname,
                                Driver1_LicenseNo = model.Driver1_LicenseNumber,
                                Driver1_IdNo = model.Driver1_InsuredUniqueID, 
                                Driver1_BirthDate = birthDate1 != null ? string.Format("{0}{1}", Convert.ToDateTime(birthDate1).Year, Convert.ToDateTime(birthDate1).ToString("MMdd")) : "",
                                Driver1_Occupation = model.Driver1_OccupationID,
                                Driver1_AddressNo = model.Driver1_Addr,
                                Driver1_Tumbol = model.Driver1_SubDistrict,
                                Driver1_Ampur = model.Driver1_District,
                                Driver1_Province = model.Driver1_Province,
                                Driver1_ZipCode = model.Driver1_PostalCode,

                                Driver2_TitleName = model.Driver2_InsuredTitle,
                                Driver2_Name = model.Driver2_InsuredName,
                                Driver2_Surname = model.Driver2_InsuredSurname,
                                Driver2_LicenseNo = model.Driver2_LicenseNumber,
                                Driver2_IdNo = model.Driver2_InsuredUniqueID,
                                Driver2_BirthDate = birthDate2 != null ? string.Format("{0}{1}", Convert.ToDateTime(birthDate2).Year, Convert.ToDateTime(birthDate2).ToString("MMdd")) : "",
                                Driver2_Occupation = model.Driver2_OccupationID,
                                Driver2_AddressNo = model.Driver2_Addr,
                                Driver2_Tumbol = model.Driver2_SubDistrict,
                                Driver2_Ampur = model.Driver2_District,
                                Driver2_Province = model.Driver2_Province,
                                Driver2_ZipCode = model.Driver2_PostalCode
                            });

                            taskAppList.Add(Task<MTI_VoluntaryChecking>.Factory.StartNew(() => json_serializer.Deserialize<MTI_VoluntaryChecking>(Convert.ToString(mtiService.VoluntaryCheckingByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, jsonVoluntary)))));
                            log.Info("Call MTIService.VoluntaryCheckingByJSONFormat - " + jsonVoluntary);

                            // --
                            MIT_CompulsoryChecking compulsoryData = new MIT_CompulsoryChecking();
                            //compulsoryData.Success = false;

                            if (model.BuyCompulsory)
                            {
                                string rateGroup = MTICompulsoryCoverageService.ResolveCmiCodeFromVehicleCode(coverageData.VehicleCode);

                                string jsonCompulsory = json_serializer.Serialize(new
                                {
                                    AgentNo = AppConfig.AgentRefCode,
                                    PolicyStatus = model.PolicyStatus,
                                    PreviousPolicyNumber = model.PreviousPolicyNumber ?? "",
                                    InsuredType = model.InsuredType,
                                    InsuredUniqueId = model.InsuredUniqueID,
                                    ChassisSerialNumber = model.ChassisSerialNumber ?? "",
                                    RateGroup = rateGroup,
                                    EffectiveDt = cpEffectiveDt != null ? string.Format("{0}{1}", Convert.ToDateTime(cpEffectiveDt).Year, Convert.ToDateTime(cpEffectiveDt).ToString("MMdd")) : "",
                                    ExpirationDt = cpExpirationDt != null ? string.Format("{0}{1}", Convert.ToDateTime(cpExpirationDt).Year, Convert.ToDateTime(cpExpirationDt).ToString("MMdd")) : ""
                                });

                                taskAppList.Add(Task<MIT_CompulsoryChecking>.Factory.StartNew(() => json_serializer.Deserialize<MIT_CompulsoryChecking>(Convert.ToString(mtiService.CompulsoryCheckingByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, jsonCompulsory)))));
                                log.Info("Call MTIService.CompulsoryCheckingByJSONFormat - " + jsonCompulsory);
                            }

                            // --
                            Task.WaitAll(taskAppList.ToArray());

                            MTI_VoluntaryChecking voluntaryData = new MTI_VoluntaryChecking();
                            voluntaryData.Success = true;

                            if (taskAppList.Count > 0)
                            {
                                voluntaryData = ((Task<MTI_VoluntaryChecking>)taskAppList[0]).Result;
                                log.Info("Response MTIService.VoluntaryCheckingByJSONFormat - " + json_serializer.Serialize(voluntaryData));
                                if (taskAppList.Count() > 1)
                                {
                                    compulsoryData = ((Task<MIT_CompulsoryChecking>)taskAppList[1]).Result;
                                    log.Info("Response MTIService.CompulsoryCheckingByJSONFormat - " + json_serializer.Serialize(compulsoryData));
                                }
                            }

                            //if (voluntaryData.Success && (model.BuyCompulsory == false || (model.BuyCompulsory && compulsoryData.Success)))
                            if (voluntaryData.Success)
                            {
                                //string reference_no = "";
                                //if (model.BuyCompulsory && compulsoryData.Success)
                                //{
                                //    MuangThai.Web.MTISVRunning.svRunning mtiRunning = new MuangThai.Web.MTISVRunning.svRunning();
                                //    reference_no = Convert.ToString(mtiRunning.GetRunning_RefNo("BROKERONLINE"));
                                //}
                                // -- 
                                string address = string.Format("{0}{1}{2}{3}{4}", model.Cont_HouseNo,
                                    !string.IsNullOrEmpty(model.Cont_VillageName) ? " หมู่บ้าน" + model.Cont_VillageName : "",
                                    !string.IsNullOrEmpty(model.Cont_VillageNo) ? " หมู่ " + model.Cont_VillageNo : "",
                                    !string.IsNullOrEmpty(model.Cont_Lane) ? " ซ." + model.Cont_Lane : "",
                                    !string.IsNullOrEmpty(model.Cont_Road) ? " ถ." + model.Cont_Road : ""
                                    );

                                var jsonData = json_serializer.Serialize(new
                                {
                                    ContractNumber = model.BuyCompulsory ? reference_no : voluntaryData.PropId,// "A1000000002",
                                    AgencyEmployee = model.AgencyEmployee, // "สมศรี รักเมืองไทย",
                                    ContractDt = string.Format("{0}{1}", dateNow.Date.Year, dateNow.Date.ToString("MMdd")), // "20151123",
                                    InsuredBranchCd = model.InsuredBranchCd, // "00001",
                                    BirthDt = model.BirthDt != null ? string.Format("{0}{1}", Convert.ToDateTime(model.BirthDt).Year, Convert.ToDateTime(model.BirthDt).ToString("MMdd")) : "", // "19800306",
                                    InsuredTitle = model.InsuredTitle ?? "", //  "นาย",
                                    InsuredName = model.InsuredName ?? "", // "สมชาย",
                                    InsuredSurname = model.InsuredSurname ?? "", // "รักเมืองไทย",
                                    InsuredNation = model.NationalityID ?? "",
                                    Addr = address,
                                    SubDistrict = model.Cont_SubDistrict ?? "", //"ลาดพร้าว",
                                    District = model.Cont_District ?? "", //"บางกะปิ",
                                    Province = model.Cont_Province ?? "", //"กรุงเทพมหานคร",
                                    PostalCode = model.Cont_PostalCode ?? "", // "10150",
                                    OccupationDesc = model.OccupationDesc ?? "", // "",
                                    MobilePhoneNumber = model.Cont_MobilePhone ?? "", // "0888888888",
                                    PhoneNumber = model.Cont_PhoneNumber ?? "", // "",
                                    OfficePhoneNumber = model.Cont_OfficePhone ?? "", // "",
                                    EmailAddr = model.Cont_EmailAddr ?? "", // "test@gmail.com",
                                    InsuredUniqueId = model.InsuredUniqueID ?? "", // "3410100738274",
                                    ReceiptAddr = model.ReceiptAddr ?? "", // "21  ซ.ลาดพร้าว 1 ลาดพร้าว  10150",
                                    LicensePlateType = model.LicensePlateType, // "general",
                                    Registration = model.Registration, // "1กก 859",
                                    RegisteredProvCd = model.RegisteredProvCd.ToString(), // "10",
                                    EngineSerialNumber = model.EngineSerialNumber ?? "", // "",
                                    Model = carModel, // "CITY",
                                    RegisteredYear = Convert.ToInt32(carYear), // 2008,
                                    SeatingCapacity = Convert.ToInt32(model.SeatingCapacity), // 5,
                                    Displacement = Convert.ToInt32(engineSize), // 1500,
                                    GrossVehOrCombinedWeight = !string.IsNullOrEmpty(model.GrossVehOrCombinedWeight) ? Convert.ToInt32(model.GrossVehOrCombinedWeight) : 0, // 1035,
                                    VehicleKey = coverageData.VehicleKey ?? "",
                                    Manufacturer = carBrand ?? "",
                                    SaleCode = model.SaleCode, // "MT000022"
                                    LoanNo = model.LoanNumber ?? "",
                                    Note = model.JobType == '2' ? "K-CAR" : "Non K-CAR"
                                });

                                log.Info("Call MTIService.GetPolicyTableByJSONFormat - " + json_serializer.Serialize(new { PropId = voluntaryData.PropId, JsonData = jsonData }));
                                MTIService.MotorResponse motorResponse = mtiService.GetPolicyTableByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, voluntaryData.PropId, false, jsonData);
                                log.Info("Response - " + json_serializer.Serialize(motorResponse));

                                if (motorResponse.Success)
                                {
                                    if (model.BuyCompulsory)
                                    {
                                        log.Info("Call MTIService.GetPolicyTableByJSONFormat - " + json_serializer.Serialize(new { PropId = compulsoryData.PropId, JsonData = jsonData }));
                                        MTIService.MotorResponse compulsoryResponse = mtiService.GetPolicyTableByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, compulsoryData.PropId, false, jsonData);
                                        log.Info("Response - " + json_serializer.Serialize(compulsoryResponse));
                                    }

                                    // --
                                    //using (TransactionScope trans = new TransactionScope())
                                    //{
                                    try
                                    {
                                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                                        // --
                                        PolicyOrderMTI policyOrderMTI = new PolicyOrderMTI
                                        {
                                            Username = "",
                                            Password = "",
                                            PropId = reference_no,
                                            PolicyNo = motorResponse.Success ? motorResponse.PolicyNo : "",
                                            CompanyCode = "",
                                            AgentID = AppConfig.AgentID,
                                            AgentNo = AppConfig.AgentRefCode,
                                            PolicyStatus = model.PolicyStatus,
                                            PreviousPolicyNumber = model.PreviousPolicyNumber,
                                            Renewyr = model.Renewyr,
                                            ImageSended = false,
                                            InstallCamera = false,
                                            CameraBrandName = "",
                                            CameraYear = "",
                                            CameraPrice = 0,
                                            ContractNumber = motorResponse.ContractNumber,
                                            ContractDt = dateNow.Date,
                                            ContractTime = dateNow.ToString("HH:mm:ss"),
                                            SaleCode = model.SaleCode,
                                            AgencyEmployee = model.AgencyEmployee,
                                            RemarkText = model.RemarkText,
                                            InsuredType = model.InsuredType,
                                            InsuredBranchCd = model.InsuredBranchCd,
                                            InsuredBranchName = model.InsuredBranchName,
                                            InsuredUniqueID = model.InsuredUniqueID,
                                            InsuredUniqueExpDate = !string.IsNullOrEmpty(model.InsuredUniqueExpDate) ? (Nullable<DateTime>)Convert.ToDateTime(model.InsuredUniqueExpDate) : null,
                                            BirthDt = !string.IsNullOrEmpty(model.BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.BirthDt) : null,
                                            Age = model.Age,
                                            NationalityID = model.NationalityID,
                                            NationalityName = model.NationalityName,
                                            Gender = model.Gender,
                                            InsuredTitle = model.InsuredTitle,
                                            InsuredName = model.InsuredName,
                                            InsuredSurname = model.InsuredSurname,
                                            Addr = model.Addr,
                                            HouseNo = model.HouseNo,
                                            VillageName = model.VillageName,
                                            VillageNo = model.VillageNo,
                                            Lane = model.Lane,
                                            Road = model.Road,
                                            SubDistrict = model.SubDistrict,
                                            District = model.District,
                                            Province = model.Province,
                                            PostalCode = model.PostalCode,
                                            MobilePhoneNumber = model.MobilePhoneNumber,
                                            PhoneNumber = model.PhoneNumber,
                                            OfficePhoneNumber = model.OfficePhoneNumber,
                                            EmailAddr = model.EmailAddr,
                                            Cont_HouseNo = model.Cont_HouseNo,
                                            Cont_VillageName = model.Cont_VillageName,
                                            Cont_VillageNo = model.Cont_VillageNo,
                                            Cont_Lane = model.Cont_Lane,
                                            Cont_Road = model.Cont_Road,
                                            Cont_SubDistrict = model.Cont_SubDistrict,
                                            Cont_District = model.Cont_District,
                                            Cont_Province = model.Cont_Province,
                                            Cont_PostalCode = model.Cont_PostalCode,
                                            Cont_MobilePhone = model.Cont_MobilePhone,
                                            Cont_PhoneNumber = model.Cont_PhoneNumber,
                                            Cont_OfficePhone = model.Cont_OfficePhone,
                                            Cont_EmailAddr = model.Cont_EmailAddr,
                                            Work_CompName = model.Work_CompName,
                                            Work_HouseNo = model.Work_HouseNo,
                                            Work_Floor = model.Work_Floor,
                                            Work_Building = model.Work_Building,
                                            Work_Lane = model.Work_Lane,
                                            Work_Road = model.Work_Road,
                                            Work_SubDistrict = model.Work_SubDistrict,
                                            Work_District = model.Work_District,
                                            Work_Province = model.Work_Province,
                                            Work_PostalCode = model.Work_PostalCode,
                                            OccupationID = model.OccupationID,
                                            OccupationName = model.OccupationName,
                                            OccupationDesc = model.OccupationDesc,
                                            IncomePerMonth = model.IncomePerMonth,
                                            ReceiptName = model.ReceiptName,
                                            ReceiptAddr = model.ReceiptAddr,
                                            Beneficiaries = model.Beneficiaries,
                                            EffectiveDt = !string.IsNullOrEmpty(model.EffectiveDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.EffectiveDt) : null,
                                            ExpirationDt = !string.IsNullOrEmpty(model.ExpirationDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.ExpirationDt) : null,
                                            WrittenAmt = coverageData.Gross,
                                            RevenueStampAmt = coverageData.Stamp,
                                            VatAmt = coverageData.Vat,
                                            CurrentTermAmt = coverageData.NetPremium,
                                            QNumPremium = model.QNumPremium,
                                            CampaignCode = coverageData.CampaignCode,
                                            CampaignName = coverageData.CampaignTitle,
                                            // CampaignName = AppConfig.PolicyTypeName(string.Format("{0}_{1}", coverageData.ClassNo, coverageData.CampaignCode)),
                                            PackageCode = coverageData.PackageCode,
                                            TypeSendImage = model.TypeSendImage ?? "",
                                            SendImageDate = model.TypeSendImage == "1" ? !string.IsNullOrEmpty(model.SendImageDate) ? (Nullable<DateTime>)Convert.ToDateTime(model.SendImageDate) : null : null,
                                            ContactTime = model.TypeSendImage == "1" ? model.ContactTime ?? "" : "",
                                            CarInspectionName = model.CarInspectionName ?? "",
                                            CarInspectionContract = model.CarInspectionContract ?? "",
                                            OrderStatus = 1,
                                            CancelRemark = "",
                                            JobType = model.JobType,
                                            LoanNumber = model.LoanNumber ?? "",
                                            IsAccept = model.IsAccept == "Y",
                                            SaleType = model.SaleType ?? "1"
                                        };

                                        log.Info("Insert data to PolicyOrderMTI - " + json_serializer.Serialize(policyOrderMTI));
                                        db.PolicyOrderMTIs.InsertOnSubmit(policyOrderMTI);

                                        db.SubmitChanges();
                                        int polOrderID = db.PolicyOrderMTIs.Max(c => c.PolOrderID);
                                        polOrderKey = AppConfig.SetEncrypt(polOrderID.ToString());

                                        PolOrderMotorMTI polOrderMotorMTI = new PolOrderMotorMTI
                                        {
                                            PolOrderID = polOrderID,
                                            BuyCompulsory = model.BuyCompulsory,
                                            MTPropId = voluntaryData.PropId,
                                            CPPropId = model.BuyCompulsory ? compulsoryData.PropId : "",
                                            CPNetPrem = model.BuyCompulsory ? confirmedCpNetPrem : 0,
                                            CPEffectiveDt = model.BuyCompulsory ? cpEffectiveDt : null,
                                            CPExpirationDt = model.BuyCompulsory ? cpExpirationDt : null,
                                            VehicleKey = coverageData.VehicleKey,
                                            Manufacturer = carBrand,
                                            Model = carModel,
                                            GearSystem = "",
                                            FuelType = "",
                                            SeatingCapacity = model.SeatingCapacity,
                                            Displacement = engineSize,
                                            GrossVehOrCombinedWeight = model.GrossVehOrCombinedWeight,
                                            ChassisSerialNumber = model.ChassisSerialNumber,
                                            EngineSerialNumber = model.EngineSerialNumber,
                                            LicensePlateType = model.LicensePlateType,
                                            Registration = model.Registration,
                                            PrvId = model.PrvId,
                                            RegisteredProvCd = model.RegisteredProvCd,
                                            RegisteredYear = carYear,
                                            PolicyTypeCd = coverageData.ClassNo.ToString(),
                                            RateGroup = coverageData.VehicleCode,
                                            WorkShop = coverageData.WorkShop,
                                            OptionValueDesc = model.OptionValueDesc,
                                            Deduct = coverageData.Deduct_Schuldig,
                                            //Deduct = coverageData.CampaignCode == "KMTP5" ? coverageData.Deduct_Schuldig != 0 ? coverageData.Deduct_Schuldig : 2000 : coverageData.Deduct_Schuldig,
                                            //SumInsured = coverageData.ODSI_PerTime,
                                            SumInsured = coverageData.SumInsure,
                                            Driver1_InsuredTitle = model.Driver1_InsuredTitle,
                                            Driver1_InsuredName = model.Driver1_InsuredName,
                                            Driver1_InsuredSurname = model.Driver1_InsuredSurname,
                                            Driver1_BirthDt = !string.IsNullOrEmpty(model.Driver1_BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.Driver1_BirthDt) : null,
                                            Driver1_Age = model.Driver1_Age,
                                            Driver1_InsuredUniqueID = model.Driver1_InsuredUniqueID,
                                            Driver1_LicenseNumber = model.Driver1_LicenseNumber,
                                            Driver1_Addr = model.Driver1_Addr,
                                            Driver1_SubDistrict = model.Driver1_SubDistrict,
                                            Driver1_District = model.Driver1_District,
                                            Driver1_Province = model.Driver1_Province,
                                            Driver1_PostalCode = model.Driver1_PostalCode,
                                            Driver1_OccupationID = model.Driver1_OccupationID,
                                            Driver1_OccupationName = model.Driver1_OccupationName,
                                            Driver1_MobilePhoneNumber = model.Driver1_MobilePhoneNumber,
                                            Driver1_PhoneNumber = model.Driver1_PhoneNumber,
                                            Driver1_OfficePhoneNumber = model.Driver1_OfficePhoneNumber,
                                            Driver1_Email = model.Driver1_Email ?? "",
                                            Driver2_InsuredTitle = model.Driver2_InsuredTitle,
                                            Driver2_InsuredName = model.Driver2_InsuredName,
                                            Driver2_InsuredSurname = model.Driver2_InsuredSurname,
                                            Driver2_BirthDt = !string.IsNullOrEmpty(model.Driver2_BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.Driver2_BirthDt) : null,
                                            Driver2_Age = model.Driver2_Age,
                                            Driver2_InsuredUniqueID = model.Driver2_InsuredUniqueID,
                                            Driver2_LicenseNumber = model.Driver2_LicenseNumber,
                                            Driver2_Addr = model.Driver2_Addr,
                                            Driver2_SubDistrict = model.Driver2_SubDistrict,
                                            Driver2_District = model.Driver2_District,
                                            Driver2_Province = model.Driver2_Province,
                                            Driver2_PostalCode = model.Driver2_PostalCode,
                                            Driver2_OccupationID = model.Driver2_OccupationID,
                                            Driver2_OccupationName = model.Driver2_OccupationName,
                                            Driver2_MobilePhoneNumber = model.Driver2_MobilePhoneNumber,
                                            Driver2_PhoneNumber = model.Driver2_PhoneNumber,
                                            Driver2_OfficePhoneNumber = model.Driver2_OfficePhoneNumber,
                                            Driver2_Email = model.Driver2_Email ?? "",
                                            ClassId = coverageData.ClassId,
                                            ClassNo = coverageData.ClassNo,
                                            ClassName = coverageData.ClassName,
                                            CampaignCode = coverageData.CampaignCode,
                                            CampaignTitle = coverageData.CampaignTitle,
                                            CampaignDescription = coverageData.CampaignDescription,
                                            PackageCode = coverageData.PackageCode,
                                            VehicleCode = coverageData.VehicleCode,
                                            PackageDescription = coverageData.PackageDescription,
                                            CanAssignDriver = coverageData.CanAssignDriver,
                                            TPBI_PerPerson = coverageData.TPBI_PerPerson,
                                            TPBI_PerTime = coverageData.TPBI_PerTime,
                                            TPPD = coverageData.TPPD,
                                            Excess = coverageData.Excess,
                                            FTSI = coverageData.FTSI,
                                            ODSI_PerTime = coverageData.ODSI_PerTime,
                                            Deduct_Schuldig = coverageData.Deduct_Schuldig,
                                            Seat = coverageData.Seat,
                                            DriverCount = coverageData.DriverCount,
                                            RohYoh1 = coverageData.RohYoh1,
                                            PassengerCount = coverageData.PassengerCount,
                                            RohYoh1_PerPerson = coverageData.RohYoh1_PerPerson,
                                            RohYoh2_PerPerson = coverageData.RohYoh2_PerPerson,
                                            RohYoh3_PerTime = coverageData.RohYoh3_PerTime,
                                            RohYoh1Premium = coverageData.RohYoh1Premium,
                                            RohYoh2Premium = coverageData.RohYoh2Premium,
                                            RohYoh3Premium = coverageData.RohYoh3Premium,
                                            Burglary = coverageData.Burglary,
                                            NameChangePremium = coverageData.NameChangePremium,
                                            UnNameChangePremium = coverageData.UnNameChangePremium,
                                            SumBasePremAndAllRohYoh = coverageData.SumBasePremAndAllRohYoh,
                                            Fleet = coverageData.Fleet,
                                            NCBType = coverageData.NCBType ?? "",
                                            NCBLoad = coverageData.NCBLoad,
                                            OtherDisc = coverageData.OtherDisc,
                                            TotalLoadDisc = coverageData.TotalLoadDisc,
                                            PrevRateCalc = coverageData.PrevRateCalc.ToString(),
                                            Gross = coverageData.Gross,
                                            Stamp = coverageData.Stamp,
                                            Vat = coverageData.Vat,
                                            NetPremium = coverageData.NetPremium,
                                            CoverageDetail = coverageData.CoverageDetail
                                        };

                                        log.Info("Insert data to PolOrderMotorMTI - " + json_serializer.Serialize(polOrderMotorMTI));
                                        db.PolOrderMotorMTIs.InsertOnSubmit(polOrderMotorMTI);
                                        db.SubmitChanges();


                                        MTI_JsonModel coverageModel = json_serializer.Deserialize<MTI_JsonModel>(jsonCoverageData);
                                        // --
                                        if (model.JobType == '2')
                                        {
                                            db.QuotationHeadMTIs.InsertOnSubmit(new QuotationHeadMTI
                                            {
                                                BrokerID = AppConfig.BrokerID,
                                                AgentID = AppConfig.AgentID,
                                                AgentNo = AppConfig.AgentRefCode,
                                                QuotationNo = model.QNumPremium,
                                                QuotationDate = DateTime.Today,
                                                CarBrand = coverageModel.MakeCode,
                                                CarBrandName = carBrand,
                                                CarModel = coverageModel.Family,
                                                CarModelName = carModel,
                                                CarYear = carYear,
                                                EngineSize = engineSize,
                                                JobType = '2',
                                                CarProv = coverageModel.PrvId,
                                                DoorSize = coverageModel.DoorNum,
                                                FuelType = coverageModel.FuelType,
                                                Transmission = coverageModel.Transmission
                                            });
                                            db.SubmitChanges();
                                            int quotID = db.QuotationHeadMTIs.Max(c => c.QuotID);
                                            
                                            db.QuotationDetailMTIs.InsertOnSubmit(new QuotationDetailMTI
                                            {
                                                QuotID = quotID,
                                                ClassId = coverageData.ClassId,
                                                ClassNo = coverageData.ClassNo,
                                                ClassName = coverageData.ClassName,
                                                CampaignCode = coverageData.CampaignCode,
                                                CampaignTitle = coverageData.CampaignTitle,
                                                CampaignDescription = coverageData.CampaignDescription,
                                                PackageCode = coverageData.PackageCode,
                                                VehicleCode = coverageData.VehicleCode,
                                                VehicleKey = coverageData.VehicleKey,
                                                PackageDescription = coverageData.PackageDescription,
                                                WorkShop = coverageData.WorkShop,
                                                CanAssignDriver = coverageData.CanAssignDriver,
                                                TPBI_PerPerson = coverageData.TPBI_PerPerson,
                                                TPBI_PerTime = coverageData.TPBI_PerTime,
                                                TPPD = coverageData.TPPD,
                                                Excess = coverageData.Excess,
                                                FTSI = coverageData.FTSI,
                                                ODSI_PerTime = coverageData.SumInsure,
                                                //ODSI_PerTime = coverageData.ODSI_PerTime,
                                                Deduct_Schuldig = coverageData.Deduct_Schuldig,
                                                Seat = coverageData.Seat,
                                                DriverCount = coverageData.DriverCount,
                                                RohYoh1 = coverageData.RohYoh1,
                                                PassengerCount = coverageData.PassengerCount,
                                                RohYoh1_PerPerson = coverageData.RohYoh1_PerPerson,
                                                RohYoh2_PerPerson = coverageData.RohYoh2_PerPerson,
                                                RohYoh3_PerTime = coverageData.RohYoh3_PerTime,
                                                RohYoh1Premium = coverageData.RohYoh1Premium,
                                                RohYoh2Premium = coverageData.RohYoh2Premium,
                                                RohYoh3Premium = coverageData.RohYoh3Premium,
                                                Burglary = coverageData.Burglary,
                                                NameChangePremium = coverageData.NameChangePremium,
                                                UnNameChangePremium = coverageData.UnNameChangePremium,
                                                SumBasePremAndAllRohYoh = coverageData.SumBasePremAndAllRohYoh,
                                                Deduct = coverageData.Deduct,
                                                Fleet = coverageData.Fleet,
                                                NCBType = "",
                                                NCBLoad = coverageData.NCBLoad,
                                                OtherDisc = coverageData.OtherDisc,
                                                TotalLoadDisc = coverageData.TotalLoadDisc,
                                                PrevRateCalc = "",
                                                Gross = coverageData.Gross,
                                                Stamp = coverageData.Stamp,
                                                Vat = coverageData.Vat,
                                                NetPremium = coverageData.NetPremium,
                                                CoverageDetail = coverageData.CoverageDetail
                                            });
                                            db.SubmitChanges();
                                        }
                                        //trans.Complete();

                                        if (AppHttp.Cache[uploadKey] != null)
                                        {
                                            List<IFormFile> filesList = (List<IFormFile>)AppHttp.Cache[uploadKey];
                                            if (filesList.Count > 0)
                                            {
                                                string virtualDirectoryPath = $"/mqadocuments/PolicyOrder/{voluntaryData.PropId}/{dateNow.ToString("yyyy", new CultureInfo("en-US"))}/{dateNow.ToString("MM")}/{dateNow.ToString("dd")}";

                                                string serverPath = AppHttp.MapPath(virtualDirectoryPath);
                                                if (!Directory.Exists(virtualDirectoryPath))
                                                {
                                                    Directory.CreateDirectory(serverPath);
                                                }
                                               
                                                foreach (var file in filesList)
                                                {
                                                    string fileTypeName = (file.FileName.Split('.')[1]).ToLower();
                                                    if (fileTypeName == "jpg" | fileTypeName == "png" || fileTypeName == "pdf")
                                                    {
                                                        string fileName = $"{Guid.NewGuid().ToString()}.{fileTypeName}";
                                                        string destinationPath = Path.Combine(serverPath, fileName);
                                                        file.SaveAs(destinationPath);
                                                        // string[] dataFile = { file.FileName, path };
                                                        db.FileResources.InsertOnSubmit(new FileResource
                                                        {
                                                            FilePath = $"{virtualDirectoryPath}/{fileName}",
                                                            Description = file.FileName,
                                                            RefID = polOrderID,
                                                            RefTable = "PolicyOrderMTI",
                                                            RefName = ""
                                                        });
                                                    }
                                                }

                                                db.SubmitChanges();
                                            }
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        log.Error(ex.Message);
                                        action = false;
                                        message = ex.Message;
                                    }
                                    //}
                                }
                                else
                                {
                                    action = false;
                                    if (motorResponse.Result == "A04")
                                    {
                                        message = "บริษัทขออภัยที่ไม่สามารถรับประกันภัยได้ หากมีข้อสงสัยสอบถามเพิ่มเติมได้ที่ 02-290-3355";
                                    }
                                    else
                                    {
                                        message = motorResponse.Description;
                                    }
                                }
                            }
                            else
                            {
                                action = false;
                                if (!voluntaryData.Success)
                                {
                                    message = voluntaryData.Description;
                                }
                                else if (model.BuyCompulsory && !compulsoryData.Success)
                                {
                                    message = compulsoryData.Description;
                                }
                                else
                                {
                                    message = "ไม่สามารถตรวจสอบข้อมูลได้";
                                }
                                // --
                                goto endFunction;
                            }
                            //}
                            } // end else (compulsory premium validated)
                        }
                        else
                        {
                            action = false;
                            message = "ไม่พบข้อมูล Coverage โปรดติดต่อผู้ดูแลระบบ";
                        }
                    }
                    else
                    {
                        action = false;
                        message = "รูปแบบทะเบียนรถที่ถูกต้อง ควรเว้นวรรคตัวอย่างเช่น\n กก 8888, 1ก 8888, 1กก 8888 เป็นต้น";
                    }
                }
                else
                {
                    action = false;
                    message = "";
                }

                endFunction:;
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            var result = new
            {
                InSession = AppConfig.IsMember,
                Action = action,
                Message = message,
                DataList = model,
                PolOrderKey = polOrderKey
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult BuyInsure_GetCompulsoryPremium(string vehicleCode, string effectiveDt, string expirationDt)
        {
            if (!AppConfig.IsMember)
            {
                return Json(new { InSession = false, Action = false, Message = "" }, JsonRequestBehavior.AllowGet);
            }

            string dateValidationMessage = MTICompulsoryCoverageService.ValidateCompulsoryCoverageDates(effectiveDt, expirationDt);
            if (!string.IsNullOrEmpty(dateValidationMessage))
            {
                return Json(new { InSession = true, Action = false, Message = dateValidationMessage }, JsonRequestBehavior.AllowGet);
            }

            DateTime eff;
            DateTime exp;
            MTICompulsoryCoverageService.TryParseUiDate(effectiveDt, out eff);
            MTICompulsoryCoverageService.TryParseUiDate(expirationDt, out exp);

            var result = MTICompulsoryCoverageService.GetCompulsoryPremium(vehicleCode, eff, exp);
            return Json(new
            {
                InSession = true,
                Action = result.Success,
                Message = result.Message,
                CPNetPrem = result.Success ? result.NetPremium.ToString(CultureInfo.InvariantCulture) : "",
                Gross = result.Gross,
                Stamp = result.Stamp,
                Vat = result.Vat,
                CmiCode = result.CmiCode
            }, JsonRequestBehavior.AllowGet);
        }

        private static string GetPhoneValidationMessage(MTI_PolOrder model)
        {
            if (model == null)
            {
                return "โปรดระบุข้อมูลเบอร์โทรศัพท์ให้ถูกต้อง";
            }

            if (!IsValidPhoneNumber(model.MobilePhoneNumber, 10) ||
                !IsValidPhoneNumber(model.PhoneNumber, 9))
            {
                return "โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง";
            }

            if (!IsValidPhoneNumber(model.Cont_MobilePhone, 10, true) ||
                !IsValidPhoneNumber(model.Cont_PhoneNumber, 9))
            {
                return "โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ปัจจุบันให้ถูกต้อง";
            }

            if (!IsValidPhoneNumber(model.Driver1_MobilePhoneNumber, 10) ||
                !IsValidPhoneNumber(model.Driver1_PhoneNumber, 9))
            {
                return "โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง";
            }

            if (!IsValidPhoneNumber(model.Driver2_MobilePhoneNumber, 10) ||
                !IsValidPhoneNumber(model.Driver2_PhoneNumber, 9))
            {
                return "โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง";
            }

            return "";
        }

        private static string GetCompulsoryCoverageDateValidationMessage(MTI_PolOrder model)
        {
            if (model == null || !model.BuyCompulsory)
            {
                return "";
            }

            return MTICompulsoryCoverageService.ValidateCompulsoryCoverageDates(model.CPEffectiveDt, model.CPExpirationDt);
        }

        private static bool IsValidPhoneNumber(string phoneNumber, int length, bool required = false)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return !required;
            }

            return phoneNumber.Length == length && phoneNumber.All(c => c >= '0' && c <= '9');
        }

        [HttpPost]
        public void BuyInsure_UploadFile()
        {
            //try
            //{
            int id = Convert.ToInt32(AppConfig.SetDecrypt(Request.Param("key").ToString()));
            IFormFile postedFile = Request.Form.Files["Filedata"];
            // --
            string dirName = DateTime.Now.ToString("yyyyMMddHHmmss") + AppConfig.UserID.ToString();
            string filePath = "FileResource/BuyInsure/" + dirName + "/" + postedFile.FileName;
            Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/BuyInsure/" + dirName));
            postedFile.SaveAs(AppHttp.MapPath("~/" + filePath));
            // --
            using (LinqDataClassesDataContext db = new LinqDataClassesDataContext())
            {
                db.FileResources.InsertOnSubmit(new FileResource
                {
                    FilePath = filePath,
                    Description = postedFile.FileName,
                    RefID = id,
                    RefTable = "PolicyOrderMTI",
                    RefName = ""
                });
                db.SubmitChanges();
                log.Info("Insert data in FileResource { FilePath: " + filePath + "}");
            }
            // --
            HttpContext.Response.StatusCode = 200;
            //}
            //catch {
            //    context.Response.StatusCode = 500;
            //}
        }

        public JsonResult BuyInsure_GetAttach()
        {
            bool inSession = AppConfig.IsMember;
            if (inSession)
            {
                var result = new
                {
                    InSession = inSession,
                    Data = ((List<FileAttachItems>)Session["FileAttach"])
                };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var result = new
                {
                    InSession = inSession
                };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult BuyInsure_Login(string username, string password)
        {
            bool action = true;
            string message = "";
            int agentID = 0;
            string email = "";
            string name = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var data = from c in db.AuthenUsers where c.UserName == username && c.Password == password select c;
                if (data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        AppConfig.SetMemID(item.UserID);
                        AppConfig.SetMemEmail(item.Email);
                        AppConfig.SetMemName(item.FullName);
                        AppConfig.SetAgentID(item.AgentID);
                        AppConfig.SetUserType(item.UserType);
                        // --
                        agentID = item.AgentID;
                        email = item.Email;
                        name = item.FullName;
                    }
                }
                else
                {
                    action = false;
                    message = "err1";
                }
            }
            catch (Exception ex)
            {
                action = false;
                message = ex.Message;
            }

            // --
            var result = new
            {
                Action = action,
                Message = message,
                Agent = agentID,
                Email = email,
                Name = name
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BuyInsure_Register(string fullname, string email, string password)
        {
            bool action = true;
            string message = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                if (db.AuthenUsers.Where(c => c.UserName.ToLower() == email.ToLower()).Count() == 0)
                {
                    DateTime dateTimeToday = DateTime.Now;
                    db.AuthenUsers.InsertOnSubmit(new AuthenUser
                    {
                        UserName = email.ToLower(),
                        Password = password,
                        FullName = fullname,
                        UserType = 'M',
                        Gender = 'M',
                        Mobile = "",
                        Email = email.ToLower(),
                        AgentID = 0,
                        BrokerID = 5,
                        Active = true,
                        CreateBy = null,
                        CreateDate = dateTimeToday,
                        UpdateBy = null,
                        UpdateDate = null
                    });
                    db.SubmitChanges();
                    // --

                    AppConfig.SetMemID(db.AuthenUsers.Where(c => c.CreateDate == dateTimeToday).Select(c => c.UserID).SingleOrDefault());
                    AppConfig.SetMemEmail(email);
                    AppConfig.SetMemName(fullname);
                    AppConfig.SetAgentID(0);
                    AppConfig.SetUserType('M');
                }
                else
                {
                    action = false;
                    message = "err1";
                }
            }
            catch (Exception ex)
            {
                action = false;
                message = ex.Message;
            }

            // --
            var result = new
            {
                Action = action,
                Message = message,
                Agent = 0
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Payment()
        {
            return View();
        }

        private string SetPremStm(char discType, decimal discount, decimal premNet, decimal premStm)
        {
            decimal value = premStm;
            if (discount > 0)
            {
                if (discType == 'P')
                    value -= (premNet * discount) / 100;
                else if (discType == 'B')
                    value -= discount;
            }
            return Math.Ceiling(value).ToString("#,##0.##");
        }

        public ActionResult Quotation_GetFormMail()
        {
            if (AppConfig.IsMember)
            {
                string from = "MTIquotation@muangthaiinsurance.com";
                string to = AppConfig.MemEmail;
                //string to = "panadda.p@muangthaiinsurance.com";
                string subject = "ข้อเสนอประกันภัยรถยนต์ บริษัท เมืองไทยประกันภัย จำกัด (มหาชน)";
                string message = "";
                return Json(new { InSession = AppConfig.IsMember, Data = new { From = from, To = to, Cc = "", Subject = subject, Message = message } }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Quotation_SendMail(string mailFrom, string mailTo, string mailSubject, string mailMessage, string quotationNo, string carBrand, string carBrandName, string carModel, string carModelName, string carYear)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsMember)
            {
                try
                {
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    string filePath = string.Format("{0}{1}.pdf", Path.GetTempPath(), quotationNo);
                    System.IO.File.WriteAllBytes(filePath, MuangThai.Web.Reports.ReportEngine.Quotation(carBrand, carBrandName, carModel, carModelName, carYear, quotationNo));
                    MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                    byte[] fileByte = AppConfig.GetBinaryFile(filePath);
                    log.Info("Call MTIService.UploadMailAttachFile");
                    string fileName = mtiService.UploadMailAttachFile(AppConfig.MTIUsername, AppConfig.MTIPassword, ".pdf", fileByte);
                    log.Info("Call MTIService.SendMail - " + json_serializer.Serialize(new { Form = mailFrom, To = mailTo, Subject = mailSubject, Body = mailMessage, FileName = fileName }));
                    mtiService.SendMail(AppConfig.MTIUsername, AppConfig.MTIPassword, mailFrom, mailTo, "", mailSubject, mailMessage, new string[] { fileName });
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex.Message);
                    action = false;
                    message = ex.Message;
                }
            }
            return Json(new { InSession = AppConfig.IsMember, Action = action, Message = message }, JsonRequestBehavior.AllowGet);
        }
    }
}
