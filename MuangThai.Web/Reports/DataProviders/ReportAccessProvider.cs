using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MuangThai.Web.Authentication.Claims;
using MuangThai.Web.Authentication.Policies;
using MuangThai.Web.Data;
using MuangThai.Web.Models.AppClass;

namespace MuangThai.Web.Reports.DataProviders;

/// <summary>
/// ตรวจสิทธิ์เข้าถึงเอกสาร (Resource-level) ก่อนสร้างรายงาน — แยกออกจากตัว Viewer/Report
/// หมายเหตุ: การเข้ารหัส ID ไม่ใช่ Authorization จึงตรวจเจ้าของจากฐานข้อมูลทุกครั้ง
/// </summary>
public interface IReportAccessProvider
{
    Task<(bool Found, bool Allowed, int PolOrderId, string JobType, string? ClassName, bool HasClass)> CheckOrderAsync(System.Security.Claims.ClaimsPrincipal user, string encryptedId);
    Task<(bool Found, bool Allowed, string CarBrand, string CarBrandName, string CarModel, string CarModelName, string CarYear)> CheckQuotationAsync(System.Security.Claims.ClaimsPrincipal user, string quotationNo);
}

public sealed class ReportAccessProvider : IReportAccessProvider
{
    private readonly IAuthorizationService _authz;
    public ReportAccessProvider(IAuthorizationService authz) => _authz = authz;

    public async Task<(bool, bool, int, string, string?, bool)> CheckOrderAsync(System.Security.Claims.ClaimsPrincipal user, string encryptedId)
    {
        int id;
        try { id = Convert.ToInt32(AppConfig.SetDecrypt(encryptedId)); } catch { return (false, false, 0, "", null, false); }
        // อ่านอย่างเดียว/คิวรีเดี่ยว ใช้ Dapper (ตามแนวทาง EF Core สำหรับเขียน, Dapper สำหรับ read-model)
        using var db = MtiDb.Create();
        var o = await db.Database.GetDbConnection().QueryFirstOrDefaultAsync<OrderRow>(
            @"SELECT TOP 1 c.AgentID, CAST(c.JobType AS varchar(10)) AS JobType, m.ClassName
              FROM dbo.PolicyOrderMTI c JOIN dbo.PolOrderMotorMTI m ON m.PolOrderID = c.PolOrderID
              WHERE c.PolOrderID = @id", new { id });
        if (o == null) return (false, false, id, "", null, false);
        var ok = (await _authz.AuthorizeAsync(user, o.AgentID, MtiPolicies.OrderOwner)).Succeeded;
        return (true, ok, id, o.JobType ?? "", o.ClassName, !string.IsNullOrEmpty(o.ClassName));
    }

    public async Task<(bool, bool, string, string, string, string, string)> CheckQuotationAsync(System.Security.Claims.ClaimsPrincipal user, string quotationNo)
    {
        using var db = MtiDb.Create();
        var h = await db.Database.GetDbConnection().QueryFirstOrDefaultAsync<QuotRow>(
            @"SELECT TOP 1 AgentID, CarBrand, CarBrandName, CarModel, CarModelName, CarYear
              FROM dbo.QuotationHeadMTI WHERE QuotationNo = @quotationNo", new { quotationNo });
        if (h == null) return (false, false, "", "", "", "", "");
        // เหมือน Reports/Quotation.aspx เดิม: สมาชิกที่ล็อกอินแล้วเปิดใบเสนอราคาได้ (ใบเสนอราคามีแต่ข้อมูลรถ/เบี้ย ไม่มีข้อมูลลูกค้า)
        // ใบเสนอราคาบางใบบันทึก AgentID = 0 จึงตรวจเจ้าของไม่ได้
        var ok = user.HasClaim(c => c.Type == MtiClaimTypes.MemID) || (await _authz.AuthorizeAsync(user, h.AgentID, MtiPolicies.OrderOwner)).Succeeded;
        return (true, ok, h.CarBrand ?? "", h.CarBrandName ?? "", h.CarModel ?? "", h.CarModelName ?? "", h.CarYear ?? "");
    }

    private sealed record OrderRow(int AgentID, string? JobType, string? ClassName);
    private sealed record QuotRow(int AgentID, string? CarBrand, string? CarBrandName, string? CarModel, string? CarModelName, string? CarYear);
}
