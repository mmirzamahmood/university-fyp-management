using FypManagement.Domain.Common;
using FypManagement.Domain.Enums;

namespace FypManagement.Domain.Entities;

public sealed class StudentProfile : BaseEntity, IAuditableEntity
{
    public Guid UserId { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Guid ProgramId { get; set; }
    public DegreeProgram? Program { get; set; }

    public string Cohort { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class SupervisorProfile : BaseEntity, IAuditableEntity
{
    public Guid UserId { get; set; }
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ExpertiseSummary { get; set; } = string.Empty;
    public int MaxCapacity { get; set; } = 5;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class SupervisorPreference : BaseEntity, IAuditableEntity
{
    public Guid CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public Guid SupervisorProfileId { get; set; }
    public SupervisorProfile? SupervisorProfile { get; set; }

    public Guid? ProjectCategoryId { get; set; }
    public ProjectCategory? ProjectCategory { get; set; }

    public string? TopicNotes { get; set; }
    public int PreferenceRank { get; set; } = 1;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class ProjectGroup : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public string GroupCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid LeaderStudentId { get; set; }
    public StudentProfile? LeaderStudent { get; set; }

    public GroupStatus Status { get; set; } = GroupStatus.Forming;

    public ICollection<GroupMember> Members { get; set; } = [];
    public ICollection<GroupInvitation> Invitations { get; set; } = [];

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }

    public bool CanMemberLeaveWithoutOverride() =>
        Status is GroupStatus.Forming or GroupStatus.Rejected;

    public void EnsureLeader(Guid studentId)
    {
        if (LeaderStudentId != studentId)
        {
            throw new DomainException("Only the designated group leader can perform this action.", "leader_required");
        }
    }
}

public sealed class GroupMember : BaseEntity, IAuditableEntity
{
    public Guid GroupId { get; set; }
    public ProjectGroup? Group { get; set; }

    /// <summary>
    /// Denormalized CycleId enables atomic DB filtered unique index on (CycleId, StudentId) WHERE Active (FR-GRP-03).
    /// </summary>
    public Guid CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public Guid StudentId { get; set; }
    public StudentProfile? Student { get; set; }

    public GroupMembershipStatus MembershipStatus { get; set; } = GroupMembershipStatus.Active;
    public DateTimeOffset JoinedAtUtc { get; set; }
    public DateTimeOffset? LeftAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class GroupInvitation : BaseEntity, IAuditableEntity
{
    public Guid GroupId { get; set; }
    public ProjectGroup? Group { get; set; }

    public Guid StudentId { get; set; }
    public StudentProfile? Student { get; set; }

    public GroupInvitationDirection Direction { get; set; }
    public GroupInvitationStatus Status { get; set; } = GroupInvitationStatus.Pending;
    public string? Message { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RespondedAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }

    public bool IsExpired(DateTimeOffset utcNow) => ExpiresAtUtc <= utcNow;
}
