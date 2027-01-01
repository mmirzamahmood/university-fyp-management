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

public sealed class GroupAndProposalService(
    ApplicationDbContext db,
    ICurrentUser currentUser,
    IAuditWriter audit,
    ISystemClock clock) : IGroupService, IProjectProposalService
{
    public async Task<PagedResponse<ProjectGroupDto>> GetGroupsAsync(Guid? cycleId, PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var pq = query.Normalize();
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var isPrivileged = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);

        var groupsQuery = db.ProjectGroups.AsNoTracking()
            .Include(g => g.Cycle)
            .Include(g => g.Members).ThenInclude(m => m.Student)
            .Include(g => g.Invitations).ThenInclude(i => i.Student)
            .AsQueryable();

        if (cycleId.HasValue)
        {
            groupsQuery = groupsQuery.Where(g => g.CycleId == cycleId.Value);
        }

        if (!isPrivileged)
        {
            var student = await db.StudentProfiles.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
            if (student is null)
            {
                return PagedResponse<ProjectGroupDto>.Create([], pq.Page, pq.PageSize, 0, currentUser.CorrelationId);
            }

            groupsQuery = groupsQuery.Where(g =>
                g.Members.Any(m => m.StudentId == student.Id && m.MembershipStatus == GroupMembershipStatus.Active)
                || g.Invitations.Any(i => i.StudentId == student.Id && i.Status == GroupInvitationStatus.Pending));
        }

        var total = await groupsQuery.CountAsync(cancellationToken);
        var groups = await groupsQuery
            .OrderByDescending(g => g.CreatedAtUtc)
            .Skip((pq.Page - 1) * pq.PageSize)
            .Take(pq.PageSize)
            .ToListAsync(cancellationToken);

        var groupIds = groups.Select(g => g.Id).ToArray();
        var projectMap = await db.Projects.AsNoTracking()
            .Where(p => groupIds.Contains(p.GroupId))
            .ToDictionaryAsync(p => p.GroupId, p => p.Id, cancellationToken);

        var dtos = groups.Select(g => MapGroupDto(g, projectMap.GetValueOrDefault(g.Id))).ToList();
        return PagedResponse<ProjectGroupDto>.Create(dtos, pq.Page, pq.PageSize, total, currentUser.CorrelationId);
    }

    public async Task<ProjectGroupDto> GetGroupByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var group = await db.ProjectGroups.AsNoTracking()
            .Include(g => g.Cycle)
            .Include(g => g.Members).ThenInclude(m => m.Student)
            .Include(g => g.Invitations).ThenInclude(i => i.Student)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken)
            ?? throw new NotFoundException("Project group not found.");

        await EnsureCanViewGroupAsync(group, cancellationToken);

        var projectId = await db.Projects.AsNoTracking()
            .Where(p => p.GroupId == group.Id)
            .Select(p => (Guid?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return MapGroupDto(group, projectId);
    }

    public async Task<ProjectGroupDto> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken = default)
    {
        var student = await RequireCurrentStudentAsync(cancellationToken);

        var cycle = await db.FypCycles.AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CycleId, cancellationToken)
            ?? throw new NotFoundException("FYP cycle not found.");

        if (cycle.Status is not (FypCycleStatus.Open or FypCycleStatus.InProgress))
        {
            throw new DomainException("Groups can only be created during an open FYP cycle.", "cycle_not_open");
        }

        var existingMembership = await db.GroupMembers.AnyAsync(
            m => m.CycleId == cycle.Id && m.StudentId == student.Id && m.MembershipStatus == GroupMembershipStatus.Active,
            cancellationToken);

        if (existingMembership)
        {
            throw new ConflictException("You already belong to an active group in this FYP cycle.", "duplicate_cycle_membership");
        }

        var count = await db.ProjectGroups.CountAsync(g => g.CycleId == cycle.Id, cancellationToken);
        var group = new ProjectGroup
        {
            CycleId = cycle.Id,
            GroupCode = $"GRP-{cycle.Code[^Math.Min(4, cycle.Code.Length)..]}-{count + 1:D3}",
            Name = request.Name.Trim(),
            LeaderStudentId = student.Id,
            Status = GroupStatus.Forming
        };

        var leaderMember = new GroupMember
        {
            GroupId = group.Id,
            CycleId = cycle.Id,
            StudentId = student.Id,
            MembershipStatus = GroupMembershipStatus.Active,
            JoinedAtUtc = clock.UtcNow
        };

        db.ProjectGroups.Add(group);
        db.GroupMembers.Add(leaderMember);
        audit.Add("group.created", "ProjectGroup", group.Id.ToString(), AuditOutcome.Succeeded, $"Created group {group.GroupCode} in cycle {cycle.Code}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetGroupByIdAsync(group.Id, cancellationToken);
    }

    public async Task<GroupInvitationDto> CreateInvitationAsync(Guid groupId, CreateGroupInvitationRequest request, CancellationToken cancellationToken = default)
    {
        var group = await db.ProjectGroups
            .Include(g => g.Cycle)
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken)
            ?? throw new NotFoundException("Project group not found.");

        var currentStudent = await RequireCurrentStudentAsync(cancellationToken);

        if (group.Status is not (GroupStatus.Forming or GroupStatus.Rejected))
        {
            throw new DomainException("Invitations can only be created while the group is Forming or Rejected.", "group_locked");
        }

        StudentProfile targetStudent;
        if (request.Direction == GroupInvitationDirection.Invite)
        {
            group.EnsureLeader(currentStudent.Id);
            var lookup = request.StudentNumberOrEmail.Trim().ToLowerInvariant();
            targetStudent = await db.StudentProfiles.FirstOrDefaultAsync(
                s => s.StudentNumber.ToLower() == lookup || s.Email.ToLower() == lookup,
                cancellationToken)
                ?? throw new NotFoundException("Invited student profile not found.");
        }
        else
        {
            targetStudent = currentStudent;
        }

        var activeCount = group.Members.Count(m => m.MembershipStatus == GroupMembershipStatus.Active);
        if (activeCount >= (group.Cycle?.MaxGroupSize ?? 3))
        {
            throw new DomainException("Group has already reached the maximum allowed size.", "group_full");
        }

        var alreadyInGroup = await db.GroupMembers.AnyAsync(
            m => m.CycleId == group.CycleId && m.StudentId == targetStudent.Id && m.MembershipStatus == GroupMembershipStatus.Active,
            cancellationToken);

        if (alreadyInGroup)
        {
            throw new ConflictException("Student is already an active member of a group in this cycle.", "duplicate_cycle_membership");
        }

        var invitation = new GroupInvitation
        {
            GroupId = group.Id,
            StudentId = targetStudent.Id,
            Direction = request.Direction,
            Status = GroupInvitationStatus.Pending,
            Message = request.Message?.Trim(),
            ExpiresAtUtc = clock.UtcNow.AddDays(7)
        };

        db.GroupInvitations.Add(invitation);
        db.Notifications.Add(new Notification
        {
            RecipientUserId = targetStudent.UserId,
            Type = "group.invitation",
            Title = $"Group invitation: {group.Name}",
            Message = $"You have a pending {request.Direction} for group {group.GroupCode}.",
            RelatedEntityType = "ProjectGroup",
            RelatedEntityId = group.Id,
            CreatedAtUtc = clock.UtcNow
        });

        audit.Add("group.invitation_created", "GroupInvitation", invitation.Id.ToString(), AuditOutcome.Succeeded, $"{request.Direction} created for group {group.GroupCode}");
        await db.SaveChangesAsync(cancellationToken);

        return new GroupInvitationDto(
            invitation.Id,
            group.Id,
            group.GroupCode,
            targetStudent.Id,
            targetStudent.FullName,
            targetStudent.StudentNumber,
            invitation.Direction,
            invitation.Status,
            invitation.Message,
            invitation.ExpiresAtUtc,
            invitation.RespondedAtUtc);
    }

    public async Task<ProjectGroupDto> RespondInvitationAsync(Guid invitationId, RespondInvitationRequest request, CancellationToken cancellationToken = default)
    {
        var invitation = await db.GroupInvitations
            .Include(i => i.Group).ThenInclude(g => g!.Cycle)
            .Include(i => i.Group).ThenInclude(g => g!.Members)
            .FirstOrDefaultAsync(i => i.Id == invitationId, cancellationToken)
            ?? throw new NotFoundException("Invitation not found.");

        var currentStudent = await RequireCurrentStudentAsync(cancellationToken);
        var group = invitation.Group!;

        if (invitation.Direction == GroupInvitationDirection.Invite && invitation.StudentId != currentStudent.Id)
        {
            throw new NotFoundException("Invitation not found.");
        }

        if (invitation.Direction == GroupInvitationDirection.JoinRequest && group.LeaderStudentId != currentStudent.Id)
        {
            throw new NotFoundException("Invitation not found.");
        }

        if (invitation.Status != GroupInvitationStatus.Pending)
        {
            throw new ConflictException("Invitation has already been processed.", "invitation_closed");
        }

        if (invitation.IsExpired(clock.UtcNow))
        {
            invitation.Status = GroupInvitationStatus.Expired;
            await db.SaveChangesAsync(cancellationToken);
            throw new DomainException("This invitation has expired.", "invitation_expired");
        }

        invitation.RespondedAtUtc = clock.UtcNow;
        if (!request.Accept)
        {
            invitation.Status = GroupInvitationStatus.Declined;
            audit.Add("group.invitation_declined", "GroupInvitation", invitation.Id.ToString(), AuditOutcome.Succeeded, $"Declined invitation {invitation.Id}");
            await db.SaveChangesAsync(cancellationToken);
            return await GetGroupByIdAsync(group.Id, cancellationToken);
        }

        var activeCount = group.Members.Count(m => m.MembershipStatus == GroupMembershipStatus.Active);
        if (activeCount >= (group.Cycle?.MaxGroupSize ?? 3))
        {
            throw new DomainException("Group is already full.", "group_full");
        }

        var alreadyActive = await db.GroupMembers.AnyAsync(
            m => m.CycleId == group.CycleId && m.StudentId == invitation.StudentId && m.MembershipStatus == GroupMembershipStatus.Active,
            cancellationToken);

        if (alreadyActive)
        {
            throw new ConflictException("Student already holds active membership in a group in this cycle.", "duplicate_cycle_membership");
        }

        invitation.Status = GroupInvitationStatus.Accepted;
        db.GroupMembers.Add(new GroupMember
        {
            GroupId = group.Id,
            CycleId = group.CycleId,
            StudentId = invitation.StudentId,
            MembershipStatus = GroupMembershipStatus.Active,
            JoinedAtUtc = clock.UtcNow
        });

        audit.Add("group.member_joined", "ProjectGroup", group.Id.ToString(), AuditOutcome.Succeeded, $"Student {invitation.StudentId} joined group {group.GroupCode}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetGroupByIdAsync(group.Id, cancellationToken);
    }

    public async Task<ProjectGroupDto> RemoveMemberAsync(Guid groupId, Guid studentId, RemoveGroupMemberRequest request, CancellationToken cancellationToken = default)
    {
        var group = await db.ProjectGroups
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken)
            ?? throw new NotFoundException("Project group not found.");

        var isCoordinator = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);
        var currentStudent = isCoordinator ? null : await RequireCurrentStudentAsync(cancellationToken);

        if (!isCoordinator && currentStudent!.Id != studentId && group.LeaderStudentId != currentStudent.Id)
        {
            throw new NotFoundException("Project group not found.");
        }

        if (!group.CanMemberLeaveWithoutOverride())
        {
            if (!isCoordinator || string.IsNullOrWhiteSpace(request.OverrideReason))
            {
                throw new DomainException("Membership changes after proposal approval require Coordinator/HOD override with a reason.", "override_reason_required");
            }
        }

        var member = group.Members.FirstOrDefault(m => m.StudentId == studentId && m.MembershipStatus == GroupMembershipStatus.Active)
            ?? throw new NotFoundException("Active group member not found.");

        member.MembershipStatus = currentStudent?.Id == studentId ? GroupMembershipStatus.Left : GroupMembershipStatus.Removed;
        member.LeftAtUtc = clock.UtcNow;

        var remainingActive = group.Members
            .Where(m => m.StudentId != studentId && m.MembershipStatus == GroupMembershipStatus.Active)
            .ToList();

        if (group.LeaderStudentId == studentId)
        {
            if (remainingActive.Count == 0)
            {
                group.Status = GroupStatus.Dissolved;
                audit.Add("group.dissolved", "ProjectGroup", group.Id.ToString(), AuditOutcome.Succeeded, $"Group {group.GroupCode} dissolved after last member left.");
            }
            else
            {
                group.LeaderStudentId = remainingActive[0].StudentId;
                audit.Add("group.leadership_transferred", "ProjectGroup", group.Id.ToString(), AuditOutcome.Succeeded, $"Leadership auto-transferred to {group.LeaderStudentId}.");
            }
        }

        audit.Add(
            "group.member_removed",
            "ProjectGroup",
            group.Id.ToString(),
            AuditOutcome.Succeeded,
            $"Removed student {studentId} from {group.GroupCode}. Override: {request.OverrideReason ?? "N/A"}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetGroupByIdAsync(group.Id, cancellationToken);
    }

    public async Task<ProjectGroupDto> TransferLeadershipAsync(Guid groupId, TransferLeadershipRequest request, CancellationToken cancellationToken = default)
    {
        var group = await db.ProjectGroups
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken)
            ?? throw new NotFoundException("Project group not found.");

        var isCoordinator = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);
        if (!isCoordinator)
        {
            var currentStudent = await RequireCurrentStudentAsync(cancellationToken);
            group.EnsureLeader(currentStudent.Id);
        }

        var targetActive = group.Members.Any(m => m.StudentId == request.NewLeaderStudentId && m.MembershipStatus == GroupMembershipStatus.Active);
        if (!targetActive)
        {
            throw new DomainException("New leader must be an active member of the group.", "invalid_leader_target");
        }

        group.LeaderStudentId = request.NewLeaderStudentId;
        audit.Add("group.leadership_transferred", "ProjectGroup", group.Id.ToString(), AuditOutcome.Succeeded, $"Transferred leadership to {request.NewLeaderStudentId}. Reason: {request.Reason ?? "N/A"}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetGroupByIdAsync(group.Id, cancellationToken);
    }

    // --- Projects & Proposals ---
    public async Task<PagedResponse<ProjectSummaryDto>> SearchProjectsAsync(
        Guid? cycleId,
        ProjectStatus? status,
        Guid? categoryId,
        Guid? supervisorProfileId,
        string? search,
        PaginationQuery query,
        CancellationToken cancellationToken = default)
    {
        var pq = query.Normalize();
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var isDeptWide = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);

        var projectsQuery = db.Projects.AsNoTracking()
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .Include(p => p.Cycle)
            .Include(p => p.Category)
            .Include(p => p.ProposalVersions)
            .Include(p => p.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .AsQueryable();

        if (!isDeptWide)
        {
            var studentId = await db.StudentProfiles.AsNoTracking().Where(s => s.UserId == userId).Select(s => (Guid?)s.Id).FirstOrDefaultAsync(cancellationToken);
            var supId = await db.SupervisorProfiles.AsNoTracking().Where(s => s.UserId == userId).Select(s => (Guid?)s.Id).FirstOrDefaultAsync(cancellationToken);
            var assignedProjectIds = await db.EvaluationAssignments.AsNoTracking()
                .Where(a => a.EvaluatorUserId == userId)
                .Select(a => a.ProjectId)
                .ToListAsync(cancellationToken);

            projectsQuery = projectsQuery.Where(p =>
                (studentId != null && p.Group!.Members.Any(m => m.StudentId == studentId && m.MembershipStatus == GroupMembershipStatus.Active))
                || (supId != null && p.SupervisorAllocations.Any(a => a.SupervisorProfileId == supId && a.IsActive))
                || assignedProjectIds.Contains(p.Id));
        }

        if (cycleId.HasValue)
        {
            projectsQuery = projectsQuery.Where(p => p.CycleId == cycleId.Value);
        }

        if (status.HasValue)
        {
            projectsQuery = projectsQuery.Where(p => p.Status == status.Value);
        }

        if (categoryId.HasValue)
        {
            projectsQuery = projectsQuery.Where(p => p.CategoryId == categoryId.Value);
        }

        if (supervisorProfileId.HasValue)
        {
            projectsQuery = projectsQuery.Where(p => p.SupervisorAllocations.Any(a => a.SupervisorProfileId == supervisorProfileId.Value && a.IsActive));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            projectsQuery = projectsQuery.Where(p => p.Title.ToLower().Contains(term) || p.ProjectCode.ToLower().Contains(term));
        }

        var total = await projectsQuery.CountAsync(cancellationToken);

        projectsQuery = (pq.SortBy?.ToLowerInvariant(), pq.SortDirection) switch
        {
            ("title", "desc") => projectsQuery.OrderByDescending(p => p.Title),
            ("title", _) => projectsQuery.OrderBy(p => p.Title),
            ("status", "desc") => projectsQuery.OrderByDescending(p => p.Status),
            ("status", _) => projectsQuery.OrderBy(p => p.Status),
            ("code", "desc") => projectsQuery.OrderByDescending(p => p.ProjectCode),
            ("code", _) => projectsQuery.OrderBy(p => p.ProjectCode),
            _ => projectsQuery.OrderByDescending(p => p.UpdatedAtUtc ?? p.CreatedAtUtc)
        };

        var items = await projectsQuery
            .Skip((pq.Page - 1) * pq.PageSize)
            .Take(pq.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(p => new ProjectSummaryDto(
            p.Id,
            p.ProjectCode,
            p.Title,
            p.GroupId,
            p.Group?.GroupCode ?? string.Empty,
            p.CycleId,
            p.Cycle?.Code ?? string.Empty,
            p.CategoryId,
            p.Category?.Name ?? string.Empty,
            p.Status,
            p.SupervisorAllocations.FirstOrDefault(a => a.IsPrimary && a.IsActive)?.SupervisorProfile?.FullName,
            p.ProposalVersions.Count,
            p.Group?.Members.Count(m => m.MembershipStatus == GroupMembershipStatus.Active) ?? 0,
            p.UpdatedAtUtc ?? p.CreatedAtUtc)).ToList();

        return PagedResponse<ProjectSummaryDto>.Create(dtos, pq.Page, pq.PageSize, total, currentUser.CorrelationId);
    }

    public async Task<ProjectDetailDto> GetProjectByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await LoadProjectWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        await EnsureCanViewProjectAsync(project, cancellationToken);
        return await MapProjectDetailAsync(project, cancellationToken);
    }

    public async Task<ProjectDetailDto> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var student = await RequireCurrentStudentAsync(cancellationToken);

        var group = await db.ProjectGroups
            .Include(g => g.Cycle)
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken)
            ?? throw new NotFoundException("Project group not found.");

        var isMember = group.Members.Any(m => m.StudentId == student.Id && m.MembershipStatus == GroupMembershipStatus.Active);
        if (!isMember)
        {
            throw new NotFoundException("Project group not found.");
        }

        if (await db.Projects.AnyAsync(p => p.GroupId == group.Id, cancellationToken))
        {
            throw new ConflictException("This group already has a project record.", "project_already_exists");
        }

        var count = await db.Projects.CountAsync(p => p.CycleId == group.CycleId, cancellationToken);
        var project = new Project
        {
            GroupId = group.Id,
            CycleId = group.CycleId,
            CategoryId = request.CategoryId,
            ProjectCode = $"FYP-{group.Cycle!.Code[^Math.Min(4, group.Cycle.Code.Length)..]}-{count + 1:D3}",
            Title = request.Title.Trim(),
            Summary = request.Summary.Trim(),
            Status = ProjectStatus.Draft
        };

        db.Projects.Add(project);
        audit.Add("project.created", "Project", project.Id.ToString(), AuditOutcome.Succeeded, $"Created project {project.ProjectCode}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetProjectByIdAsync(project.Id, cancellationToken);
    }

    public async Task<ProjectDetailDto> UpdateProjectAsync(Guid id, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = await db.Projects
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        var isCoord = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);
        if (!isCoord)
        {
            await EnsureStudentInGroupAsync(project.Group!, cancellationToken);
            if (project.Status is ProjectStatus.Approved or ProjectStatus.Active or ProjectStatus.Completed)
            {
                throw new DomainException("Approved or active projects cannot be edited directly. Submit a ChangeRequest instead.", "project_locked");
            }
        }

        if (!string.IsNullOrWhiteSpace(request.RowVersionBase64))
        {
            db.Entry(project).Property(x => x.RowVersion).OriginalValue = Convert.FromBase64String(request.RowVersionBase64);
        }

        if (!string.IsNullOrWhiteSpace(request.Title))
        {
            project.Title = request.Title.Trim();
        }

        if (!string.IsNullOrWhiteSpace(request.Summary))
        {
            project.Summary = request.Summary.Trim();
        }

        if (request.CategoryId.HasValue)
        {
            project.CategoryId = request.CategoryId.Value;
        }

        audit.Add("project.updated", "Project", project.Id.ToString(), AuditOutcome.Succeeded, $"Updated project {project.ProjectCode}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetProjectByIdAsync(project.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<ProposalVersionDto>> GetProposalVersionsAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var detail = await GetProjectByIdAsync(projectId, cancellationToken);
        return detail.ProposalVersions;
    }

    public async Task<ProposalVersionDto> SubmitProposalVersionAsync(Guid projectId, SubmitProposalVersionRequest request, CancellationToken cancellationToken = default)
    {
        var project = await db.Projects
            .Include(p => p.Cycle)
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .Include(p => p.ProposalVersions)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        var isCoordinator = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);
        if (!isCoordinator)
        {
            await EnsureStudentInGroupAsync(project.Group!, cancellationToken);
        }

        if (project.Status is ProjectStatus.Approved or ProjectStatus.Active or ProjectStatus.Completed or ProjectStatus.Cancelled)
        {
            throw new DomainException("Approved or active proposals are locked. Submit a ChangeRequest instead.", "proposal_locked");
        }

        if (project.Status == ProjectStatus.Rejected && !project.Cycle!.AllowRejectedResubmission && !isCoordinator)
        {
            throw new DomainException("Resubmission after rejection is not enabled for this cycle.", "resubmission_not_allowed");
        }

        string? overrideReason = null;
        if (!request.SaveAsDraft)
        {
            var activeMemberCount = project.Group!.Members.Count(m => m.MembershipStatus == GroupMembershipStatus.Active);
            if (activeMemberCount < project.Cycle!.MinGroupSize || activeMemberCount > project.Cycle.MaxGroupSize)
            {
                throw new DomainException(
                    $"Group size ({activeMemberCount}) must be between {project.Cycle.MinGroupSize} and {project.Cycle.MaxGroupSize} before submitting.",
                    "invalid_group_size");
            }

            if (!project.Cycle.IsProposalWindowOpen(clock.UtcNow))
            {
                if (!isCoordinator || string.IsNullOrWhiteSpace(request.DeadlineOverrideReason))
                {
                    throw new DomainException(
                        "Proposal submission window is closed. A Coordinator/HOD deadline override reason is required.",
                        "submission_window_closed");
                }

                overrideReason = request.DeadlineOverrideReason.Trim();
            }
        }

        var nextVersion = project.ProposalVersions.Count == 0
            ? 1
            : project.ProposalVersions.Max(v => v.VersionNumber) + 1;

        var version = new ProposalVersion
        {
            ProjectId = project.Id,
            VersionNumber = nextVersion,
            Title = request.Title.Trim(),
            Abstract = request.Abstract.Trim(),
            ProblemStatement = request.ProblemStatement.Trim(),
            Objectives = request.Objectives.Trim(),
            Methodology = request.Methodology.Trim(),
            IsDraft = request.SaveAsDraft,
            SubmittedAtUtc = request.SaveAsDraft ? null : clock.UtcNow,
            SubmittedBy = request.SaveAsDraft ? null : currentUser.UserId,
            DeadlineOverrideReason = overrideReason
        };

        db.ProposalVersions.Add(version);
        project.Title = version.Title;

        if (!request.SaveAsDraft)
        {
            if (project.Status != ProjectStatus.ProposalSubmitted)
            {
                project.TransitionTo(ProjectStatus.ProposalSubmitted);
            }

            project.Group!.Status = GroupStatus.Submitted;
            audit.Add(
                overrideReason is null ? "proposal.submitted" : "proposal.submitted_with_override",
                "ProposalVersion",
                version.Id.ToString(),
                AuditOutcome.Succeeded,
                $"Submitted proposal v{nextVersion} for {project.ProjectCode}. Override: {overrideReason ?? "None"}");
        }
        else
        {
            audit.Add("proposal.draft_saved", "ProposalVersion", version.Id.ToString(), AuditOutcome.Succeeded, $"Saved draft v{nextVersion} for {project.ProjectCode}");
        }

        await db.SaveChangesAsync(cancellationToken);

        return new ProposalVersionDto(
            version.Id,
            version.ProjectId,
            version.VersionNumber,
            version.Title,
            version.Abstract,
            version.ProblemStatement,
            version.Objectives,
            version.Methodology,
            version.IsDraft,
            version.SubmittedAtUtc,
            version.DeadlineOverrideReason,
            []);
    }

    public async Task<ProposalReviewDto> ReviewProposalVersionAsync(Guid versionId, ReviewProposalRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can review proposals.");
        }

        var version = await db.ProposalVersions
            .Include(v => v.Project).ThenInclude(p => p!.Group).ThenInclude(g => g!.Members).ThenInclude(m => m.Student)
            .FirstOrDefaultAsync(v => v.Id == versionId, cancellationToken)
            ?? throw new NotFoundException("Proposal version not found.");

        if (version.IsDraft)
        {
            throw new DomainException("Draft proposals cannot be reviewed until submitted.", "cannot_review_draft");
        }

        var project = version.Project!;
        if (request.BeginReviewOnly)
        {
            if (project.Status == ProjectStatus.ProposalSubmitted)
            {
                project.TransitionTo(ProjectStatus.UnderReview);
                audit.Add("proposal.review_started", "Project", project.Id.ToString(), AuditOutcome.Succeeded, $"Started review for {project.ProjectCode}");
                await db.SaveChangesAsync(cancellationToken);
            }

            return new ProposalReviewDto(Guid.Empty, currentUser.UserId!.Value, currentUser.Email ?? "Coordinator", ProposalReviewDecision.RevisionRequired, "Review started.", clock.UtcNow);
        }

        var review = new ProposalReview
        {
            ProposalVersionId = version.Id,
            ReviewerUserId = currentUser.UserId!.Value,
            Decision = request.Decision,
            Comments = request.Comments.Trim(),
            DecisionAtUtc = clock.UtcNow
        };
        db.ProposalReviews.Add(review);

        switch (request.Decision)
        {
            case ProposalReviewDecision.Approved:
                project.TransitionTo(ProjectStatus.Approved);
                project.Group!.Status = GroupStatus.Approved;
                await InstantiateMilestonesFromTemplatesAsync(project, cancellationToken);
                break;
            case ProposalReviewDecision.RevisionRequired:
                project.TransitionTo(ProjectStatus.RevisionRequired);
                break;
            case ProposalReviewDecision.Rejected:
                project.TransitionTo(ProjectStatus.Rejected);
                project.Group!.Status = GroupStatus.Rejected;
                break;
        }

        foreach (var member in project.Group!.Members.Where(m => m.MembershipStatus == GroupMembershipStatus.Active))
        {
            if (member.Student is not null)
            {
                db.Notifications.Add(new Notification
                {
                    RecipientUserId = member.Student.UserId,
                    Type = "proposal.reviewed",
                    Title = $"Proposal decision: {request.Decision}",
                    Message = $"Proposal v{version.VersionNumber} for {project.ProjectCode} was marked {request.Decision}.",
                    RelatedEntityType = "Project",
                    RelatedEntityId = project.Id,
                    CreatedAtUtc = clock.UtcNow
                });
            }
        }

        audit.Add("proposal.reviewed", "ProposalReview", review.Id.ToString(), AuditOutcome.Succeeded, $"Proposal v{version.VersionNumber} ({project.ProjectCode}) -> {request.Decision}");
        await db.SaveChangesAsync(cancellationToken);

        var reviewerName = await db.Users.AsNoTracking()
            .Where(u => u.Id == review.ReviewerUserId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken) ?? "Reviewer";

        return new ProposalReviewDto(review.Id, review.ReviewerUserId, reviewerName, review.Decision, review.Comments, review.DecisionAtUtc);
    }

    public async Task<ChangeRequestDto> CreateChangeRequestAsync(Guid projectId, CreateChangeRequestInput request, CancellationToken cancellationToken = default)
    {
        var project = await db.Projects
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        await EnsureStudentInGroupAsync(project.Group!, cancellationToken);

        var cr = new ChangeRequest
        {
            ProjectId = project.Id,
            RequestedBy = currentUser.UserId!.Value,
            Summary = request.Summary.Trim(),
            Details = request.Details.Trim(),
            Status = ChangeRequestStatus.Pending
        };
        db.ChangeRequests.Add(cr);
        audit.Add("change_request.created", "ChangeRequest", cr.Id.ToString(), AuditOutcome.Succeeded, $"Change request submitted for {project.ProjectCode}");
        await db.SaveChangesAsync(cancellationToken);

        return new ChangeRequestDto(cr.Id, cr.ProjectId, cr.RequestedBy, cr.Summary, cr.Details, cr.Status, cr.ReviewedBy, cr.DecisionComments, cr.DecisionAtUtc, cr.CreatedAtUtc);
    }

    public async Task<ChangeRequestDto> DecideChangeRequestAsync(Guid changeRequestId, DecideChangeRequestInput request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can decide change requests.");
        }

        var cr = await db.ChangeRequests.FirstOrDefaultAsync(c => c.Id == changeRequestId, cancellationToken)
            ?? throw new NotFoundException("Change request not found.");

        cr.Status = request.Approve ? ChangeRequestStatus.Approved : ChangeRequestStatus.Rejected;
        cr.ReviewedBy = currentUser.UserId;
        cr.DecisionComments = request.Comments.Trim();
        cr.DecisionAtUtc = clock.UtcNow;

        audit.Add("change_request.decided", "ChangeRequest", cr.Id.ToString(), AuditOutcome.Succeeded, $"Change request {cr.Id} -> {cr.Status}");
        await db.SaveChangesAsync(cancellationToken);

        return new ChangeRequestDto(cr.Id, cr.ProjectId, cr.RequestedBy, cr.Summary, cr.Details, cr.Status, cr.ReviewedBy, cr.DecisionComments, cr.DecisionAtUtc, cr.CreatedAtUtc);
    }

    private async Task InstantiateMilestonesFromTemplatesAsync(Project project, CancellationToken cancellationToken)
    {
        if (await db.ProjectMilestones.AnyAsync(m => m.ProjectId == project.Id, cancellationToken))
        {
            return;
        }

        var templates = await db.MilestoneTemplates.AsNoTracking()
            .Where(t => t.CycleId == project.CycleId)
            .OrderBy(t => t.SequenceOrder)
            .ToListAsync(cancellationToken);

        foreach (var template in templates)
        {
            db.ProjectMilestones.Add(new ProjectMilestone
            {
                ProjectId = project.Id,
                TemplateId = template.Id,
                Name = template.Name,
                Description = template.Description,
                SequenceOrder = template.SequenceOrder,
                Weight = template.Weight,
                DueDateUtc = template.DueDateUtc,
                Status = MilestoneStatus.NotStarted
            });
        }
    }

    private async Task<StudentProfile> RequireCurrentStudentAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        return await db.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken)
            ?? throw new ForbiddenException("A Student profile is required for this action.");
    }

    private async Task EnsureCanViewGroupAsync(ProjectGroup group, CancellationToken cancellationToken)
    {
        if (currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            return;
        }

        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var student = await db.StudentProfiles.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
        if (student is null)
        {
            throw new NotFoundException("Project group not found.");
        }

        var isMember = group.Members.Any(m => m.StudentId == student.Id && m.MembershipStatus == GroupMembershipStatus.Active);
        var isInvited = group.Invitations.Any(i => i.StudentId == student.Id && i.Status == GroupInvitationStatus.Pending);
        if (!isMember && !isInvited)
        {
            throw new NotFoundException("Project group not found.");
        }
    }

    private async Task EnsureStudentInGroupAsync(ProjectGroup group, CancellationToken cancellationToken)
    {
        var student = await RequireCurrentStudentAsync(cancellationToken);
        if (!group.Members.Any(m => m.StudentId == student.Id && m.MembershipStatus == GroupMembershipStatus.Active))
        {
            throw new NotFoundException("Project not found.");
        }
    }

    private async Task EnsureCanViewProjectAsync(Project project, CancellationToken cancellationToken)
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
        var isStudentMember = activeMemberIds.Length > 0 && await db.StudentProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeMemberIds.Contains(s.Id), cancellationToken);
        if (isStudentMember)
        {
            return;
        }

        var activeSupervisorIds = project.SupervisorAllocations
            .Where(a => a.IsActive)
            .Select(a => a.SupervisorProfileId)
            .ToArray();
        var isAssignedSupervisor = activeSupervisorIds.Length > 0 && await db.SupervisorProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeSupervisorIds.Contains(s.Id), cancellationToken);
        if (isAssignedSupervisor)
        {
            return;
        }

        var isAssignedEvaluator = await db.EvaluationAssignments.AsNoTracking()
            .AnyAsync(a => a.ProjectId == project.Id && a.EvaluatorUserId == userId, cancellationToken);
        if (isAssignedEvaluator)
        {
            return;
        }

        // Anti-enumeration policy (SRS §6.5): 404 over 403 for unauthorized specific resource ID.
        throw new NotFoundException("Project not found.");
    }

    private Task<Project?> LoadProjectWithDetailsAsync(Guid id, CancellationToken cancellationToken) =>
        db.Projects.AsNoTracking()
            .Include(p => p.Cycle)
            .Include(p => p.Category)
            .Include(p => p.Group).ThenInclude(g => g!.Members).ThenInclude(m => m.Student)
            .Include(p => p.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .Include(p => p.ProposalVersions).ThenInclude(v => v.Reviews)
            .Include(p => p.ChangeRequests)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    private async Task<ProjectDetailDto> MapProjectDetailAsync(Project p, CancellationToken cancellationToken)
    {
        var reviewerIds = p.ProposalVersions.SelectMany(v => v.Reviews).Select(r => r.ReviewerUserId).Distinct().ToArray();
        var reviewerNames = await db.Users.AsNoTracking()
            .Where(u => reviewerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var documents = await db.Documents.AsNoTracking()
            .Where(d => d.ProjectId == p.Id)
            .OrderByDescending(d => d.UploadedAtUtc)
            .Select(d => new DocumentDto(d.Id, d.ProjectId, d.ProposalVersionId, d.ProgressSubmissionId, d.PreviousDocumentId, d.VersionNumber, d.OriginalFileNameSanitized, d.ContentType, d.SizeBytes, d.Sha256Checksum, d.UploadedBy, d.UploadedAtUtc))
            .ToListAsync(cancellationToken);

        var members = p.Group!.Members
            .Where(m => m.MembershipStatus == GroupMembershipStatus.Active)
            .OrderByDescending(m => m.StudentId == p.Group.LeaderStudentId)
            .ThenBy(m => m.JoinedAtUtc)
            .Select(m => new GroupMemberDto(m.StudentId, m.Student!.UserId, m.Student.StudentNumber, m.Student.FullName, m.Student.Email, m.StudentId == p.Group.LeaderStudentId, m.MembershipStatus, m.JoinedAtUtc))
            .ToList();

        return new ProjectDetailDto(
            p.Id,
            p.ProjectCode,
            p.Title,
            p.Summary,
            p.GroupId,
            p.Group.GroupCode,
            p.CycleId,
            p.Cycle?.Code ?? string.Empty,
            p.CategoryId,
            p.Category?.Name ?? string.Empty,
            p.Status,
            members,
            p.SupervisorAllocations
                .OrderByDescending(a => a.IsActive)
                .ThenByDescending(a => a.IsPrimary)
                .ThenByDescending(a => a.AssignedAtUtc)
                .Select(a => new SupervisorAllocationDto(a.Id, a.ProjectId, a.SupervisorProfileId, a.SupervisorProfile?.FullName ?? string.Empty, a.SupervisorProfile?.Email ?? string.Empty, a.IsPrimary, a.IsActive, a.AssignedAtUtc, a.DeactivatedAtUtc, a.CapacityOverrideReason, a.ChangeReason))
                .ToList(),
            p.ProposalVersions
                .OrderByDescending(v => v.VersionNumber)
                .Select(v => new ProposalVersionDto(
                    v.Id,
                    v.ProjectId,
                    v.VersionNumber,
                    v.Title,
                    v.Abstract,
                    v.ProblemStatement,
                    v.Objectives,
                    v.Methodology,
                    v.IsDraft,
                    v.SubmittedAtUtc,
                    v.DeadlineOverrideReason,
                    v.Reviews.OrderByDescending(r => r.DecisionAtUtc)
                        .Select(r => new ProposalReviewDto(r.Id, r.ReviewerUserId, reviewerNames.GetValueOrDefault(r.ReviewerUserId, "Reviewer"), r.Decision, r.Comments, r.DecisionAtUtc))
                        .ToList()))
                .ToList(),
            p.ChangeRequests.OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => new ChangeRequestDto(c.Id, c.ProjectId, c.RequestedBy, c.Summary, c.Details, c.Status, c.ReviewedBy, c.DecisionComments, c.DecisionAtUtc, c.CreatedAtUtc))
                .ToList(),
            documents,
            Convert.ToBase64String(p.RowVersion));
    }

    private static ProjectGroupDto MapGroupDto(ProjectGroup g, Guid? projectId) => new(
        g.Id,
        g.CycleId,
        g.Cycle?.Code ?? string.Empty,
        g.GroupCode,
        g.Name,
        g.LeaderStudentId,
        g.Status,
        g.Members.Where(m => m.MembershipStatus == GroupMembershipStatus.Active)
            .OrderByDescending(m => m.StudentId == g.LeaderStudentId)
            .ThenBy(m => m.JoinedAtUtc)
            .Select(m => new GroupMemberDto(m.StudentId, m.Student!.UserId, m.Student.StudentNumber, m.Student.FullName, m.Student.Email, m.StudentId == g.LeaderStudentId, m.MembershipStatus, m.JoinedAtUtc))
            .ToList(),
        g.Invitations.Where(i => i.Status == GroupInvitationStatus.Pending)
            .OrderByDescending(i => i.CreatedAtUtc)
            .Select(i => new GroupInvitationDto(i.Id, g.Id, g.GroupCode, i.StudentId, i.Student?.FullName ?? string.Empty, i.Student?.StudentNumber ?? string.Empty, i.Direction, i.Status, i.Message, i.ExpiresAtUtc, i.RespondedAtUtc))
            .ToList(),
        projectId,
        Convert.ToBase64String(g.RowVersion));
}
