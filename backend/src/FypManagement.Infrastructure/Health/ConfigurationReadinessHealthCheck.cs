using FypManagement.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FypManagement.Infrastructure.Health;

public sealed class ConfigurationReadinessHealthCheck(
    IConfiguration configuration,
    IServiceProvider serviceProvider) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var hasConnectionString = !string.IsNullOrWhiteSpace(
            configuration.GetConnectionString("DefaultConnection"));

        if (!hasConnectionString)
        {
            return HealthCheckResult.Degraded(
                "DefaultConnection is not configured.",
                data: new Dictionary<string, object>
                {
                    ["databaseConfigured"] = false,
                    ["databaseReachable"] = false
                });
        }

        try
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var canConnect = await db.Database.CanConnectAsync(cancellationToken);

            var data = new Dictionary<string, object>
            {
                ["databaseConfigured"] = true,
                ["databaseReachable"] = canConnect
            };

            return canConnect
                ? HealthCheckResult.Healthy("Database connectivity verified.", data)
                : HealthCheckResult.Unhealthy("Database is configured but unreachable.", data: data);
        }
        catch
        {
            // Never leak connection strings or exception details.
            return HealthCheckResult.Unhealthy(
                "Database connectivity check failed.",
                data: new Dictionary<string, object>
                {
                    ["databaseConfigured"] = true,
                    ["databaseReachable"] = false
                });
        }
    }
}
