using ClosedXML.Excel;
using log4net;
using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using MuangThai.Web.Reports.Files;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Controllers
{
    public class MemberController : LegacyController
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>ข้อมูลผู้ใช้ปัจจุบันสำหรับส่วนหัวของ SPA (แทนการ render ใน _PageHeader.cshtml เดิม)</summary>
        [HttpGet]
        public JsonResult Session_Info()
        {
            return Json(new { IsMember = AppConfig.IsMember, IsWebAdmin = AppConfig.IsWebAdmin, FullName = AppConfig.FullName ?? "", Version = AppConfig.AppVersion }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Login()
        {
            return View();
        }

        private string GetSoap(string empid)
        {
            string URI = "https://motorqa-uat.muangthaiinsurance.com/Data/GetSoap2";
            string parameters = "empid=" + empid;

            using (WebClient wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                string HtmlResult = wc.UploadString(URI, parameters);
                StringReader theReader = new StringReader(HtmlResult);
                DataSet theDataSet = new DataSet();
                theDataSet.ReadXml(theReader);
                return Convert.ToString(theDataSet.Tables[1].Rows[0][0]);
            }

        }

        //[HttpPost]
        //public JsonResult Login_Submit_1(string email, string password)
        //{
        //    bool action = true;
        //    string message = "";

        //    try
        //    {
        //        MuangThai.Web.MTIKBTeam.wsQryKBTeam mtiKBTeam = new MTIKBTeam.wsQryKBTeam();
        //        string strComm = "SELECT * FROM DATATFB WHERE EMPID='" + email + "' AND CACCOUNTNO='" + password + "' AND CACTIVE='Y'";
        //        log.Info("Call wsQryKBTeam Service - (" + strComm + ")");
        //        string json = Convert.ToString(mtiKBTeam.getJsonOleDb(AppConfig.MTIKBTeamConnStr, strComm));
        //        log.Info("Response - " + json);
        //        DataSet dataSet = JsonConvert.DeserializeObject<DataSet>(json);
        //        DataTable dataTable = dataSet.Tables[0];


        //        // --
        //        // LinqDataClassesDataContext db = new LinqDataClassesDataContext();

        //        //var data = from c in db.AuthenUsers
        //        //           join a in (
        //        //            from g1 in db.Agents
        //        //            join g2 in db.AgentGroups on g1.AgentGroupID equals g2.AgentGroupID into leftjoin1
        //        //            from lj1 in leftjoin1.DefaultIfEmpty()
        //        //            select new { g1.AgentID, g1.EmployeeCode, g1.EmployeeName, g1.AgentGroupID, lj1.AgentRefCode, lj1.RCCodeBranch, g1.PermitExpireDate }
        //        //           ) on c.AgentID equals a.AgentID into leftjoin
        //        //           from lj in leftjoin.DefaultIfEmpty()
        //        //           where c.UserName == email && c.Password == password
        //        //           select new
        //        //           {
        //        //               c.UserID,
        //        //               c.Email,
        //        //               c.FullName,
        //        //               c.AgentID,
        //        //               RCCodeBranch = lj.RCCodeBranch ?? "",
        //        //               AgentRefCode = lj.AgentRefCode ?? "",
        //        //               EmployeeCode = lj.EmployeeCode ?? "",
        //        //               EmployeeName = lj.EmployeeName ?? "",
        //        //               AgentGroupID = lj != null ? lj.AgentGroupID : 0,
        //        //               c.UserType,
        //        //               c.UserStatus,
        //        //               lj.PermitExpireDate
        //        //           };

        //        if (dataTable.Rows.Count > 0)
        //        {
        //            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
        //            DataRow row = dataTable.Rows[0];
        //            // --
        //            var userData = from c in db.AuthenUsers where c.UserName == email select c;
        //            if (userData.Count() > 0)
        //            {
        //                foreach (var user in userData)
        //                {
        //                    //user.FullName = item
        //                }
        //            }
        //            else
        //            {

        //            }


        //            //foreach (var item in dataTable.Rows[0])
        //            //{                       
        //            //    // --
        //            //    AppConfig.SetMemID(item.UserID);
        //            //    AppConfig.SetMemEmail(item.Email);
        //            //    AppConfig.SetMemName(item.FullName);
        //            //    AppConfig.SetFullName(item.FullName);
        //            //    AppConfig.SetAgentID(item.AgentID);
        //            //    AppConfig.SetAgentRefCode(item.AgentRefCode);
        //            //    AppConfig.SetEmployeeCode(item.EmployeeCode);
        //            //    AppConfig.SetEmployeeName(item.EmployeeName);
        //            //    AppConfig.SetUserType(item.UserType);
        //            //    AppConfig.SetUserStatus(item.UserStatus);

        //            //    if (item.AgentGroupID > 0)
        //            //    {
        //            //        var agentGroups = (from c in db.AgentGroups where c.AgentGroupID == item.AgentGroupID select new { c.RCCodeBranch, c.AgentGroupName }).FirstOrDefault();
        //            //        AppConfig.SetRCCodeBranch(agentGroups.RCCodeBranch ?? "");
        //            //        AppConfig.SetAgentGroupName(agentGroups.AgentGroupName ?? "");
        //            //    }
        //            //    else
        //            //    {
        //            //        AppConfig.SetRCCodeBranch("");
        //            //        AppConfig.SetAgentGroupName("");
        //            //    }

        //            //}
        //        }
        //        else
        //        {
        //            action = false;
        //            message = "รหัสผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex.Message);
        //        action = false;
        //        message = ex.Message;
        //    }

        //    // --
        //    var result = new
        //    {
        //        Action = action,
        //        Message = message
        //    };
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        [HttpPost]
        public JsonResult Login_Submit(string email, string password)
        {
            bool action = true;
            string message = "";

            try
            {
                // --
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                // เดิมเป็น left join หลายชั้นใน LINQ to SQL; EF Core materialize แถวที่ไม่มี Agent ไม่ได้ จึงแยกเป็นคิวรีย่อยแบบ null-safe
                var data = db.AuthenUsers.Where(c => c.UserName == email && c.Password == password).ToList().Select(c =>
                {
                    var lj = db.Agents.Where(g1 => g1.AgentID == c.AgentID)
                        .Select(g1 => new { g1.AgentID, g1.EmployeeCode, g1.EmployeeName, g1.AgentGroupID, g1.PermitExpireDate, g1.Email, g1.BankStructure })
                        .FirstOrDefault();
                    var grp = lj == null ? null : db.AgentGroups.Where(g2 => g2.AgentGroupID == lj.AgentGroupID)
                        .Select(g2 => new { g2.AgentRefCode, g2.RCCodeBranch }).FirstOrDefault();
                    return new
                    {
                        c.UserID,
                        Email = lj?.Email ?? "",
                        FullName = lj?.EmployeeName ?? "",
                        c.AgentID,
                        RCCodeBranch = grp?.RCCodeBranch ?? "",
                        AgentRefCode = grp?.AgentRefCode ?? "",
                        EmployeeCode = lj?.EmployeeCode ?? "",
                        EmployeeName = lj?.EmployeeName ?? "",
                        AgentGroupID = lj != null ? lj.AgentGroupID : 0,
                        c.UserType,
                        c.UserStatus,
                        PermitExpireDate = lj?.PermitExpireDate,
                        BankStructure = lj != null ? (lj.BankStructure ?? "") : ""
                    };
                }).ToList();

                if (data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        if ((item.PermitExpireDate == null || item.PermitExpireDate < DateTime.Today) && item.UserType != 'A')
                        {
                            action = false;
                            message = "วันที่ใบอนุญาตของคุณหมดอายุแล้ว";
                        }
                        else
                        {
                            AppConfig.SetMemID(item.UserID);
                            AppConfig.SetMemEmail(item.Email);
                            AppConfig.SetMemName(item.FullName);
                            AppConfig.SetFullName(item.FullName);
                            AppConfig.SetAgentID(item.AgentID);
                            AppConfig.SetAgentRefCode(item.AgentRefCode);
                            AppConfig.SetEmployeeCode(item.EmployeeCode);
                            AppConfig.SetEmployeeName(item.EmployeeName);
                            AppConfig.SetUserType(item.UserType);
                            AppConfig.SetUserStatus(item.UserStatus);

                            // SaleGroupCode จาก BankStructure ตำแหน่ง 8-10 (1-based)
                            string saleGroupCode = "";
                            if (!string.IsNullOrEmpty(item.BankStructure) && item.BankStructure.Length >= 10)
                                saleGroupCode = item.BankStructure.Substring(7, 3);
                            AppConfig.SetSaleGroupCode(saleGroupCode);

                            if (item.AgentGroupID > 0)
                            {
                                var agentGroups = (from c in db.AgentGroups where c.AgentGroupID == item.AgentGroupID select new { c.RCCodeBranch, c.AgentGroupName }).FirstOrDefault();
                                AppConfig.SetRCCodeBranch(agentGroups.RCCodeBranch ?? "");
                                AppConfig.SetAgentGroupName(agentGroups.AgentGroupName ?? "");
                            }
                            else
                            {
                                AppConfig.SetRCCodeBranch("");
                                AppConfig.SetAgentGroupName("");
                            }
                        }

                    }
                }
                else
                {
                    action = false;
                    message = "รหัสผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            // --
            var result = new
            {
                Action = action,
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Register_Submit(string fullname, string email, string password)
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
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Forget()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Forget_Submit(string email)
        {
            bool action = true;
            string message = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var data = (from c in db.AuthenUsers where c.Email.ToLower() == email.ToLower() select new { c.UserName, c.Password }).Take(1);
                if (data.Count() > 0)
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient(AppConfig.MailSmtpServer);
                    mail.From = new MailAddress(AppConfig.MailAddress, AppConfig.MailDisplayName);
                    mail.To.Add(email.ToLower());
                    mail.Subject = "ข้อมูลในการเข้าใช้งานระบบ บริษัท เมืองไทยประกันภัย จำกัด (มหาชน)";
                    mail.Body = string.Format("ข้อมูลในการเข้าใช้งานเว็บไซต์ ของท่านคือ\r\n------------------\r\nรหัสผู้ใช้ : {0}\r\nรหัสผ่าน : {1}\r\n------------------", data.Single().UserName, data.Single().Password);
                    SmtpServer.Port = AppConfig.MailSmtpPort;
                    SmtpServer.UseDefaultCredentials = true;
                    SmtpServer.Credentials = new NetworkCredential(AppConfig.MailAddress, AppConfig.MailPassworld);
                    SmtpServer.EnableSsl = false;
                    SmtpServer.Send(mail);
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
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditProfile()
        {
            if (AppConfig.IsMember)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
        }

        public JsonResult EditProfile_GetData()
        {
            if (AppConfig.IsMember)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var data = (from c in db.AuthenUsers where c.UserID == AppConfig.MemID select new { c.FullName, c.UserName, c.Email }).Single();
                    return Json(new { InSession = AppConfig.IsMember, Data = data }, JsonRequestBehavior.AllowGet);
                }
                catch
                {
                    return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult EditProfile_Submit(string fullName, string email, string oldPassw, string newUser, string newPassw)
        {
            bool action = true;
            string message = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var data = (from c in db.AuthenUsers where c.UserID == AppConfig.MemID select c).Single();
                if (data.Password == oldPassw)
                {
                    if (!string.IsNullOrEmpty(newUser))
                    {
                        if (db.AuthenUsers.Where(c => c.UserID != AppConfig.MemID && c.UserName.ToLower() == newUser.ToLower()).Count() > 0)
                        {
                            action = false;
                            message = "รหัสผู้ใช้ " + newUser + " ซ้ำ กรุณาเปลี่ยนใหม่";
                            goto endFunction;
                        }
                        // --
                        data.UserName = newUser;
                    }
                    // --
                    data.FullName = fullName;
                    data.Email = email.ToLower();
                    data.Password = !string.IsNullOrEmpty(newPassw) ? newPassw : data.Password;
                    db.SubmitChanges();
                    // --
                    AppConfig.SetFullName(fullName);
                    AppConfig.SetMemName(fullName);
                    AppConfig.SetMemEmail(email.ToLower());
                }
                else
                {
                    action = false;
                    message = "คุณระบุรหัสผู้ใช้เดิมไม่ถูกต้อง";
                }
                endFunction:;
            }
            catch (Exception ex)
            {
                action = false;
                message = ex.Message;
            }

            // --
            var result = new
            {
                InSession = AppConfig.IsMember,
                Action = action,
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Order()
        {
            if (AppConfig.IsMember)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public JsonResult Order_GetData(string textSearch, int pageSize, int pageNumber)
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var data = from c in db.PolicyOrderMTIs
                               join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                               orderby c.PolOrderID descending
                               select new
                               {
                                   c.PropId,
                                   c.AgentID,
                                   c.SaleCode,
                                   c.CampaignCode,
                                   c.InsuredBranchName,
                                   c.PolOrderID,
                                   c.QNumPremium,
                                   CreateDate = c.ContractDt,
                                   PolicyType = m.PolicyTypeCd + "_" + c.CampaignCode,
                                   c.CampaignName,
                                   m.ClassNo,
                                   m.ClassName,
                                   c.InsuredTitle,
                                   c.InsuredName,
                                   c.InsuredSurname,
                                   OrderPrice = m.BuyCompulsory ? (c.CurrentTermAmt + m.CPNetPrem) : c.CurrentTermAmt,
                                   m.BuyCompulsory,
                                   c.OrderStatus,
                                   c.JobType,
                                   c.FilePath,
                                   FileResource = db.FileResources.Where(f => f.RefID == c.PolOrderID && f.RefTable == "PolicyOrderMTI").Select(f => new { f.FileID, f.FilePath, f.Description }).ToList()
                               };

                    if (AppConfig.UserStatus != '1')
                    {
                        // data = data.Where(c => c.AgentID == AppConfig.AgentID && c.CreateDate.Date == DateTime.Today);
                        data = data.Where(c => c.AgentID == AppConfig.AgentID);
                    }

                    if (!string.IsNullOrEmpty(textSearch))
                    {
                        data = data.Where(c => c.PropId.Contains(textSearch) || c.QNumPremium.Contains(textSearch) || c.PolicyType.Contains(textSearch) || c.InsuredTitle.Contains(textSearch) || c.InsuredName.Contains(textSearch) || c.InsuredSurname.Contains(textSearch) || c.SaleCode.Contains(textSearch) || c.InsuredBranchName.Contains(textSearch));
                    }

                    int totalCount = data.Count();
                    var dataList = data.OrderByDescending(c => c.PolOrderID).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList().Select(c => new
                    {
                        c.PolOrderID,
                        c.PropId,
                        c.CampaignCode,
                        QNumPremium = c.QNumPremium ?? "",
                        PolOrderKey = AppConfig.SetEncrypt(c.PolOrderID.ToString()),
                        CreateDate = Convert.ToDateTime(c.CreateDate).ToString("d MMM yyyy"),
                        //PolTypeAlias = AppConfig.PolicyTypeName(c.PolicyType) + (c.BuyCompulsory ? " (พรบ.)" : ""),
                        //PolTypeAlias = c.CampaignName + (c.BuyCompulsory ? " (พรบ.)" : ""),
                        PolTypeAlias = (c.ClassNo != null ? string.Format("ประกันภัยรถยนต์ประเภท {0}{1}", c.ClassNo, (c.ClassName.IndexOf('+') >=0 ? "+" :"")) : c.CampaignName) + (c.BuyCompulsory ? " (พรบ.)" : ""),
                        CustName = string.Format("{0}{1} {2}", c.InsuredTitle, c.InsuredName, c.InsuredSurname),
                        OrderPrice = c.OrderPrice.ToString("#,##0.00"),
                        c.SaleCode,
                        c.InsuredBranchName,
                        //IsEdit = (c.CreateDate.Date == DateTime.Today || AppConfig.UserStatus == '1') && c.BuyCompulsory != true,
                        IsEdit = c.CreateDate.Date == DateTime.Today,
                        IsDelete = true, // c.CreateDate.Date == DateTime.Today || AppConfig.UserStatus == '1',
                        //IsDelete = c.CreateDate.Date == DateTime.Today,
                        OrderStatus = c.OrderStatus.ToString(),
                        OrderStatusText = AppConfig.OrderStatusText(c.OrderStatus),
                        c.JobType,
                        FilePath = c.FilePath ?? "",
                        c.FileResource,
                        UserStatus = AppConfig.UserStatus
                    });

                    var result = new
                    {
                        InSession = AppConfig.IsMember,
                        Data = dataList,
                        TotalCount = totalCount
                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Order_Delete(string key)
        {
            bool action = true;
            string message = "";
            try
            {
                if (AppConfig.IsMember)
                {
                    // --
                    int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(key));
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    log.Info("Delete data in PolicyOrderMTI { PolOrderID: " + polOrderID.ToString() + "}");
                    var data = (from c in db.PolicyOrderMTIs where c.PolOrderID == polOrderID select c).Single();
                    db.PolicyOrderMTIs.DeleteOnSubmit(data);
                    log.Info("Delete data in PolOrderMotorMTI { PolOrderID: " + polOrderID.ToString() + "}");
                    var motor = (from c in db.PolOrderMotorMTIs where c.PolOrderID == polOrderID select c).Single();
                    db.PolOrderMotorMTIs.DeleteOnSubmit(motor);
                    db.SubmitChanges();
                }
                else
                { }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            // --
            return Json(new { InSession = AppConfig.IsMember, Action = action, Message = message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Order_Cancel(string key, string remark)
        {
            bool action = true;
            string message = "";
            try
            {
                if (AppConfig.IsMember)
                {
                    // --
                    int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(key));
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var order = (from c in db.PolicyOrderMTIs join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID where c.PolOrderID == polOrderID select new { m.BuyCompulsory, m.MTPropId, m.CPPropId }).FirstOrDefault();
                    if (!string.IsNullOrEmpty(order.MTPropId))
                    {
                        JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                        log.Info(string.Format("Call {0}/{1}?PropId={2}", AppConfig.MTIApiBaseURL, AppConfig.MTIApiCancelByPropId, order.MTPropId));
                        var client = new RestClient(new RestClientOptions(AppConfig.MTIApiBaseURL) { Timeout = TimeSpan.FromSeconds(20), Authenticator = new HttpBasicAuthenticator(AppConfig.MTIUsername, AppConfig.MTIPassword) });
                        var request = new RestRequest(string.Format("{0}?PropId={1}", AppConfig.MTIApiCancelByPropId, order.MTPropId), Method.Patch);
                        request.AddHeader("apikey", AppConfig.MTIApiBaseKey);
                        RestResponse response = client.Execute(request);
                        log.Info("Response - " + response.Content);
                        dynamic mtiCancelByMTPropID = json_serializer.DeserializeObject(response.Content);

                        if (mtiCancelByMTPropID.ContainsKey("Code"))
                        {
                            if (mtiCancelByMTPropID["Code"] == "C02")
                            {
                                if (order.BuyCompulsory)
                                {
                                    log.Info(string.Format("Call {0}/{1}?PropId={2}", AppConfig.MTIApiBaseURL, AppConfig.MTIApiCancelByPropId, order.CPPropId));
                                    client = new RestClient(new RestClientOptions(AppConfig.MTIApiBaseURL) { Timeout = TimeSpan.FromSeconds(20), Authenticator = new HttpBasicAuthenticator(AppConfig.MTIUsername, AppConfig.MTIPassword) });
                                    request = new RestRequest(string.Format("{0}?PropId={1}", AppConfig.MTIApiCancelByPropId, order.CPPropId), Method.Patch);
                                    request.AddHeader("apikey", AppConfig.MTIApiBaseKey);
                                    response = client.Execute(request);
                                    log.Info("Response - " + response.Content);
                                    //dynamic mtiCancelByCPPropID = json_serializer.DeserializeObject(response.Content);
                                }
                                // --
                                log.Info("Update data in PolicyOrderMTI - " + json_serializer.Serialize(new { OrderStatus = 2, CancelRemark = remark }));
                                var data = from c in db.PolicyOrderMTIs where c.PolOrderID == polOrderID select c;
                                foreach (var item in data)
                                {
                                    item.OrderStatus = 2;
                                    item.CancelRemark = remark;
                                }
                                db.SubmitChanges();
                                message = mtiCancelByMTPropID["Result"];
                            }
                            else
                            {
                                action = false;
                                message = mtiCancelByMTPropID["Result"];
                            }
                        }
                        else if (mtiCancelByMTPropID.ContainsKey("message"))
                        {
                            action = false;
                            message = mtiCancelByMTPropID["message"];
                        }
                        else
                        {
                            action = false;
                            message = "ไม่สามารถยกเลิกรายการได้ โปรดติดต่อผู้ดูแลระบบ";
                        }
                    }
                }
                else
                { }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            // --
            return Json(new { InSession = AppConfig.IsMember, Action = action, Message = message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Order_GetPolicy(string key)
        {
            bool action = true;
            string message = "";
            string policyNo = "";
            string url = "";

            try
            {
                if (AppConfig.IsMember)
                {
                    // --
                    int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(key));
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var data = (from p in db.PolicyOrderMTIs join m in db.PolOrderMotorMTIs on p.PolOrderID equals m.PolOrderID where p.PolOrderID == polOrderID select new { p, m }).ToList();
                    foreach (var item in data)
                    {

                        string address = string.Format("{0}{1}{2}{3}{4}", item.p.Cont_HouseNo,
                            !string.IsNullOrEmpty(item.p.Cont_VillageName) ? " หมู่บ้าน" + item.p.Cont_VillageName : "",
                            !string.IsNullOrEmpty(item.p.Cont_VillageNo) ? " หมู่ " + item.p.Cont_VillageNo : "",
                            !string.IsNullOrEmpty(item.p.Cont_Lane) ? " ซ." + item.p.Cont_Lane : "",
                            !string.IsNullOrEmpty(item.p.Cont_Road) ? " ถ." + item.p.Cont_Road : ""
                            );

                        string jsonData = json_serializer.Serialize(new
                        {
                            ContractNumber = item.p.ContractNumber ?? "",// "A1000000002",
                            AgencyEmployee = item.p.AgencyEmployee, // "สมศรี รักเมืองไทย",
                            ContractDt = string.Format("{0}{1}", item.p.ContractDt.Year, item.p.ContractDt.ToString("MMdd")), // "20151123",
                            InsuredBranchCd = item.p.InsuredBranchCd, // "00001",
                            BirthDt = item.p.BirthDt != null ? string.Format("{0}{1}", Convert.ToDateTime(item.p.BirthDt).Year, Convert.ToDateTime(item.p.BirthDt).ToString("MMdd")) : "", // "19800306",
                            InsuredTitle = item.p.InsuredTitle ?? "", //  "นาย",
                            InsuredName = item.p.InsuredName ?? "", // "สมชาย",
                            InsuredSurname = item.p.InsuredSurname ?? "", // "รักเมืองไทย",
                            //Addr = item.p.Addr ?? "", // "21  ซ.ลาดพร้าว 1 ลาดพร้าว",
                            Addr = address,
                            SubDistrict = item.p.Cont_SubDistrict ?? "", //"ลาดพร้าว",
                            District = item.p.Cont_District ?? "", //"บางกะปิ",
                            Province = item.p.Cont_Province ?? "", //"กรุงเทพมหานคร",
                            PostalCode = item.p.Cont_PostalCode ?? "", // "10150",
                            OccupationDesc = item.p.OccupationDesc ?? "", // "",
                            MobilePhoneNumber = item.p.MobilePhoneNumber ?? "", // "0888888888",
                            PhoneNumber = item.p.PhoneNumber ?? "", // "",
                            OfficePhoneNumber = item.p.OfficePhoneNumber ?? "", // "",
                            EmailAddr = item.p.EmailAddr ?? "", // "test@gmail.com",
                            InsuredUniqueId = item.p.InsuredUniqueID ?? "", // "3410100738274",
                            ReceiptAddr = item.p.ReceiptAddr ?? "", // "21  ซ.ลาดพร้าว 1 ลาดพร้าว  10150",
                            LicensePlateType = item.m.LicensePlateType, // "general",
                            Registration = item.m.Registration, // "1กก 859",
                            RegisteredProvCd = item.m.RegisteredProvCd.ToString(), // "10",
                            EngineSerialNumber = item.m.EngineSerialNumber ?? "", // "",
                            Model = item.m.Model, // "CITY",
                            RegisteredYear = Convert.ToInt32(item.m.RegisteredYear), // 2008,
                            SeatingCapacity = Convert.ToInt32(item.m.SeatingCapacity), // 5,
                            Displacement = Convert.ToInt32(item.m.Displacement), // 1500,
                            GrossVehOrCombinedWeight = !string.IsNullOrEmpty(item.m.GrossVehOrCombinedWeight) ? Convert.ToInt32(item.m.GrossVehOrCombinedWeight) : 0, // 1035,
                            VehicleKey = item.m.VehicleKey ?? "",
                            Manufacturer = item.m.Manufacturer ?? "",
                            SaleCode = item.p.SaleCode, // "MT000022"
                            Note = item.p.JobType == '2' ? "K-CAR" : "Non K-CAR"
                        });

                        log.Info("Call MTIService.GetPolicyTableByJSONFormat - " + json_serializer.Serialize(new { PropId = item.m.MTPropId, JsonData = jsonData }));
                        MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
                        MTIService.MotorResponse motorResponse = mtiService.GetPolicyTableByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, item.m.MTPropId, false, jsonData);
                        log.Info("Response - " + json_serializer.Serialize(motorResponse));

                        if (!string.IsNullOrEmpty(item.m.CPPropId))
                        {
                            mtiService.GetPolicyTableByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, item.m.CPPropId, false, jsonData);
                        }

                        if (motorResponse.Success)
                        {
                            policyNo = motorResponse.PolicyNo;
                            url = motorResponse.Url;
                            message = motorResponse.Description;

                            log.Info("Update data in PolicyOrderMTI - " + json_serializer.Serialize(new { PolicyNo = motorResponse.PolicyNo }));
                            var policy = (from p in db.PolicyOrderMTIs where p.PolOrderID == polOrderID select p).Single();
                            policy.PolicyNo = motorResponse.PolicyNo;
                            db.SubmitChanges();
                        }
                        else
                        {
                            action = false;
                            message = motorResponse.Description;
                        }
                    }
                }
                else
                { }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            // --
            return Json(new
            {
                InSession = AppConfig.IsMember,
                Action = action,
                Message = message,
                PolicyNo = policyNo,
                Url = url
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public void Order_UploadFile()
        {

            int id = Convert.ToInt32(AppConfig.SetDecrypt(Request.Param("key").ToString()));
            string propId = Request.Param("propId").ToString();
            IFormFile postedFile = Request.Form.Files["Filedata"];
            DateTime dateNow = DateTime.Now;
            //int propId = Convert.ToInt32(Request.Param("PropId").ToString());

            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            //string propId = db.PolicyOrderMTIs.Where(c => c.PolOrderID == id).Single().PropId;
            string virtualDirectoryPath = $"/mqadocuments/PolicyOrder/{propId}/{dateNow.ToString("yyyy", new CultureInfo("en-US"))}/{dateNow.ToString("MM")}/{dateNow.ToString("dd")}";

            string serverPath = AppHttp.MapPath(virtualDirectoryPath);
            if (!Directory.Exists(virtualDirectoryPath))
            {
                Directory.CreateDirectory(serverPath);
            }

            string fileName = $"{Guid.NewGuid().ToString()}.{postedFile.FileName.Split('.')[1]}";
            string destinationPath = Path.Combine(serverPath, fileName);
            postedFile.SaveAs(destinationPath);
            // string[] dataFile = { file.FileName, path };
            db.FileResources.InsertOnSubmit(new FileResource
            {
                FilePath = $"{virtualDirectoryPath}/{fileName}",
                Description = postedFile.FileName,
                RefID = id,
                RefTable = "PolicyOrderMTI",
                RefName = ""
            });
            db.SubmitChanges();
            log.Info("Insert data in FileResource { FilePath: " + $"{virtualDirectoryPath}/{fileName}" + "}");
            HttpContext.Response.StatusCode = 200;

            //try
            //{
            //int id = Convert.ToInt32(AppConfig.SetDecrypt(Request.Param("key").ToString()));
            //IFormFile postedFile = Request.Form.Files["Filedata"];
            //// --
            //string dirName = DateTime.Now.ToString("yyyyMMddHHmmss") + AppConfig.UserID.ToString();
            //string filePath = "FileResource/OrderFiles/" + dirName + "/" + postedFile.FileName;
            //Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/OrderFiles/" + dirName));
            //postedFile.SaveAs(AppHttp.MapPath("~/" + filePath));
            //// --
            //using (LinqDataClassesDataContext db = new LinqDataClassesDataContext())
            //{
            //    db.FileResources.InsertOnSubmit(new FileResource
            //    {
            //        FilePath = filePath,
            //        Description = postedFile.FileName,
            //        RefID = id,
            //        RefTable = "PolicyOrderMTI",
            //        RefName = ""
            //    });
            //    db.SubmitChanges();
            //    log.Info("Insert data in FileResource { FilePath: " + filePath + "}");
            //}
            // --
            HttpContext.Response.StatusCode = 200;
            //}
            //catch {
            //    context.Response.StatusCode = 500;
            //}
        }

        [HttpPost]
        public JsonResult Order_GetFiles(string key)
        {
            int id = Convert.ToInt32(AppConfig.SetDecrypt(key));
            List<MTI_PolOrderFile> fileList = new List<MTI_PolOrderFile>();
            if (AppConfig.IsMember)
            {
                using (LinqDataClassesDataContext db = new LinqDataClassesDataContext())
                {
                    var qOrder = (from c in db.PolicyOrderMTIs where c.PolOrderID == id select c).ToList();
                    foreach (var item in qOrder)
                    {
                        if (!string.IsNullOrEmpty(item.FilePath))
                        {
                            string[] data = item.FilePath.Split('/');
                            fileList.Add(new MTI_PolOrderFile { FilePath = item.FilePath, FileName = data[data.Length - 1] });
                            db.FileResources.InsertOnSubmit(new FileResource
                            {
                                FilePath = item.FilePath,
                                Description = data[data.Length - 1],
                                RefID = id,
                                RefTable = "PolicyOrderMTI",
                                RefName = ""
                            });
                            item.FilePath = "";
                            db.SubmitChanges();
                        }
                    }
                    // --
                    var qResource = (from c in db.FileResources where c.RefID == id && c.RefTable == "PolicyOrderMTI" select new { c.FileID, c.FilePath, c.Description }).ToList();
                    foreach (var item in qResource)
                    {
                        fileList.Add(new MTI_PolOrderFile { FileKey = AppConfig.SetEncrypt(item.FileID.ToString()), FilePath = item.FilePath, FileName = item.Description });
                    }
                }
            }
            // --
            return Json(new { InSession = AppConfig.IsMember, Data = fileList }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Order_DeleteFile(string key)
        {
            bool action = true;
            string message = "";
            try
            {
                int id = Convert.ToInt32(AppConfig.SetDecrypt(key));
                if (AppConfig.IsMember)
                {
                    using (LinqDataClassesDataContext db = new LinqDataClassesDataContext())
                    {
                        var fileResource = (from c in db.FileResources where c.FileID == id && c.RefTable == "PolicyOrderMTI" select c).ToList();
                        foreach (var item in fileResource)
                        {
                            string pathDel = AppHttp.MapPath("~/" + item.FilePath);
                            if (System.IO.File.Exists(pathDel))
                            {
                                log.Info("Delete data in FileResource { FilePath: " + item.FilePath + "}");
                                System.IO.File.Delete(pathDel);
                                System.IO.Directory.Delete(Path.GetDirectoryName(pathDel));
                            }
                        }
                        db.FileResources.DeleteAllOnSubmit(fileResource);
                        db.SubmitChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                action = false;
                message = ex.Message;
                log.Info("Delete data in FileResource { ID: " + key + ", Error: " + message + "}");
            }
            // --

            // --
            return Json(new { InSession = AppConfig.IsMember, Action = action, Message = message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Order_SendMail(string id, string jobType, string docNo, string mailFrom, string mailTo, string mailSubject, string mailMessage)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsMember)
            {
                try
                {
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    string filePath = "";
                    if (jobType == "2")
                    {
                        filePath = string.Format("{0}{1}.pdf", Path.GetTempPath(), docNo);
                        System.IO.File.WriteAllBytes(filePath, MuangThai.Web.Reports.ReportEngine.ApplicationKCar(id));
                    }
                    else
                    {
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
                        var data = (from m in db.PolOrderMotorMTIs where m.PolOrderID == polOrderID select new { m.Manufacturer, m.Model, m.RegisteredYear }).FirstOrDefault();

                        filePath = string.Format("{0}{1}.pdf", Path.GetTempPath(), docNo);
                        System.IO.File.WriteAllBytes(filePath, MuangThai.Web.Reports.ReportEngine.Quotation("", data.Manufacturer, "", data.Model, data.RegisteredYear, docNo));
                        db.Dispose();
                    }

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

        [HttpGet]
        public JsonResult Order_GetDetail(string packid)
        {
            try
            {
                int packID = Convert.ToInt32(AppConfig.SetDecrypt(packid));
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                var packageList = from p1 in db.PolOrderMotors
                                  join p2 in db.PolicyOrders on p1.PolOrderID equals p2.PolOrderID
                                  join m in (
                                    from c1 in db.CarBrandModels join c2 in db.CarBrands on c1.CarBrandID equals c2.CarBrandID select new { c1.CarModelID, c1.CarModelName, c2.CarBrandName }
                                    )
                                  on p1.CarModelID equals m.CarModelID into leftjoin
                                  from lj in leftjoin.DefaultIfEmpty()
                                  where p2.BrokerID == AppConfig.BrokerID && p1.PolOrderID == packID

                                  select new
                                  {
                                      p1.PolOrderID,
                                      p2.CustName,
                                      p2.Phone,
                                      CarBrandName = lj != null ? lj.CarBrandName : "",
                                      CarModelName = lj != null ? lj.CarModelName : "",
                                      p1.CarYear,
                                      InsureName = p2.Insure.Prefix + " " + p2.Insure.Name,
                                      InsureLogo = p2.Insure.LogoPath ?? "",
                                      PolTypeName = p2.PolicyType.PolTypeName,
                                      PolTypeAlias = p2.PolicyType.PolTypeAlias,
                                      p1.Mt_ThirdBodilyPers,
                                      p1.Mt_ThirdBodilyAccid,
                                      p1.Mt_ThirdCtpl,
                                      p1.Mt_ThirdAmtDeduc,
                                      p2.SumInsureMin,
                                      p2.SumInsureMax,
                                      p1.Mt_OwnDamage,
                                      p1.Mt_OwnAmtDeduc,
                                      p1.Mt_Flood,
                                      p1.Mt_FireTheft,
                                      p1.Mt_Terrorism,
                                      p1.Mt_Accessories,
                                      p1.Mt_RenovType,
                                      p1.Mt_BodilyDrivCount,
                                      p1.Mt_BodilyDrivCover,
                                      p1.Mt_BodilyPassCount,
                                      p1.Mt_BodilyPassCover,
                                      p1.Mt_TempDrivPers,
                                      p1.Mt_TempDrivCover,
                                      p1.Mt_TempPassPers,
                                      p1.Mt_TempPassCover,
                                      p1.Mt_MedicalPers,
                                      p1.Mt_MedicalBaht,
                                      p1.Mt_MedicalPassPers,
                                      p1.Mt_MedicalPassBaht,
                                      p1.Mt_BailBondIns,
                                      p1.Mt_PremNet,
                                      p1.Mt_PremStm,
                                      p2.Discount,
                                      p2.DiscType,
                                      p2.Giveaway
                                  };

                decimal decimalValue;
                var data = from p in packageList.ToList()
                           select new
                           {
                               p.PolOrderID,
                               PackageKey = AppConfig.SetEncrypt(p.PolOrderID.ToString()),
                               p.CustName,
                               p.Phone,
                               p.CarBrandName,
                               p.CarModelName,
                               p.CarYear,
                               p.InsureName,
                               InsureLogo = p.InsureLogo != "" ? string.Format("{0}/{1}", AppConfig.AdminURL, p.InsureLogo) : "",
                               p.PolTypeAlias,
                               p.PolTypeName,
                               SumInsureMin = p.SumInsureMin.ToString("#,##0"),
                               SumInsureMax = p.SumInsureMax > 0 ? p.SumInsureMax.ToString("#,##0") : "",
                               ThirdAmtDeduc = p.Mt_ThirdAmtDeduc.ToString("#,##0"),
                               ThirdBodilyPers = p.Mt_ThirdBodilyPers.ToString("#,##0"),
                               ThirdBodilyAccid = p.Mt_ThirdBodilyAccid.ToString("#,##0"),
                               ThirdCtpl = p.Mt_ThirdCtpl.ToString("#,##0"),
                               OwnDamage = Decimal.TryParse(p.Mt_OwnDamage, out decimalValue) ? Convert.ToDecimal(p.Mt_OwnDamage).ToString("#,##0") : p.Mt_OwnDamage,
                               OwnAmtDeduc = Decimal.TryParse(p.Mt_OwnAmtDeduc, out decimalValue) ? Convert.ToDecimal(p.Mt_OwnAmtDeduc).ToString("#,##0") : p.Mt_OwnAmtDeduc,
                               Flood = Decimal.TryParse(p.Mt_Flood, out decimalValue) ? Convert.ToDecimal(p.Mt_Flood).ToString("#,##0") : p.Mt_Flood,
                               FireTheft = Decimal.TryParse(p.Mt_FireTheft, out decimalValue) ? Convert.ToDecimal(p.Mt_FireTheft).ToString("#,##0") : p.Mt_FireTheft,
                               Terrorism = Decimal.TryParse(p.Mt_Terrorism, out decimalValue) ? Convert.ToDecimal(p.Mt_Terrorism).ToString("#,##0") : p.Mt_Terrorism,
                               Accessories = Decimal.TryParse(p.Mt_Accessories, out decimalValue) ? Convert.ToDecimal(p.Mt_Accessories).ToString("#,##0") : p.Mt_Accessories,
                               BodilyDrivCount = p.Mt_BodilyDrivCount.ToString("#,##0"),
                               BodilyDrivCover = p.Mt_BodilyDrivCover.ToString("#,##0"),
                               BodilyPassCount = p.Mt_BodilyPassCount.ToString("#,##0"),
                               BodilyPassCover = p.Mt_BodilyPassCover.ToString("#,##0"),
                               TempDrivPers = p.Mt_TempDrivPers.ToString("#,##0"),
                               TempDrivCover = p.Mt_TempDrivCover.ToString("#,##0"),
                               TempPassPers = p.Mt_TempPassPers.ToString("#,##0"),
                               TempPassCover = p.Mt_TempPassCover.ToString("#,##0"),
                               MedicalPers = p.Mt_MedicalPers.ToString("#,##0"),
                               MedicalBaht = p.Mt_MedicalBaht.ToString("#,##0"),
                               MedicalPassPers = p.Mt_MedicalPassPers.ToString("#,##0"),
                               MedicalPassBaht = p.Mt_MedicalPassBaht.ToString("#,##0"),
                               BailBondIns = p.Mt_BailBondIns.ToString("#,##0"),
                               RenovType = p.Mt_RenovType == '2' ? "ห้าง" : "อู่",
                               PremStm = SetPremStm(p.DiscType, p.Discount, p.Mt_PremNet, p.Mt_PremStm),
                               Discount = p.Discount.ToString("#,##0"),
                               DiscType = p.DiscType == 'P' ? "%" : "บาท",
                               Giveaway = string.IsNullOrEmpty(p.Giveaway) ? "" : "ของแถม " + p.Giveaway
                           };

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult OrderDetail()
        {
            if (AppConfig.IsMember)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpGet]
        public JsonResult OrderDetail_GetData(string id = "")
        {
            if (AppConfig.IsMember)
            {
                MTI_PolOrder model = new MTI_PolOrder();
                int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                var data = from c in db.PolicyOrderMTIs where c.PolOrderID == polOrderID select c;
                foreach (var item in data)
                {
                    model.JobType = item.JobType;
                    model.CampaignCode = item.CampaignCode;
                    model.LoanNumber = item.LoanNumber;
                    model.AgentNo = item.AgentNo;
                    model.PolicyStatus = item.PolicyStatus;
                    model.PreviousPolicyNumber = item.PreviousPolicyNumber;
                    model.Renewyr = item.Renewyr;
                    model.SaleCode = item.SaleCode;
                    model.AgencyEmployee = item.AgencyEmployee;
                    model.RemarkText = item.RemarkText;
                    model.InsuredType = item.InsuredType;
                    model.InsuredBranchCd = item.InsuredBranchCd;
                    model.InsuredBranchName = item.InsuredBranchName;
                    model.InsuredUniqueID = item.InsuredUniqueID;
                    model.InsuredUniqueExpDate = item.InsuredUniqueExpDate != null ? Convert.ToDateTime(item.InsuredUniqueExpDate).ToString("dd/MM/yyyy") : "";
                    model.BirthDt = item.BirthDt != null ? Convert.ToDateTime(item.BirthDt).ToString("dd/MM/yyyy") : "";
                    model.Age = item.Age;
                    model.NationalityID = item.NationalityID;
                    model.Gender = item.Gender;
                    model.InsuredTitle = item.InsuredTitle;
                    model.InsuredName = item.InsuredName;
                    model.InsuredSurname = item.InsuredSurname;
                    model.Addr = item.Addr;
                    model.HouseNo = item.HouseNo;
                    model.VillageName = item.VillageName;
                    model.VillageNo = item.VillageNo;
                    model.Lane = item.Lane;
                    model.Road = item.Road;
                    model.SubDistrict = item.SubDistrict;
                    model.District = item.District;
                    model.Province = item.Province;
                    model.PostalCode = item.PostalCode;
                    model.MobilePhoneNumber = item.MobilePhoneNumber;
                    model.PhoneNumber = item.PhoneNumber;
                    model.OfficePhoneNumber = item.OfficePhoneNumber;
                    model.EmailAddr = item.EmailAddr ?? "";
                    model.Cont_HouseNo = item.Cont_HouseNo;
                    model.Cont_VillageName = item.Cont_VillageName;
                    model.Cont_VillageNo = item.Cont_VillageNo;
                    model.Cont_Lane = item.Cont_Lane;
                    model.Cont_Road = item.Cont_Road;
                    model.Cont_SubDistrict = item.Cont_SubDistrict;
                    model.Cont_District = item.Cont_District;
                    model.Cont_Province = item.Cont_Province;
                    model.Cont_PostalCode = item.Cont_PostalCode;
                    model.Cont_MobilePhone = item.Cont_MobilePhone;
                    model.Cont_PhoneNumber = item.Cont_PhoneNumber;
                    model.Cont_OfficePhone = item.Cont_OfficePhone;
                    model.Cont_EmailAddr = item.Cont_EmailAddr ?? "";
                    model.Work_CompName = item.Work_CompName;
                    model.Work_HouseNo = item.Work_HouseNo;
                    model.Work_Floor = item.Work_Floor;
                    model.Work_Building = item.Work_Building;
                    model.Work_Lane = item.Work_Lane;
                    model.Work_Road = item.Work_Road;
                    model.Work_SubDistrict = item.Work_SubDistrict;
                    model.Work_District = item.Work_District;
                    model.Work_Province = item.Work_Province;
                    model.Work_PostalCode = item.Work_PostalCode;
                    model.OccupationID = item.OccupationID;
                    model.OccupationName = item.OccupationName;
                    model.OccupationDesc = item.OccupationDesc;
                    model.IncomePerMonth = item.IncomePerMonth ?? "";
                    model.ReceiptName = item.ReceiptName;
                    model.ReceiptAddr = item.ReceiptAddr;
                    model.Beneficiaries = item.Beneficiaries;
                    model.TypeSendImage = item.TypeSendImage ?? "";
                    model.SendImageDate = item.SendImageDate != null ? Convert.ToDateTime(item.SendImageDate).ToString("dd/MM/yyyy") : "";
                    model.ContactTime = item.ContactTime ?? "";
                    model.CarInspectionName = item.CarInspectionName ?? "";
                    model.CarInspectionContract = item.CarInspectionContract ?? "";
                    model.OrderStatus = item.OrderStatus.ToString();
                    model.IsAccept = item.IsAccept ? "Y" : "N";
                    model.IsEdit = item.ContractDt == DateTime.Today;
                    model.IsEsanCampaign = AppConfig.IsEsanCampaign(item.CampaignCode);

                    var dataMotor = (from c in db.PolOrderMotorMTIs where c.PolOrderID == polOrderID select c).Single();
                    model.BuyCompulsory = dataMotor.BuyCompulsory;
                    model.CPNetPrem = dataMotor.CPNetPrem.ToString();
                    model.CPEffectiveDt = dataMotor.CPEffectiveDt != null ? Convert.ToDateTime(dataMotor.CPEffectiveDt).ToString("dd/MM/yyyy") : "";
                    model.CPExpirationDt = dataMotor.CPExpirationDt != null ? Convert.ToDateTime(dataMotor.CPExpirationDt).ToString("dd/MM/yyyy") : "";
                    model.NetPremTotal = dataMotor.BuyCompulsory ? item.CurrentTermAmt + dataMotor.CPNetPrem : (decimal)0.00;
                    model.Manufacturer = dataMotor.Manufacturer;
                    model.Model = dataMotor.Model;
                    model.RegisteredYear = dataMotor.RegisteredYear;
                    model.PolicyTypeCd = dataMotor.PolicyTypeCd;
                    model.RateGroup = dataMotor.RateGroup;
                    model.RateGroupName = AppConfig.RateGroupName(dataMotor.RateGroup);
                    model.WorkShop = dataMotor.WorkShop;
                    model.SeatingCapacity = dataMotor.SeatingCapacity;
                    model.Displacement = dataMotor.Displacement;
                    model.GrossVehOrCombinedWeight = dataMotor.GrossVehOrCombinedWeight;
                    model.ChassisSerialNumber = dataMotor.ChassisSerialNumber;
                    model.EngineSerialNumber = dataMotor.EngineSerialNumber;
                    model.LicensePlateType = dataMotor.LicensePlateType;
                    model.Registration = dataMotor.Registration;
                    model.PrvId = dataMotor.PrvId;
                    model.RegisteredProvCd = dataMotor.RegisteredProvCd;
                    model.EffectiveDt = item.EffectiveDt != null ? Convert.ToDateTime(item.EffectiveDt).ToString("dd/MM/yyyy") : "";
                    model.ExpirationDt = item.ExpirationDt != null ? Convert.ToDateTime(item.ExpirationDt).ToString("dd/MM/yyyy") : "";
                    model.OptionValueDesc = dataMotor.OptionValueDesc;
                    model.CurrentTermAmt = item.CurrentTermAmt.ToString();
                    model.QNumPremium = item.QNumPremium;
                    //model.Deduct = dataMotor.Deduct.ToString();
                    model.Deduct = item.CampaignCode == "KMTP5" ? dataMotor.Deduct != 0 ? dataMotor.Deduct.ToString() : "2000" : dataMotor.Deduct.ToString();
                    model.SumInsured = dataMotor.SumInsured.ToString();
                    model.Driver1_InsuredTitle = dataMotor.Driver1_InsuredTitle;
                    model.Driver1_InsuredName = dataMotor.Driver1_InsuredName;
                    model.Driver1_InsuredSurname = dataMotor.Driver1_InsuredSurname;
                    model.Driver1_BirthDt = dataMotor.Driver1_BirthDt != null ? Convert.ToDateTime(dataMotor.Driver1_BirthDt).ToString("dd/MM/yyyy") : "";
                    model.Driver1_Age = dataMotor.Driver1_Age;
                    model.Driver1_InsuredUniqueID = dataMotor.Driver1_InsuredUniqueID;
                    model.Driver1_LicenseNumber = dataMotor.Driver1_LicenseNumber;
                    model.Driver1_Addr = dataMotor.Driver1_Addr;
                    model.Driver1_SubDistrict = dataMotor.Driver1_SubDistrict;
                    model.Driver1_District = dataMotor.Driver1_District;
                    model.Driver1_Province = dataMotor.Driver1_Province;
                    model.Driver1_PostalCode = dataMotor.Driver1_PostalCode;
                    model.Driver1_OccupationID = dataMotor.Driver1_OccupationID;
                    model.Driver1_OccupationName = dataMotor.Driver1_OccupationName;
                    model.Driver1_MobilePhoneNumber = dataMotor.Driver1_MobilePhoneNumber;
                    model.Driver1_PhoneNumber = dataMotor.Driver1_PhoneNumber;
                    model.Driver1_OfficePhoneNumber = dataMotor.Driver1_OfficePhoneNumber;
                    model.Driver1_Email = dataMotor.Driver1_Email ?? "";
                    model.Driver2_InsuredTitle = dataMotor.Driver2_InsuredTitle;
                    model.Driver2_InsuredName = dataMotor.Driver2_InsuredName;
                    model.Driver2_InsuredSurname = dataMotor.Driver2_InsuredSurname;
                    model.Driver2_BirthDt = dataMotor.Driver2_BirthDt != null ? Convert.ToDateTime(dataMotor.Driver2_BirthDt).ToString("dd/MM/yyyy") : "";
                    model.Driver2_Age = dataMotor.Driver2_Age;
                    model.Driver2_InsuredUniqueID = dataMotor.Driver2_InsuredUniqueID;
                    model.Driver2_LicenseNumber = dataMotor.Driver2_LicenseNumber;
                    model.Driver2_Addr = dataMotor.Driver2_Addr;
                    model.Driver2_SubDistrict = dataMotor.Driver2_SubDistrict;
                    model.Driver2_District = dataMotor.Driver2_District;
                    model.Driver2_Province = dataMotor.Driver2_Province;
                    model.Driver2_PostalCode = dataMotor.Driver2_PostalCode;
                    model.Driver2_OccupationID = dataMotor.Driver2_OccupationID;
                    model.Driver2_OccupationName = dataMotor.Driver2_OccupationName;
                    model.Driver2_MobilePhoneNumber = dataMotor.Driver2_MobilePhoneNumber;
                    model.Driver2_PhoneNumber = dataMotor.Driver2_PhoneNumber;
                    model.Driver2_OfficePhoneNumber = dataMotor.Driver2_OfficePhoneNumber;
                    model.Driver2_Email = dataMotor.Driver2_Email ?? "";
                }

                return Json(model, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult OrderDetail_Submit(string id, MTI_PolOrder model)
        {
            bool action = true;
            string message = "";
            // --
            if (AppConfig.IsMember)
            {
                try
                {
                    string phoneValidationMessage = GetPhoneValidationMessage(model);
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
                    else if (Regex.IsMatch(model.Registration, AppConfig.RegistrationPattern))
                    {
                        JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        DateTime dateNow = DateTime.Now;

                        int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
                        //using (TransactionScope trans = new TransactionScope())
                        //{
                        var data = (from c in db.PolicyOrderMTIs where c.PolOrderID == polOrderID select c).Single();
                        var motor = (from c in db.PolOrderMotorMTIs where c.PolOrderID == polOrderID select c).Single();
                        bool canEditOrder = data.ContractDt.Date == DateTime.Today;
                        decimal confirmedCpNetPrem = motor.CPNetPrem;
                        if (canEditOrder && motor.BuyCompulsory)
                        {
                            string cpDateValidationMessage = GetCompulsoryCoverageDateValidationMessage(model, true);
                            if (!string.IsNullOrEmpty(cpDateValidationMessage))
                            {
                                action = false;
                                message = cpDateValidationMessage;
                                return Json(new { Action = action, Message = message }, JsonRequestBehavior.AllowGet);
                            }

                            DateTime cpEff;
                            DateTime cpExp;
                            if (!MTICompulsoryCoverageService.TryParseUiDate(model.CPEffectiveDt, out cpEff) ||
                                !MTICompulsoryCoverageService.TryParseUiDate(model.CPExpirationDt, out cpExp))
                            {
                                action = false;
                                message = "รูปแบบวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ. ไม่ถูกต้อง";
                                return Json(new { Action = action, Message = message }, JsonRequestBehavior.AllowGet);
                            }

                            var cpPremiumResult = MTICompulsoryCoverageService.GetCompulsoryPremium(motor.RateGroup, cpEff, cpExp);
                            if (!cpPremiumResult.Success)
                            {
                                action = false;
                                message = cpPremiumResult.Message;
                                return Json(new { Action = action, Message = message }, JsonRequestBehavior.AllowGet);
                            }
                            confirmedCpNetPrem = cpPremiumResult.NetPremium;
                        }

                        data.PolicyStatus = model.PolicyStatus;
                        data.PreviousPolicyNumber = model.PreviousPolicyNumber;
                        data.Renewyr = model.Renewyr;
                        data.SaleCode = model.SaleCode;
                        data.AgencyEmployee = model.AgencyEmployee;
                        data.RemarkText = model.RemarkText;
                        data.LoanNumber = model.LoanNumber ?? "";
                        data.InsuredType = model.InsuredType;
                        data.InsuredBranchCd = model.InsuredBranchCd;
                        data.InsuredBranchName = model.InsuredBranchName;
                        data.InsuredUniqueID = model.InsuredUniqueID;
                        data.InsuredUniqueExpDate = !string.IsNullOrEmpty(model.InsuredUniqueExpDate) ? (Nullable<DateTime>)Convert.ToDateTime(model.InsuredUniqueExpDate) : null;
                        data.BirthDt = !string.IsNullOrEmpty(model.BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.BirthDt) : null;
                        data.Age = model.Age;
                        data.NationalityID = model.NationalityID;
                        data.NationalityName = model.NationalityName;
                        data.Gender = model.Gender;
                        data.InsuredTitle = model.InsuredTitle;
                        data.InsuredName = model.InsuredName;
                        data.InsuredSurname = model.InsuredSurname;
                        data.Addr = model.Addr;
                        data.HouseNo = model.HouseNo;
                        data.VillageName = model.VillageName;
                        data.VillageNo = model.VillageNo;
                        data.Lane = model.Lane;
                        data.Road = model.Road;
                        data.SubDistrict = model.SubDistrict;
                        data.District = model.District;
                        data.Province = model.Province;
                        data.PostalCode = model.PostalCode;
                        data.MobilePhoneNumber = model.MobilePhoneNumber;
                        data.PhoneNumber = model.PhoneNumber ?? "";
                        data.OfficePhoneNumber = model.OfficePhoneNumber;
                        data.EmailAddr = model.EmailAddr ?? "";
                        data.Cont_HouseNo = model.Cont_HouseNo;
                        data.Cont_VillageName = model.Cont_VillageName;
                        data.Cont_VillageNo = model.Cont_VillageNo;
                        data.Cont_Lane = model.Cont_Lane;
                        data.Cont_Road = model.Cont_Road;
                        data.Cont_SubDistrict = model.Cont_SubDistrict;
                        data.Cont_District = model.Cont_District;
                        data.Cont_Province = model.Cont_Province;
                        data.Cont_PostalCode = model.Cont_PostalCode;
                        data.Cont_MobilePhone = model.Cont_MobilePhone ?? "";
                        data.Cont_PhoneNumber = model.Cont_PhoneNumber;
                        data.Cont_OfficePhone = model.Cont_OfficePhone;
                        data.Cont_EmailAddr = model.Cont_EmailAddr ?? "";
                        data.Work_CompName = model.Work_CompName;
                        data.Work_HouseNo = model.Work_HouseNo;
                        data.Work_Floor = model.Work_Floor;
                        data.Work_Building = model.Work_Building;
                        data.Work_Lane = model.Work_Lane;
                        data.Work_Road = model.Work_Road;
                        data.Work_SubDistrict = model.Work_SubDistrict;
                        data.Work_District = model.Work_District;
                        data.Work_Province = model.Work_Province;
                        data.Work_PostalCode = model.Work_PostalCode;
                        data.OccupationID = model.OccupationID;
                        data.OccupationName = model.OccupationName;
                        data.OccupationDesc = model.OccupationDesc;
                        data.ReceiptName = model.ReceiptName;
                        data.ReceiptAddr = model.ReceiptAddr;
                        data.Beneficiaries = model.Beneficiaries;
                        data.EffectiveDt = !string.IsNullOrEmpty(model.EffectiveDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.EffectiveDt) : null;
                        data.ExpirationDt = !string.IsNullOrEmpty(model.ExpirationDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.ExpirationDt) : null;
                        data.QNumPremium = model.QNumPremium;
                        data.TypeSendImage = model.TypeSendImage ?? "";
                        data.SendImageDate = model.TypeSendImage == "1" ? !string.IsNullOrEmpty(model.SendImageDate) ? (Nullable<DateTime>)Convert.ToDateTime(model.SendImageDate) : null : null;
                        data.ContactTime = model.TypeSendImage == "1" ? model.ContactTime ?? "" : "";
                        data.CarInspectionName = model.CarInspectionName ?? "";
                        data.CarInspectionContract = model.CarInspectionContract ?? "";
                        data.IsAccept = model.IsAccept == "Y";
                        //log.Info("Update PolicyOrderMTI - " + json_serializer.Serialize(data));

                        // --
                        if (canEditOrder)
                        {
                            if (motor.BuyCompulsory)
                            {
                                motor.CPEffectiveDt = !string.IsNullOrEmpty(model.CPEffectiveDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.CPEffectiveDt) : null;
                                motor.CPExpirationDt = !string.IsNullOrEmpty(model.CPExpirationDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.CPExpirationDt) : null;
                                motor.CPNetPrem = confirmedCpNetPrem;
                            }
                            else
                            {
                                motor.CPEffectiveDt = null;
                                motor.CPExpirationDt = null;
                            }
                        }
                        motor.SeatingCapacity = model.SeatingCapacity;
                        motor.Displacement = model.Displacement;
                        motor.GrossVehOrCombinedWeight = model.GrossVehOrCombinedWeight;
                        motor.ChassisSerialNumber = model.ChassisSerialNumber;
                        motor.EngineSerialNumber = model.EngineSerialNumber;
                        motor.LicensePlateType = model.LicensePlateType;
                        motor.Registration = model.Registration;
                        motor.PrvId = model.PrvId;
                        motor.RegisteredProvCd = model.RegisteredProvCd;
                        motor.OptionValueDesc = model.OptionValueDesc;
                        motor.Driver1_InsuredTitle = model.Driver1_InsuredTitle;
                        motor.Driver1_InsuredName = model.Driver1_InsuredName;
                        motor.Driver1_InsuredSurname = model.Driver1_InsuredSurname;
                        motor.Driver1_BirthDt = !string.IsNullOrEmpty(model.Driver1_BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.Driver1_BirthDt) : null;
                        motor.Driver1_Age = model.Driver1_Age;
                        motor.Driver1_InsuredUniqueID = model.Driver1_InsuredUniqueID;
                        motor.Driver1_LicenseNumber = model.Driver1_LicenseNumber;
                        motor.Driver1_Addr = model.Driver1_Addr;
                        motor.Driver1_SubDistrict = model.Driver1_SubDistrict;
                        motor.Driver1_District = model.Driver1_District;
                        motor.Driver1_Province = model.Driver1_Province;
                        motor.Driver1_PostalCode = model.Driver1_PostalCode;
                        motor.Driver1_OccupationID = model.Driver1_OccupationID;
                        motor.Driver1_OccupationName = model.Driver1_OccupationName;
                        motor.Driver1_MobilePhoneNumber = model.Driver1_MobilePhoneNumber;
                        motor.Driver1_PhoneNumber = model.Driver1_PhoneNumber;
                        motor.Driver1_OfficePhoneNumber = model.Driver1_OfficePhoneNumber;
                        motor.Driver1_Email = model.Driver1_Email ?? "";
                        motor.Driver2_InsuredTitle = model.Driver2_InsuredTitle;
                        motor.Driver2_InsuredName = model.Driver2_InsuredName;
                        motor.Driver2_InsuredSurname = model.Driver2_InsuredSurname;
                        motor.Driver2_BirthDt = !string.IsNullOrEmpty(model.Driver2_BirthDt) ? (Nullable<DateTime>)Convert.ToDateTime(model.Driver2_BirthDt) : null;
                        motor.Driver2_Age = model.Driver2_Age;
                        motor.Driver2_InsuredUniqueID = model.Driver2_InsuredUniqueID;
                        motor.Driver2_LicenseNumber = model.Driver2_LicenseNumber;
                        motor.Driver2_Addr = model.Driver2_Addr;
                        motor.Driver2_SubDistrict = model.Driver2_SubDistrict;
                        motor.Driver2_District = model.Driver2_District;
                        motor.Driver2_Province = model.Driver2_Province;
                        motor.Driver2_PostalCode = model.Driver2_PostalCode;
                        motor.Driver2_OccupationID = model.Driver2_OccupationID;
                        motor.Driver2_OccupationName = model.Driver2_OccupationName;
                        motor.Driver2_MobilePhoneNumber = model.Driver2_MobilePhoneNumber;
                        motor.Driver2_PhoneNumber = model.Driver2_PhoneNumber;
                        motor.Driver2_OfficePhoneNumber = model.Driver2_OfficePhoneNumber;
                        motor.Driver2_Email = model.Driver2_Email ?? "";
                        //log.Info("Update PolOrderMotorMTI - " + json_serializer.Serialize(motor));
                        // --
                        db.SubmitChanges();
                        //trans.Complete();
                        //}

                        // --
                        MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();

                        string address = string.Format("{0}{1}{2}{3}{4}", model.Cont_HouseNo,
                                !string.IsNullOrEmpty(model.Cont_VillageName) ? " หมู่บ้าน" + model.Cont_VillageName : "",
                                !string.IsNullOrEmpty(model.Cont_VillageNo) ? " หมู่ " + model.Cont_VillageNo : "",
                                !string.IsNullOrEmpty(model.Cont_Lane) ? " ซ." + model.Cont_Lane : "",
                                !string.IsNullOrEmpty(model.Cont_Road) ? " ถ." + model.Cont_Road : ""
                                );

                        string jsonData = json_serializer.Serialize(new
                        {
                            ContractNumber = data.PropId,// "A1000000002",
                            AgencyEmployee = model.AgencyEmployee, // "สมศรี รักเมืองไทย",
                            ContractDt = string.Format("{0}{1}", data.ContractDt.Date.Year, data.ContractDt.Date.ToString("MMdd")), // "20151123",
                            InsuredBranchCd = model.InsuredBranchCd, // "00001",
                            BirthDt = model.BirthDt != null ? string.Format("{0}{1}", Convert.ToDateTime(model.BirthDt).Year, Convert.ToDateTime(model.BirthDt).ToString("MMdd")) : "", // "19800306",
                            InsuredTitle = model.InsuredTitle ?? "", //  "นาย",
                            InsuredName = model.InsuredName ?? "", // "สมชาย",
                            InsuredSurname = model.InsuredSurname ?? "", // "รักเมืองไทย",
                            // InsuredNation = model.NationalityID ?? "",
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
                            Model = model.Model, // "CITY",
                            RegisteredYear = Convert.ToInt32(motor.RegisteredYear), // 2008,
                            SeatingCapacity = Convert.ToInt32(model.SeatingCapacity), // 5,
                            Displacement = Convert.ToInt32(model.Displacement), // 1500,
                            GrossVehOrCombinedWeight = !string.IsNullOrEmpty(model.GrossVehOrCombinedWeight) ? Convert.ToInt32(model.GrossVehOrCombinedWeight) : 0, // 1035,
                            VehicleKey = motor.VehicleKey ?? "",
                            Manufacturer = motor.Manufacturer ?? "",
                            SaleCode = model.SaleCode, // "MT000022"
                            LoanNo = model.LoanNumber ?? "",
                            Note = model.JobType == '2' ? "K-CAR" : "Non K-CAR"
                        });

                        log.Info("Call MTIService.GetPolicyTableByJSONFormat - " + json_serializer.Serialize(new { PropId = motor.MTPropId, JsonData = jsonData }));
                        MTIService.MotorResponse motorResponse = mtiService.GetPolicyTableByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, motor.MTPropId, false, jsonData);
                        if (motor.BuyCompulsory)
                        {
                            MTIService.MotorResponse compulsoryResponse = mtiService.GetPolicyTableByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, motor.CPPropId, false, jsonData);
                            log.Info("Response - " + json_serializer.Serialize(compulsoryResponse));
                        }
                    }
                    else
                    {
                        action = false;
                        message = "รูปแบบทะเบียนรถที่ถูกต้อง ควรเว้นวรรคตัวอย่างเช่น\n กก 8888, 1ก 8888, 1กก 8888 เป็นต้น";
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex.Message);
                    action = false;
                    message = ex.Message;
                }

                // --
                return Json(new { Action = action, Message = message }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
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

        [HttpPost]
        public JsonResult OrderDetail_GetCompulsoryPremium(string id, string effectiveDt, string expirationDt)
        {
            if (!AppConfig.IsMember)
            {
                return Json(new { InSession = false, Action = false, Message = "" }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                int polOrderID = Convert.ToInt32(AppConfig.SetDecrypt(id));
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var motor = (from c in db.PolOrderMotorMTIs where c.PolOrderID == polOrderID select c).SingleOrDefault();
                if (motor == null || !motor.BuyCompulsory)
                {
                    return Json(new { InSession = true, Action = false, Message = "ไม่พบรายการซื้อ พ.ร.บ." }, JsonRequestBehavior.AllowGet);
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

                var result = MTICompulsoryCoverageService.GetCompulsoryPremium(motor.RateGroup, eff, exp);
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
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { InSession = true, Action = false, Message = "เกิดข้อผิดพลาดขณะคำนวณเบี้ย พ.ร.บ." }, JsonRequestBehavior.AllowGet);
            }
        }

        private static string GetCompulsoryCoverageDateValidationMessage(MTI_PolOrder model, bool requireCompulsory = false)
        {
            if (model == null || (!model.BuyCompulsory && !requireCompulsory))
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

        private string SetPremStm(char discType, decimal discount, decimal premNet, decimal premStm)
        {
            decimal value = premStm;
            if (discount > 0)
            {
                if (discType == 'P')
                    value -= (premNet * discount) / 100;
                else
                    value -= discount;
            }
            return Math.Ceiling(value).ToString("#,##0.##");
        }

        public ActionResult Quotation()
        {
            if (AppConfig.IsMember)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public JsonResult Quotation_GetData(string textSearch, string startDate, string endDate, int pageSize, int pageNumber)
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var data = from c in db.QuotationHeadMTIs
                               join a in (
                                   from a1 in db.Agents
                                   join a2 in db.AgentGroups on a1.AgentGroupID equals a2.AgentGroupID into leftjoin1
                                   from lj1 in leftjoin1.DefaultIfEmpty()
                                   select new { a1.AgentID, a1.EmployeeCode, lj1.AgentGroupName }
                               ) on c.AgentID equals a.AgentID into leftjoin
                               from lj in leftjoin.DefaultIfEmpty()
                               where c.JobType == '1'
                               orderby c.QuotID descending
                               select new
                               {
                                   c.AgentID,
                                   AgentGroupName = lj.AgentGroupName ?? "",
                                   EmployeeCode = lj.EmployeeCode ?? "",
                                   c.QuotID,
                                   c.QuotationNo,
                                   c.QuotationDate,
                                   c.CarBrand,
                                   c.CarBrandName,
                                   c.CarModel,
                                   c.CarModelName,
                                   c.CarYear,
                                   c.EngineSize,
                                   c.CarProv,
                                   c.DoorSize,
                                   c.Transmission,
                                   c.FuelType,
                                   //VehicleCode = db.QuotationDetailMTIs.Where(m => m.QuotID == c.QuotID).Select(c=>c.VehicleCode).FirstOrDefault(),
                                   Package = db.QuotationDetailMTIs.Where(m => m.QuotID == c.QuotID).Select(m => m.VehicleKey + "_" + m.CampaignCode + "_" + m.PackageCode).ToList()
                               };

                    if (AppConfig.UserStatus != '1')
                    {
                        DateTime dateStart = DateTime.Today.AddDays(-30);
                        DateTime dateEnd = DateTime.Today;

                        if (!string.IsNullOrEmpty(startDate))
                        {
                            dateStart = Convert.ToDateTime(startDate);
                        }
                        if (!string.IsNullOrEmpty(endDate))
                        {
                            dateEnd = Convert.ToDateTime(endDate);
                        }
                        data = data.Where(c => c.AgentID == AppConfig.AgentID && c.QuotationDate >= dateStart && c.QuotationDate <= dateEnd);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(startDate))
                        {
                            DateTime dateStart = Convert.ToDateTime(startDate);
                            data = data.Where(c => c.QuotationDate >= dateStart);
                        }
                        if (!string.IsNullOrEmpty(endDate))
                        {
                            DateTime dateEnd = Convert.ToDateTime(endDate);
                            data = data.Where(c => c.QuotationDate <= dateEnd);
                        }
                    }

                    if (!string.IsNullOrEmpty(textSearch))
                    {
                        data = data.Where(c => c.QuotationNo.Contains(textSearch) || c.CarBrandName.Contains(textSearch) || c.CarModelName.Contains(textSearch) || c.CarYear.Contains(textSearch) || c.AgentGroupName.Contains(textSearch) || c.EmployeeCode.Contains(textSearch));
                    }

                    int totalCount = data.Count();

                    var dataList = data.ToList().OrderByDescending(c => c.QuotID).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(c => new
                    {
                        QuoKey = AppConfig.SetEncrypt(c.QuotID.ToString()),
                        c.QuotationNo,
                        QuotationDate = Convert.ToDateTime(c.QuotationDate).ToString("d MMM yyyy"),
                        c.AgentGroupName,
                        c.EmployeeCode,
                        c.CarBrand,
                        c.CarBrandName,
                        c.CarModel,
                        c.CarModelName,
                        c.CarYear,
                        c.EngineSize,
                        //RateGroupName = AppConfig.RateGroupName(c.VehicleCode),
                        PackageList = c.Package.Select(p => AppConfig.SetEncrypt(p)).ToList()
                    });

                    var result = new
                    {
                        InSession = AppConfig.IsMember,
                        Data = dataList,
                        TotalCount = totalCount
                    };

                    // --

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>ดาวน์โหลดใบเสนอราคา (PDF) — ทดแทนหน้า Reports/Quotation.aspx เดิมของ DevExpress</summary>
        [HttpGet]
        public ActionResult Quotation_Pdf(string no)
        {
            if (!AppConfig.IsMember) return Unauthorized();
            using (var db = new LinqDataClassesDataContext())
            {
                var h = db.QuotationHeadMTIs.Where(c => c.QuotationNo == no && c.AgentID == AppConfig.AgentID)
                    .Select(c => new { c.CarBrand, c.CarBrandName, c.CarModel, c.CarModelName, c.CarYear }).FirstOrDefault();
                if (h == null) return NotFound();
                return File(MuangThai.Web.Reports.ReportEngine.Quotation(h.CarBrand, h.CarBrandName, h.CarModel, h.CarModelName, h.CarYear, no), "application/pdf", no + ".pdf");
            }
        }

        [HttpPost]
        public JsonResult Quotation_Delete(string key)
        {
            bool action = true;
            string message = "";
            try
            {
                if (AppConfig.IsMember)
                {
                    // --
                    int dataID = Convert.ToInt32(AppConfig.SetDecrypt(key));
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    log.Info("Delete data in QuotationHeadMTI - " + json_serializer.Serialize(new { QuotID = dataID }));
                    var data = from c in db.QuotationHeadMTIs where c.QuotID == dataID && c.AgentID == AppConfig.AgentID select c;
                    foreach (var item in data)
                    {
                        db.QuotationHeadMTIs.DeleteOnSubmit(item);
                        var detail = from c in db.QuotationDetailMTIs where c.QuotID == dataID select c;
                        db.QuotationDetailMTIs.DeleteAllOnSubmit(detail);
                        db.SubmitChanges();
                    }

                }
                else
                { }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            // --
            return Json(new { InSession = AppConfig.IsMember, Action = action, Message = message }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ReportOrder()
        {
            if (AppConfig.IsMember)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public JsonResult ReportOrder_GetData(char searchJob, string searchType, string textSearch, string dateType, string startDate, string endDate, int pageSize, int pageNumber, string saleType)
        {
            try
            {
                if (AppConfig.IsMember)
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                    string agentName = db.Agents.Where(c => c.AgentID == AppConfig.AgentID).Select(c => c.Name).FirstOrDefault();

                    var data = from c in db.PolicyOrderMTIs
                               join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                               orderby c.PolOrderID descending
                               where c.JobType == searchJob
                               select new
                               {
                                   c.AgentID,
                                   c.PolOrderID,
                                   PropId = m.BuyCompulsory ? c.PropId : m.MTPropId,
                                   c.QNumPremium,
                                   CreateDate = c.ContractDt,
                                   PolicyType = m.PolicyTypeCd + "_" + c.CampaignCode,
                                   c.InsuredTitle,
                                   CustName = c.InsuredName + " " + c.InsuredSurname,
                                   OrderPrice = c.CurrentTermAmt,
                                   c.CampaignCode,
                                   c.CampaignName,
                                   c.EffectiveDt,
                                   c.ExpirationDt,
                                   c.SaleCode,
                                   c.AgencyEmployee,
                                   c.InsuredBranchCd,
                                   c.InsuredBranchName,
                                   c.OrderStatus,
                                   c.JobType,
                                   c.SaleType
                               };

                    if (AppConfig.UserStatus != '1')
                    {
                        data = data.Where(c => c.AgentID == AppConfig.AgentID);
                    }

                    if (!string.IsNullOrEmpty(searchType))
                    {
                        switch (searchType)
                        {
                            case "1":
                                data = data.Where(c => c.QNumPremium.Contains(textSearch));
                                break;
                            case "2":
                                data = data.Where(c => c.PropId.Contains(textSearch));
                                break;
                            case "3":
                                data = data.Where(c => c.SaleCode.Contains(textSearch));
                                break;
                            case "4":
                                data = data.Where(c => c.CustName.Contains(textSearch));
                                break;
                        }
                    }

                    if (!string.IsNullOrEmpty(dateType))
                    {
                        DateTime? date1 = Convert.ToDateTime(startDate);
                        DateTime? date2 = Convert.ToDateTime(endDate);
                        switch (dateType)
                        {
                            case "1":
                                data = data.Where(c => c.CreateDate >= date1 && c.CreateDate <= date2);
                                break;
                            case "2":
                                data = data.Where(c => c.EffectiveDt >= date1 && c.EffectiveDt <= date2);
                                break;
                        }
                    }


                    if (!string.IsNullOrEmpty(saleType))
                    {
                        data = data.Where(c => c.SaleType == saleType);
                    }

                    int totalCount = data.Count();

                    var dataList = data.OrderByDescending(c => c.PolOrderID).ToList()
                        .Select((c, index) => new
                        {
                            No = index + 1,
                            c.PolOrderID,
                            c.PropId,
                            c.QNumPremium,
                            c.CreateDate,
                            c.PolicyType,
                            c.CustName,
                            c.OrderPrice,
                            c.CampaignCode,
                            c.CampaignName,
                            c.EffectiveDt,
                            c.ExpirationDt,
                            c.SaleCode,
                            c.AgencyEmployee,
                            c.InsuredBranchCd,
                            c.InsuredBranchName,
                            c.OrderStatus,
                            c.JobType,
                            c.SaleType
                        })
                        .Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(c => new
                        {
                            c.No,
                            c.PolOrderID,
                            c.PropId,
                            c.QNumPremium,
                            PolOrderKey = AppConfig.SetEncrypt(c.PolOrderID.ToString()),
                            CreateDate = Convert.ToDateTime(c.CreateDate).ToString("d MMM yyyy"),
                            PolTypeAlias = c.CampaignName, // AppConfig.PolicyTypeName(c.PolicyType),
                            c.InsuredBranchName,
                            c.SaleCode,
                            c.AgencyEmployee,
                            c.CustName,
                            c.CampaignName,
                            OrderPrice = c.OrderPrice.ToString("#,##0.00"),
                            CoverDate = string.Format("{0} - {1}", Convert.ToDateTime(c.EffectiveDt).ToString("dd/MM/yyyy"), Convert.ToDateTime(c.ExpirationDt).ToString("dd/MM/yyyy")),
                            c.OrderStatus,
                            OrderStatusText = AppConfig.OrderStatusText(c.OrderStatus),
                            JobType = c.JobType == '2' ? "Car to cash" : "Non Car to cash",
                            SaleType = c.SaleType == "1" ? "สาขาธนาคาร" : c.SaleType == "2" ? "นอกสถานที่ของธนาคาร" : ""
                        });

                    var result = new
                    {
                        InSession = AppConfig.IsMember,
                        Data = dataList,
                        TotalCount = totalCount
                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult ReportOrder_ExportData(char jobType, string searchType, string textSearch, string dateType, string startDate, string endDate, string saleType)
        {
            DataTable table = new DataTable();
            table.Columns.Add("รหัสภาค", typeof(string));
            table.Columns.Add("รหัสเขต", typeof(string));
            table.Columns.Add("รหัสสาขา", typeof(string));
            table.Columns.Add("ชื่อสาขา(ชื่อเต็ม)", typeof(string));
            table.Columns.Add("รหัสพนักงาน", typeof(string));
            table.Columns.Add("ชื่อ-นามสกุลพนักงาน", typeof(string));
            table.Columns.Add("วันที่ทำรายการ", typeof(string));
            table.Columns.Add("เวลาที่ทำรายการ", typeof(string));
            table.Columns.Add("เลขที่ข้อเสนอ", typeof(string));
            table.Columns.Add("เลขที่ Order/เลขที่ใบคำขอ", typeof(string));
            table.Columns.Add("เลขที่ใบคำขอหลักภาคสมัครใจ", typeof(string));
            table.Columns.Add("เลขที่ใบคำขอ พรบ.", typeof(string));
            table.Columns.Add("คำนำหน้า", typeof(string));
            table.Columns.Add("ชื่อ-สกุลผู้เอาประกันภัย", typeof(string));
            table.Columns.Add("บัตรประชาชน/Passport", typeof(string));
            table.Columns.Add("วันเดือนปีเกิด", typeof(string));
            table.Columns.Add("อายุ", typeof(string));
            table.Columns.Add("เพศ", typeof(string));
            table.Columns.Add("อาชีพ", typeof(string));
            table.Columns.Add("เบอร์มือถือ", typeof(string));
            table.Columns.Add("วันที่คุ้มครอง", typeof(string));
            table.Columns.Add("Campaign", typeof(string));
            table.Columns.Add("ประเภทประกันภัย", typeof(string));
            table.Columns.Add("ประเภทที่จดทะเบียน", typeof(string));
            table.Columns.Add("ซ่อมอู่/ซ่อมห้าง", typeof(string));
            table.Columns.Add("เบี้ยประกัน", typeof(string));
            table.Columns.Add("พรบ.", typeof(string));
            table.Columns.Add("ยี่ห้อรถ", typeof(string));
            table.Columns.Add("รุ่นรถ", typeof(string));
            table.Columns.Add("ทะเบียนรถ", typeof(string));
            table.Columns.Add("จังหวัดที่จดทะเบียน", typeof(string));
            table.Columns.Add("ปีที่จดทะเบียน", typeof(string));
            table.Columns.Add("ขนาดเครื่องยนต์", typeof(string));
            table.Columns.Add("วิธีการถ่ายรูป", typeof(string));
            table.Columns.Add("สถานะรายการ", typeof(string));
            table.Columns.Add("เลขที่ กธ.", typeof(string));
            table.Columns.Add("หมายเหตุ", typeof(string));
            table.Columns.Add("ประเภทงาน", typeof(string));
            table.Columns.Add("Loan number", typeof(string));
            table.Columns.Add("วิธีการเสนอขายกรมธรรม์", typeof(string));

            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            var groupData = from a1 in db.Agents
                            join a2 in db.AgentGroups on a1.AgentGroupID equals a2.AgentGroupID
                            select new { a1.AgentID, a2.Region, a2.Zone };

            var data = from c in db.PolicyOrderMTIs
                       join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                       join a in groupData on c.AgentID equals a.AgentID into leftjoin1
                       from lj1 in leftjoin1.DefaultIfEmpty()
                       where c.JobType == jobType
                       orderby c.PolOrderID descending
                       select new
                       {
                           c.PolOrderID,
                           c.AgentID,
                           lj1.Region,
                           lj1.Zone,
                           c.PropId,
                           PolicyType = m.PolicyTypeCd + "_" + c.CampaignCode,
                           m.RateGroup,
                           m.WorkShop,
                           c.CurrentTermAmt,
                           m.Manufacturer,
                           m.Model,
                           m.PrvId,
                           m.RegisteredProvCd,
                           m.RegisteredYear,
                           m.Displacement,
                           m.Registration,
                           c.QNumPremium,
                           c.InsuredTitle,
                           CustName = c.InsuredName + " " + c.InsuredSurname,
                           CreateDate = c.ContractDt,
                           c.ContractTime,
                           c.EffectiveDt,
                           c.ExpirationDt,
                           c.SaleCode,
                           c.AgencyEmployee,
                           c.InsuredUniqueID,
                           c.BirthDt,
                           c.Age,
                           c.Gender,
                           c.OccupationName,
                           c.MobilePhoneNumber,
                           c.InsuredBranchCd,
                           c.InsuredBranchName,
                           c.TypeSendImage,
                           m.BuyCompulsory,
                           m.CPNetPrem,
                           m.MTPropId,
                           m.CPPropId,
                           c.OrderStatus,
                           c.CancelRemark,
                           c.PolicyNo,
                           c.JobType,
                           c.LoanNumber,
                           c.CampaignCode,
                           m.ClassNo,
                           m.ClassName,
                           c.SaleType
                       };

            if (AppConfig.UserStatus != '1')
            {
                data = data.Where(c => c.AgentID == AppConfig.AgentID);
            }

            if (!string.IsNullOrEmpty(searchType))
            {
                switch (searchType)
                {
                    case "1":
                        data = data.Where(c => c.QNumPremium.Contains(textSearch));
                        break;
                    case "2":
                        data = data.Where(c => c.PropId.Contains(textSearch));
                        break;
                    case "3":
                        data = data.Where(c => c.SaleCode.Contains(textSearch));
                        break;
                    case "4":
                        data = data.Where(c => c.CustName.Contains(textSearch));
                        break;
                }
            }

            if (!string.IsNullOrEmpty(dateType))
            {
                DateTime? date1 = Convert.ToDateTime(startDate);
                DateTime? date2 = Convert.ToDateTime(endDate);
                switch (dateType)
                {
                    case "1":
                        data = data.Where(c => c.CreateDate >= date1 && c.CreateDate <= date2);
                        break;
                    case "2":
                        data = data.Where(c => c.EffectiveDt >= date1 && c.EffectiveDt <= date2);
                        break;
                }
            }

            if (!string.IsNullOrEmpty(saleType))
            {
                data = data.Where(c => c.SaleType == saleType);
            }


            MTIService.Service mtiService = new MTIService.Service();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetProvince> provinceList = json_serializer.Deserialize<List<MTI_GetProvince>>(Convert.ToString(mtiService.GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword)));
            foreach (var item in data)
            {
                table.Rows.Add(
                    item.Region ?? "",
                    item.Zone ?? "",
                    item.InsuredBranchCd ?? "",
                    item.InsuredBranchName ?? "",
                    item.SaleCode ?? "",
                    item.AgencyEmployee ?? "",
                    item.CreateDate.ToString("dd/MM/yyyy"),
                    item.ContractTime ?? "",
                    item.QNumPremium ?? "",
                    item.PropId ?? "",
                    item.MTPropId ?? "",
                    item.CPPropId ?? "",
                    item.InsuredTitle ?? "",
                    item.CustName ?? "",
                    item.InsuredUniqueID ?? "",
                    item.BirthDt != null ? Convert.ToDateTime(item.BirthDt).ToString("dd/MM/yyyy") : "",
                    item.Age ?? "",
                    item.Gender == "F" ? "หญิง" : item.Gender == "M" ? "ชาย" : "",
                    item.OccupationName ?? "",
                    item.MobilePhoneNumber ?? "",
                    string.Format("{0} - {1}",
                    Convert.ToDateTime(item.EffectiveDt).ToString("dd/MM/yyyy"),
                    Convert.ToDateTime(item.ExpirationDt).ToString("dd/MM/yyyy")),
                    item.CampaignCode ?? "",
                    item.ClassNo != null ? string.Format("ประกันภัยรถยนต์ประเภท {0}{1}", item.ClassNo, item.ClassName.IndexOf('+') >= 0 ? "+" : "") : " ",
                    AppConfig.RateGroupName(item.RateGroup),
                    item.WorkShop ?? "",
                    item.CurrentTermAmt.ToString("#,##0.00"),
                    item.BuyCompulsory ? item.CPNetPrem.ToString("#,##0.00") : "",
                    item.Manufacturer ?? "",
                    item.Model ?? "",
                    item.Registration ?? "",
                    item.RegisteredProvCd == "99" ? "ป้ายแดง" : provinceList.Where(c => c.PrvShort == item.RegisteredProvCd).Select(c => c.PrvName).FirstOrDefault(),
                    item.RegisteredYear ?? "",
                    item.Displacement ?? "",
                    item.TypeSendImage == "1" ? "เมืองไทยถ่ายรูป" : item.TypeSendImage == "2" ? "ส่งรูปถ่ายผ่าน Claim Di" : "",
                    AppConfig.OrderStatusText(item.OrderStatus),
                    item.PolicyNo ?? "",
                    item.CancelRemark ?? "",
                    item.JobType == '2' ? "Car to cash" : "Non Car to cash",
                    item.LoanNumber ?? "",
                    item.SaleType == "1" ? "สาขาธนาคาร" : item.SaleType == "2" ? "นอกสถานที่ของธนาคาร" : ""
                );
            }

            //// --
            //int count = 0;
            //int total = 0;
            //int totalData = data.Count();
            //List<int> orderIDList = new List<int>();
            //foreach (var item in data)
            //{
            //    orderIDList.Add(item.PolOrderID);
            //    count++;
            //    total++;
            //    if (count == 2000 || total == totalData)
            //    {
            //        var dataUpdate = from c in db.PolicyOrderMTIs where orderIDList.Contains(c.PolOrderID) select c;
            //        foreach (var itemUp in dataUpdate)
            //        {
            //            itemUp.OrderStatus = 3;
            //        }
            //        db.SubmitChanges();
            //        count = 0;
            //        orderIDList.Clear();
            //    }
            //}

            // --
            return ExportExcel(table, "ข้อมูลกรมธรรม์", "ข้อมูลกรมธรรม์");
        }

        [HttpGet]
        public ActionResult ReportOrder_ExportKCarData(string searchType, string textSearch, string dateType, string startDate, string endDate, string saleType)
        {
            DataTable table = new DataTable();
            table.Columns.Add("รหัสภาค", typeof(string));
            table.Columns.Add("รหัสเขต", typeof(string));
            table.Columns.Add("รหัสสาขา", typeof(string));
            table.Columns.Add("ชื่อสาขา(ชื่อเต็ม)", typeof(string));
            table.Columns.Add("รหัสพนักงาน", typeof(string));
            table.Columns.Add("ชื่อ-นามสกุลพนักงาน", typeof(string));
            table.Columns.Add("วันที่ทำรายการ", typeof(string));
            table.Columns.Add("เวลาที่ทำรายการ", typeof(string));
            table.Columns.Add("คำนำหน้า", typeof(string));
            table.Columns.Add("ชื่อ-สกุลผู้เอาประกันภัย", typeof(string));
            table.Columns.Add("ทะเบียนรถ", typeof(string));
            table.Columns.Add("เบอร์มือถือ", typeof(string));
            table.Columns.Add("เลขที่ข้อเสนอ", typeof(string));
            //table.Columns.Add("เลขที่ Order/เลขที่ใบคำขอ", typeof(string));
            //table.Columns.Add("เลขที่ใบคำขอหลักภาคสมัครใจ", typeof(string));
            //table.Columns.Add("เลขที่ใบคำขอ พรบ.", typeof(string));
            //table.Columns.Add("บัตรประชาชน/Passport", typeof(string));
            //table.Columns.Add("วันเดือนปีเกิด", typeof(string));
            //table.Columns.Add("อายุ", typeof(string));
            //table.Columns.Add("เพศ", typeof(string));
            //table.Columns.Add("อาชีพ", typeof(string));
            //table.Columns.Add("วันที่คุ้มครอง", typeof(string));
            table.Columns.Add("Campaign", typeof(string));
            table.Columns.Add("ประเภทประกันภัย", typeof(string));
            table.Columns.Add("ประเภทที่จดทะเบียน", typeof(string));
            table.Columns.Add("ซ่อมอู่/ซ่อมห้าง", typeof(string));
            table.Columns.Add("เบี้ยประกัน", typeof(string));
            table.Columns.Add("พรบ.", typeof(string));
            table.Columns.Add("ยี่ห้อรถ", typeof(string));
            table.Columns.Add("รุ่นรถ", typeof(string));
            table.Columns.Add("จังหวัดที่จดทะเบียน", typeof(string));
            table.Columns.Add("ปีที่จดทะเบียน", typeof(string));
            table.Columns.Add("ขนาดเครื่องยนต์", typeof(string));
            table.Columns.Add("ประเภทงาน", typeof(string));
            table.Columns.Add("Loan number", typeof(string));
            table.Columns.Add("วิธีการเสนอขายกรมธรรม์", typeof(string));
            //table.Columns.Add("วิธีการถ่ายรูป", typeof(string));
            //table.Columns.Add("สถานะรายการ", typeof(string));
            //table.Columns.Add("เลขที่ กธ.", typeof(string));
            //table.Columns.Add("หมายเหตุ", typeof(string));

            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            var groupData = from a1 in db.Agents
                            join a2 in db.AgentGroups on a1.AgentGroupID equals a2.AgentGroupID
                            select new { a1.AgentID, a2.Region, a2.Zone };

            var data = from c in db.PolicyOrderMTIs
                       join m in db.PolOrderMotorMTIs on c.PolOrderID equals m.PolOrderID
                       join a in groupData on c.AgentID equals a.AgentID into leftjoin1
                       from lj1 in leftjoin1.DefaultIfEmpty()
                       orderby c.PolOrderID descending
                       select new
                       {
                           c.PolOrderID,
                           c.AgentID,
                           lj1.Region,
                           lj1.Zone,
                           c.PropId,
                           PolicyType = m.PolicyTypeCd + "_" + c.CampaignCode,
                           m.RateGroup,
                           m.WorkShop,
                           c.CurrentTermAmt,
                           m.Manufacturer,
                           m.Model,
                           m.PrvId,
                           m.RegisteredProvCd,
                           m.RegisteredYear,
                           m.Displacement,
                           m.Registration,
                           c.QNumPremium,
                           c.InsuredTitle,
                           CustName = c.InsuredName + " " + c.InsuredSurname,
                           CreateDate = c.ContractDt,
                           c.ContractTime,
                           c.EffectiveDt,
                           c.ExpirationDt,
                           c.SaleCode,
                           c.AgencyEmployee,
                           //c.InsuredUniqueID,
                           //c.BirthDt,
                           //c.Age,
                           //c.Gender,
                           //c.OccupationName,
                           c.MobilePhoneNumber,
                           c.InsuredBranchCd,
                           c.InsuredBranchName,
                           //c.TypeSendImage,
                           m.BuyCompulsory,
                           m.CPNetPrem,
                           //m.MTPropId,
                           //m.CPPropId,
                           c.OrderStatus,
                           //c.CancelRemark,
                           //c.PolicyNo
                           c.JobType,
                           c.LoanNumber,
                           c.CampaignCode,
                           c.CampaignName,
                           m.ClassNo,
                           m.ClassName,
                           c.SaleType
                       };

            if (AppConfig.UserStatus != '1')
            {
                data = data.Where(c => c.AgentID == AppConfig.AgentID);
            }

            if (!string.IsNullOrEmpty(searchType))
            {
                switch (searchType)
                {
                    case "1":
                        data = data.Where(c => c.QNumPremium.Contains(textSearch));
                        break;
                    case "2":
                        data = data.Where(c => c.PropId.Contains(textSearch));
                        break;
                    case "3":
                        data = data.Where(c => c.SaleCode.Contains(textSearch));
                        break;
                    case "4":
                        data = data.Where(c => c.CustName.Contains(textSearch));
                        break;
                }
            }

            if (!string.IsNullOrEmpty(dateType))
            {
                DateTime? date1 = Convert.ToDateTime(startDate);
                DateTime? date2 = Convert.ToDateTime(endDate);
                switch (dateType)
                {
                    case "1":
                        data = data.Where(c => c.CreateDate >= date1 && c.CreateDate <= date2);
                        break;
                    case "2":
                        data = data.Where(c => c.EffectiveDt >= date1 && c.EffectiveDt <= date2);
                        break;
                }
            }

            if (!string.IsNullOrEmpty(saleType))
            {
                data = data.Where(c => c.SaleType == saleType);
            }

            MTIService.Service mtiService = new MTIService.Service();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetProvince> provinceList = json_serializer.Deserialize<List<MTI_GetProvince>>(Convert.ToString(mtiService.GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword)));
            foreach (var item in data)
            {
                table.Rows.Add(
                    item.Region ?? "",
                    item.Zone ?? "",
                    item.InsuredBranchCd ?? "",
                    item.InsuredBranchName ?? "",
                    item.SaleCode ?? "",
                    item.AgencyEmployee ?? "",
                    item.CreateDate.ToString("dd/MM/yyyy"),
                    item.ContractTime ?? "",
                    item.InsuredTitle ?? "",
                    item.CustName ?? "",
                    item.Registration ?? "",
                    item.MobilePhoneNumber ?? "",
                    item.QNumPremium ?? "",
                    //item.PropId ?? "",
                    //item.MTPropId ?? "",
                    //item.CPPropId ?? "",
                    //item.InsuredUniqueID ?? "",
                    //item.BirthDt != null ? Convert.ToDateTime(item.BirthDt).ToString("dd/MM/yyyy") : "",
                    //item.Age ?? "",
                    //item.Gender == "F" ? "หญิง" : item.Gender == "M" ? "ชาย" : "",
                    //item.OccupationName ?? "",
                    //string.Format("{0} - {1}", Convert.ToDateTime(item.EffectiveDt).ToString("dd/MM/yyyy"), Convert.ToDateTime(item.ExpirationDt).ToString("dd/MM/yyyy")),
                    item.CampaignCode ?? "",
                    //item.CampaignName ?? "1",  //AppConfig.PolicyTypeName(item.PolicyType),
                    item.ClassNo != null ? string.Format("ประกันภัยรถยนต์ประเภท {0}{1}", item.ClassNo, item.ClassName.IndexOf('+') >=0 ? "+" : "") : " ",
                    AppConfig.RateGroupName(item.RateGroup),
                    item.WorkShop ?? "",
                    item.CurrentTermAmt.ToString("#,##0.00"),
                    item.BuyCompulsory ? item.CPNetPrem.ToString("#,##0.00") : "",
                    item.Manufacturer ?? "",
                    item.Model ?? "",
                    item.RegisteredProvCd == "99" ? "ป้ายแดง" : provinceList.Where(c => c.PrvShort == item.RegisteredProvCd).Select(c => c.PrvName).FirstOrDefault(),
                    item.RegisteredYear ?? "",
                    item.Displacement ?? "",
                    item.JobType == '2' ? "Car to cash" : "Non Car to cash",
                    item.LoanNumber ?? "",
                    item.SaleType == "1" ? "สาขาธนาคาร" : item.SaleType == "2" ? "นอกสถานที่ของธนาคาร" : ""
                    //item.TypeSendImage == "1" ? "เมืองไทยถ่ายรูป" : item.TypeSendImage == "2" ? "ส่งรูปถ่ายผ่าน Claim Di" : "",
                    //AppConfig.OrderStatusText(item.OrderStatus),
                    //item.PolicyNo ?? "",
                    //item.CancelRemark ?? ""
                    );
            }

            // --
            return ExportExcel(table, "ข้อมูลใบข้อเสนอสินเชื่อรถยนต์", "ข้อมูลใบข้อเสนอสินเชื่อรถยนต์");
        }

        [HttpGet]
        public ActionResult ReportQuotation_ExportData(string textSearch, string startDate, string endDate)
        {
            DataTable table = new DataTable();
            table.Columns.Add("รหัสภาค", typeof(string));
            table.Columns.Add("รหัสเขต", typeof(string));
            table.Columns.Add("รหัสสาขา", typeof(string));
            table.Columns.Add("ชื่อสาขา(ชื่อเต็ม)", typeof(string));
            table.Columns.Add("รหัสพนักงาน", typeof(string));
            table.Columns.Add("ชื่อ-นามสกุลพนักงาน", typeof(string));
            table.Columns.Add("วันที่ทำรายการ", typeof(string));
            table.Columns.Add("เวลาที่ทำรายการ", typeof(string));
            table.Columns.Add("เลขที่ข้อเสนอ", typeof(string));
            table.Columns.Add("ประเภทประกันภัย", typeof(string));
            table.Columns.Add("ประเภทที่จดทะเบียน", typeof(string));
            table.Columns.Add("ทุนประกันภัย", typeof(string));
            table.Columns.Add("ซ่อมอู่/ซ่อมห้าง", typeof(string));
            table.Columns.Add("เบี้ยประกันภัย", typeof(string));
            table.Columns.Add("พรบ.", typeof(string));
            table.Columns.Add("ยี่ห้อรถ", typeof(string));
            table.Columns.Add("รุ่นรถ", typeof(string));
            table.Columns.Add("ปีที่จดทะเบียน", typeof(string));
            table.Columns.Add("ขนาดเครื่องยนต์", typeof(string));

            List<FilterItemModel> policyTypeList = AppConfig.PolicyTypeList();

            LinqDataClassesDataContext db = new LinqDataClassesDataContext();

            var groupData = from a1 in db.Agents
                            join a2 in db.AgentGroups on a1.AgentGroupID equals a2.AgentGroupID
                            select new { a1.AgentID, AgentName = a1.Name, a2.AgentGroupName, a2.Region, a2.Zone, a1.EmployeeCode, a2.RCCodeBranch };

            var data = from c in db.QuotationHeadMTIs
                       join m in db.QuotationDetailMTIs on c.QuotID equals m.QuotID
                       join a in groupData on c.AgentID equals a.AgentID into leftjoin1
                       from lj1 in leftjoin1.DefaultIfEmpty()
                       orderby c.QuotID descending
                       where c.JobType == '1'
                       select new
                       {
                           c.AgentID,
                           lj1.Region,
                           lj1.Zone,
                           c.QuotationDate,
                           c.QuotationNo,
                           c.CarBrandName,
                           c.CarModelName,
                           c.CarYear,
                           c.EngineSize,
                           lj1.AgentGroupName,
                           lj1.EmployeeCode,
                           lj1.RCCodeBranch,
                           lj1.AgentName,
                           m.ClassNo,
                           m.CampaignCode,
                           m.CampaignTitle,
                           m.VehicleCode,
                           m.WorkShop,
                           m.ODSI_PerTime,
                           m.NetPremium

                       };

            if (AppConfig.UserStatus != '1')
            {
                DateTime dateStart = DateTime.Today.AddDays(-30);
                DateTime dateEnd = DateTime.Today;

                if (!string.IsNullOrEmpty(startDate))
                {
                    dateStart = Convert.ToDateTime(startDate);
                }
                if (!string.IsNullOrEmpty(endDate))
                {
                    dateEnd = Convert.ToDateTime(endDate);
                }
                data = data.Where(c => c.AgentID == AppConfig.AgentID && c.QuotationDate >= dateStart && c.QuotationDate <= dateEnd);
            }
            else
            {
                if (!string.IsNullOrEmpty(startDate))
                {
                    DateTime dateStart = Convert.ToDateTime(startDate);
                    data = data.Where(c => c.QuotationDate >= dateStart);
                }
                if (!string.IsNullOrEmpty(endDate))
                {
                    DateTime dateEnd = Convert.ToDateTime(endDate);
                    data = data.Where(c => c.QuotationDate <= dateEnd);
                }
            }

            if (!string.IsNullOrEmpty(textSearch))
            {
                data = data.Where(c => c.QuotationNo.Contains(textSearch) || c.CarBrandName.Contains(textSearch) || c.CarModelName.Contains(textSearch) || c.CarYear.Contains(textSearch) || c.AgentGroupName.Contains(textSearch) || c.EmployeeCode.Contains(textSearch));
            }


            foreach (var item in data)
            {
                //string polTypeName = "";
                //if (item.ClassNo == 1)
                //{
                //    polTypeName = policyTypeList.Where(c => c.ItemID == "1_").Select(c => c.ItemName).FirstOrDefault();
                //}
                //else
                //{
                //    string itemSearch = string.Format("{0}_{1}", item.ClassNo, item.CampaignCode);
                //    polTypeName = policyTypeList.Where(c => c.ItemID == itemSearch).Select(c => c.ItemName).FirstOrDefault();
                //}

                // --
                table.Rows.Add(
                    item.Region ?? "",
                    item.Zone ?? "",
                    item.RCCodeBranch ?? "",
                    item.AgentGroupName ?? "",
                    item.EmployeeCode ?? "",
                    item.AgentName ?? "",
                    item.QuotationDate.ToString("dd/MM/yyyy"),
                    "",
                    item.QuotationNo ?? "",
                    item.CampaignTitle, //polTypeName ?? "",
                    AppConfig.RateGroupName(item.VehicleCode),
                    item.ODSI_PerTime.ToString(),
                    item.WorkShop ?? "",
                    item.NetPremium.ToString(),
                    "",
                    item.CarBrandName,
                    item.CarModelName,
                    item.CarYear,
                    item.EngineSize
                    );
            }

            return ExportExcel(table, "ข้อมูลเสนอราคา", "ข้อมูลเสนอราคา");
        }

        private ActionResult ExportExcel(DataTable table, string sheetName, string fileName)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(table, sheetName);
                using (MemoryStream ms = new MemoryStream())
                {
                    wb.SaveAs(ms);
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName + ".xlsx");
                }
            }
        }

    }
}
