using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using MuangThai.Web.Authentication;
using MuangThai.Web.Authentication.Handlers;
using MuangThai.Web.Authentication.Policies;
using MuangThai.Web.Configuration;
using MuangThai.Web.Data;
using MuangThai.Web.Filters;
using MuangThai.Web.Reports.DataProviders;
using MuangThai.Web.Services.Authentication;
using MuangThai.Web.Services.FileStorage;
using MuangThai.Web.Services.Interfaces;
using MuangThai.Web.Services.Quotation;
using MuangThai.Web.Utilities;

namespace MuangThai.Web.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>ตัวเลือกการตั้งค่า (Storage / Auth)</summary>
    public static IServiceCollection AddMtiOptions(this IServiceCollection s, IConfiguration c)
    {
        s.Configure<StorageOptions>(c.GetSection(StorageOptions.Section));
        s.Configure<AuthOptions>(c.GetSection(AuthOptions.Section));
        return s;
    }

    /// <summary>EF Core (Database First, ไม่เปลี่ยน schema) — connection string จาก ConnectionStrings:MuangThaiDemoConnectionString</summary>
    public static IServiceCollection AddMtiData(this IServiceCollection s, IConfiguration c)
    {
        var cs = c.GetConnectionString("MuangThaiDemoConnectionString");
        if (!string.IsNullOrWhiteSpace(cs))
        {
            var b = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(cs);
            if (!cs.Contains("TrustServerCertificate", StringComparison.OrdinalIgnoreCase)) b.TrustServerCertificate = true;
            b.MultipleActiveResultSets = true;   // โค้ดเดิมรันคิวรีซ้อนใน foreach
            cs = b.ConnectionString;
        }
        s.AddDbContextFactory<MtiDbContext>(o => o.UseSqlServer(string.IsNullOrWhiteSpace(cs) ? "Server=(local);Database=MTI_MOTORQA_OLD;Trusted_Connection=True;TrustServerCertificate=True" : cs));
        return s;
    }

    /// <summary>Cookie Authentication (2 scheme: Member/Admin) + Claims/Policies + Anti-forgery + Rate limiting + Data Protection</summary>
    public static IServiceCollection AddMtiSecurity(this IServiceCollection s, IConfiguration c, IWebHostEnvironment env)
    {
        var auth = c.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? new AuthOptions();
        var storage = c.GetSection(StorageOptions.Section).Get<StorageOptions>() ?? new StorageOptions();

        // Data Protection keys อยู่นอกโฟลเดอร์ publish (เปลี่ยนเป็น path ถาวร/แชร์ได้ผ่าน Storage:DataProtectionKeys ถ้ามีหลาย server)
        var keys = Path.IsPathRooted(storage.DataProtectionKeys) ? storage.DataProtectionKeys : Path.Combine(env.ContentRootPath, storage.DataProtectionKeys);
        Directory.CreateDirectory(keys);
        s.AddDataProtection().SetApplicationName("MuangThai.Web").PersistKeysToFileSystem(new DirectoryInfo(keys));

        void Cookie(CookieAuthenticationOptions o, string name)
        {
            o.Cookie.Name = name;
            o.Cookie.HttpOnly = true;
            o.Cookie.SameSite = SameSiteMode.Lax;
            o.Cookie.SecurePolicy = auth.SecureCookies ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
            o.ExpireTimeSpan = TimeSpan.FromMinutes(auth.IdleMinutes);
            o.SlidingExpiration = true;
            o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = StatusCodes.Status401Unauthorized; return Task.CompletedTask; };
            o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = StatusCodes.Status403Forbidden; return Task.CompletedTask; };
            o.Events.OnValidatePrincipal = async ctx =>
            {
                // Absolute lifetime (ไม่ถูกต่ออายุด้วย sliding): หมดเวลาแล้วต้องล็อกอินใหม่
                if (ctx.Properties.Items.TryGetValue("abs", out var v) && long.TryParse(v, out var t) &&
                    DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(t) > TimeSpan.FromHours(auth.AbsoluteHours))
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(ctx.Scheme.Name);
                }
            };
        }

        s.AddAuthentication(o => { o.DefaultScheme = AuthSchemes.Member; o.DefaultChallengeScheme = AuthSchemes.Member; })
         .AddCookie(AuthSchemes.Member, o => Cookie(o, ".MtiMember"))
         .AddCookie(AuthSchemes.Admin, o => Cookie(o, ".MtiAdmin"));
        s.AddAuthorization(MtiPolicies.Register);
        s.AddSingleton<IAuthorizationHandler, OrderOwnerHandler>();

        s.AddAntiforgery(o =>
        {
            o.HeaderName = "X-XSRF-TOKEN";
            o.Cookie.Name = ".MtiAF";
            o.Cookie.HttpOnly = true;
            o.Cookie.SameSite = SameSiteMode.Lax;
            o.Cookie.SecurePolicy = auth.SecureCookies ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
        });

        s.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = auth.LoginPermitPerMinute, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        });

        // Session ใช้เก็บข้อมูลชั่วคราวเท่านั้น (รายการไฟล์แนบระหว่างกรอกฟอร์ม) — ตัวตนผู้ใช้อยู่ใน cookie/claims
        s.AddDistributedMemoryCache();
        s.AddSession(o =>
        {
            o.IdleTimeout = TimeSpan.FromMinutes(Math.Max(auth.IdleMinutes, 30));
            o.Cookie.Name = ".MtiSession"; o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; o.Cookie.SameSite = SameSiteMode.Lax;
            o.Cookie.SecurePolicy = auth.SecureCookies ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
        });
        return s;
    }

    public static IServiceCollection AddMtiMvc(this IServiceCollection s)
    {
        s.AddHttpContextAccessor();
        var mvc = s.AddControllers(o =>
        {
            o.ValueProviderFactories.Insert(0, new JsonBodyValueProviderFactory());   // JSON body → พารามิเตอร์แบบ MVC 5
            o.MaxIAsyncEnumerableBufferLimit = int.MaxValue;
            o.Filters.Add<CsrfValidationFilter>();                // CSRF: ทุกคำขอที่เปลี่ยนข้อมูล
            o.Filters.AddService<ApiExceptionFilter>();
        }).AddNewtonsoftJson(o => o.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver());
        s.AddScoped<ApiExceptionFilter>();
        s.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o => o.MultipartBodyLengthLimit = 100L * 1024 * 1024);
        s.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database", tags: ["ready"]);
        return s;
    }

    /// <summary>บริการระดับ Application (Authentication / FileStorage / Quotation / Reporting)</summary>
    public static IServiceCollection AddMtiServices(this IServiceCollection s)
    {
        s.AddScoped<IAuthService, AuthService>();
        s.AddScoped<IQuotationService, QuotationService>();
        s.AddScoped<IReportAccessProvider, ReportAccessProvider>();
        s.AddDevExpressControls();
        s.ConfigureReportingServices(c => c.DisableCheckForCustomControllers().ConfigureWebDocumentViewer(v => v.UseCachedReportSourceBuilder()));
        // ต้องลงทะเบียนหลัง ConfigureReportingServices เพื่อทับ resolver เริ่มต้นของ DevExpress
        s.Replace(ServiceDescriptor.Scoped<DevExpress.XtraReports.Web.WebDocumentViewer.IWebDocumentViewerReportResolver, MtiReportResolver>());
        s.AddSingleton<IFileStorage, PrivateFileStorage>();
        s.AddHostedService<TempUploadCleanupService>();
        s.AddHostedService<MuangThai.Web.Services.Integrations.MtiCacheWarmupService>();
        return s;
    }
}
