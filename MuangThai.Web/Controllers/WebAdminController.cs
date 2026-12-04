using SixLabors.ImageSharp;
using Image = SixLabors.ImageSharp.Image;
using MuangThai.Web.Models.AppClass;
using MuangThai.Web.Data;
using System;
using Microsoft.AspNetCore.Authorization;
using MuangThai.Web.Authentication.Policies;
using System.Collections.Generic;

using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using System.Web.Script.Serialization;

namespace MuangThai.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    [Authorize(Policy = MtiPolicies.Admin)]
    public class WebAdminController : LegacyController
    {
        // GET: Admin
        
        [HttpPost]
        public JsonResult WhyMake_HeaderSubmit(string textNormal, string textLarge)
        {
            bool action = true;
            string message = "";
            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    MtiDbContext db = MtiDb.Create();
                    var q = (from c in db.WB_WhyMakeHDs select c).Single();
                    q.TextNormal = textNormal;
                    q.TextLarge = textLarge;
                    db.SaveChanges();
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
                    MtiDbContext db = MtiDb.Create();
                    var q = (from c in db.WB_WhyMakeCTs where c.RowID == row select c).Single();
                    db.WB_WhyMakeCTs.Remove(q);
                    db.SaveChanges();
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
                        MtiDbContext db = MtiDb.Create();
                        db.WB_WhyMakeCTs.Add(new WB_WhyMakeCT
                        {
                            TextHeader = textHeader,
                            TextContent = textContent,
                            Picture = picPath
                        });
                        db.SaveChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPath))
                        {
                            Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/WhyMake"));
                            image.Save(AppHttp.MapPath("~/" + picPath));
                        }
                    }
                    else if (formType == "edit")
                    {
                        MtiDbContext db = MtiDb.Create();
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

                        db.SaveChanges();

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
                    MtiDbContext db = MtiDb.Create();
                    db.WB_InsureCompanies.Add(new WB_InsureCompany
                    {
                        CompName = "",
                        Url = "",
                        LogoPath = picPath
                    });
                    db.SaveChanges();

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
                    MtiDbContext db = MtiDb.Create();
                    var q = (from c in db.WB_InsureCompanies where c.RowID == row select c).Single();
                    db.WB_InsureCompanies.Remove(q);
                    db.SaveChanges();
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
                        MtiDbContext db = MtiDb.Create();
                        db.WB_SlideHomes.Add(new WB_SlideHome
                        {
                            SlideHeadText_1 = headText1,
                            SlideHeadText_2 = headText2,
                            SlideDetailText_1 = detailText1,
                            SlideDetailText_2 = detailText2,
                            SlidePic = picPath
                        });
                        db.SaveChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPath))
                        {
                            Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/SlideHome"));
                            image.Save(AppHttp.MapPath("~/" + picPath));
                        }
                    }
                    else if (formType == "edit")
                    {
                        MtiDbContext db = MtiDb.Create();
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

                        db.SaveChanges();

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
                    MtiDbContext db = MtiDb.Create();
                    var q = (from c in db.WB_SlideHomes where c.RowID == row select c).Single();
                    db.WB_SlideHomes.Remove(q);
                    db.SaveChanges();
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