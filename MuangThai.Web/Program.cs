using System.Globalization;
using Microsoft.AspNetCore.Localization;
using MuangThai.Web.Extensions;
using MuangThai.Web.Utilities;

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

builder.Logging.AddLog4Net("log4net.config");
log4net.Config.XmlConfigurator.Configure(
    log4net.LogManager.GetRepository(System.Reflection.Assembly.GetEntryAssembly()!),
    new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));

builder.ConfigureRemoteEnvironment();           // environment "Remote": ต่อฐานข้อมูลบนเซิร์ฟเวอร์ปลายทาง (รหัสใน secrets/.env)
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 100L * 1024 * 1024);

builder.Services
    .AddMtiOptions(builder.Configuration)
    .AddMtiData(builder.Configuration)
    .AddMtiSecurity(builder.Configuration, builder.Environment)
    .AddMtiMvc()
    .AddMtiServices();

var app = builder.Build();
app.WireLegacyStatics();

if (await app.RunDevToolsAsync(args)) return;

// ---- Culture ไทย (เดิม th-TH) ----
var th = new CultureInfo("th-TH");
app.UseRequestLocalization(new RequestLocalizationOptions { DefaultRequestCulture = new RequestCulture(th), SupportedCultures = [th], SupportedUICultures = [th] });

app.UseMtiPipeline();
app.MapMtiEndpoints();
app.Run();
