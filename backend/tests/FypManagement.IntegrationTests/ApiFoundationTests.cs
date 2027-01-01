using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FypManagement.Api.Middleware;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FypManagement.IntegrationTests;

public sealed class ApiFoundationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory = factory.WithWebHostBuilder(builder =>
    {
        builder.UseEnvironment("Development");
    });

    [Fact]
    public async Task HealthLive_ReturnsOkWithCorrelationIdAndSecurityHeaders()
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add(CorrelationIdMiddleware.HeaderName, "test-corr-123");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("test-corr-123", response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single());
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Healthy", json.GetProperty("status").GetString());
        Assert.Equal("test-corr-123", json.GetProperty("traceId").GetString());
    }

    [Fact]
    public async Task HealthReady_DoesNotLeakConnectionStringSecrets()
    {
        const string sentinelSecret = "SuperSecretSentinelValue_DoNotLeak!";
        using var secretFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Server=127.0.0.1,1439;Password={sentinelSecret};Connect Timeout=2;");
        });

        using var client = secretFactory.CreateClient();
        using var response = await client.GetAsync("/health/ready");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.DoesNotContain(sentinelSecret, body, StringComparison.Ordinal);
        Assert.Contains("\"databaseConfigured\":true", body, StringComparison.Ordinal);
        Assert.Contains("\"databaseReachable\":false", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SystemInfo_ReturnsStandardizedApiEnvelope()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync("/api/v1/system/info");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.TryGetProperty("traceId", out var traceId));
        Assert.False(string.IsNullOrWhiteSpace(traceId.GetString()));

        var data = json.GetProperty("data");
        Assert.Equal("1.0.0", data.GetProperty("version").GetString());
        Assert.Equal(6, data.GetProperty("roles").GetArrayLength());
    }

    [Fact]
    public async Task UnknownEndpoint_ReturnsNotFound()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync("/api/v1/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CorsPolicy_AllowsConfiguredOrigin()
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/system/info");
        request.Headers.Add("Origin", "http://localhost:5173");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("http://localhost:5173", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }
}
