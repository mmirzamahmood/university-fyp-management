using FypManagement.Domain.Common;
using FypManagement.Domain.Enums;

namespace FypManagement.Domain.Entities;

public sealed class Department : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class DegreeProgram : BaseEntity, IAuditableEntity
{
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class ProjectCategory : BaseEntity, IAuditableEntity
{
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class AcademicSession : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset StartDateUtc { get; set; }
    public DateTimeOffset EndDateUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class FypCycle : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid SessionId { get; set; }
    public AcademicSession? Session { get; set; }

    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int MinGroupSize { get; set; } = 2;
    public int MaxGroupSize { get; set; } = 3;
    public DateTimeOffset ProposalOpenUtc { get; set; }
    public DateTimeOffset ProposalCloseUtc { get; set; }
    public bool AllowRejectedResubmission { get; set; } = true;
    public bool AllowCoSupervision { get; set; }
    public FypCycleStatus Status { get; set; } = FypCycleStatus.Draft;

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }

    public bool IsProposalWindowOpen(DateTimeOffset utcNow) =>
        Status is FypCycleStatus.Open or FypCycleStatus.InProgress
        && utcNow >= ProposalOpenUtc
        && utcNow <= ProposalCloseUtc;

    public void ValidateGroupSizeRange()
    {
        if (MinGroupSize < 1 || MaxGroupSize < MinGroupSize || MaxGroupSize > 10)
        {
            throw new DomainException("Group size limits must satisfy 1 <= MinGroupSize <= MaxGroupSize <= 10.", "invalid_group_size_limits");
        }
    }

    public void ValidateDates()
    {
        if (ProposalCloseUtc <= ProposalOpenUtc)
        {
            throw new DomainException("Proposal close date must be after the proposal open date.", "invalid_proposal_window");
        }
    }
}
