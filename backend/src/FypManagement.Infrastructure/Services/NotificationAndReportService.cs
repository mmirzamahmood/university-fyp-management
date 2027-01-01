using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Application.Services;
using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;
using FypManagement.Domain.Services;
using FypManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FypManagement.Infrastructure.Services;

public sealed class NotificationAndReportService(
    ApplicationDbContext db,
    ICurrentUser currentUser,
    IAuditWriter audit,
    ISystemClock clock) : INotificationAndReportService
{
    public async Task<PagedResponse<NotificationDto>> GetMyNotificationsAsync(PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var pq = query.Normalize();

        var q = db.Notifications.AsNoTracking().Where(n => n.RecipientUserId == userId);
        var total = await q.CountAsync(cancellationToken);

        var items = await q.OrderByDescending(n => n.CreatedAtUtc)
            .Skip((pq.Page - 1) * pq.PageSize)
            .Take(pq.PageSize)
            .Select(n => new NotificationDto(n.Id, n.Type, n.Title, n.Message, n.RelatedEntityType, n.RelatedEntityId, n.CreatedAtUtc, n.ReadAtUtc))
            .ToListAsync(cancellationToken);

        return PagedResponse<NotificationDto>.Create(items, pq.Page, pq.PageSize, total, currentUser.CorrelationId);
    }

    public async Task MarkNotificationReadAsync(Guid notificationId, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var notification = await db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId && n.RecipientUserId == userId, cancellationToken)
            ?? throw new NotFoundException("Notification not found.");

        notification.ReadAtUtc ??= clock.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllNotificationsReadAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var unread = await db.Notifications.Where(n => n.RecipientUserId == userId && n.ReadAtUtc == null).ToListAsync(cancellationToken);
        var now = clock.UtcNow;
        foreach (var n in unread)
        {
            n.ReadAtUtc = now;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AnnouncementDto>> GetAnnouncementsAsync(Guid? cycleId, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var q = db.Announcements.AsNoTracking()
            .Where(a => a.ExpiresAtUtc == null || a.ExpiresAtUtc > now);

        if (cycleId.HasValue)
        {
            q = q.Where(a => a.CycleId == null || a.CycleId == cycleId.Value);
        }

        return await q.OrderByDescending(a => a.PublishedAtUtc)
            .Take(20)
            .Select(a => new AnnouncementDto(a.Id, a.CycleId, a.DepartmentId, a.Title, a.Body, a.PublishedAtUtc, a.ExpiresAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can publish announcements.");
        }

        var entity = new Announcement
        {
            CycleId = request.CycleId,
            DepartmentId = request.DepartmentId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            PublishedBy = currentUser.UserId!.Value,
            PublishedAtUtc = clock.UtcNow,
            ExpiresAtUtc = request.ExpiresAtUtc?.ToUniversalTime()
        };

        db.Announcements.Add(entity);
        audit.Add("announcement.created", "Announcement", entity.Id.ToString(), AuditOutcome.Succeeded, $"Published announcement '{entity.Title}'");
        await db.SaveChangesAsync(cancellationToken);

        return new AnnouncementDto(entity.Id, entity.CycleId, entity.DepartmentId, entity.Title, entity.Body, entity.PublishedAtUtc, entity.ExpiresAtUtc);
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var primaryRole = currentUser.Roles.FirstOrDefault() ?? SystemRoles.Student;
        var isDeptWide = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin, SystemRoles.SystemAdmin);
        var now = clock.UtcNow;

        var unreadNotifications = await db.Notifications.AsNoTracking()
            .CountAsync(n => n.RecipientUserId == userId && n.ReadAtUtc == null, cancellationToken);

        var announcements = await GetAnnouncementsAsync(null, cancellationToken);

        IQueryable<Project> projectsQuery = db.Projects.AsNoTracking();
        int activeSupervision = 0;
        int pendingEvalAssignments = 0;

        if (!isDeptWide)
        {
            var studentId = await db.StudentProfiles.AsNoTracking().Where(s => s.UserId == userId).Select(s => (Guid?)s.Id).FirstOrDefaultAsync(cancellationToken);
            var supId = await db.SupervisorProfiles.AsNoTracking().Where(s => s.UserId == userId).Select(s => (Guid?)s.Id).FirstOrDefaultAsync(cancellationToken);
            var assignedProjectIds = await db.EvaluationAssignments.AsNoTracking()
                .Where(a => a.EvaluatorUserId == userId)
                .Select(a => a.ProjectId)
                .ToListAsync(cancellationToken);

            pendingEvalAssignments = assignedProjectIds.Count;
            if (supId.HasValue)
            {
                activeSupervision = await db.SupervisorAllocations.AsNoTracking()
                    .CountAsync(a => a.SupervisorProfileId == supId.Value && a.IsActive, cancellationToken);
            }

            projectsQuery = projectsQuery.Where(p =>
                (studentId != null && p.Group!.Members.Any(m => m.StudentId == studentId && m.MembershipStatus == GroupMembershipStatus.Active))
                || (supId != null && p.SupervisorAllocations.Any(a => a.SupervisorProfileId == supId && a.IsActive))
                || assignedProjectIds.Contains(p.Id));
        }
        else
        {
            activeSupervision = await db.SupervisorAllocations.AsNoTracking().CountAsync(a => a.IsActive, cancellationToken);
            pendingEvalAssignments = await db.EvaluationAssignments.AsNoTracking().CountAsync(cancellationToken);
        }

        var visibleProjectIds = await projectsQuery.Select(p => p.Id).ToListAsync(cancellationToken);
        var byStatusRaw = await projectsQuery
            .GroupBy(p => p.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var byStatus = byStatusRaw
            .Select(g => new ProjectStatusCountDto(g.Status.ToString(), g.Count))
            .OrderBy(r => r.Status)
            .ToList();

        var pendingProposals = isDeptWide
            ? await db.Projects.AsNoTracking().CountAsync(p => p.Status == ProjectStatus.ProposalSubmitted || p.Status == ProjectStatus.UnderReview, cancellationToken)
            : 0;

        var overdueMilestones = await db.ProjectMilestones.AsNoTracking()
            .CountAsync(m => visibleProjectIds.Contains(m.ProjectId) && m.Status != MilestoneStatus.Approved && m.DueDateUtc < now, cancellationToken);

        return new DashboardSummaryDto(
            primaryRole,
            visibleProjectIds.Count,
            pendingProposals,
            overdueMilestones,
            activeSupervision,
            pendingEvalAssignments,
            unreadNotifications,
            announcements.Take(5).ToList(),
            byStatus);
    }

    public async Task<IReadOnlyList<ProjectStatusCountDto>> GetProjectStatusReportAsync(Guid? cycleId, CancellationToken cancellationToken = default)
    {
        RequireReportAccess();
        var q = db.Projects.AsNoTracking();
        if (cycleId.HasValue)
        {
            q = q.Where(p => p.CycleId == cycleId.Value);
        }

        audit.Add("report.project_status_viewed", "Report", cycleId?.ToString() ?? "all", AuditOutcome.Succeeded, "Viewed project status report");
        await db.SaveChangesAsync(cancellationToken);

        var grouped = await q.GroupBy(p => p.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return grouped
            .Select(g => new ProjectStatusCountDto(g.Status.ToString(), g.Count))
            .OrderBy(r => r.Status)
            .ToList();
    }

    public async Task<IReadOnlyList<SupervisorWorkloadReportRowDto>> GetSupervisorWorkloadReportAsync(Guid? departmentId, CancellationToken cancellationToken = default)
    {
        RequireReportAccess();
        var q = db.SupervisorProfiles.AsNoTracking().Include(s => s.Department).AsQueryable();
        if (departmentId.HasValue)
        {
            q = q.Where(s => s.DepartmentId == departmentId.Value);
        }

        var supervisors = await q.OrderBy(s => s.FullName).ToListAsync(cancellationToken);
        var ids = supervisors.Select(s => s.Id).ToArray();
        var counts = await db.SupervisorAllocations.AsNoTracking()
            .Where(a => ids.Contains(a.SupervisorProfileId) && a.IsActive)
            .GroupBy(a => a.SupervisorProfileId)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        audit.Add("report.supervisor_workload_viewed", "Report", departmentId?.ToString() ?? "all", AuditOutcome.Succeeded, "Viewed supervisor workload report");
        await db.SaveChangesAsync(cancellationToken);

        return supervisors.Select(s =>
        {
            var active = counts.GetValueOrDefault(s.Id, 0);
            return new SupervisorWorkloadReportRowDto(s.Id, s.FullName, s.Department?.Name ?? string.Empty, active, s.MaxCapacity, active > s.MaxCapacity);
        }).ToList();
    }

    public async Task<IReadOnlyList<EvaluationReportRowDto>> GetEvaluationReportAsync(Guid? cycleId, CancellationToken cancellationToken = default)
    {
        RequireReportAccess();
        var q = db.EvaluationEvents.AsNoTracking()
            .Include(e => e.Criteria)
            .Include(e => e.Assignments).ThenInclude(a => a.Project)
            .AsQueryable();

        if (cycleId.HasValue)
        {
            q = q.Where(e => e.CycleId == cycleId.Value);
        }

        var events = await q.OrderByDescending(e => e.EventDateUtc).ToListAsync(cancellationToken);
        var eventIds = events.Select(e => e.Id).ToArray();
        var scores = await db.EvaluationScores.AsNoTracking().Where(s => eventIds.Contains(s.EvaluationEventId)).ToListAsync(cancellationToken);

        var rows = new List<EvaluationReportRowDto>();
        foreach (var ev in events)
        {
            var projects = ev.Assignments.Select(a => a.Project!).DistinctBy(p => p.Id).ToList();
            foreach (var p in projects)
            {
                decimal finalScore = 0m;
                if (ev.Criteria.Count > 0 && ev.Criteria.Sum(c => c.Weight) == 100.00m)
                {
                    var inputs = ev.Criteria.OrderBy(c => c.SequenceOrder)
                        .Select(c => new CriterionScoreInput(
                            c.Id,
                            c.Name,
                            c.MaxScore,
                            c.Weight,
                            scores.Where(s => s.EvaluationEventId == ev.Id && s.ProjectId == p.Id && s.RubricCriterionId == c.Id).Select(s => s.Score).ToList()))
                        .ToList();
                    finalScore = EvaluationMath.ComputeWeightedTotal(inputs).FinalScoreOutOf100;
                }

                rows.Add(new EvaluationReportRowDto(ev.Title, p.ProjectCode, p.Title, ev.Status.ToString(), finalScore, ev.PublishedAtUtc));
            }
        }

        audit.Add("report.evaluations_viewed", "Report", cycleId?.ToString() ?? "all", AuditOutcome.Succeeded, "Viewed evaluation report");
        await db.SaveChangesAsync(cancellationToken);

        return rows;
    }

    public async Task<PagedResponse<AuditLogDto>> GetAuditLogsAsync(string? entityType, string? action, PaginationQuery query, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin, SystemRoles.SystemAdmin))
        {
            throw new ForbiddenException("You do not have permission to view audit logs.");
        }

        var pq = query.Normalize();
        var q = db.AuditLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(entityType))
        {
            q = q.Where(a => a.EntityType == entityType.Trim());
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            q = q.Where(a => a.Action.Contains(action.Trim()));
        }

        var total = await q.CountAsync(cancellationToken);
        var items = await q.OrderByDescending(a => a.OccurredAtUtc)
            .Skip((pq.Page - 1) * pq.PageSize)
            .Take(pq.PageSize)
            .Select(a => new AuditLogDto(a.Id, a.ActorUserId, a.Action, a.EntityType, a.EntityId, a.Outcome, a.CorrelationId, a.SafeChangeSummary, a.OccurredAtUtc))
            .ToListAsync(cancellationToken);

        return PagedResponse<AuditLogDto>.Create(items, pq.Page, pq.PageSize, total, currentUser.CorrelationId);
    }

    private void RequireReportAccess()
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Department reports are restricted to FYP Coordinators and HOD Administrators.");
        }
    }
}
