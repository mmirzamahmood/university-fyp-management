using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FypManagement.Infrastructure.Health;

/// <summary>
/// Phase 1 readiness check confirming required runtime configuration exists without exposing values.
/// Database ping verification will be added alongside EF Core in Phase 2 (Work Item 06).
/// </summary>
public sealed class ConfigurationReadinessHealthCheck(IConfiguration configuration) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var hasConnectionString = !string.IsNullOrWhiteSpace(
            configuration.GetConnectionString("DefaultConnection"));

        var data = new Dictionary<string, object>
        {
            ["databaseConfigured"] = hasConnectionString,
            ["databaseCheck"] = "pending_phase_2_ef_core"
        };

        return Task.FromResult(
            hasConnectionString
                ? HealthCheckResult.Healthy("Runtime configuration is loaded.", data)
                : HealthCheckResult.Degraded("DefaultConnection is not configured yet.", data: data));
    }
}
