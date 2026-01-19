using Microsoft.Extensions.Diagnostics.HealthChecks;
using TendersApiAssignment.Infrastructure.External.TendersGuru;

namespace TendersApiAssignment.Infrastructure.HealthChecks;

public class TendersGuruApiHealthCheck(ITendersGuruApi api) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await api.GetTendersAsync(1, cancellationToken);

            return result != null
                ? HealthCheckResult.Healthy("TendersGuru API is reachable and returning data.")
                : HealthCheckResult.Degraded("TendersGuru API returned no data or an error occurred.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Degraded("TendersGuru unreachable", ex);
        }
    }
}