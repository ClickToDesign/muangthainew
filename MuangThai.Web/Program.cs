using System.Globalization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using MuangThai.Web.Data;
using MuangThai.Web.Infrastructure;

// ---- โหลด .env (ค้นหาขึ้นไปจากโฟลเดอร์ปัจจุบัน) ตัวแปรที่ตั้งไว้แล้วใน shell จะไม่ถูกทับ ----
{
    var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
    while (dir != null && !File.Exists(Path.Combine(dir.FullName, ".env"))) dir = dir.Parent;
    if (dir != null)
        foreach (var raw in File.ReadAllLines(Path.Combine(dir.FullName, ".env")))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            var i = line.IndexOf('=');
            if (i <= 0) continue;
            var key = line[..i].Trim();
            if (Environment.GetEnvironmentVariable(key) == null) Environment.SetEnvironmentVariable(key, line[(i + 1)..].Trim().Trim('"'));
        }
}

var builder = WebApplication.CreateBuilder(args);

// ---- Logging (log4net แทนของเดิม) ----
builder.Logging.AddLog4Net("log4net.config");
// โค้ดเดิมเรียก LogManager.GetLogger(...) โดยตรง (เดิมตั้งค่าใน Global.asax: XmlConfigurator.Configure)
log4net.Config.XmlConfigurator.Configure(
    log4net.LogManager.GetRepository(System.Reflection.Assembly.GetEntryAssembly()!),
    new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));

// ---- MVC + JSON (Newtonsoft ให้ผลลัพธ์ JSON ตรงกับ JavaScriptSerializer/Json() เดิม) ----
builder.Services.AddControllersWithViews(o =>
{
    o.ValueProviderFactories.Insert(0, new JsonBodyValueProviderFactory());
    o.MaxIAsyncEnumerableBufferLimit = int.MaxValue; // MVC 5 เดิมส่ง IQueryable ทั้งชุดได้ไม่จำกัด
})
    .AddNewtonsoftJson(o => o.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver());

// ---- Session (เดิม timeout 300 นาที) ----
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(300);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
    o.Cookie.SameSite = SameSiteMode.Lax;                              // กัน CSRF จากเว็บอื่น
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;          // ใช้ https จริงเมื่อ deploy ผ่าน HTTPS
    o.Cookie.Name = ".MuangThai.Session";
});
builder.Services.AddHttpContextAccessor();

// ---- ไฟล์อัปโหลดใหญ่ (เดิม maxRequestLength 5 GB) ----
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 5L * 1024 * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 5L * 1024 * 1024 * 1024);

// ---- environment "Remote": ต่อฐานข้อมูลบนเซิร์ฟเวอร์อื่น โดยรหัสผ่านอยู่ใน user-secrets (ConnectionStrings:MuangThaiRemote) ----
if (builder.Environment.IsEnvironment("Remote"))
{
    builder.Configuration.AddUserSecrets(System.Reflection.Assembly.GetExecutingAssembly(), optional: true);
    var remote = builder.Configuration.GetConnectionString("MuangThaiRemote");
    if (string.IsNullOrWhiteSpace(remote))
        throw new InvalidOperationException("ยังไม่ได้ตั้งค่า ConnectionStrings:MuangThaiRemote — รัน scripts/set-remote-db.sh ก่อน");
    builder.Configuration["ConnectionStrings:MuangThaiDemoConnectionString"] = remote;   // ให้ทุกจุดในแอป (รวม Migration) ใช้ตัวเดียวกัน
    var host = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(remote);
    Console.WriteLine($"[Remote] ฐานข้อมูล: {host.DataSource} / {host.InitialCatalog} (user: {host.UserID}) — การบันทึกทั้งหมดจะลงเซิร์ฟเวอร์นี้จริง");
}

// ---- ฐานข้อมูล: ConnectionStrings:MuangThaiDemoConnectionString (ตั้งผ่าน user-secrets / env) ----
var connStr = builder.Configuration.GetConnectionString("MuangThaiDemoConnectionString");
if (!string.IsNullOrWhiteSpace(connStr))
{
    // Microsoft.Data.SqlClient รุ่นใหม่บังคับ Encrypt=true: SQL Server เดิมใช้ใบรับรองที่ไม่ได้ออกโดย CA จึงต้อง trust ไว้ (ตั้ง Encrypt/Trust ใน connection string เองได้)
    var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connStr);
    if (!connStr.Contains("TrustServerCertificate", StringComparison.OrdinalIgnoreCase)) csb.TrustServerCertificate = true;
    csb.MultipleActiveResultSets = true; // LINQ to SQL เดิมรันคิวรีซ้อนใน foreach ได้ จึงต้องเปิด MARS
    connStr = csb.ConnectionString;
}
builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (!string.IsNullOrWhiteSpace(connStr)) o.UseSqlServer(connStr);
    else o.UseSqlServer("Server=(local);Database=MTI_MOTORQA_OLD;Trusted_Connection=True;TrustServerCertificate=True"); // placeholder ไม่มีรหัสผ่าน
}, contextLifetime: ServiceLifetime.Scoped, optionsLifetime: ServiceLifetime.Singleton);

var app = builder.Build();

if (args.Contains("--validate-model"))
{
    using var scope = app.Services.CreateScope();
    var model = scope.ServiceProvider.GetRequiredService<AppDbContext>().Model;
    Console.WriteLine($"EF model OK: {model.GetEntityTypes().Count()} entities");
    return;
}

MuangThai.Web.Models.DB.LinqDataClassesDataContext.SharedOptions = app.Services.GetRequiredService<DbContextOptions<AppDbContext>>();
AppHttp.Configure(app.Services.GetRequiredService<IHttpContextAccessor>(), app.Environment, app.Configuration);

// ตรวจฐานข้อมูล (อ่านอย่างเดียว): เชื่อมต่อได้ไหม และมีตารางที่ entity ต้องใช้ครบไหม
if (args.Length == 1 && args[0] == "--check-db")
{
    using var scope = app.Services.CreateScope();
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        Console.WriteLine("เชื่อมต่อ: " + (ctx.Database.CanConnect() ? "สำเร็จ" : "ไม่สำเร็จ"));
        var existing = new HashSet<string>(
            ctx.Database.SqlQueryRaw<string>("SELECT s.name + '.' + t.name AS Value FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id").ToList(),
            StringComparer.OrdinalIgnoreCase);
        var needed = ctx.Model.GetEntityTypes().Select(e => (e.GetSchema() ?? "dbo") + "." + e.GetTableName()).ToList();
        var missing = needed.Where(n => !existing.Contains(n)).ToList();
        Console.WriteLine($"ตารางที่แอปใช้ {needed.Count} ตาราง, พบในฐานข้อมูล {needed.Count - missing.Count}, ขาด {missing.Count}");
        foreach (var m in missing.Take(40)) Console.WriteLine("  ขาด: " + m);
    }
    catch (Exception ex) { Console.WriteLine("ผิดพลาด: " + ex.GetBaseException().Message); }
    return;
}

// เครื่องมือพัฒนา: dotnet run -- --make-placeholders  สร้างรูป "ตัวอย่าง" ให้ไฟล์ที่ฐานข้อมูลอ้างถึงแต่ไม่มีอยู่จริง (ไม่ทับไฟล์ที่มีอยู่)
if (args.Length == 1 && args[0] == "--make-placeholders")
{
    MuangThai.Web.Reports.PlaceholderImages.Run();
    return;
}

// เครื่องมือทดสอบ: dotnet run -- --render-application <PolOrderID> <ไฟล์.pdf>
if (args.Length == 3 && args[0] == "--render-application")
{
    var id = MuangThai.Web.Models.AppClass.AppConfig.SetEncrypt(args[1]);
    new MuangThai.Web.Reports.Files.RpApplicationKCar(id).ExportToPdf(args[2]);
    Console.WriteLine("application PDF written: " + args[2]);
    return;
}

// เครื่องมือทดสอบ: dotnet run -- --render-quotation <เลขที่ข้อเสนอ> <ไฟล์.pdf>
if (args.Length == 3 && args[0] == "--render-quotation")
{
    new MuangThai.Web.Reports.Files.RpQuotation("", "TOYOTA", "", "YARIS", "2020", Array.Empty<string>(), args[1]).ExportToPdf(args[2]);
    Console.WriteLine("quotation PDF written: " + args[2]);
    return;
}

// ---- Culture ไทย (เดิม th-TH) ----
var th = new CultureInfo("th-TH");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(th),
    SupportedCultures = [th],
    SupportedUICultures = [th]
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ---- Security headers + ตรวจ Origin ของคำขอที่เปลี่ยนข้อมูล (กัน CSRF เพิ่มจาก SameSite) ----
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "SAMEORIGIN";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";

    var m = ctx.Request.Method;
    if (!(HttpMethods.IsGet(m) || HttpMethods.IsHead(m) || HttpMethods.IsOptions(m)) && ctx.Request.Headers.TryGetValue("Origin", out var origin))
    {
        if (!Uri.TryCreate(origin.ToString(), UriKind.Absolute, out var o) || !string.Equals(o.Authority, ctx.Request.Host.Value, StringComparison.OrdinalIgnoreCase))
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            await ctx.Response.WriteAsync("Cross-origin request blocked");
            return;
        }
    }
    await next();
});

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Angular SPA (build ไว้ที่ wwwroot/app โดย `npm run build:web` ในโฟลเดอร์ MuangThai.Client)
app.MapFallbackToFile("app/{*path}", "app/index.html");

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
