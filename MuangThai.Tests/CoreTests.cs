using System.Net;
using System.Text;
using System.Web.Services.Protocols;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using MuangThai.Web.Infrastructure;
using MuangThai.Web.Models.AppClass;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MuangThai.Tests;

public class ImageTests
{
    [Fact]
    public void HardResize_ProducesExactTargetSize()
    {
        using var src = new Image<Rgb24>(1000, 1000);
        var img = ImageClass.HardResizeImage(154, 142, src);
        Assert.Equal(154, img.Width);
        Assert.Equal(142, img.Height);
    }
}

public class JsonBodyBindingTests
{
    [Fact]
    public async Task JsonBody_IsExposedAsFlatAndNestedValues()
    {
        var http = new DefaultHttpContext();
        http.Request.ContentType = "application/json";
        http.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"email":"a@b.c","model":{"CarBrand":"TOYO","List":[{"ItemID":"1"}]},"flag":true}"""));
        var ctx = new ValueProviderFactoryContext(new ActionContext(http, new RouteData(), new ActionDescriptor()));
        await new JsonBodyValueProviderFactory().CreateValueProviderAsync(ctx);
        var vp = Assert.Single(ctx.ValueProviders);
        Assert.Equal("a@b.c", vp.GetValue("email").FirstValue);
        Assert.Equal("TOYO", vp.GetValue("model.CarBrand").FirstValue);
        Assert.Equal("1", vp.GetValue("model.List[0].ItemID").FirstValue);
        Assert.Equal("true", vp.GetValue("flag").FirstValue);
    }
}

public class SoapShimTests
{
    private sealed class Proxy : SoapHttpClientProtocol
    {
        [SoapDocumentMethod("http://t.org/Echo", RequestNamespace = "http://t.org/", ResponseNamespace = "http://t.org/")]
        public string Echo(string text, int n) => (string)Invoke("Echo", new object[] { text, n })[0];
    }

    [Fact]
    public void Invoke_SendsSoap11AndParsesResult()
    {
        var listener = new HttpListener();
        var url = $"http://localhost:{Random.Shared.Next(20000, 40000)}/";
        listener.Prefixes.Add(url);
        listener.Start();
        string? action = null, body = null;
        var server = Task.Run(() =>
        {
            var c = listener.GetContext();
            action = c.Request.Headers["SOAPAction"];
            body = new StreamReader(c.Request.InputStream).ReadToEnd();
            var resp = Encoding.UTF8.GetBytes("""<?xml version="1.0"?><soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/"><soap:Body><EchoResponse xmlns="http://t.org/"><EchoResult>hello สวัสดี</EchoResult></EchoResponse></soap:Body></soap:Envelope>""");
            c.Response.ContentType = "text/xml; charset=utf-8";
            c.Response.OutputStream.Write(resp);
            c.Response.Close();
        });
        var result = new Proxy { Url = url }.Echo("x<y", 7);
        server.Wait(5000);
        listener.Stop();
        Assert.Equal("hello สวัสดี", result);
        Assert.Equal("\"http://t.org/Echo\"", action);
        Assert.Contains("<Echo xmlns=\"http://t.org/\">", body);
        Assert.Contains("x&lt;y", body);
        Assert.Contains(">7<", body);
    }

    [Fact]
    public void Invoke_ThrowsOnSoapFault()
    {
        var listener = new HttpListener();
        var url = $"http://localhost:{Random.Shared.Next(40001, 60000)}/";
        listener.Prefixes.Add(url);
        listener.Start();
        Task.Run(() =>
        {
            var c = listener.GetContext();
            var resp = Encoding.UTF8.GetBytes("""<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/"><soap:Body><soap:Fault><faultcode>soap:Server</faultcode><faultstring>boom</faultstring></soap:Fault></soap:Body></soap:Envelope>""");
            c.Response.StatusCode = 500;
            c.Response.OutputStream.Write(resp);
            c.Response.Close();
        });
        var ex = Assert.Throws<SoapException>(() => new Proxy { Url = url }.Echo("a", 1));
        listener.Stop();
        Assert.Contains("boom", ex.Message);
    }
}
