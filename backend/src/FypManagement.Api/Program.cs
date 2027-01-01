using System.Text.Json;
using System.Text.Json.Serialization;
using FypManagement.Api.Middleware;
using FypManagement.Application;
using FypManagement.Application.Common;
using FypManagement.Domain.Security;
using FypManagement.Infrastructure;
using FypManagement.Infrastructure.Configuration;
using FypManagement.Infrastructure.Health;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddOpenApi();

const string spaCorsPolicy = "SpaCorsPolicy";
var allowedOrigins = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>()?
    .GetAllowedOriginList() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(spaCorsPolicy, policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .WithExposedHeaders(CorrelationIdMiddleware.HeaderName);
        }
    });
});

builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy("Process is alive."), tags: ["live"])
    .AddCheck<ConfigurationReadinessHealthCheck>("configuration", tags: ["ready"]);

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseCors(spaCorsPolicy);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = WriteSafeHealthResponseAsync
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteSafeHealthResponseAsync
});

var apiV1 = app.MapGroup("/api/v1");

apiV1.MapGet("/system/info", (ISystemClock clock, IHostEnvironment env, HttpContext context) =>
{
    var payload = new SystemInfoResponse(
        Name: "University FYP & Project Management System (FYPMS)",
        Version: "0.1.0-foundation",
        Phase: "Phase 1 — Foundation",
        Environment: env.EnvironmentName,
        UtcNow: clock.UtcNow,
        Roles: SystemRoles.All);

    return Results.Ok(new ApiResponse<SystemInfoResponse>(payload, context.TraceIdentifier));
})
.WithName("GetSystemInfo")
.WithTags("System")
.Produces<ApiResponse<SystemInfoResponse>>(StatusCodes.Status200OK);

app.Run();

static Task WriteSafeHealthResponseAsync(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";

    var response = new
    {
        status = report.Status.ToString(),
        traceId = context.TraceIdentifier,
        checks = report.Entries.ToDictionary(
            entry => entry.Key,
            entry => new
            {
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                data = entry.Value.Data
            })
    };

    return context.Response.WriteAsJsonAsync(response);
}

public sealed record SystemInfoResponse(
    string Name,
    string Version,
    string Phase,
    string Environment,
    DateTimeOffset UtcNow,
    IReadOnlyList<string> Roles);

public partial class Program;
