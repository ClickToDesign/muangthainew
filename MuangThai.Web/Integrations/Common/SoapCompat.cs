// ตัวแทน System.Web.Services (ASMX client proxy) เดิม ที่ไม่มีใน .NET สมัยใหม่
// ใช้ SOAP 1.1 แบบ document/literal/wrapped ผ่าน HttpClient + XmlSerializer
// เพื่อให้ Web Reference เดิม 4 ตัว (MTIService, MTIBlueService, MTILookupDataService, MTISVRunning) ทำงานได้โดยไม่ต้องแก้จุดเรียกใช้
using System.ComponentModel;
using System.Net;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace System.Web.Services
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public sealed class WebServiceBindingAttribute : Attribute
    {
        public string Name { get; set; } = "";
        public string Namespace { get; set; } = "";
        public string Location { get; set; } = "";
    }
}

namespace System.Web.Services.Description
{
    public enum SoapBindingUse { Default, Encoded, Literal }
}

namespace System.Web.Services.Protocols
{
    public enum SoapParameterStyle { Default, Bare, Wrapped }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class SoapDocumentMethodAttribute : Attribute
    {
        public SoapDocumentMethodAttribute() { }
        public SoapDocumentMethodAttribute(string action) { Action = action; }
        public string Action { get; set; } = "";
        public string RequestNamespace { get; set; } = "";
        public string ResponseNamespace { get; set; } = "";
        public Description.SoapBindingUse Use { get; set; }
        public SoapParameterStyle ParameterStyle { get; set; }
        public string? RequestElementName { get; set; }
        public string? ResponseElementName { get; set; }
        public bool OneWay { get; set; }
    }

    public class InvokeCompletedEventArgs : AsyncCompletedEventArgs
    {
        private readonly object[] _results;
        internal InvokeCompletedEventArgs(Exception? error, bool cancelled, object? userState, object[] results)
            : base(error, cancelled, userState) { _results = results; }
        public object[] Results { get { RaiseExceptionIfNecessary(); return _results; } }
    }

    public class SoapException : Exception
    {
        public SoapException(string message, string? code = null) : base(message) { Code = code; }
        public string? Code { get; }
    }

    public abstract class SoapHttpClientProtocol : Component
    {
        private static readonly HttpClient Http = new(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        }) { Timeout = Threading.Timeout.InfiniteTimeSpan };

        public string Url { get; set; } = "";
        public int Timeout { get; set; } = 100000;
        public bool UseDefaultCredentials { get; set; }
        public ICredentials? Credentials { get; set; }
        public bool PreAuthenticate { get; set; }
        public string UserAgent { get; set; } = "MuangThai.Web";
        public CookieContainer? CookieContainer { get; set; }

        protected bool IsLocalFileSystemWebService(string? url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return Uri.TryCreate(url, UriKind.Absolute, out var u) && u.IsLoopback;
        }

        protected void CancelAsync(object? userState) { }

        /// <summary>
        /// เมธอดอ่านอย่างเดียวที่ผลเปลี่ยนไม่บ่อย → แคชในหน่วยความจำ (ลดการเรียก SOAP ซ้ำ ๆ ที่ช้า)
        /// ข้อมูลอ้างอิง (ยี่ห้อ/รุ่น/ปี/จังหวัด/คำนำหน้า ฯลฯ) 1 ชั่วโมง, ผลเบี้ยจากตารางอัตรา 10 นาที — ไม่แคชผลที่ผิดพลาด
        /// </summary>
        private static TimeSpan? CacheTtl(string m) => m switch
        {
            "GetAllCoverageFromRateOnWebServiceByJSONFormat" => TimeSpan.FromMinutes(10),
            "GetBrand" or "GetModelByVehCode" or "GetYear" or "GetEngineSizeAfterYear" or "GetDoorAfterEngineSize"
                or "GetTransmissionAfterDoor" or "GetFuelTypeAfterTransmission" or "GetProvinceList"
                or "GetInitial_DS" or "GetOccupation_DS" or "GetNationality_DS" or "GetTumAmpPro_DS" => TimeSpan.FromHours(1),
            _ => null,
        };

        protected object[] Invoke(string methodName, object?[] parameters)
        {
            var ttl = CacheTtl(methodName);
            if (ttl == null) return InvokeUncached(methodName, parameters);

            var key = GetType().Name + "|" + methodName + "|" + Newtonsoft.Json.JsonConvert.SerializeObject(parameters);
            var hit = MuangThai.Web.Utilities.ShortCache.GetOrAdd(key, ttl.Value, () => InvokeUncached(methodName, parameters),
                r => r != null && r.Length > 0 && r[0] != null && !(r[0] is string str && string.IsNullOrWhiteSpace(str)));
            // DataSet เป็นอ็อบเจ็กต์ที่แก้ไขได้ → ส่งสำเนาให้ผู้เรียกเสมอ
            return hit.Select(o => o is System.Data.DataSet ds ? ds.Copy() : o).ToArray();
        }

        private object[] InvokeUncached(string methodName, object?[] parameters)
        {
            using var cts = new CancellationTokenSource(Timeout > 0 ? Timeout : Threading.Timeout.Infinite);
            return InvokeCoreAsync(methodName, parameters, cts.Token).GetAwaiter().GetResult();
        }

        protected void InvokeAsync(string methodName, object?[] parameters, SendOrPostCallback callback, object? userState)
        {
            Task.Run(async () =>
            {
                InvokeCompletedEventArgs args;
                try
                {
                    using var cts = new CancellationTokenSource(Timeout > 0 ? Timeout : Threading.Timeout.Infinite);
                    var r = await InvokeCoreAsync(methodName, parameters, cts.Token);
                    args = new InvokeCompletedEventArgs(null, false, userState, r);
                }
                catch (Exception ex) { args = new InvokeCompletedEventArgs(ex, false, userState, Array.Empty<object>()); }
                callback(args);
            });
        }

        private async Task<object[]> InvokeCoreAsync(string methodName, object?[] parameters, CancellationToken ct)
        {
            var method = GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .First(m => m.Name == methodName && m.GetCustomAttribute<SoapDocumentMethodAttribute>() != null);
            var attr = method.GetCustomAttribute<SoapDocumentMethodAttribute>()!;
            var reqNs = XNamespace.Get(attr.RequestNamespace);
            var resNs = string.IsNullOrEmpty(attr.ResponseNamespace) ? attr.RequestNamespace : attr.ResponseNamespace;
            var ps = method.GetParameters();

            var body = new XElement(reqNs + (attr.RequestElementName ?? methodName));
            for (int i = 0; i < ps.Length; i++)
            {
                var value = parameters[i];
                var ser = GetSerializer(ps[i].ParameterType, ps[i].Name!, attr.RequestNamespace);
                var doc = new XDocument();
                using (var w = doc.CreateWriter())
                    ser.Serialize(w, value, NoNamespaces());
                body.Add(doc.Root);
            }

            XNamespace soap = "http://schemas.xmlsoap.org/soap/envelope/";
            var envelope = new XDocument(new XDeclaration("1.0", "utf-8", null),
                new XElement(soap + "Envelope",
                    new XAttribute(XNamespace.Xmlns + "soap", soap.NamespaceName),
                    new XElement(soap + "Body", body)));

            using var req = new HttpRequestMessage(HttpMethod.Post, Url)
            {
                Content = new StringContent(envelope.Declaration + Environment.NewLine + envelope.ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "text/xml")
            };
            req.Headers.Add("SOAPAction", "\"" + attr.Action + "\"");
            req.Headers.UserAgent.ParseAdd(UserAgent);

            using var res = await Http.SendAsync(req, ct);
            var text = await res.Content.ReadAsStringAsync(ct);
            XDocument respDoc;
            try { respDoc = XDocument.Parse(text); }
            catch (XmlException) { throw new WebException($"HTTP {(int)res.StatusCode}: {text}"); }

            var respBody = respDoc.Root?.Element(soap + "Body");
            var fault = respBody?.Element(soap + "Fault");
            if (fault != null)
                throw new SoapException(fault.Element("faultstring")?.Value ?? "SOAP Fault", fault.Element("faultcode")?.Value);
            if (!res.IsSuccessStatusCode) throw new WebException($"HTTP {(int)res.StatusCode}");

            if (method.ReturnType == typeof(void)) return Array.Empty<object>();

            var wrapper = respBody?.Elements().FirstOrDefault();
            var resultEl = wrapper?.Elements().FirstOrDefault(e => e.Name.LocalName == methodName + "Result")
                           ?? wrapper?.Elements().FirstOrDefault();
            if (resultEl == null)
            {
                if (method.ReturnType == typeof(string) || !method.ReturnType.IsValueType && wrapper != null && !wrapper.HasElements) return new object?[] { null }!;
                throw new SoapException("ไม่พบผลลัพธ์ใน SOAP response ของ " + methodName + ": " + (text.Length > 300 ? text[..300] : text));
            }

            var rser = GetSerializer(method.ReturnType, resultEl.Name.LocalName, resultEl.Name.NamespaceName);
            using var reader = resultEl.CreateReader();
            return new[] { rser.Deserialize(reader)! };
        }

        // XmlSerializer ที่สร้างด้วย XmlRootAttribute ไม่ถูกแคชโดย .NET และการสร้างพร้อมกันครั้งแรก (เช่น DataSet) ทำให้ผลลัพธ์เป็น null
        // จึงแคชและสร้างทีละตัว
        private static readonly Dictionary<(Type, string, string), XmlSerializer> SerializerCache = new();
        private static XmlSerializer GetSerializer(Type type, string root, string ns)
        {
            lock (SerializerCache)
            {
                if (!SerializerCache.TryGetValue((type, root, ns), out var s))
                    SerializerCache[(type, root, ns)] = s = new XmlSerializer(type, new XmlRootAttribute(root) { Namespace = ns });
                return s;
            }
        }

        private static XmlSerializerNamespaces NoNamespaces()
        {
            var n = new XmlSerializerNamespaces();
            n.Add("", "");
            return n;
        }
    }
}
