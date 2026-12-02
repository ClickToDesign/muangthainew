using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MuangThai.Web.Models;

namespace MuangThai.Web.Models.AppClass
{
    public class AppConfig
    {
        public static readonly string AppVersion = "Version 1.4.01 (UPDATE 16/10/2026)";
        // public static readonly string MigrationPassword = "123456";
        public static readonly int BrokerID = 5;
        public static readonly string AdminURL = AppHttp.Setting("WebBackendURL"); 
        public static readonly string MTIUsername = AppHttp.Setting("MTIUsername");
        public static readonly string MTIPassword = AppHttp.Setting("MTIPassword");
        public static readonly string MTICaller = AppHttp.Setting("MTICaller");
        public static readonly string MTIApiBaseURL = AppHttp.Setting("MTIApiBaseURL");
        public static readonly string MTIApiBaseKey = AppHttp.Setting("MTIApiBaseKey");
        //public static readonly string MTIKBTeamURL = AppHttp.Setting("MTIKBTeamURL");
        public static readonly string MTIApiCancelByPropId = AppHttp.Setting("MTIApiCancelByPropId");
        public static readonly string MTIHolidayApiURL = AppHttp.Setting("MTIHolidayApiURL");
        public static readonly string MTIHolidayApiKey = AppHttp.Setting("MTIHolidayApiKey");
        public static readonly string RegistrationPattern = AppHttp.Setting("RegistrationPattern");
        //public static readonly string MTIKBTeamConnStr = AppHttp.Setting("MTIKBTeamConnStr");

        public static string MigrationPassword
        {
            get
            {
                return AppHttp.Setting("MigrationPassword") ?? string.Empty;
            }
        }

        private static readonly string _encryptionKey = "ins@Premium!2016#";
        // -- Mail Server --
        public static readonly string MailSmtpServer = "mail.clicktodesign.net";
        public static readonly int MailSmtpPort = 25;
        public static readonly string MailServer = "mail.clicktodesign.net";
        public static readonly int MailPort = 110;
        //public static readonly string MailDisplayName = "www.MuangThai.com";
        public static readonly string MailDisplayName = "www.clicktodesign.net";
        public static readonly string MailAddress = "";
        public static readonly string MailPassworld = "";


        public static bool IsWebAdmin { get { return AppHttp.Session["UserID"] != null; } }
        public static bool IsMember { get { return AppHttp.Session["MemID"] != null; } }
        public static bool IsAgent { get { return AppHttp.Session["UserType"] != null ? Convert.ToChar(AppHttp.Session["UserType"]) == 'U' : false; } }

        public static int UserID
        {
            get { try { return (int)AppHttp.Session["UserID"]; } catch { return 0; } }
        }

        public static void SetUserID(int value)
        {
            if (AppHttp.Session["UserID"] != null)
                AppHttp.Session["UserID"] = value;
            else
                AppHttp.Session.Add("UserID", value);
        }

        public static char UserType
        {
            get { try { return Convert.ToChar(AppHttp.Session["UserType"]); } catch { return 'U'; } }
        }

        public static void SetUserType(char value)
        {
            if (AppHttp.Session["UserType"] != null)
                AppHttp.Session["UserType"] = value;
            else
                AppHttp.Session.Add("UserType", value);
        }

        public static char UserStatus
        {
            get { try { return Convert.ToChar(AppHttp.Session["UserStatus"]); } catch { return '2'; } }
        }

        public static void SetUserStatus(char value)
        {
            if (AppHttp.Session["UserStatus"] != null)
                AppHttp.Session["UserStatus"] = value;
            else
                AppHttp.Session.Add("UserStatus", value);
        }


        public static string FullName
        {
            get { try { return (string)AppHttp.Session["FullName"]; } catch { return ""; }  }
        }
        
        public static string MemEmail
        {
            get { try { return AppHttp.Session["MemEmail"].ToString(); } catch { return ""; } }
        }

        public static void SetMemEmail(string value)
        {
            if (AppHttp.Session["MemEmail"] != null)
                AppHttp.Session["MemEmail"] = value;
            else
                AppHttp.Session.Add("MemEmail", value);
        }

        public static string MemName
        {
            get { try { return AppHttp.Session["MemName"].ToString(); } catch { return ""; } }
        }

        public static void SetMemName(string value)
        {
            if (AppHttp.Session["MemName"] != null)
                AppHttp.Session["MemName"] = value;
            else
                AppHttp.Session.Add("MemName", value);
        }

        public static int AgentID
        {
            get { try { return (int)AppHttp.Session["AgentID"]; } catch { return 0; } }
        }

        public static void SetAgentID(int value)
        {
            if (AppHttp.Session["AgentID"] != null)
                AppHttp.Session["AgentID"] = value;
            else
                AppHttp.Session.Add("AgentID", value);
        }

        public static string AgentRefCode
        {
            get { try { return (string)AppHttp.Session["AgentRefCode"]; } catch { return ""; } }
        }

        public static void SetAgentRefCode(string value)
        {
            if (AppHttp.Session["AgentRefCode"] != null)
                AppHttp.Session["AgentRefCode"] = value;
            else
                AppHttp.Session.Add("AgentRefCode", value);
        }
        
        public static string RCCodeBranch
        {
            get { try { return (string)AppHttp.Session["RCCodeBranch"]; } catch { return ""; } }
        }

        public static void SetRCCodeBranch(string value)
        {
            if (AppHttp.Session["RCCodeBranch"] != null)
                AppHttp.Session["RCCodeBranch"] = value;
            else
                AppHttp.Session.Add("RCCodeBranch", value);
        }

        public static string AgentGroupName
        {
            get { try { return (string)AppHttp.Session["AgentGroupName"]; } catch { return ""; } }
        }

        public static void SetAgentGroupName(string value)
        {
            if (AppHttp.Session["AgentGroupName"] != null)
                AppHttp.Session["AgentGroupName"] = value;
            else
                AppHttp.Session.Add("AgentGroupName", value);
        }

        public static string EmployeeCode
        {
            get { try { return (string)AppHttp.Session["EmployeeCode"]; } catch { return ""; } }
        }

        public static void SetEmployeeCode(string value)
        {
            if (AppHttp.Session["EmployeeCode"] != null)
                AppHttp.Session["EmployeeCode"] = value;
            else
                AppHttp.Session.Add("EmployeeCode", value);
        }

        public static string EmployeeName
        {
            get { try { return (string)AppHttp.Session["EmployeeName"]; } catch { return ""; } }
        }

        public static void SetEmployeeName(string value)
        {
            if (AppHttp.Session["EmployeeName"] != null)
                AppHttp.Session["EmployeeName"] = value;
            else
                AppHttp.Session.Add("EmployeeName", value);
        }

        public static string SaleGroupCode
        {
            get { try { return (string)AppHttp.Session["SaleGroupCode"]; } catch { return ""; } }
        }

        public static void SetSaleGroupCode(string value)
        {
            if (AppHttp.Session["SaleGroupCode"] != null)
                AppHttp.Session["SaleGroupCode"] = value;
            else
                AppHttp.Session.Add("SaleGroupCode", value);
        }

        public static int MemID
        {
            get { try { return (int)AppHttp.Session["MemID"]; } catch { return 0; } }
        }

        public static void SetMemID(int value)
        {
            if (AppHttp.Session["MemID"] != null)
                AppHttp.Session["MemID"] = value;
            else
                AppHttp.Session.Add("MemID", value);
        }
        
        public static void SetFullName(string value)
        {
            if (AppHttp.Session["FullName"] != null)
                AppHttp.Session["FullName"] = value;
            else
                AppHttp.Session.Add("FullName", value);
        }
        
        #region // ### Encrypt - Decrypt ###

        public static string SetEncrypt(string textEncrypt)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(textEncrypt);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(_encryptionKey, new byte[] { 0x76, 0x49, 0x6e, 0x61, 0x4d, 0x20, 0x64, 0x65, 0x65, 0x76, 0x65, 0x64, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    textEncrypt = Convert.ToBase64String(ms.ToArray());
                }
            }
            // --
            textEncrypt = textEncrypt.Replace("/", "_|SL|_");
            textEncrypt = textEncrypt.Replace("+", "_|PL|_");
            // --
            return textEncrypt;
        }

        public static string SetDecrypt(string textDecrypt)
        {
            textDecrypt = textDecrypt.Replace("_|SL|_", "/");
            textDecrypt = textDecrypt.Replace("_|PL|_", "+");
            // --
            byte[] cipherBytes = Convert.FromBase64String(textDecrypt);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(_encryptionKey, new byte[] { 0x76, 0x49, 0x6e, 0x61, 0x4d, 0x20, 0x64, 0x65, 0x65, 0x76, 0x65, 0x64, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    textDecrypt = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return textDecrypt;
        }

        public static string MD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();

            //compute hash from the bytes of text
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));

            //get hash result after compute it
            byte[] result = md5.Hash;

            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                //change it into 2 hexadecimal digits
                //for each byte
                strBuilder.Append(result[i].ToString("x2"));
            }

            return strBuilder.ToString();
        }

        public static string GetDateTimeKey
        {
            get { return DateTime.Now.ToString("yyyyMMddHHmmss", new CultureInfo("en-US")); }
        }


        #endregion

        //private static string[] CampaignList = { "1_", "2_KL2", "2_TFPLUS", "2_TF2P16", "2_2PSP", "2_2PCARE", "2_2PBAO", "2_KB2PG", "3_TPSAVE", "3_KMTP5", "3_3PSP", "3_3PBAO" };
        //private static string[] ClassIdList = { "1", "2", "4,6,8", "4,6,8", "4,6,8", "4,6,8", "4,6,8", "4,6,8", "3", "5,7", "5", "5" };
        private static string[] CampaignList = { "1_", "2_KL2", "2_2PCARE", "2_2PBAO", "2_KB2PG", "3_TPSAVE", "3_KMTP5", "3_3PBAO" };
        private static string[] ClassIdList = { "1", "2", "4,6,8", "4,6,8", "4,6,8", "3", "5,7", "5" };

        public static List<FilterItemModel> PolicyTypeList() {
            List<FilterItemModel> polTypeList = new List<FilterItemModel>();
            //string[] polVal = { "1_ ", "2_MTP888", "2_TFPLUS", "2_TF2P16", "3_TP3P16", "3_TP316" };
            //string[] polName = { "ประกันรถยนต์ชั้น 1 ", "เมืองไทยขับดี ยกกำลัง 8", "เมืองไทย 2+ พลัส", "เมืองไทย 2+ เซฟ", "เมืองไทย 3+ เซฟ", "เมืองไทย 3 เซฟ" };
            //string[] polVal = { "1_", "2_MTP2", "3_KMTP5", "3_TPSAVE" };
            string[] polVal = CampaignList; // { "1_", "2_KL2", "2_TFPLUS", "2_TF2P16", "2_2PCARE", "3_KMTP5", "3_TPSAVE" };
            //string[] polAlias = { "1", "2", "2+", "2+", "2+", "2+", "2+", "2+", "3", "3+", "3+", "3+" };
            //string[] polName = { "ประกันภัยรถยนต์ประเภท 1", "ประกันภัยรถยนต์ประเภท 2", "ประกันภัยรถยนต์ประเภท 2+", "ประกันภัยรถยนต์ประเภท 2+", "ประกันภัยรถยนต์ประเภท 2+", "ประกันภัยรถยนต์ประเภท 2+", "ประกันรถยนต์ประเภท 2+ เบาเบา", "ประกันรถยนต์ประเภท 2+ ไม่เคลม คืนเงิน", "ประกันภัยรถยนต์ประเภท 3 (Car protect 3)", "ประกันภัยรถยนต์ประเภท 3+", "ประกันภัยรถยนต์ประเภท 3+", "ประกันภัยรถยนต์ประเภท 3+ เบาเบา" };
            string[] polAlias = { "1", "2", "2+", "2+", "2+", "3", "3+", "3+" };
            string[] polName = { "ประกันภัยรถยนต์ประเภท 1", "ประกันภัยรถยนต์ประเภท 2", "ประกันภัยรถยนต์ประเภท 2+", "ประกันรถยนต์ประเภท 2+ เบาเบา", "ประกันรถยนต์ประเภท 2+ ไม่เคลม คืนเงิน", "ประกันภัยรถยนต์ประเภท 3 (Car protect 3)", "ประกันภัยรถยนต์ประเภท 3+", "ประกันภัยรถยนต์ประเภท 3+ เบาเบา" };
            //string[] polName = { "ประกันภัยรถยนต์ประเภท 1", "ประกันภัยรถยนต์ประเภท 2", "ประกันภัยรถยนต์ประเภท 2+", "ประกันภัยรถยนต์ประเภท 2+ เซฟ", "ประกันภัยรถยนต์ประเภท 2+ Care", "ประกันภัยรถยนต์ประเภท 3+ (Car protect 3+)", "ประกันภัยรถยนต์ประเภท 3 (Car protect 3)" };
            for (int i = 0; i < polVal.Length; i++) {
                polTypeList.Add(new FilterItemModel { ItemID = polVal[i], ItemName = polName[i], ItemAlias = polAlias[i], ItemChecked = false, ItemStatus = true });
            }
            return polTypeList;
        }

        public static string GetClassId(List<string> polTypeList)
        {
            List<string> classid = new List<string>();
            foreach (var item in polTypeList) {
                for (int i = 0; i <= CampaignList.Length; i++) {
                    if (CampaignList[i] == item) {
                        string[] splitVal = ClassIdList[i].Split(',');
                        foreach (var id in splitVal) {
                            classid.Add(id);
                        }
                        break;
                    }
                }
            }
            return string.Join(", ", classid.Distinct());
        }

        public static string PolicyTypeName(string code) {
            List<FilterItemModel> policyTypeList = AppConfig.PolicyTypeList();
           
            if (code.Substring(0, 2) == "1_")
            {
                return policyTypeList.Where(c => c.ItemID == "1_").Select(c => c.ItemName).FirstOrDefault() ?? "";
            }
            else
            {
                return policyTypeList.Where(c => c.ItemID == code).Select(c => c.ItemName).FirstOrDefault() ?? "";
            }
        }

        private static readonly HashSet<string> EsanProvinceNames = new HashSet<string>
        {
            "กาฬสินธุ์", "ขอนแก่น", "ชัยภูมิ", "นครพนม", "นครราชสีมา",
            "บึงกาฬ", "บุรีรัมย์", "มหาสารคาม", "มุกดาหาร", "ยโสธร",
            "ร้อยเอ็ด", "เลย", "ศรีสะเกษ", "สกลนคร", "สุรินทร์",
            "หนองคาย", "หนองบัวลำภู", "อำนาจเจริญ", "อุดรธานี", "อุบลราชธานี"
        };

        public static string ResolveProvinceRegion(string prvName)
        {
            if (!string.IsNullOrEmpty(prvName) && EsanProvinceNames.Contains(prvName))
            {
                return "ESAN";
            }
            return "";
        }

        public static bool IsEsanRegion(string region)
        {
            return string.Equals(region, "ESAN", StringComparison.OrdinalIgnoreCase);
        }

        public static List<MTI_Coverage> FilterCampaignByProvinceRegion(IEnumerable<MTI_Coverage> list, string region)
        {
            if (list == null)
            {
                return new List<MTI_Coverage>();
            }
            if (IsEsanRegion(region))
            {
                return list.ToList();
            }
            return list.Where(c => !IsEsanCampaign(c.CampaignCode)).ToList();
        }

        private static readonly Dictionary<string, string> CampaignTitleOverrides =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "ESAN26", "ประกันรถยนต์ตรงใจภาคอีสาน" }
            };

        public static bool IsEsanCampaign(string campaignCode)
        {
            return !string.IsNullOrEmpty(campaignCode)
                && CampaignTitleOverrides.ContainsKey(campaignCode);
        }

        public static string ResolveCampaignTitle(string campaignCode, string originalTitle)
        {
            if (string.IsNullOrEmpty(campaignCode))
            {
                return originalTitle;
            }
            string overrideTitle;
            if (CampaignTitleOverrides.TryGetValue(campaignCode, out overrideTitle))
            {
                return overrideTitle;
            }
            return originalTitle;
        }

        public static void ApplyCampaignTitleOverrides(IList<MTI_Coverage> list)
        {
            if (list == null)
            {
                return;
            }
            foreach (var item in list)
            {
                if (item == null)
                {
                    continue;
                }
                item.CampaignTitle = ResolveCampaignTitle(item.CampaignCode, item.CampaignTitle);
            }
        }

        public static void ApplyCampaignTitleOverrides(MTI_CoverageByCode item)
        {
            if (item == null)
            {
                return;
            }
            item.CampaignTitle = ResolveCampaignTitle(item.CampaignCode, item.CampaignTitle);
        }

        public static string VehicleCode(string carBody, string carUse) {
            string vehCode = "";
            switch (carBody)
            {
                case "sedan":
                    vehCode = carUse == "2" ? "120" : "110";
                    break;
                case "pickup":
                    vehCode = carUse == "2" ? "340" : "320";
                    break;
                case "van":
                    vehCode = carUse == "2" ? "220" : "210";
                    break;
            }
            return vehCode;
        }

        public static string RateGroupName(string code)
        {
            if (code == "120" || code == "110")
            {
                return "รถเก๋ง,กระบะ 4 ประตู";
            }
            else if (code == "340" || code == "320")
            {
                return "กระบะ 2 ประตู";
            }
            else if (code == "220" || code == "210")
            {
                return "รถตู้";
            }
            else {
                return "";
            }
        }

        public static string OrderStatusText(short status)
        {
            switch (status) {
                case 1:
                    return "ลงทะเบียนแล้ว";
                case 2:
                    return "ยกเลิกรายการ";
                case 3:
                    return "โอนเข้าระบบแล้ว";
                default:
                    return "";
            }
        }

        public static byte[] GetBinaryFile(string filename)
        {
            byte[] bytes;
            using (FileStream file = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                bytes = new byte[file.Length];
                file.Read(bytes, 0, (int)file.Length);
            }
            return bytes;
        }



    }

}