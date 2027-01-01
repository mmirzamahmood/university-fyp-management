using FypManagement.Api.Middleware;
using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Application.Services;
using FypManagement.Domain.Enums;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace FypManagement.Api.Endpoints;

public static class ApiEndpoints
{
    public static void MapFypManagementApi(this WebApplication app)
    {
        var api = app.MapGroup("/api/v1");

        // --- System Info (public) ---
        api.MapGet("/system/info", (ISystemClock clock, IHostEnvironment env, HttpContext ctx) =>
            Results.Ok(new ApiResponse<SystemInfoResponse>(
                new SystemInfoResponse(
                    "ProMent — University FYP & Project Management System",
                    "1.0.0",
                    "All Phases (v1.0.0)",
                    env.EnvironmentName,
                    clock.UtcNow,
                    FypManagement.Domain.Security.SystemRoles.All),
                ctx.TraceIdentifier)))
            .WithTags("System");

        // --- Auth & CSRF ---
        var auth = api.MapGroup("/auth").WithTags("Auth");

        auth.MapGet("/csrf-token", (IAntiforgery antiforgery, HttpContext ctx, IHostEnvironment env) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(ctx);
            ctx.Response.Cookies.Append(
                CsrfProtectionMiddleware.CookieName,
                tokens.RequestToken!,
                new CookieOptions
                {
                    HttpOnly = false,
                    SameSite = SameSiteMode.Lax,
                    Secure = !env.IsDevelopment() && !env.IsEnvironment("Testing"),
                    IsEssential = true
                });
            return Results.Ok(new ApiResponse<object>(new { headerName = CsrfProtectionMiddleware.HeaderName, token = tokens.RequestToken }, ctx.TraceIdentifier));
        });

        auth.MapPost("/login", async (LoginRequest req, IAuthService svc, IAntiforgery antiforgery, HttpContext ctx, IHostEnvironment env, CancellationToken ct) =>
        {
            var user = await svc.LoginAsync(req, ct);
            var tokens = antiforgery.GetAndStoreTokens(ctx);
            ctx.Response.Cookies.Append(
                CsrfProtectionMiddleware.CookieName,
                tokens.RequestToken!,
                new CookieOptions
                {
                    HttpOnly = false,
                    SameSite = SameSiteMode.Lax,
                    Secure = !env.IsDevelopment() && !env.IsEnvironment("Testing"),
                    IsEssential = true
                });
            return Results.Ok(new ApiResponse<CurrentUserDto>(user, ctx.TraceIdentifier));
        }).RequireRateLimiting("auth");

        auth.MapPost("/logout", async (IAuthService svc, HttpContext ctx, CancellationToken ct) =>
        {
            await svc.LogoutAsync(ct);
            ctx.Response.Cookies.Delete(CsrfProtectionMiddleware.CookieName);
            return Results.Ok(new ApiResponse<object>(new { signedOut = true }, ctx.TraceIdentifier));
        }).RequireAuthorization();

        auth.MapPost("/forgot-password", async (ForgotPasswordRequest req, IAuthService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ForgotPasswordResponse>(await svc.ForgotPasswordAsync(req, ct), ctx.TraceIdentifier)))
            .RequireRateLimiting("auth");

        auth.MapPost("/reset-password", async (ResetPasswordRequest req, IAuthService svc, HttpContext ctx, CancellationToken ct) =>
        {
            await svc.ResetPasswordAsync(req, ct);
            return Results.Ok(new ApiResponse<object>(new { reset = true }, ctx.TraceIdentifier));
        }).RequireRateLimiting("auth");

        // --- Users & Admin ---
        var users = api.MapGroup("/users").WithTags("Users").RequireAuthorization();
        users.MapGet("/me", async (IAuthService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<CurrentUserDto>(await svc.GetCurrentUserAsync(ct), ctx.TraceIdentifier)));
        users.MapPatch("/me/profile", async (UpdateMyProfileRequest req, IAuthService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<CurrentUserDto>(await svc.UpdateMyProfileAsync(req, ct), ctx.TraceIdentifier)));

        var admin = api.MapGroup("/admin").WithTags("Admin").RequireAuthorization();
        admin.MapGet("/users", async (int? page, int? pageSize, string? search, IAuthService svc, CancellationToken ct) =>
            Results.Ok(await svc.ListUsersAsync(new PaginationQuery(page ?? 1, pageSize ?? 20), search, ct)));
        admin.MapPatch("/users/{id:guid}/status", async (Guid id, UpdateUserStatusRequest req, IAuthService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<AdminUserDto>(await svc.UpdateUserStatusAsync(id, req, ct), ctx.TraceIdentifier)));
        admin.MapPut("/users/{id:guid}/roles", async (Guid id, UpdateUserRolesRequest req, IAuthService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<AdminUserDto>(await svc.UpdateUserRolesAsync(id, req, ct), ctx.TraceIdentifier)));

        // --- Academic Config ---
        var cfg = api.MapGroup(string.Empty).WithTags("Configuration").RequireAuthorization();
        cfg.MapGet("/departments", async (IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<DepartmentDto>>(await svc.GetDepartmentsAsync(ct), ctx.TraceIdentifier)));
        cfg.MapPost("/departments", async (CreateDepartmentRequest req, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/departments", new ApiResponse<DepartmentDto>(await svc.CreateDepartmentAsync(req, ct), ctx.TraceIdentifier)));

        cfg.MapGet("/degree-programs", async (Guid? departmentId, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<DegreeProgramDto>>(await svc.GetProgramsAsync(departmentId, ct), ctx.TraceIdentifier)));
        cfg.MapPost("/degree-programs", async (CreateDegreeProgramRequest req, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/degree-programs", new ApiResponse<DegreeProgramDto>(await svc.CreateProgramAsync(req, ct), ctx.TraceIdentifier)));

        cfg.MapGet("/categories", async (Guid? departmentId, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<ProjectCategoryDto>>(await svc.GetCategoriesAsync(departmentId, ct), ctx.TraceIdentifier)));
        cfg.MapPost("/categories", async (CreateProjectCategoryRequest req, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/categories", new ApiResponse<ProjectCategoryDto>(await svc.CreateCategoryAsync(req, ct), ctx.TraceIdentifier)));

        cfg.MapGet("/academic-sessions", async (IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<AcademicSessionDto>>(await svc.GetSessionsAsync(ct), ctx.TraceIdentifier)));
        cfg.MapPost("/academic-sessions", async (CreateAcademicSessionRequest req, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/academic-sessions", new ApiResponse<AcademicSessionDto>(await svc.CreateSessionAsync(req, ct), ctx.TraceIdentifier)));

        cfg.MapGet("/fyp-cycles", async (IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<FypCycleDto>>(await svc.GetCyclesAsync(ct), ctx.TraceIdentifier)));
        cfg.MapGet("/fyp-cycles/{id:guid}", async (Guid id, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<FypCycleDto>(await svc.GetCycleByIdAsync(id, ct), ctx.TraceIdentifier)));
        cfg.MapPost("/fyp-cycles", async (CreateFypCycleRequest req, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var created = await svc.CreateCycleAsync(req, ct);
            return Results.Created($"/api/v1/fyp-cycles/{created.Id}", new ApiResponse<FypCycleDto>(created, ctx.TraceIdentifier));
        });
        cfg.MapPatch("/fyp-cycles/{id:guid}", async (Guid id, UpdateFypCycleRequest req, IAcademicConfigService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<FypCycleDto>(await svc.UpdateCycleAsync(id, req, ct), ctx.TraceIdentifier)));

        // --- Groups & Invitations ---
        var groups = api.MapGroup("/groups").WithTags("Groups").RequireAuthorization();
        groups.MapGet("/", async (Guid? cycleId, int? page, int? pageSize, IGroupService svc, CancellationToken ct) =>
            Results.Ok(await svc.GetGroupsAsync(cycleId, new PaginationQuery(page ?? 1, pageSize ?? 20), ct)));
        groups.MapGet("/{id:guid}", async (Guid id, IGroupService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProjectGroupDto>(await svc.GetGroupByIdAsync(id, ct), ctx.TraceIdentifier)));
        groups.MapPost("/", async (CreateGroupRequest req, IGroupService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var created = await svc.CreateGroupAsync(req, ct);
            return Results.Created($"/api/v1/groups/{created.Id}", new ApiResponse<ProjectGroupDto>(created, ctx.TraceIdentifier));
        });
        groups.MapPost("/{id:guid}/invitations", async (Guid id, CreateGroupInvitationRequest req, IGroupService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/groups/{id}/invitations", new ApiResponse<GroupInvitationDto>(await svc.CreateInvitationAsync(id, req, ct), ctx.TraceIdentifier)));
        groups.MapDelete("/{id:guid}/members/{studentId:guid}", async (Guid id, Guid studentId, string? overrideReason, IGroupService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProjectGroupDto>(await svc.RemoveMemberAsync(id, studentId, new RemoveGroupMemberRequest(overrideReason), ct), ctx.TraceIdentifier)));
        groups.MapPost("/{id:guid}/transfer-leadership", async (Guid id, TransferLeadershipRequest req, IGroupService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProjectGroupDto>(await svc.TransferLeadershipAsync(id, req, ct), ctx.TraceIdentifier)));

        api.MapPost("/group-invitations/{id:guid}/respond", async (Guid id, RespondInvitationRequest req, IGroupService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProjectGroupDto>(await svc.RespondInvitationAsync(id, req, ct), ctx.TraceIdentifier)))
            .WithTags("Groups").RequireAuthorization();

        // --- Projects & Proposals ---
        var projects = api.MapGroup("/projects").WithTags("Projects").RequireAuthorization();
        projects.MapGet("/", async (
            Guid? cycleId,
            ProjectStatus? status,
            Guid? categoryId,
            Guid? supervisorProfileId,
            string? search,
            int? page,
            int? pageSize,
            string? sortBy,
            string? sortDirection,
            IProjectProposalService svc,
            CancellationToken ct) =>
            Results.Ok(await svc.SearchProjectsAsync(cycleId, status, categoryId, supervisorProfileId, search, new PaginationQuery(page ?? 1, pageSize ?? 20, sortBy, sortDirection ?? "desc"), ct)));
        projects.MapGet("/{id:guid}", async (Guid id, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProjectDetailDto>(await svc.GetProjectByIdAsync(id, ct), ctx.TraceIdentifier)));
        projects.MapPost("/", async (CreateProjectRequest req, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var created = await svc.CreateProjectAsync(req, ct);
            return Results.Created($"/api/v1/projects/{created.Id}", new ApiResponse<ProjectDetailDto>(created, ctx.TraceIdentifier));
        });
        projects.MapPatch("/{id:guid}", async (Guid id, UpdateProjectRequest req, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProjectDetailDto>(await svc.UpdateProjectAsync(id, req, ct), ctx.TraceIdentifier)));
        projects.MapGet("/{id:guid}/proposal-versions", async (Guid id, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<ProposalVersionDto>>(await svc.GetProposalVersionsAsync(id, ct), ctx.TraceIdentifier)));
        projects.MapPost("/{id:guid}/proposal-versions", async (Guid id, SubmitProposalVersionRequest req, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var created = await svc.SubmitProposalVersionAsync(id, req, ct);
            return Results.Created($"/api/v1/projects/{id}/proposal-versions", new ApiResponse<ProposalVersionDto>(created, ctx.TraceIdentifier));
        });
        projects.MapPost("/{id:guid}/change-requests", async (Guid id, CreateChangeRequestInput req, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/projects/{id}/change-requests", new ApiResponse<ChangeRequestDto>(await svc.CreateChangeRequestAsync(id, req, ct), ctx.TraceIdentifier)));

        api.MapPost("/proposal-versions/{versionId:guid}/reviews", async (Guid versionId, ReviewProposalRequest req, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProposalReviewDto>(await svc.ReviewProposalVersionAsync(versionId, req, ct), ctx.TraceIdentifier)))
            .WithTags("Proposals").RequireAuthorization();

        api.MapPost("/change-requests/{id:guid}/decide", async (Guid id, DecideChangeRequestInput req, IProjectProposalService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ChangeRequestDto>(await svc.DecideChangeRequestAsync(id, req, ct), ctx.TraceIdentifier)))
            .WithTags("Proposals").RequireAuthorization();

        // --- Supervisors & Allocation ---
        var sups = api.MapGroup("/supervisors").WithTags("Supervisors").RequireAuthorization();
        sups.MapGet("/", async (Guid? departmentId, ISupervisorService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<SupervisorProfileDto>>(await svc.GetSupervisorsAsync(departmentId, ct), ctx.TraceIdentifier)));
        sups.MapGet("/{id:guid}/workload", async (Guid id, ISupervisorService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<SupervisorWorkloadReportRowDto>(await svc.GetWorkloadAsync(id, ct), ctx.TraceIdentifier)));
        sups.MapGet("/me/preferences", async (Guid? cycleId, ISupervisorService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<SupervisorPreferenceDto>>(await svc.GetMyPreferencesAsync(cycleId, ct), ctx.TraceIdentifier)));
        sups.MapPut("/me/preferences", async (UpdateSupervisorPreferencesRequest req, ISupervisorService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<SupervisorPreferenceDto>>(await svc.UpdateMyPreferencesAsync(req, ct), ctx.TraceIdentifier)));

        projects.MapPost("/{id:guid}/supervisor-allocations", async (Guid id, AllocateSupervisorRequest req, ISupervisorService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<AllocationResponseDto>(await svc.AllocateSupervisorAsync(id, req, ct), ctx.TraceIdentifier)));

        // --- Milestones & Progress ---
        api.MapGet("/fyp-cycles/{cycleId:guid}/milestone-templates", async (Guid cycleId, IMilestoneService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<MilestoneTemplateDto>>(await svc.GetTemplatesAsync(cycleId, ct), ctx.TraceIdentifier)))
            .WithTags("Milestones").RequireAuthorization();
        api.MapPost("/fyp-cycles/{cycleId:guid}/milestone-templates", async (Guid cycleId, CreateMilestoneTemplateRequest req, IMilestoneService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/fyp-cycles/{cycleId}/milestone-templates", new ApiResponse<MilestoneTemplateDto>(await svc.CreateTemplateAsync(cycleId, req, ct), ctx.TraceIdentifier)))
            .WithTags("Milestones").RequireAuthorization();

        projects.MapGet("/{id:guid}/milestones", async (Guid id, IMilestoneService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<ProjectMilestoneDto>>(await svc.GetProjectMilestonesAsync(id, ct), ctx.TraceIdentifier)));
        api.MapPost("/milestones/{id:guid}/submissions", async (Guid id, CreateProgressSubmissionRequest req, IMilestoneService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created($"/api/v1/milestones/{id}/submissions", new ApiResponse<ProgressSubmissionDto>(await svc.SubmitProgressAsync(id, req, ct), ctx.TraceIdentifier)))
            .WithTags("Milestones").RequireAuthorization();
        api.MapPost("/progress-submissions/{id:guid}/review", async (Guid id, ReviewProgressSubmissionRequest req, IMilestoneService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<ProgressSubmissionDto>(await svc.ReviewProgressAsync(id, req, ct), ctx.TraceIdentifier)))
            .WithTags("Milestones").RequireAuthorization();

        // --- Documents ---
        var docs = api.MapGroup("/documents").WithTags("Documents").RequireAuthorization();
        docs.MapPost("/", async (
            [FromForm] Guid projectId,
            [FromForm] Guid? proposalVersionId,
            [FromForm] Guid? progressSubmissionId,
            [FromForm] Guid? previousDocumentId,
            IFormFile file,
            IDocumentService svc,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            await using var stream = file.OpenReadStream();
            var dto = await svc.UploadAsync(projectId, proposalVersionId, progressSubmissionId, previousDocumentId, file.FileName, file.ContentType, file.Length, stream, ct);
            return Results.Created($"/api/v1/documents/{dto.Id}", new ApiResponse<DocumentDto>(dto, ctx.TraceIdentifier));
        }).DisableAntiforgery().RequireRateLimiting("upload");

        docs.MapGet("/{id:guid}", async (Guid id, IDocumentService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<DocumentDto>(await svc.GetMetadataAsync(id, ct), ctx.TraceIdentifier)));
        docs.MapGet("/{id:guid}/download", async (Guid id, IDocumentService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var (meta, stream) = await svc.DownloadAsync(id, ct);
            ctx.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
            return Results.File(stream, meta.ContentType, fileDownloadName: meta.OriginalFileName);
        });

        // --- Evaluations ---
        var evals = api.MapGroup("/evaluation-events").WithTags("Evaluations").RequireAuthorization();
        evals.MapGet("/", async (Guid? cycleId, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<EvaluationEventDto>>(await svc.GetEventsAsync(cycleId, ct), ctx.TraceIdentifier)));
        evals.MapPost("/", async (CreateEvaluationEventRequest req, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var created = await svc.CreateEventAsync(req, ct);
            return Results.Created($"/api/v1/evaluation-events/{created.Id}", new ApiResponse<EvaluationEventDto>(created, ctx.TraceIdentifier));
        });
        evals.MapPut("/{id:guid}/rubric", async (Guid id, UpdateRubricRequest req, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<EvaluationEventDto>(await svc.UpdateRubricAsync(id, req, ct), ctx.TraceIdentifier)));
        evals.MapPost("/{id:guid}/assignments", async (Guid id, AssignEvaluatorRequest req, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<EvaluationAssignmentDto>(await svc.AssignEvaluatorAsync(id, req, ct), ctx.TraceIdentifier)));
        evals.MapPut("/{id:guid}/projects/{projectId:guid}/scores", async (Guid id, Guid projectId, SubmitScoresRequest req, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
        {
            await svc.SubmitScoresAsync(id, projectId, req, ct);
            return Results.Ok(new ApiResponse<object>(new { saved = true }, ctx.TraceIdentifier));
        });
        evals.MapPost("/{id:guid}/moderate", async (Guid id, ModerateScoreRequest req, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
        {
            await svc.ModerateScoreAsync(id, req, ct);
            return Results.Ok(new ApiResponse<object>(new { moderated = true }, ctx.TraceIdentifier));
        });
        evals.MapPost("/{id:guid}/publish", async (Guid id, PublishEvaluationRequest req, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<EvaluationEventDto>(await svc.PublishEventAsync(id, req, ct), ctx.TraceIdentifier)));

        projects.MapGet("/{id:guid}/results", async (Guid id, IEvaluationService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<ProjectEvaluationResultDto>>(await svc.GetProjectResultsAsync(id, ct), ctx.TraceIdentifier)));

        // --- Notifications, Announcements & Dashboard ---
        api.MapGet("/dashboard/summary", async (INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<DashboardSummaryDto>(await svc.GetDashboardSummaryAsync(ct), ctx.TraceIdentifier)))
            .WithTags("Dashboard").RequireAuthorization();

        var notif = api.MapGroup("/notifications").WithTags("Notifications").RequireAuthorization();
        notif.MapGet("/", async (int? page, int? pageSize, INotificationAndReportService svc, CancellationToken ct) =>
            Results.Ok(await svc.GetMyNotificationsAsync(new PaginationQuery(page ?? 1, pageSize ?? 20), ct)));
        notif.MapPost("/{id:guid}/read", async (Guid id, INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
        {
            await svc.MarkNotificationReadAsync(id, ct);
            return Results.Ok(new ApiResponse<object>(new { read = true }, ctx.TraceIdentifier));
        });
        notif.MapPost("/read-all", async (INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
        {
            await svc.MarkAllNotificationsReadAsync(ct);
            return Results.Ok(new ApiResponse<object>(new { readAll = true }, ctx.TraceIdentifier));
        });

        api.MapGet("/announcements", async (Guid? cycleId, INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Ok(new ApiResponse<IReadOnlyList<AnnouncementDto>>(await svc.GetAnnouncementsAsync(cycleId, ct), ctx.TraceIdentifier)))
            .WithTags("Announcements").RequireAuthorization();
        api.MapPost("/announcements", async (CreateAnnouncementRequest req, INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
            Results.Created("/api/v1/announcements", new ApiResponse<AnnouncementDto>(await svc.CreateAnnouncementAsync(req, ct), ctx.TraceIdentifier)))
            .WithTags("Announcements").RequireAuthorization();

        // --- Reports (JSON & injection-safe CSV) & Audit ---
        var reports = api.MapGroup("/reports").WithTags("Reports").RequireAuthorization().RequireRateLimiting("export");
        reports.MapGet("/project-status", async (Guid? cycleId, string? format, INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var rows = await svc.GetProjectStatusReportAsync(cycleId, ct);
            if (WantsCsv(format, ctx))
            {
                var csv = CsvFormulaSanitizer.BuildCsv(["Status", "Count"], rows.Select(r => new[] { r.Status, r.Count.ToString() }));
                return Results.Text(csv, "text/csv; charset=utf-8");
            }

            return Results.Ok(new ApiResponse<IReadOnlyList<ProjectStatusCountDto>>(rows, ctx.TraceIdentifier));
        });

        reports.MapGet("/supervisor-workload", async (Guid? departmentId, string? format, INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var rows = await svc.GetSupervisorWorkloadReportAsync(departmentId, ct);
            if (WantsCsv(format, ctx))
            {
                var csv = CsvFormulaSanitizer.BuildCsv(
                    ["Supervisor", "Department", "ActiveProjects", "MaxCapacity", "IsOverCapacity"],
                    rows.Select(r => new[] { r.FullName, r.DepartmentName, r.ActiveProjects.ToString(), r.MaxCapacity.ToString(), r.IsOverCapacity.ToString() }));
                return Results.Text(csv, "text/csv; charset=utf-8");
            }

            return Results.Ok(new ApiResponse<IReadOnlyList<SupervisorWorkloadReportRowDto>>(rows, ctx.TraceIdentifier));
        });

        reports.MapGet("/evaluations", async (Guid? cycleId, string? format, INotificationAndReportService svc, HttpContext ctx, CancellationToken ct) =>
        {
            var rows = await svc.GetEvaluationReportAsync(cycleId, ct);
            if (WantsCsv(format, ctx))
            {
                var csv = CsvFormulaSanitizer.BuildCsv(
                    ["Event", "ProjectCode", "ProjectTitle", "Status", "FinalScoreOutOf100", "PublishedAtUtc"],
                    rows.Select(r => new[] { r.EventTitle, r.ProjectCode, r.ProjectTitle, r.EventStatus, r.FinalScoreOutOf100.ToString("0.00"), r.PublishedAtUtc?.ToString("O") }));
                return Results.Text(csv, "text/csv; charset=utf-8");
            }

            return Results.Ok(new ApiResponse<IReadOnlyList<EvaluationReportRowDto>>(rows, ctx.TraceIdentifier));
        });

        api.MapGet("/audit-logs", async (string? entityType, string? action, int? page, int? pageSize, INotificationAndReportService svc, CancellationToken ct) =>
            Results.Ok(await svc.GetAuditLogsAsync(entityType, action, new PaginationQuery(page ?? 1, pageSize ?? 20), ct)))
            .WithTags("Audit").RequireAuthorization();
    }

    private static bool WantsCsv(string? format, HttpContext ctx) =>
        string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase)
        || (ctx.Request.Headers.Accept.ToString().Contains("text/csv", StringComparison.OrdinalIgnoreCase));
}
