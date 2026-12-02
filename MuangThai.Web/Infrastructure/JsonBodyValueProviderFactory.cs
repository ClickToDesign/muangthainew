using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json.Linq;

namespace MuangThai.Web.Infrastructure;

/// <summary>
/// ให้ action แบบพารามิเตอร์ธรรมดา (เช่น Login_Submit(string email, string password)) รับค่าจาก JSON body ได้
/// เหมือน JsonValueProviderFactory ของ ASP.NET MVC 5 เดิม (ซึ่ง AngularJS/Angular ส่ง $http.post(url, {…}) มา)
/// ค่าซ้อนกันจะถูกกระจายเป็นชื่อแบบ "a.b" และ "a[0]" ให้ตรงกับการ bind ของ MVC
/// </summary>
public sealed class JsonBodyValueProviderFactory : IValueProviderFactory
{
    public async Task CreateValueProviderAsync(ValueProviderFactoryContext context)
    {
        var request = context.ActionContext.HttpContext.Request;
        if (request.ContentType == null || !request.ContentType.Contains("json", StringComparison.OrdinalIgnoreCase)) return;

        request.EnableBuffering();
        string body;
        using (var reader = new StreamReader(request.Body, leaveOpen: true))
            body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        if (string.IsNullOrWhiteSpace(body)) return;

        JToken token;
        try { token = JToken.Parse(body); } catch { return; }

        var values = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>(StringComparer.OrdinalIgnoreCase);
        Flatten(token, "", values);
        context.ValueProviders.Add(new JQueryFormValueProvider(BindingSource.Form, values, CultureInfo.InvariantCulture));
    }

    private static void Flatten(JToken token, string prefix, Dictionary<string, Microsoft.Extensions.Primitives.StringValues> acc)
    {
        switch (token)
        {
            case JObject obj:
                foreach (var p in obj.Properties())
                    Flatten(p.Value, prefix.Length == 0 ? p.Name : prefix + "." + p.Name, acc);
                break;
            case JArray arr:
                for (int i = 0; i < arr.Count; i++) Flatten(arr[i], $"{prefix}[{i}]", acc);
                break;
            case JValue v when v.Type != JTokenType.Null:
                acc[prefix] = v.Type == JTokenType.Date
                    ? ((DateTime)v.Value!).ToString("o", CultureInfo.InvariantCulture)
                    : Convert.ToString(v.Value, CultureInfo.InvariantCulture) ?? "";
                if (v.Type == JTokenType.Boolean) acc[prefix] = ((bool)v.Value!) ? "true" : "false";
                break;
        }
    }
}
