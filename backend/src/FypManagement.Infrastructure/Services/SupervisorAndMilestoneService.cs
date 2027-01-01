using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Application.Services;
using FypManagement.Domain.Common;
using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;
using FypManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FypManagement.Infrastructure.Services;

public sealed class SupervisorAndMilestoneService(
    ApplicationDbContext db,
    ICurrentUser currentUser,
    IAuditWriter audit,
    ISystemClock clock) : ISupervisorService, IMilestoneService
{
    public async Task<IReadOnlyList<SupervisorProfileDto>> GetSupervisorsAsync(Guid? departmentId, CancellationToken cancellationToken = default)
    {
        var query = db.SupervisorProfiles.AsNoTracking()
            .Include(s => s.Department)
            .AsQueryable();

        if (departmentId.HasValue)
        {
            query = query.Where(s => s.DepartmentId == departmentId.Value);
        }

        var supervisors = await query.OrderBy(s => s.FullName).ToListAsync(cancellationToken);
        var ids = supervisors.Select(s => s.Id).ToArray();
        var activeCounts = await db.SupervisorAllocations.AsNoTracking()
            .Where(a => ids.Contains(a.SupervisorProfileId) && a.IsActive)
            .GroupBy(a => a.SupervisorProfileId)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        return supervisors.Select(s => new SupervisorProfileDto(
            s.Id,
            s.UserId,
            s.DepartmentId,
            s.Department?.Name ?? string.Empty,
            s.FullName,
            s.Email,
            s.ExpertiseSummary,
            s.MaxCapacity,
            activeCounts.GetValueOrDefault(s.Id, 0))).ToList();
    }

    public async Task<SupervisorWorkloadReportRowDto> GetWorkloadAsync(Guid supervisorProfileId, CancellationToken cancellationToken = default)
    {
        var supervisor = await db.SupervisorProfiles.AsNoTracking()
            .Include(s => s.Department)
            .FirstOrDefaultAsync(s => s.Id == supervisorProfileId, cancellationToken)
            ?? throw new NotFoundException("Supervisor profile not found.");

        var activeCount = await db.SupervisorAllocations.AsNoTracking()
            .CountAsync(a => a.SupervisorProfileId == supervisor.Id && a.IsActive, cancellationToken);

        return new SupervisorWorkloadReportRowDto(
            supervisor.Id,
            supervisor.FullName,
            supervisor.Department?.Name ?? string.Empty,
            activeCount,
            supervisor.MaxCapacity,
            activeCount > supervisor.MaxCapacity);
    }

    public async Task<IReadOnlyList<SupervisorPreferenceDto>> GetMyPreferencesAsync(Guid? cycleId, CancellationToken cancellationToken = default)
    {
        var supervisor = await RequireCurrentSupervisorAsync(cancellationToken);
        var query = db.SupervisorPreferences.AsNoTracking()
            .Include(p => p.ProjectCategory)
            .Where(p => p.SupervisorProfileId == supervisor.Id);

        if (cycleId.HasValue)
        {
            query = query.Where(p => p.CycleId == cycleId.Value);
        }

        return await query
            .OrderBy(p => p.PreferenceRank)
            .Select(p => new SupervisorPreferenceDto(p.Id, p.CycleId, p.ProjectCategoryId, p.ProjectCategory != null ? p.ProjectCategory.Name : null, p.TopicNotes, p.PreferenceRank))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SupervisorPreferenceDto>> UpdateMyPreferencesAsync(UpdateSupervisorPreferencesRequest request, CancellationToken cancellationToken = default)
    {
        var supervisor = await RequireCurrentSupervisorAsync(cancellationToken);

        var existing = await db.SupervisorPreferences
            .Where(p => p.CycleId == request.CycleId && p.SupervisorProfileId == supervisor.Id)
            .ToListAsync(cancellationToken);

        db.SupervisorPreferences.RemoveRange(existing);

        foreach (var item in request.Preferences.OrderBy(p => p.PreferenceRank))
        {
            db.SupervisorPreferences.Add(new SupervisorPreference
            {
                CycleId = request.CycleId,
                SupervisorProfileId = supervisor.Id,
                ProjectCategoryId = item.ProjectCategoryId,
                TopicNotes = item.TopicNotes?.Trim(),
                PreferenceRank = item.PreferenceRank
            });
        }

        audit.Add("supervisor.preferences_updated", "SupervisorProfile", supervisor.Id.ToString(), AuditOutcome.Succeeded, $"Updated preferences for cycle {request.CycleId}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetMyPreferencesAsync(request.CycleId, cancellationToken);
    }

    public async Task<AllocationResponseDto> AllocateSupervisorAsync(Guid projectId, AllocateSupervisorRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can allocate supervisors.");
        }

        var project = await db.Projects
            .Include(p => p.Cycle)
            .Include(p => p.Group).ThenInclude(g => g!.Members).ThenInclude(m => m.Student)
            .Include(p => p.SupervisorAllocations)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        if (project.Status is not (ProjectStatus.Approved or ProjectStatus.Active))
        {
            throw new DomainException("Supervisors can only be allocated to Approved or Active projects.", "project_not_approved");
        }

        if (!request.IsPrimary && !project.Cycle!.AllowCoSupervision)
        {
            throw new DomainException("Co-supervision is disabled for this FYP cycle.", "co_supervision_disabled");
        }

        var supervisor = await db.SupervisorProfiles.FirstOrDefaultAsync(s => s.Id == request.SupervisorProfileId, cancellationToken)
            ?? throw new NotFoundException("Supervisor profile not found.");

        var currentActiveForSupervisor = await db.SupervisorAllocations
            .CountAsync(a => a.SupervisorProfileId == supervisor.Id && a.IsActive && a.ProjectId != project.Id, cancellationToken);

        var activeCountAfter = currentActiveForSupervisor + 1;
        var overCapacity = activeCountAfter > supervisor.MaxCapacity;
        string? warning = null;

        if (overCapacity)
        {
            warning = $"Supervisor {supervisor.FullName} will be at {activeCountAfter}/{supervisor.MaxCapacity} active projects (over capacity).";
            if (!request.AcknowledgeOverCapacity || string.IsNullOrWhiteSpace(request.CapacityOverrideReason))
            {
                throw new DomainException(
                    $"{warning} Explicit over-capacity acknowledgment and reason are required.",
                    "supervisor_capacity_exceeded");
            }
        }

        // Preserve allocation history by deactivating prior active primary allocation (FR-SUP-05).
        if (request.IsPrimary)
        {
            var priorPrimaries = project.SupervisorAllocations.Where(a => a.IsPrimary && a.IsActive).ToList();
            foreach (var prior in priorPrimaries)
            {
                prior.IsActive = false;
                prior.DeactivatedAtUtc = clock.UtcNow;
                prior.ChangeReason = request.ChangeReason ?? "Reassigned primary supervisor";
            }
        }

        var allocation = new SupervisorAllocation
        {
            ProjectId = project.Id,
            SupervisorProfileId = supervisor.Id,
            IsPrimary = request.IsPrimary,
            IsActive = true,
            AssignedBy = currentUser.UserId!.Value,
            AssignedAtUtc = clock.UtcNow,
            CapacityOverrideReason = overCapacity ? request.CapacityOverrideReason!.Trim() : null,
            ChangeReason = request.ChangeReason?.Trim()
        };

        db.SupervisorAllocations.Add(allocation);

        if (request.IsPrimary && project.Status == ProjectStatus.Approved)
        {
            project.TransitionTo(ProjectStatus.Active);
            // Ensure milestones exist from templates.
            if (!await db.ProjectMilestones.AnyAsync(m => m.ProjectId == project.Id, cancellationToken))
            {
                var templates = await db.MilestoneTemplates.AsNoTracking()
                    .Where(t => t.CycleId == project.CycleId)
                    .OrderBy(t => t.SequenceOrder)
                    .ToListAsync(cancellationToken);

                foreach (var t in templates)
                {
                    db.ProjectMilestones.Add(new ProjectMilestone
                    {
                        ProjectId = project.Id,
                        TemplateId = t.Id,
                        Name = t.Name,
                        Description = t.Description,
                        SequenceOrder = t.SequenceOrder,
                        Weight = t.Weight,
                        DueDateUtc = t.DueDateUtc,
                        Status = MilestoneStatus.NotStarted
                    });
                }
            }
        }

        db.Notifications.Add(new Notification
        {
            RecipientUserId = supervisor.UserId,
            Type = "supervisor.allocated",
            Title = $"Assigned to project {project.ProjectCode}",
            Message = $"You were assigned as {(request.IsPrimary ? "Primary Supervisor" : "Co-Supervisor")} for '{project.Title}'.",
            RelatedEntityType = "Project",
            RelatedEntityId = project.Id,
            CreatedAtUtc = clock.UtcNow
        });

        audit.Add(
            overCapacity ? "supervisor.allocated_over_capacity" : "supervisor.allocated",
            "SupervisorAllocation",
            allocation.Id.ToString(),
            AuditOutcome.Succeeded,
            $"Allocated {supervisor.FullName} (Primary={request.IsPrimary}) to {project.ProjectCode}. Capacity={activeCountAfter}/{supervisor.MaxCapacity}. Override: {request.CapacityOverrideReason ?? "None"}");

        await db.SaveChangesAsync(cancellationToken);

        return new AllocationResponseDto(
            new SupervisorAllocationDto(
                allocation.Id,
                allocation.ProjectId,
                allocation.SupervisorProfileId,
                supervisor.FullName,
                supervisor.Email,
                allocation.IsPrimary,
                allocation.IsActive,
                allocation.AssignedAtUtc,
                allocation.DeactivatedAtUtc,
                allocation.CapacityOverrideReason,
                allocation.ChangeReason),
            overCapacity,
            activeCountAfter,
            supervisor.MaxCapacity,
            warning);
    }

    // --- Milestones & Progress ---
    public async Task<IReadOnlyList<MilestoneTemplateDto>> GetTemplatesAsync(Guid cycleId, CancellationToken cancellationToken = default) =>
        await db.MilestoneTemplates.AsNoTracking()
            .Where(t => t.CycleId == cycleId)
            .OrderBy(t => t.SequenceOrder)
            .Select(t => new MilestoneTemplateDto(t.Id, t.CycleId, t.Name, t.Description, t.DueDateUtc, t.SequenceOrder, t.Weight))
            .ToListAsync(cancellationToken);

    public async Task<MilestoneTemplateDto> CreateTemplateAsync(Guid cycleId, CreateMilestoneTemplateRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can create milestone templates.");
        }

        if (!await db.FypCycles.AnyAsync(c => c.Id == cycleId, cancellationToken))
        {
            throw new NotFoundException("FYP cycle not found.");
        }

        var entity = new MilestoneTemplate
        {
            CycleId = cycleId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            DueDateUtc = request.DueDateUtc.ToUniversalTime(),
            SequenceOrder = request.SequenceOrder,
            Weight = decimal.Round(request.Weight, 2)
        };
        db.MilestoneTemplates.Add(entity);
        audit.Add("milestone.template_created", "MilestoneTemplate", entity.Id.ToString(), AuditOutcome.Succeeded, $"Created template '{entity.Name}' for cycle {cycleId}");
        await db.SaveChangesAsync(cancellationToken);

        return new MilestoneTemplateDto(entity.Id, entity.CycleId, entity.Name, entity.Description, entity.DueDateUtc, entity.SequenceOrder, entity.Weight);
    }

    public async Task<IReadOnlyList<ProjectMilestoneDto>> GetProjectMilestonesAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var project = await db.Projects.AsNoTracking()
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .Include(p => p.SupervisorAllocations)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        await EnsureCanAccessProjectMilestonesAsync(project, cancellationToken);

        var milestones = await db.ProjectMilestones.AsNoTracking()
            .Include(m => m.Submissions)
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.SequenceOrder)
            .ToListAsync(cancellationToken);

        var submitterIds = milestones.SelectMany(m => m.Submissions).Select(s => s.SubmittedBy).Distinct().ToArray();
        var submitterNames = await db.Users.AsNoTracking()
            .Where(u => submitterIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var now = clock.UtcNow;
        return milestones.Select(m => new ProjectMilestoneDto(
            m.Id,
            m.ProjectId,
            m.TemplateId,
            m.Name,
            m.Description,
            m.SequenceOrder,
            m.Weight,
            m.Status,
            m.IsOverdue(now),
            m.DueDateUtc,
            m.SubmittedAtUtc,
            m.CompletedAtUtc,
            m.Submissions.OrderByDescending(s => s.SubmittedAtUtc)
                .Select(s => new ProgressSubmissionDto(
                    s.Id,
                    s.ProjectMilestoneId,
                    s.SubmittedBy,
                    submitterNames.GetValueOrDefault(s.SubmittedBy, "User"),
                    s.Notes,
                    s.SubmittedAtUtc,
                    s.ReviewStatus,
                    s.ReviewedBy,
                    s.Feedback,
                    s.ReviewedAtUtc))
                .ToList())).ToList();
    }

    public async Task<ProgressSubmissionDto> SubmitProgressAsync(Guid milestoneId, CreateProgressSubmissionRequest request, CancellationToken cancellationToken = default)
    {
        var milestone = await db.ProjectMilestones
            .Include(m => m.Project).ThenInclude(p => p!.Group).ThenInclude(g => g!.Members)
            .Include(m => m.Project).ThenInclude(p => p!.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .FirstOrDefaultAsync(m => m.Id == milestoneId, cancellationToken)
            ?? throw new NotFoundException("Milestone not found.");

        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var student = await db.StudentProfiles.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
        var isMember = student is not null && milestone.Project!.Group!.Members.Any(m => m.StudentId == student.Id && m.MembershipStatus == GroupMembershipStatus.Active);
        if (!isMember)
        {
            throw new NotFoundException("Milestone not found.");
        }

        if (string.IsNullOrWhiteSpace(request.Notes))
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["notes"] = ["Progress update notes are required."]
            });
        }

        var submission = new ProgressSubmission
        {
            ProjectMilestoneId = milestone.Id,
            SubmittedBy = userId,
            Notes = request.Notes.Trim(),
            SubmittedAtUtc = clock.UtcNow,
            ReviewStatus = ProgressReviewStatus.Pending
        };
        db.ProgressSubmissions.Add(submission);

        milestone.Status = MilestoneStatus.Submitted;
        milestone.SubmittedAtUtc = clock.UtcNow;

        foreach (var alloc in milestone.Project!.SupervisorAllocations.Where(a => a.IsActive && a.SupervisorProfile is not null))
        {
            db.Notifications.Add(new Notification
            {
                RecipientUserId = alloc.SupervisorProfile!.UserId,
                Type = "milestone.submitted",
                Title = $"Milestone submitted: {milestone.Name}",
                Message = $"{milestone.Project.ProjectCode} submitted a progress update for '{milestone.Name}'.",
                RelatedEntityType = "Project",
                RelatedEntityId = milestone.ProjectId,
                CreatedAtUtc = clock.UtcNow
            });
        }

        audit.Add("milestone.progress_submitted", "ProgressSubmission", submission.Id.ToString(), AuditOutcome.Succeeded, $"Submitted progress for '{milestone.Name}' ({milestone.Project.ProjectCode})");
        await db.SaveChangesAsync(cancellationToken);

        var name = await db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? "Student";
        return new ProgressSubmissionDto(submission.Id, submission.ProjectMilestoneId, submission.SubmittedBy, name, submission.Notes, submission.SubmittedAtUtc, submission.ReviewStatus, null, null, null);
    }

    public async Task<ProgressSubmissionDto> ReviewProgressAsync(Guid submissionId, ReviewProgressSubmissionRequest request, CancellationToken cancellationToken = default)
    {
        var submission = await db.ProgressSubmissions
            .Include(s => s.ProjectMilestone).ThenInclude(m => m!.Project).ThenInclude(p => p!.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .Include(s => s.ProjectMilestone).ThenInclude(m => m!.Project).ThenInclude(p => p!.Group).ThenInclude(g => g!.Members).ThenInclude(m => m.Student)
            .FirstOrDefaultAsync(s => s.Id == submissionId, cancellationToken)
            ?? throw new NotFoundException("Progress submission not found.");

        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var isAssignedSupervisor = submission.ProjectMilestone!.Project!.SupervisorAllocations
            .Any(a => a.IsActive && a.SupervisorProfile?.UserId == userId);

        if (!isAssignedSupervisor)
        {
            // Strict 404 isolation for unrelated supervisors (SRS §11.1 Scenario 5).
            throw new NotFoundException("Progress submission not found.");
        }

        if (request.Decision == ProgressReviewStatus.Pending)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["decision"] = ["Decision must be Approved or ChangesRequested."]
            });
        }

        submission.ReviewStatus = request.Decision;
        submission.Feedback = request.Feedback.Trim();
        submission.ReviewedBy = userId;
        submission.ReviewedAtUtc = clock.UtcNow;

        var milestone = submission.ProjectMilestone;
        if (request.Decision == ProgressReviewStatus.Approved)
        {
            milestone.Status = MilestoneStatus.Approved;
            milestone.CompletedAtUtc = clock.UtcNow;
        }
        else
        {
            milestone.Status = MilestoneStatus.ChangesRequested;
        }

        foreach (var member in milestone.Project!.Group!.Members.Where(m => m.MembershipStatus == GroupMembershipStatus.Active && m.Student is not null))
        {
            db.Notifications.Add(new Notification
            {
                RecipientUserId = member.Student!.UserId,
                Type = "milestone.reviewed",
                Title = $"Milestone feedback: {milestone.Name}",
                Message = $"Supervisor marked '{milestone.Name}' as {request.Decision}.",
                RelatedEntityType = "Project",
                RelatedEntityId = milestone.ProjectId,
                CreatedAtUtc = clock.UtcNow
            });
        }

        audit.Add("milestone.progress_reviewed", "ProgressSubmission", submission.Id.ToString(), AuditOutcome.Succeeded, $"Reviewed '{milestone.Name}' -> {request.Decision}");
        await db.SaveChangesAsync(cancellationToken);

        var submitterName = await db.Users.AsNoTracking().Where(u => u.Id == submission.SubmittedBy).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? "Student";
        return new ProgressSubmissionDto(submission.Id, submission.ProjectMilestoneId, submission.SubmittedBy, submitterName, submission.Notes, submission.SubmittedAtUtc, submission.ReviewStatus, submission.ReviewedBy, submission.Feedback, submission.ReviewedAtUtc);
    }

    private async Task<SupervisorProfile> RequireCurrentSupervisorAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        return await db.SupervisorProfiles.FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken)
            ?? throw new ForbiddenException("A Supervisor profile is required for this action.");
    }

    private async Task EnsureCanAccessProjectMilestonesAsync(Project project, CancellationToken cancellationToken)
    {
        if (currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            return;
        }

        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var activeMemberIds = project.Group!.Members
            .Where(m => m.MembershipStatus == GroupMembershipStatus.Active)
            .Select(m => m.StudentId)
            .ToArray();
        var isStudent = activeMemberIds.Length > 0 && await db.StudentProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeMemberIds.Contains(s.Id), cancellationToken);
        if (isStudent)
        {
            return;
        }

        var activeSupervisorIds = project.SupervisorAllocations
            .Where(a => a.IsActive)
            .Select(a => a.SupervisorProfileId)
            .ToArray();
        var isSupervisor = activeSupervisorIds.Length > 0 && await db.SupervisorProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeSupervisorIds.Contains(s.Id), cancellationToken);
        if (isSupervisor)
        {
            return;
        }

        var isEvaluator = await db.EvaluationAssignments.AsNoTracking()
            .AnyAsync(a => a.ProjectId == project.Id && a.EvaluatorUserId == userId, cancellationToken);
        if (isEvaluator)
        {
            return;
        }

        throw new NotFoundException("Project not found.");
    }
}
