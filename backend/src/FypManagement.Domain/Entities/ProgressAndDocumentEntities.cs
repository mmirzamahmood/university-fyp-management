using FypManagement.Domain.Common;
using FypManagement.Domain.Enums;

namespace FypManagement.Domain.Entities;

public sealed class MilestoneTemplate : BaseEntity, IAuditableEntity
{
    public Guid CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset DueDateUtc { get; set; }
    public int SequenceOrder { get; set; }
    public decimal Weight { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class ProjectMilestone : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid? TemplateId { get; set; }
    public MilestoneTemplate? Template { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SequenceOrder { get; set; }
    public decimal Weight { get; set; }
    public MilestoneStatus Status { get; set; } = MilestoneStatus.NotStarted;
    public DateTimeOffset DueDateUtc { get; set; }
    public DateTimeOffset? SubmittedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }

    public ICollection<ProgressSubmission> Submissions { get; set; } = [];

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }

    public bool IsOverdue(DateTimeOffset utcNow) =>
        Status != MilestoneStatus.Approved && DueDateUtc < utcNow;
}

public sealed class ProgressSubmission : BaseEntity, IAuditableEntity
{
    public Guid ProjectMilestoneId { get; set; }
    public ProjectMilestone? ProjectMilestone { get; set; }

    public Guid SubmittedBy { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAtUtc { get; set; }

    public ProgressReviewStatus ReviewStatus { get; set; } = ProgressReviewStatus.Pending;
    public Guid? ReviewedBy { get; set; }
    public string? Feedback { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class Document : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid? ProposalVersionId { get; set; }
    public ProposalVersion? ProposalVersion { get; set; }

    public Guid? ProgressSubmissionId { get; set; }
    public ProgressSubmission? ProgressSubmission { get; set; }

    public Guid? PreviousDocumentId { get; set; }
    public Document? PreviousDocument { get; set; }

    public int VersionNumber { get; set; } = 1;
    public string OriginalFileNameSanitized { get; set; } = string.Empty;
    public string StorageKey { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string Sha256Checksum { get; set; } = string.Empty;
    public Guid UploadedBy { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}
