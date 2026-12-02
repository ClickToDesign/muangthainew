using SixLabors.ImageSharp;
using Image = SixLabors.ImageSharp.Image;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Models.DB;
using System;
using System.Collections.Generic;

using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Controllers
{
    public class WebAdminController : LegacyController
    {
        // GET: Admin
        public ActionResult Index()
        {
            if (AppConfig.IsWebAdmin)
            {
                return Redirect("../../");
            }
            else
            {
                return RedirectToAction("Login");
            }

        }

        public ActionResult Login()
        {
            if (AppConfig.IsWebAdmin)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View();
            }

        }

        [HttpPost]
        public JsonResult Login_Submit(string username, string password)
        {
            bool action = true;
            string message = "";

            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();

                var userList = from rm in db.AuthenRoleMenus
                               join mn in db.AuthenMenus on rm.MenuID equals mn.MenuID
                               join ru in db.AuthenRoleUsers on rm.RoleID equals ru.RoleID
                               where mn.MenuCode == "MN05"
                               select new { ru.UserID };

                var q = from c in db.AuthenUsers
                        where c.UserName == username && c.Password == password &&
                        (c.UserType == 'A' || (c.BrokerID == AppConfig.BrokerID && c.UserType != 'A' && userList.Where(u => u.UserID == c.UserID).Count() > 0))
                        select new { c.UserID, c.FullName };

                // --
                if (q.Count() > 0)
                {
                    foreach (var item in q)
                    {
                        AppConfig.SetUserID(item.UserID);
                        AppConfig.SetFullName(item.FullName);
                    }
                }
                else
                {
                    action = false;
                    message = "err1";
                }
            }
            catch (Exception e)
            {
                action = false;
                message = e.Message;
            }


            // --
            var result = new
            {
                Action = action,
                Message = message
            };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index","Home");
        }


        public ActionResult WhyMake()
        {
            if (AppConfig.IsWebAdmin)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        [HttpPost]
        public JsonResult WhyMake_HeaderSubmit(string textNormal, string textLarge)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = (from c in db.WB_WhyMakeHDs select c).Single();
                    q.TextNormal = textNormal;
                    q.TextLarge = textLarge;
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
        public JsonResult WhyMake_ContentDel(int row)
        {
            bool action = true;
            string message = "";

            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = (from c in db.WB_WhyMakeCTs where c.RowID == row select c).Single();
                    db.WB_WhyMakeCTs.DeleteOnSubmit(q);
                    db.SubmitChanges();
                    // --
                    if (!string.IsNullOrEmpty(q.Picture))
                    {
                        string filePath = AppHttp.MapPath("~/" + q.Picture);
                        if (System.IO.File.Exists(filePath)) { System.IO.File.Delete(filePath); }
                    }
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
        public JsonResult WhyMake_ContentSubmit(string formType, int rowID, string textHeader, string textContent, string picture)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    string picPath = "";
                    Image image = null;

                    if (formType == "add")
                    {
                        if (!string.IsNullOrEmpty(picture))
                        {
                            JavaScriptSerializer jss = new JavaScriptSerializer();
                            dynamic dict = jss.Deserialize<dynamic>(picture);
                            string outputImage = Convert.ToString(dict["output"]["image"]);
                            image = ImageClass.Base64ToImage(outputImage.Split(',')[1]);
                            image = ImageClass.HardResizeImage(154, 142, image);
                            string picName = AppConfig.GetDateTimeKey + ".jpg";
                            picPath = "FileResource/WhyMake/" + picName;
                        }

                        // --
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        db.WB_WhyMakeCTs.InsertOnSubmit(new WB_WhyMakeCT
                        {
                            TextHeader = textHeader,
                            TextContent = textContent,
                            Picture = picPath
                        });
                        db.SubmitChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPath))
                        {
                            Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/WhyMake"));
                            image.Save(AppHttp.MapPath("~/" + picPath));
                        }
                    }
                    else if (formType == "edit")
                    {
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        var q = (from c in db.WB_WhyMakeCTs where c.RowID == rowID select c).Single();
                        string picPathOld = q.Picture ?? "";
                        q.TextHeader = textHeader;
                        q.TextContent = textContent;

                        // --
                        if (!string.IsNullOrEmpty(picture))
                        {
                            JavaScriptSerializer jss = new JavaScriptSerializer();
                            dynamic dict = jss.Deserialize<dynamic>(picture);
                            string inputName = Convert.ToString(dict["input"]["name"]);
                            string outputImage = Convert.ToString(dict["output"]["image"]);
                            int outputWidth = Convert.ToInt32(dict["output"]["width"]);
                            int outputHeight = Convert.ToInt32(dict["output"]["height"]);

                            // --
                            string picNameOld = "";
                            try { string[] picSplit = picPathOld.Split('/'); picNameOld = picSplit[picSplit.Length - 1]; }
                            catch { }

                            if (inputName != picNameOld || (inputName == picNameOld && (outputWidth != 154 || outputHeight != 142)))
                            {
                                image = ImageClass.Base64ToImage(outputImage.Split(',')[1]);
                                image = ImageClass.HardResizeImage(154, 142, image);
                                string picName = AppConfig.GetDateTimeKey + ".jpg";
                                picPath = "FileResource/WhyMake/" + picName;
                                // --
                                q.Picture = picPath;
                                Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/WhyMake"));
                                image.Save(AppHttp.MapPath("~/" + picPath));
                            }
                        }
                        else
                        {
                            q.Picture = "";
                        }

                        db.SubmitChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPathOld) && (string.IsNullOrEmpty(picture) || !string.IsNullOrEmpty(picPath)))
                        {
                            string filePath = AppHttp.MapPath("~/" + picPathOld);
                            if (System.IO.File.Exists(filePath)) { System.IO.File.Delete(filePath); }
                        }
                    }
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

        public ActionResult InsureCompany()
        {
            if (AppConfig.IsWebAdmin)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        [HttpPost]
        public JsonResult InsureCompany_Submit(string picture)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    string picPath = "";
                    Image image = null;

                    if (!string.IsNullOrEmpty(picture))
                    {
                        JavaScriptSerializer jss = new JavaScriptSerializer();
                        dynamic dict = jss.Deserialize<dynamic>(picture);
                        string outputImage = Convert.ToString(dict["output"]["image"]);
                        image = ImageClass.Base64ToImage(outputImage.Split(',')[1]);
                        string picName = AppConfig.GetDateTimeKey + ".jpg";
                        picPath = "FileResource/InsCompany/" + picName;
                    }

                    // --
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    db.WB_InsureCompanies.InsertOnSubmit(new WB_InsureCompany
                    {
                        CompName = "",
                        Url = "",
                        LogoPath = picPath
                    });
                    db.SubmitChanges();

                    // --
                    if (!string.IsNullOrEmpty(picPath))
                    {
                        Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/InsCompany"));
                        image.Save(AppHttp.MapPath("~/" + picPath));
                    }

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
        public JsonResult InsureCompany_Delete(int row)
        {
            bool action = true;
            string message = "";

            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = (from c in db.WB_InsureCompanies where c.RowID == row select c).Single();
                    db.WB_InsureCompanies.DeleteOnSubmit(q);
                    db.SubmitChanges();
                    // --
                    if (!string.IsNullOrEmpty(q.LogoPath))
                    {
                        string filePath = AppHttp.MapPath("~/" + q.LogoPath);
                        if (System.IO.File.Exists(filePath)) { System.IO.File.Delete(filePath); }
                    }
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


        public ActionResult SlideHome()
        {
            if (AppConfig.IsWebAdmin)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        [HttpPost]
        public JsonResult SlideHome_Submit(string formType, int rowID, string headText1, string headText2, string detailText1, string detailText2, string picture) {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    string picPath = "";
                    Image image = null;

                    if (formType == "add")
                    {
                        if (!string.IsNullOrEmpty(picture))
                        {
                            JavaScriptSerializer jss = new JavaScriptSerializer();
                            dynamic dict = jss.Deserialize<dynamic>(picture);
                            string outputImage = Convert.ToString(dict["output"]["image"]);
                            image = ImageClass.Base64ToImage(outputImage.Split(',')[1]);
                            image = ImageClass.HardResizeImage(1920, 763, image);
                            string picName = AppConfig.GetDateTimeKey + ".jpg";
                            picPath = "FileResource/SlideHome/" + picName;
                        }

                        // --
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        db.WB_SlideHomes.InsertOnSubmit(new WB_SlideHome
                        {
                            SlideHeadText_1 = headText1,
                            SlideHeadText_2 = headText2,
                            SlideDetailText_1 = detailText1,
                            SlideDetailText_2 = detailText2,
                            SlidePic = picPath
                        });
                        db.SubmitChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPath))
                        {
                            Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/SlideHome"));
                            image.Save(AppHttp.MapPath("~/" + picPath));
                        }
                    }
                    else if (formType == "edit")
                    {
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        var q = (from c in db.WB_SlideHomes where c.RowID == rowID select c).Single();
                        string picPathOld = q.SlidePic ?? "";
                        q.SlideHeadText_1 = headText1;
                        q.SlideHeadText_2 = headText2;
                        q.SlideDetailText_1 = detailText1;
                        q.SlideDetailText_2 = detailText2;

                        // --
                        if (!string.IsNullOrEmpty(picture))
                        {
                            JavaScriptSerializer jss = new JavaScriptSerializer();
                            dynamic dict = jss.Deserialize<dynamic>(picture);
                            string inputName = Convert.ToString(dict["input"]["name"]);
                            string outputImage = Convert.ToString(dict["output"]["image"]);
                            int outputWidth = Convert.ToInt32(dict["output"]["width"]);
                            int outputHeight = Convert.ToInt32(dict["output"]["height"]);

                            // --
                            string picNameOld = "";
                            try { string[] picSplit = picPathOld.Split('/'); picNameOld = picSplit[picSplit.Length - 1]; }
                            catch { }

                            if (inputName != picNameOld || (inputName == picNameOld && (outputWidth != 154 || outputHeight != 142)))
                            {
                                image = ImageClass.Base64ToImage(outputImage.Split(',')[1]);
                                image = ImageClass.HardResizeImage(1920, 763, image);
                                string picName = AppConfig.GetDateTimeKey + ".jpg";
                                picPath = "FileResource/SlideHome/" + picName;
                                // --
                                q.SlidePic = picPath;
                                Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/SlideHome"));
                                image.Save(AppHttp.MapPath("~/" + picPath));
                            }
                        }
                        else
                        {
                            q.SlidePic = "";
                        }

                        db.SubmitChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPathOld) && (string.IsNullOrEmpty(picture) || !string.IsNullOrEmpty(picPath)))
                        {
                            string filePath = AppHttp.MapPath("~/" + picPathOld);
                            if (System.IO.File.Exists(filePath)) { System.IO.File.Delete(filePath); }
                        }
                    }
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
        public JsonResult SlideHome_Delete(int row)
        {
            bool action = true;
            string message = "";

            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = (from c in db.WB_SlideHomes where c.RowID == row select c).Single();
                    db.WB_SlideHomes.DeleteOnSubmit(q);
                    db.SubmitChanges();
                    // --
                    if (!string.IsNullOrEmpty(q.SlidePic))
                    {
                        string filePath = AppHttp.MapPath("~/" + q.SlidePic);
                        if (System.IO.File.Exists(filePath)) { System.IO.File.Delete(filePath); }
                    }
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