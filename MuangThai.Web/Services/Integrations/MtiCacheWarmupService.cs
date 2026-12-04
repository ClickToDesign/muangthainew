using MuangThai.Web.Models.AppClass;
using MuangThai.Web.MTIBlueService;

namespace MuangThai.Web.Services.Integrations;

/// <summary>
/// อุ่นแคชข้อมูลอ้างอิงจาก MTI (ยี่ห้อรถ จังหวัด) ตอนเริ่มระบบและต่ออายุทุก 50 นาที
/// เพื่อให้ผู้ใช้ไม่ต้องรอการเรียก SOAP ที่ช้าตอนเปิดหน้าครั้งแรก — ล้มเหลวได้โดยไม่กระทบระบบ
/// </summary>
public sealed class MtiCacheWarmupService : BackgroundService
{
    private readonly ILogger<MtiCacheWarmupService> _log;
    public MtiCacheWarmupService(ILogger<MtiCacheWarmupService> log) => _log = log;

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(3), ct);
        while (!ct.IsCancellationRequested)
        {
            await Task.Run(() =>
            {
                try { new MtiBlueService().GetBrand(AppConfig.MTIUsername, AppConfig.MTIPassword); } catch (Exception ex) { _log.LogWarning("อุ่นแคชยี่ห้อรถไม่สำเร็จ: {Msg}", ex.GetBaseException().Message); }
                try { new MuangThai.Web.MTIService.Service().GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword); } catch (Exception ex) { _log.LogWarning("อุ่นแคชจังหวัดไม่สำเร็จ: {Msg}", ex.GetBaseException().Message); }
            }, ct);
            _log.LogInformation("อุ่นแคชข้อมูลอ้างอิง MTI เรียบร้อย");
            await Task.Delay(TimeSpan.FromMinutes(50), ct);
        }
    }
}
