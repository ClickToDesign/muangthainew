using Microsoft.EntityFrameworkCore;

namespace MuangThai.Web.Data;

/// <summary>
/// จุดสร้าง DbContext สำหรับโค้ดที่ยังไม่ผ่าน DI (static helper, controller เดิมที่ย้ายมา)
/// ใช้ IDbContextFactory ภายใน: ทุกครั้งที่เรียกได้ context ใหม่ (ผู้เรียกต้อง Dispose เมื่อเหมาะสม)
/// โค้ดใหม่ควรรับ IDbContextFactory&lt;MtiDbContext&gt; ผ่าน constructor แทน
/// </summary>
public static class MtiDb
{
    private static IDbContextFactory<MtiDbContext>? _factory;
    public static void Configure(IDbContextFactory<MtiDbContext> factory) => _factory = factory;
    public static MtiDbContext Create() => (_factory ?? throw new InvalidOperationException("MtiDb ยังไม่ถูกตั้งค่า")).CreateDbContext();
}
