using Microsoft.EntityFrameworkCore;
using MuangThai.Web.Data;

namespace MuangThai.Web.Extensions;

public static class DevToolsExtensions
{
    /// <summary>environment "Remote": ใช้ ConnectionStrings:MuangThaiRemote เป็นฐานข้อมูลหลัก (ไม่แสดงรหัสผ่านใน log)</summary>
    public static void ConfigureRemoteEnvironment(this WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsEnvironment("Remote")) return;
        builder.Configuration.AddUserSecrets(System.Reflection.Assembly.GetExecutingAssembly(), optional: true);
        var remote = builder.Configuration.GetConnectionString("MuangThaiRemote");
        if (string.IsNullOrWhiteSpace(remote)) throw new InvalidOperationException("ยังไม่ได้ตั้งค่า ConnectionStrings:MuangThaiRemote — ตั้งใน .env หรือ scripts/set-remote-db.sh");
        builder.Configuration["ConnectionStrings:MuangThaiDemoConnectionString"] = remote;
        var h = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(remote);
        Console.WriteLine($"[Remote] ฐานข้อมูล: {h.DataSource} / {h.InitialCatalog} (user: {h.UserID}) — การบันทึกทั้งหมดจะลงเซิร์ฟเวอร์นี้จริง");
    }

    /// <summary>เครื่องมือพัฒนา: --validate-model (ตรวจ EF model โดยไม่ต่อ DB), --check-db (อ่านอย่างเดียว) คืน true ถ้าจบหลังรันเครื่องมือ</summary>
    public static async Task<bool> RunDevToolsAsync(this WebApplication app, string[] args)
    {
        if (args.Length != 1 || args[0] is not ("--validate-model" or "--check-db")) return false;
        var f = app.Services.GetRequiredService<IDbContextFactory<MtiDbContext>>();
        await using var ctx = f.CreateDbContext();
        if (args[0] == "--validate-model") { Console.WriteLine($"EF model OK: {ctx.Model.GetEntityTypes().Count()} entities"); return true; }
        try
        {
            Console.WriteLine("เชื่อมต่อ: " + (await ctx.Database.CanConnectAsync() ? "สำเร็จ" : "ไม่สำเร็จ"));
            var existing = new HashSet<string>(await ctx.Database.SqlQueryRaw<string>("SELECT s.name + '.' + t.name AS Value FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id").ToListAsync(), StringComparer.OrdinalIgnoreCase);
            var needed = ctx.Model.GetEntityTypes().Select(e => (e.GetSchema() ?? "dbo") + "." + e.GetTableName()).ToList();
            var missing = needed.Where(n => !existing.Contains(n)).ToList();
            Console.WriteLine($"ตารางที่แอปใช้ {needed.Count} ตาราง, พบในฐานข้อมูล {needed.Count - missing.Count}, ขาด {missing.Count}");
            foreach (var m in missing.Take(40)) Console.WriteLine("  ขาด: " + m);
        }
        catch (Exception ex) { Console.WriteLine("ผิดพลาด: " + ex.GetBaseException().Message); }
        return true;
    }
}
