using FypManagement.Domain.Common;
using FypManagement.Domain.Enums;

namespace FypManagement.Domain.Entities;

public sealed class Project : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid GroupId { get; set; }
    public ProjectGroup? Group { get; set; }

    public Guid CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public Guid CategoryId { get; set; }
    public ProjectCategory? Category { get; set; }

    public string ProjectCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;

    public ICollection<ProposalVersion> ProposalVersions { get; set; } = [];
    public ICollection<ChangeRequest> ChangeRequests { get; set; } = [];
    public ICollection<SupervisorAllocation> SupervisorAllocations { get; set; } = [];
    public ICollection<ProjectMilestone> Milestones { get; set; } = [];

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }

    public void TransitionTo(ProjectStatus target)
    {
        if (!IsValidTransition(Status, target))
        {
            throw new DomainException(
                $"Cannot transition project from '{Status}' to '{target}'.",
                "invalid_project_status_transition");
        }

        Status = target;
    }

    public static bool IsValidTransition(ProjectStatus current, ProjectStatus target) => (current, target) switch
    {
        (ProjectStatus.Draft, ProjectStatus.ProposalSubmitted) => true,
        (ProjectStatus.ProposalSubmitted, ProjectStatus.UnderReview) => true,
        (ProjectStatus.ProposalSubmitted, ProjectStatus.Approved) => true,
        (ProjectStatus.ProposalSubmitted, ProjectStatus.RevisionRequired) => true,
        (ProjectStatus.ProposalSubmitted, ProjectStatus.Rejected) => true,
        (ProjectStatus.UnderReview, ProjectStatus.RevisionRequired) => true,
        (ProjectStatus.UnderReview, ProjectStatus.Rejected) => true,
        (ProjectStatus.UnderReview, ProjectStatus.Approved) => true,
        (ProjectStatus.RevisionRequired, ProjectStatus.ProposalSubmitted) => true,
        (ProjectStatus.Rejected, ProjectStatus.ProposalSubmitted) => true,
        (ProjectStatus.Approved, ProjectStatus.Active) => true,
        (ProjectStatus.Active, ProjectStatus.Completed) => true,
        (ProjectStatus.Active, ProjectStatus.Cancelled) => true,
        (ProjectStatus.Approved, ProjectStatus.Cancelled) => true,
        _ => false
    };
}

public sealed class ProposalVersion : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public int VersionNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Abstract { get; set; } = string.Empty;
    public string ProblemStatement { get; set; } = string.Empty;
    public string Objectives { get; set; } = string.Empty;
    public string Methodology { get; set; } = string.Empty;
    public bool IsDraft { get; set; }
    public DateTimeOffset? SubmittedAtUtc { get; set; }
    public Guid? SubmittedBy { get; set; }
    public string? DeadlineOverrideReason { get; set; }

    public ICollection<ProposalReview> Reviews { get; set; } = [];

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class ProposalReview : BaseEntity, IAuditableEntity
{
    public Guid ProposalVersionId { get; set; }
    public ProposalVersion? ProposalVersion { get; set; }

    public Guid ReviewerUserId { get; set; }
    public ProposalReviewDecision Decision { get; set; }
    public string Comments { get; set; } = string.Empty;
    public DateTimeOffset DecisionAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class ChangeRequest : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid RequestedBy { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public ChangeRequestStatus Status { get; set; } = ChangeRequestStatus.Pending;
    public Guid? ReviewedBy { get; set; }
    public string? DecisionComments { get; set; }
    public DateTimeOffset? DecisionAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class SupervisorAllocation : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid SupervisorProfileId { get; set; }
    public SupervisorProfile? SupervisorProfile { get; set; }

    public bool IsPrimary { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public Guid AssignedBy { get; set; }
    public DateTimeOffset AssignedAtUtc { get; set; }
    public DateTimeOffset? DeactivatedAtUtc { get; set; }
    public string? CapacityOverrideReason { get; set; }
    public string? ChangeReason { get; set; }

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}
