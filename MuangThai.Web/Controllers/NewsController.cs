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
    public class NewsController : LegacyController
    {
        // GET: News
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult News_GetData(int pageSize, int pageNumber)
        {
            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var q = from c in db.WB_News orderby c.NewsID descending select new { c.NewsID, c.NewsHeader, c.NewsDetail, c.NewsPic, c.CreateDate };

                int totalCount = q.Count();


                var data = q.AsEnumerable().Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(c => new
                {
                    NewsID = c.NewsID,
                    NewsHeader = c.NewsHeader,
                    NewsDetail = c.NewsDetail,
                    NewsPic = c.NewsPic ?? "",
                    CreateDate = c.CreateDate.ToString("d MMMM yyyy")
                });

                var result = new
                {
                    Data = data,
                    TotalCount = totalCount
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult News_Delete(int row)
        {
            bool action = true;
            string message = "";

            if (AppConfig.IsWebAdmin)
            {
                try
                {
                    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                    var q = (from c in db.WB_News where c.NewsID == row select c).Single();
                    db.WB_News.DeleteOnSubmit(q);
                    db.SubmitChanges();
                    // --
                    if (!string.IsNullOrEmpty(q.NewsPic))
                    {
                        string filePath = AppHttp.MapPath("~/" + q.NewsPic);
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
        public JsonResult NewsForm_Submit(string formType, int newsID, string newsHeader, string newsDetail, string picture)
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
                            //image = ImageClass.HardResizeImage(1920, 763, image);
                            string picName = AppConfig.GetDateTimeKey + ".jpg";
                            picPath = "FileResource/News/" + picName;
                        }

                        // --
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        db.WB_News.InsertOnSubmit(new WB_New
                        {
                            NewsHeader = newsHeader,
                            NewsDetail = newsDetail,
                            NewsPic = picPath,
                            CreateDate = DateTime.Now
                        });
                        db.SubmitChanges();

                        // --
                        if (!string.IsNullOrEmpty(picPath))
                        {
                            Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/News"));
                            image.Save(AppHttp.MapPath("~/" + picPath));
                        }
                    }
                    else if (formType == "edit")
                    {
                        LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                        var q = (from c in db.WB_News where c.NewsID == newsID select c).Single();
                        string picPathOld = q.NewsPic ?? "";
                        q.NewsHeader = newsHeader;
                        q.NewsDetail = newsDetail;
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
                                string picName = AppConfig.GetDateTimeKey + ".jpg";
                                picPath = "FileResource/News/" + picName;
                                // --
                                q.NewsPic = picPath;
                                Directory.CreateDirectory(AppHttp.MapPath("~/FileResource/News"));
                                image.Save(AppHttp.MapPath("~/" + picPath));
                            }
                        }
                        else
                        {
                            q.NewsPic = "";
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

        /// <summary>ข้อมูลข่าวแบบ JSON สำหรับหน้า SPA (หน้า Razor เดิมใช้ ViewData)</summary>
        [HttpGet]
        public JsonResult News_GetDetail(int id)
        {
            using (var db = new LinqDataClassesDataContext())
            {
                var q = db.WB_News.Where(c => c.NewsID == id).Select(c => new { c.NewsID, c.NewsHeader, c.NewsDetail, c.NewsPic, c.CreateDate }).FirstOrDefault();
                return Json(q, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Detail(int id)
        {
            try
            {
                LinqDataClassesDataContext db = new LinqDataClassesDataContext();
                var q = (from c in db.WB_News where c.NewsID == id select new { c.NewsHeader, c.NewsDetail, c.NewsPic, c.CreateDate }).Single();
                ViewData["NewsHeader"] = q.NewsHeader;
                ViewData["NewsDetail"] = q.NewsDetail;
                ViewData["NewsPic"] = q.NewsPic;
                ViewData["CreateDate"] = q.CreateDate.ToString("d MMMM yyyy");
                return View();
            }
            catch
            {
                return RedirectToAction("index", "news");
            }

        }

    }
}