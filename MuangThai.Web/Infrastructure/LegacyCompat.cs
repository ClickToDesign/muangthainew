using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace MuangThai.Web.Infrastructure
{
    public enum JsonRequestBehavior { AllowGet, DenyGet }

    /// <summary>Controller ฐานที่รองรับ Json(data, JsonRequestBehavior.AllowGet) แบบ MVC 5 เดิม</summary>
    public abstract class LegacyController : Controller
    {
        protected SessionBag Session => AppHttp.Session;
        protected JsonResult Json(object? data, JsonRequestBehavior behavior) => base.Json(data);
        protected ContentResult Content(string content, string contentType, System.Text.Encoding encoding)
            => new() { Content = content, ContentType = contentType + "; charset=" + encoding.WebName };
    }
}

namespace System.Web.Script.Serialization
{
    /// <summary>ตัวแทน JavaScriptSerializer เดิม โดยใช้ Newtonsoft.Json</summary>
    public class JavaScriptSerializer
    {
        public int MaxJsonLength { get; set; } = int.MaxValue;
        public int RecursionLimit { get; set; } = 100;
        public string Serialize(object? obj) => JsonConvert.SerializeObject(obj);
        public T? Deserialize<T>(string input) => JsonConvert.DeserializeObject<T>(input);
        public object? Deserialize(string input, Type type) => JsonConvert.DeserializeObject(input, type);
        public object? DeserializeObject(string input) => JsonConvert.DeserializeObject(input);
    }
}
