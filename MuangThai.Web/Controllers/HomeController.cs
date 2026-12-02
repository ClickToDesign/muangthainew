using MuangThai.Web.Models;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;

namespace MuangThai.Web.Controllers
{
    public class HomeController : LegacyController
    {
        public ActionResult Index()
        {
            // เปิดใช้ UI ใหม่ (Angular) ด้วย Features:UseAngularSpa=true (ค่าเริ่มต้นคือหน้า Razor/AngularJS เดิม)
            if (string.Equals(AppHttp.Config["Features:UseAngularSpa"], "true", StringComparison.OrdinalIgnoreCase))
                return Redirect("/app/");
            if (AppConfig.IsMember)
            {
                List<SlideHomeModel> model = new List<SlideHomeModel>();
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                model = (from c in db.WB_SlideHomes
                         select new SlideHomeModel
                         {
                             HeadText1 = c.SlideHeadText_1,
                             HeadText2 = c.SlideHeadText_2,
                             DetailText1 = c.SlideDetailText_1,
                             DetailText2 = c.SlideDetailText_2,
                             SlidePic = c.SlidePic
                         }).ToList();

                // --
                ViewData["SlideData"] = model;
                return View();
            }
            else {
                return Redirect("member/#/login");
            }
        }
        public ActionResult Main()
        {
            return View();
        }

        public ActionResult Error()
        {
            return View();
        }

        [Route("Contact")]
        public ActionResult Contact()
        {
            return View();
        }

        [HttpGet]
        public JsonResult Contact_GetData()
        {
            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                WBContactModel model = new WBContactModel();
                var q = from c in db.WB_Contacts select c;

                foreach (var item in q)
                {
                    model.CompName = item.CompName;
                    model.Address_1 = item.Address_1;
                    model.Address_2 = item.Address_2;
                    model.Telephone = item.Telephone;
                    model.Email = item.Email;
                    model.OfficeTime_1 = item.OfficeTime_1;
                    model.OfficeTime_2 = item.OfficeTime_2;
                    model.Latitude = item.Latitude;
                    model.Longitude = item.Longitude;
                }
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Contact_Submit(WBContactModel model)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = from c in db.WB_Contacts select c;
                    foreach (var item in q)
                    {
                        item.CompName = model.CompName;
                        item.Address_1 = model.Address_1;
                        item.Address_2 = model.Address_2;
                        item.Telephone = model.Telephone;
                        item.Email = model.Email;
                        item.OfficeTime_1 = model.OfficeTime_1;
                        item.OfficeTime_2 = model.OfficeTime_2;
                        item.Latitude = model.Latitude;
                        item.Longitude = model.Longitude;
                    }
                    db.SubmitChanges();
                }
                catch (Exception e)
                {
                    action = false;
                    message = e.Message;
                }
            }
            // --
            var result = new
            {
                InSession = AppConfig.IsWebAdmin,
                Action = action,
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        
        [HttpPost]
        public JsonResult Contact_SendForm(string name = "", string email = "", string subject = "", string message = "")
        {
            bool action = true;
            string errMessage = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var q = (from c in db.WB_Contacts select c).Single();
                if (!string.IsNullOrEmpty(q.Email))
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient(AppConfig.MailSmtpServer);
                    mail.From = new MailAddress(AppConfig.MailAddress, AppConfig.MailDisplayName);
                    mail.To.Add(q.Email.ToLower());
                    mail.Subject = "[จากเว็บไซต์] " + subject;
                    mail.Body = string.Format("มีการส่งข้อมูลติดต่อจากทางหน้าเว็บไซต์ โดยมีรายละเอียดดังต่อไปนี้ \n\n\nชื่อ-นามสกุล : {0}\n\nอีเมล์ : {1}\n\nชื่อเรื่อง : {2}\n\nข้อความ : {3}", name, email, subject, message);
                    SmtpServer.Port = AppConfig.MailSmtpPort;
                    SmtpServer.UseDefaultCredentials = true;
                    SmtpServer.Credentials = new NetworkCredential(AppConfig.MailAddress, AppConfig.MailPassworld);
                    SmtpServer.EnableSsl = false;
                    SmtpServer.Send(mail);
                }
                else {
                    action = false;
                    errMessage = "err1";
                }
            }
            catch (Exception e)
            {
                action = false;
                errMessage = e.Message;
            }
            // --
            var result = new
            {
                Action = action,
                Message = errMessage
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Contact_SendMail(string name = "", string mobile = "", string email = "")
        {
            bool action = true;
            string errMessage = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var q = (from c in db.WB_Contacts select c).Single();
                if (!string.IsNullOrEmpty(q.Email))
                {
                    MailMessage mail = new MailMessage();
                    SmtpClient SmtpServer = new SmtpClient(AppConfig.MailSmtpServer);
                    mail.From = new MailAddress(AppConfig.MailAddress, AppConfig.MailDisplayName);
                    mail.To.Add(q.Email.ToLower());
                    mail.Subject = "[จากเว็บไซต์] ขอปรึกษาเรื่องการซื้อประกันภัยรถยนต์";
                    mail.Body = string.Format("มีการส่งข้อมูลปรึกษาเรื่องการซื้อประกันภัยรถยนต์จากทางหน้าเว็บไซต์ โดยมีรายละเอียดดังต่อไปนี้ \n\n\nชื่อ-นามสกุล : {0}\n\nเบอร์มือถือ : {1}\n\nอีเมล์ : {2}", name, mobile, email);
                    SmtpServer.Port = AppConfig.MailSmtpPort;
                    SmtpServer.UseDefaultCredentials = true;
                    SmtpServer.Credentials = new NetworkCredential(AppConfig.MailAddress, AppConfig.MailPassworld);
                    SmtpServer.EnableSsl = false;
                    SmtpServer.Send(mail);
                }
                else
                {
                    action = false;
                    errMessage = "err1";
                }
            }
            catch (Exception e)
            {
                action = false;
                errMessage = e.Message;
            }
            // --
            var result = new
            {
                Action = action,
                Message = errMessage
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [Route("About")]
        public ActionResult About()
        {
            return View();
        }

        [HttpGet]
        public JsonResult About_GetData()
        {
            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var data = from c in db.WB_Abouts orderby c.RowID ascending select new { c.RowID, c.AboutDetail, c.AboutPic };
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult About_Submit(int rowID, string aboutDetail)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = (from c in db.WB_Abouts where c.RowID == rowID select c).Single();
                    q.AboutDetail = aboutDetail;
                    db.SubmitChanges();
                }
                catch (Exception e)
                {
                    action = false;
                    message = e.Message;
                }
            }
            // --
            var result = new
            {
                InSession = AppConfig.IsWebAdmin,
                Action = action,
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}