using Microsoft.Extensions.Diagnostics.HealthChecks;
using MuangThai.Web.Data;

namespace MuangThai.Web.Extensions;

public sealed class DatabaseHealthCheck : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        try
        {
            using var db = MtiDb.Create();
            return await db.Database.CanConnectAsync(ct) ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("database unreachable");
        }
        catch (Exception ex) { return HealthCheckResult.Unhealthy("database error", ex); }
    }
}
