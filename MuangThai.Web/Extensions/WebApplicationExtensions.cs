using DevExpress.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using MuangThai.Web.Data;
using MuangThai.Web.Middleware;
using MuangThai.Web.Services.Interfaces;
using MuangThai.Web.Utilities;

namespace MuangThai.Web.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>เชื่อมจุดที่โค้ดเดิม (static helper) ต้องใช้บริการ ก่อนเริ่มรับคำขอ</summary>
    public static void WireLegacyStatics(this WebApplication app)
    {
        MtiDb.Configure(app.Services.GetRequiredService<IDbContextFactory<MtiDbContext>>());
        AppHttp.Configure(app.Services.GetRequiredService<IHttpContextAccessor>(), app.Environment, app.Configuration);
    }

    public static WebApplication UseMtiPipeline(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<SecurityMiddleware>();
        if (!app.Environment.IsDevelopment()) { app.UseHsts(); app.UseHttpsRedirection(); }

        // เนื้อหาเว็บสาธารณะที่ผู้ดูแลอัปโหลด (/FileResource/...) — ไม่ใช่เอกสารส่วนบุคคล
        var storage = app.Services.GetRequiredService<IFileStorage>();
        var pub = Path.Combine(storage.PublicRoot, "FileResource"); Directory.CreateDirectory(pub);
        // wwwroot = ผลลัพธ์ build ของ Angular — index.html ห้ามแคช (อ้างชื่อไฟล์ chunk ที่เปลี่ยนทุก build) ส่วนไฟล์ที่มี hash แคชได้
        app.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = ctx =>
            {
                if (ctx.File.Name.Equals("index.html", StringComparison.OrdinalIgnoreCase))
                    ctx.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            },
        });
        app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(pub), RequestPath = "/FileResource" });

        app.UseDevExpressControls();
        app.UseRouting();
        app.UseSession();
        app.UseMiddleware<PrincipalMergeMiddleware>();
        app.UseRateLimiter();
        app.UseAuthorization();
        return app;
    }

    public static void MapMtiEndpoints(this WebApplication app)
    {
        app.MapControllers();
        app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
        app.MapHealthChecks("/health/ready", new() { Predicate = r => r.Tags.Contains("ready") });
        // API ที่ไม่พบต้องได้ 404 (ไม่ใช่ index.html) ส่วน path อื่นเป็น SPA route
        app.MapFallback("/api/{**path}", () => Results.NotFound());
        app.MapFallbackToFile("index.html", new StaticFileOptions
        {
            OnPrepareResponse = ctx => ctx.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate",
        });
    }
}
