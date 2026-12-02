using Microsoft.EntityFrameworkCore;
using MuangThai.Web.Data;

namespace MuangThai.Web.Models.DB;

/// <summary>
/// ตัวแทน LinqDataClassesDataContext (LINQ to SQL) เดิม ให้โค้ดเดิม
/// (new LinqDataClassesDataContext(), SubmitChanges, InsertOnSubmit ...) ทำงานบน EF Core ได้
/// </summary>
public class LinqDataClassesDataContext : AppDbContext
{
    public static DbContextOptions<AppDbContext>? SharedOptions { get; set; }

    public LinqDataClassesDataContext()
        : base(SharedOptions ?? throw new InvalidOperationException("DbContextOptions ยังไม่ถูกตั้งค่า")) { }

    public void SubmitChanges() => SaveChanges();

    public int ExecuteCommand(string sql, params object[] parameters)
        => Database.ExecuteSqlRaw(ToIndexedPlaceholders(sql), parameters);

    // LINQ to SQL ใช้ {0},{1} ซึ่ง ExecuteSqlRaw ก็ใช้รูปแบบเดียวกัน
    private static string ToIndexedPlaceholders(string sql) => sql;
}

public static class LinqToSqlTableExtensions
{
    public static void InsertOnSubmit<T>(this DbSet<T> set, T entity) where T : class => set.Add(entity);
    public static void InsertAllOnSubmit<T>(this DbSet<T> set, IEnumerable<T> entities) where T : class => set.AddRange(entities);
    public static void DeleteOnSubmit<T>(this DbSet<T> set, T entity) where T : class => set.Remove(entity);
    public static void DeleteAllOnSubmit<T>(this DbSet<T> set, IEnumerable<T> entities) where T : class => set.RemoveRange(entities);
}
