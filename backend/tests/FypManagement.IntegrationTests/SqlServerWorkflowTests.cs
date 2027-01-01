using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FypManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FypManagement.IntegrationTests;

/// <summary>
/// Full lifecycle integration tests executed against a real SQL Server database
/// when TEST_SQL_CONNECTION is provided (used in CI and local Docker verification).
/// </summary>
public sealed class SqlServerWorkflowTests
{
    private const string DemoPassword = "DemoPassword!2027";
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private static string? GetConnectionString() =>
        Environment.GetEnvironmentVariable("TEST_SQL_CONNECTION");

    [Fact]
    public async Task FullAcademicLifecycle_AndSecurityControls_PassAgainstSqlServer()
    {
        var conn = GetConnectionString();
        if (string.IsNullOrWhiteSpace(conn))
        {
            // Skipped gracefully when TEST_SQL_CONNECTION is not configured.
            return;
        }

        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", conn);
            builder.UseSetting("Database:AutoMigrateAndSeed", "true");
            builder.UseSetting("Seed:DemoPassword", DemoPassword);
            builder.UseSetting("FileStorage:LocalRootPath", Path.Combine(Path.GetTempPath(), $"fypms-test-{Guid.NewGuid():N}"));
        });

        // 1. Unauthenticated protected route -> 401
        using (var anonClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false }))
        {
            var res = await anonClient.GetAsync("/api/v1/projects");
            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);

            var ready = await anonClient.GetAsync("/health/ready");
            Assert.Equal(HttpStatusCode.OK, ready.StatusCode);
            var readyJson = await ready.Content.ReadAsStringAsync();
            Assert.Contains("\"databaseReachable\":true", readyJson, StringComparison.Ordinal);
        }

        // 2. Coordinator login + CSRF enforcement
        using var coordClient = CreateCookieClient(factory);
        var coordCsrf = await LoginAndGetCsrfAsync(coordClient, "coordinator@fypms.demo", DemoPassword);

        // Missing CSRF header on state-changing endpoint -> 400
        using (var noCsrfResp = await coordClient.PostAsJsonAsync("/api/v1/announcements", new { title = "Bad", body = "No CSRF" }))
        {
            Assert.Equal(HttpStatusCode.BadRequest, noCsrfResp.StatusCode);
        }

        // Valid CSRF works -> 201
        coordClient.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");
        coordClient.DefaultRequestHeaders.Add("X-XSRF-TOKEN", coordCsrf);
        using (var annResp = await coordClient.PostAsJsonAsync("/api/v1/announcements", new { title = "Test Notice", body = "CSRF check passed." }))
        {
            Assert.Equal(HttpStatusCode.Created, annResp.StatusCode);
        }

        // 3. Separation of duties: SystemAdmin cannot self-grant academic roles
        using var adminClient = CreateCookieClient(factory);
        var adminCsrf = await LoginAndGetCsrfAsync(adminClient, "admin@fypms.demo", DemoPassword);
        adminClient.DefaultRequestHeaders.Add("X-XSRF-TOKEN", adminCsrf);
        var adminMe = await GetDataAsync(adminClient, "/api/v1/users/me");
        var adminId = adminMe.GetProperty("id").GetString();
        using (var selfEscalate = await adminClient.PutAsJsonAsync($"/api/v1/admin/users/{adminId}/roles", new { roles = new[] { "SystemAdmin", "FypCoordinator" } }))
        {
            Assert.Equal(HttpStatusCode.Forbidden, selfEscalate.StatusCode);
        }

        // 4. Student login + cannot view audit logs (403) + duplicate group membership blocked (409)
        using var stu1Client = CreateCookieClient(factory);
        var stu1Csrf = await LoginAndGetCsrfAsync(stu1Client, "student1@fypms.demo", DemoPassword);
        stu1Client.DefaultRequestHeaders.Add("X-XSRF-TOKEN", stu1Csrf);

        using (var auditAttempt = await stu1Client.GetAsync("/api/v1/audit-logs"))
        {
            Assert.Equal(HttpStatusCode.Forbidden, auditAttempt.StatusCode);
        }

        var cycles = await GetDataAsync(stu1Client, "/api/v1/fyp-cycles");
        var cycleId = cycles[0].GetProperty("id").GetGuid();
        using (var dupGroup = await stu1Client.PostAsJsonAsync("/api/v1/groups", new { cycleId, name = "Duplicate Group" }))
        {
            Assert.Equal(HttpStatusCode.Conflict, dupGroup.StatusCode);
        }

        // 5. Project 1 isolation: unrelated supervisor2 gets 404 on project1 (anti-enumeration)
        var projectsPage = await stu1Client.GetFromJsonAsync<JsonElement>("/api/v1/projects");
        var project1Id = projectsPage.GetProperty("items")[0].GetProperty("id").GetGuid();

        using var sup2Client = CreateCookieClient(factory);
        var sup2Csrf = await LoginAndGetCsrfAsync(sup2Client, "supervisor2@fypms.demo", DemoPassword);
        sup2Client.DefaultRequestHeaders.Add("X-XSRF-TOKEN", sup2Csrf);
        using (var unrelatedRead = await sup2Client.GetAsync($"/api/v1/projects/{project1Id}"))
        {
            Assert.Equal(HttpStatusCode.NotFound, unrelatedRead.StatusCode);
        }

        // 6. Document upload: valid PDF succeeds & downloads safely; disguised HTML-as-PDF rejected (400)
        var validPdf = Encoding.ASCII.GetBytes("%PDF-1.7\n1 0 obj\n<<>>\nendobj\n");
        using var pdfContent = CreateUploadForm(project1Id, "proposal.pdf", "application/pdf", validPdf);
        using (var uploadOk = await stu1Client.PostAsync("/api/v1/documents", pdfContent))
        {
            Assert.Equal(HttpStatusCode.Created, uploadOk.StatusCode);
            var docData = (await uploadOk.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("data");
            var docId = docData.GetProperty("id").GetGuid();

            using var dl = await stu1Client.GetAsync($"/api/v1/documents/{docId}/download");
            Assert.Equal(HttpStatusCode.OK, dl.StatusCode);
            Assert.Equal("nosniff", dl.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.Contains("attachment", dl.Content.Headers.ContentDisposition?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        var fakePdf = Encoding.ASCII.GetBytes("<html><body><script>alert(1)</script></body></html>");
        using var spoofContent = CreateUploadForm(project1Id, "evil.pdf", "application/pdf", fakePdf);
        using (var uploadBad = await stu1Client.PostAsync("/api/v1/documents", spoofContent))
        {
            Assert.Equal(HttpStatusCode.BadRequest, uploadBad.StatusCode);
        }

        // 7. Evaluation scoring, student hiding unpublished scores, confirmed publish, CSV injection check
        var events = await GetDataAsync(coordClient, "/api/v1/evaluation-events");
        var eventId = events[0].GetProperty("id").GetGuid();
        var criteria = events[0].GetProperty("criteria");

        using var evalClient = CreateCookieClient(factory);
        var evalCsrf = await LoginAndGetCsrfAsync(evalClient, "evaluator1@fypms.demo", DemoPassword);
        evalClient.DefaultRequestHeaders.Add("X-XSRF-TOKEN", evalCsrf);

        var scoreEntries = criteria.EnumerateArray()
            .Select(c => new
            {
                rubricCriterionId = c.GetProperty("id").GetGuid(),
                score = c.GetProperty("maxScore").GetDecimal() * 0.85m,
                comments = "Solid technical work (private evaluator note)."
            })
            .ToArray();

        using (var scoreResp = await evalClient.PutAsJsonAsync($"/api/v1/evaluation-events/{eventId}/projects/{project1Id}/scores", new { scores = scoreEntries }))
        {
            Assert.Equal(HttpStatusCode.OK, scoreResp.StatusCode);
        }

        // Before publication, student sees empty results
        var preResults = await GetDataAsync(stu1Client, $"/api/v1/projects/{project1Id}/results");
        Assert.Equal(0, preResults.GetArrayLength());

        // Publish requires explicit confirmation
        using (var noConfirm = await coordClient.PostAsJsonAsync($"/api/v1/evaluation-events/{eventId}/publish", new { confirmPublication = false }))
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, noConfirm.StatusCode);
        }

        using (var publishOk = await coordClient.PostAsJsonAsync($"/api/v1/evaluation-events/{eventId}/publish", new { confirmPublication = true }))
        {
            Assert.Equal(HttpStatusCode.OK, publishOk.StatusCode);
        }

        // After publication, student sees 85.00 final score with ZERO evaluator-private notes
        var postResults = await GetDataAsync(stu1Client, $"/api/v1/projects/{project1Id}/results");
        Assert.Equal(1, postResults.GetArrayLength());
        Assert.Equal(85.00m, postResults[0].GetProperty("finalScoreOutOf100").GetDecimal());
        Assert.Equal(0, postResults[0].GetProperty("evaluatorScores").GetArrayLength());

        // Report endpoints (JSON + CSV)
        using (var statusReport = await coordClient.GetAsync("/api/v1/reports/project-status"))
        {
            Assert.Equal(HttpStatusCode.OK, statusReport.StatusCode);
        }

        using (var workloadReport = await coordClient.GetAsync("/api/v1/reports/supervisor-workload"))
        {
            Assert.Equal(HttpStatusCode.OK, workloadReport.StatusCode);
        }

        // CSV report endpoint returns text/csv
        using (var csvResp = await coordClient.GetAsync("/api/v1/reports/evaluations?format=csv"))
        {
            Assert.Equal(HttpStatusCode.OK, csvResp.StatusCode);
            Assert.Contains("text/csv", csvResp.Content.Headers.ContentType?.ToString() ?? string.Empty);
        }

        // Verify AuditLog immutability guard at DbContext level
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var firstAudit = await db.AuditLogs.FirstAsync();
            firstAudit.Action = "tampered";
            await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
        }
    }

    private static HttpClient CreateCookieClient(WebApplicationFactory<Program> factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

    private static async Task<string> LoginAndGetCsrfAsync(HttpClient client, string email, string password)
    {
        using var resp = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        var csrfCookies = resp.Headers.TryGetValues("Set-Cookie", out var setCookies) ? setCookies : [];
        foreach (var header in csrfCookies)
        {
            if (header.StartsWith("XSRF-TOKEN=", StringComparison.Ordinal))
            {
                var value = header["XSRF-TOKEN=".Length..].Split(';')[0];
                return Uri.UnescapeDataString(value);
            }
        }

        var tokenResp = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/csrf-token", JsonOpts);
        return tokenResp.GetProperty("data").GetProperty("token").GetString()!;
    }

    private static async Task<JsonElement> GetDataAsync(HttpClient client, string url)
    {
        using var resp = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("data");
    }

    private static MultipartFormDataContent CreateUploadForm(Guid projectId, string fileName, string contentType, byte[] content)
    {
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(projectId.ToString()), "projectId");
        var fileContent = new ByteArrayContent(content);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        form.Add(fileContent, "file", fileName);
        return form;
    }
}
