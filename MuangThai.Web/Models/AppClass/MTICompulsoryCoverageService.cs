using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Globalization;
using System.Linq;

namespace MuangThai.Web.Models.AppClass
{
    public static class MTICompulsoryCoverageService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MTICompulsoryCoverageService));

        /// <summary>
        /// ClassNo ของผลิตภัณฑ์ พ.ร.บ. ตามสัญญา GetCoverage (ภาคบังคับ)
        /// </summary>
        public const string CompulsoryClassNo = "P";

        public class CompulsoryPremiumResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public decimal NetPremium { get; set; }
            public decimal Gross { get; set; }
            public decimal Stamp { get; set; }
            public decimal Vat { get; set; }
            public string CmiCode { get; set; }
            public int HttpStatusCode { get; set; }
        }

        public static string ResolveCmiCodeFromVehicleCode(string vehicleCode)
        {
            if (string.IsNullOrEmpty(vehicleCode))
            {
                return "";
            }

            if (vehicleCode == "120" || vehicleCode == "110")
            {
                return "1.10";
            }
            if (vehicleCode == "340" || vehicleCode == "320")
            {
                return "1.40A";
            }
            if (vehicleCode == "220" || vehicleCode == "210")
            {
                return "1.20A";
            }
            return "";
        }

        public static string FormatApiDate(DateTime date)
        {
            return date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        public static bool TryParseUiDate(string dateText, out DateTime date)
        {
            date = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(dateText))
            {
                return false;
            }

            DateTime parsed;
            if (DateTime.TryParse(dateText, CultureInfo.GetCultureInfo("th-TH"), DateTimeStyles.None, out parsed))
            {
                date = parsed.Date;
                return true;
            }
            if (DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                date = parsed.Date;
                return true;
            }
            return false;
        }

        /// <summary>
        /// ตรวจช่วงคุ้มครอง พ.ร.บ. ให้สอดคล้องกับ client getCpCoverageDateError
        /// (Date-only, Today จาก server, AddMonths(6), AddYears(2), end ต้องมากกว่า start)
        /// </summary>
        public static string ValidateCompulsoryCoverageDates(string effectiveDtText, string expirationDtText, DateTime? serverToday = null)
        {
            if (string.IsNullOrWhiteSpace(effectiveDtText) || string.IsNullOrWhiteSpace(expirationDtText))
            {
                return "โปรดระบุวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ.";
            }

            DateTime effectiveDt;
            DateTime expirationDt;
            if (!TryParseUiDate(effectiveDtText, out effectiveDt) || !TryParseUiDate(expirationDtText, out expirationDt))
            {
                return "รูปแบบวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ. ไม่ถูกต้อง";
            }

            return ValidateCompulsoryCoverageDates(effectiveDt, expirationDt, serverToday);
        }

        public static string ValidateCompulsoryCoverageDates(DateTime effectiveDt, DateTime expirationDt, DateTime? serverToday = null)
        {
            DateTime today = (serverToday ?? DateTime.Today).Date;
            DateTime startDt = effectiveDt.Date;
            DateTime endDt = expirationDt.Date;
            DateTime maxStart = today.AddMonths(6);

            if (startDt < today)
            {
                return "วันเริ่มคุ้มครอง พ.ร.บ. ห้ามย้อนหลัง";
            }
            if (startDt > maxStart)
            {
                return "วันเริ่มคุ้มครอง พ.ร.บ. เลือกได้ล่วงหน้าสูงสุด 6 เดือน";
            }
            if (endDt <= startDt)
            {
                return "วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องมากกว่าวันเริ่มต้น";
            }

            DateTime maxEnd = startDt.AddYears(2);
            if (endDt > maxEnd)
            {
                return "วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องไม่เกิน 2 ปีนับจากวันเริ่มคุ้มครอง";
            }

            return "";
        }

        public static CompulsoryPremiumResult GetCompulsoryPremium(string vehicleCode, DateTime effectiveDt, DateTime expirationDt)
        {
            string cmiCode = ResolveCmiCodeFromVehicleCode(vehicleCode);
            if (string.IsNullOrEmpty(cmiCode))
            {
                return new CompulsoryPremiumResult
                {
                    Success = false,
                    Message = "ไม่สามารถระบุรหัส พ.ร.บ. จากประเภทรถได้"
                };
            }

            if (expirationDt.Date <= effectiveDt.Date)
            {
                return new CompulsoryPremiumResult
                {
                    Success = false,
                    Message = "วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องมากกว่าวันเริ่มต้น",
                    CmiCode = cmiCode
                };
            }

            try
            {
                var payload = new
                {
                    ClassNo = CompulsoryClassNo,
                    CMICode = cmiCode,
                    EffectiveDt = FormatApiDate(effectiveDt),
                    ExpirationDt = FormatApiDate(expirationDt)
                };
                string body = JsonConvert.SerializeObject(payload);
                log.Info(string.Format("Call {0}/GetCoverage - CMICode={1}, EffectiveDt={2}, ExpirationDt={3}",
                    AppConfig.MTIApiBaseURL, cmiCode, payload.EffectiveDt, payload.ExpirationDt));

                var client = new RestClient(new RestClientOptions(AppConfig.MTIApiBaseURL) { Timeout = TimeSpan.FromSeconds(20), Authenticator = new HttpBasicAuthenticator(AppConfig.MTIUsername, AppConfig.MTIPassword) });
                var request = new RestRequest("GetCoverage", Method.Post);
                request.AddHeader("apikey", AppConfig.MTIApiBaseKey);
                request.AddStringBody(body, "application/json");

                RestResponse response = client.Execute(request);
                int statusCode = response != null ? (int)response.StatusCode : 0;
                string content = response != null ? response.Content : "";

                if (response == null || statusCode < 200 || statusCode >= 300)
                {
                    log.Error(string.Format("GetCoverage HTTP {0}", statusCode));
                    return new CompulsoryPremiumResult
                    {
                        Success = false,
                        Message = "ไม่สามารถคำนวณเบี้ย พ.ร.บ. ได้ในขณะนี้",
                        CmiCode = cmiCode,
                        HttpStatusCode = statusCode
                    };
                }

                JObject root = JObject.Parse(content);
                JToken resultToken = root["Result"];
                string code = resultToken != null ? Convert.ToString(resultToken["Code"]) : "";
                string resultMessage = resultToken != null ? Convert.ToString(resultToken["Result"]) : "";

                if (code != "0")
                {
                    log.Info(string.Format("GetCoverage business code={0}, message={1}", code, resultMessage));
                    return new CompulsoryPremiumResult
                    {
                        Success = false,
                        Message = string.IsNullOrEmpty(resultMessage) ? "คำนวณเบี้ย พ.ร.บ. ไม่สำเร็จ" : resultMessage,
                        CmiCode = cmiCode,
                        HttpStatusCode = statusCode
                    };
                }

                JArray coverages = root["Coverages"] as JArray;
                if (coverages == null || coverages.Count == 0)
                {
                    return new CompulsoryPremiumResult
                    {
                        Success = false,
                        Message = "ไม่พบข้อมูลความคุ้มครอง พ.ร.บ.",
                        CmiCode = cmiCode,
                        HttpStatusCode = statusCode
                    };
                }

                JToken matched = coverages.FirstOrDefault(c =>
                    string.Equals(Convert.ToString(c["CMICode"]), cmiCode, StringComparison.OrdinalIgnoreCase));
                if (matched == null)
                {
                    matched = coverages[0];
                }

                string matchedCmi = Convert.ToString(matched["CMICode"]);
                if (!string.Equals(matchedCmi, cmiCode, StringComparison.OrdinalIgnoreCase))
                {
                    return new CompulsoryPremiumResult
                    {
                        Success = false,
                        Message = "รหัส พ.ร.บ. จากผลคำนวณไม่ตรงกับประเภทรถ",
                        CmiCode = cmiCode,
                        HttpStatusCode = statusCode
                    };
                }

                decimal netPremium = matched["NetPremium"] != null ? Convert.ToDecimal(matched["NetPremium"]) : 0m;
                if (netPremium <= 0m)
                {
                    return new CompulsoryPremiumResult
                    {
                        Success = false,
                        Message = "เบี้ย พ.ร.บ. จากผลคำนวณไม่ถูกต้อง",
                        CmiCode = cmiCode,
                        HttpStatusCode = statusCode
                    };
                }

                return new CompulsoryPremiumResult
                {
                    Success = true,
                    Message = resultMessage,
                    NetPremium = netPremium,
                    Gross = matched["Gross"] != null ? Convert.ToDecimal(matched["Gross"]) : 0m,
                    Stamp = matched["Stamp"] != null ? Convert.ToDecimal(matched["Stamp"]) : 0m,
                    Vat = matched["Vat"] != null ? Convert.ToDecimal(matched["Vat"]) : 0m,
                    CmiCode = cmiCode,
                    HttpStatusCode = statusCode
                };
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return new CompulsoryPremiumResult
                {
                    Success = false,
                    Message = "เกิดข้อผิดพลาดขณะคำนวณเบี้ย พ.ร.บ.",
                    CmiCode = cmiCode
                };
            }
        }
    }
}
