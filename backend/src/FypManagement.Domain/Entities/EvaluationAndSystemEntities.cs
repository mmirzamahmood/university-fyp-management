using FypManagement.Domain.Common;
using FypManagement.Domain.Enums;

namespace FypManagement.Domain.Entities;

public sealed class EvaluationEvent : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset EventDateUtc { get; set; }
    public EvaluationEventStatus Status { get; set; } = EvaluationEventStatus.Draft;
    public EvaluationAggregationPolicy AggregationPolicy { get; set; } = EvaluationAggregationPolicy.CriterionAverageWeighted;

    public DateTimeOffset? PublishedAtUtc { get; set; }
    public Guid? PublishedBy { get; set; }

    public ICollection<RubricCriterion> Criteria { get; set; } = [];
    public ICollection<EvaluationPanel> PanelMembers { get; set; } = [];
    public ICollection<EvaluationAssignment> Assignments { get; set; } = [];

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class EvaluationPanel : BaseEntity, IAuditableEntity
{
    public Guid EvaluationEventId { get; set; }
    public EvaluationEvent? EvaluationEvent { get; set; }

    public Guid EvaluatorUserId { get; set; }
    public string RoleInPanel { get; set; } = "Member";

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class EvaluationAssignment : BaseEntity, IAuditableEntity
{
    public Guid EvaluationEventId { get; set; }
    public EvaluationEvent? EvaluationEvent { get; set; }

    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid EvaluatorUserId { get; set; }
    public Guid AssignedBy { get; set; }
    public DateTimeOffset AssignedAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class RubricCriterion : BaseEntity, IAuditableEntity
{
    public Guid EvaluationEventId { get; set; }
    public EvaluationEvent? EvaluationEvent { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MaxScore { get; set; }
    public decimal Weight { get; set; }
    public string? Guidance { get; set; }
    public int SequenceOrder { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class EvaluationScore : BaseEntity, IAuditableEntity, IHasRowVersion
{
    public Guid EvaluationEventId { get; set; }
    public EvaluationEvent? EvaluationEvent { get; set; }

    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid RubricCriterionId { get; set; }
    public RubricCriterion? RubricCriterion { get; set; }

    public Guid EvaluatorUserId { get; set; }
    public decimal Score { get; set; }
    public string? Comments { get; set; }
    public EvaluationScoreStatus ModerationStatus { get; set; } = EvaluationScoreStatus.Submitted;
    public Guid? ModeratedBy { get; set; }
    public string? ModerationComments { get; set; }
    public DateTimeOffset SubmittedAtUtc { get; set; }

    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class Notification : BaseEntity
{
    public Guid RecipientUserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? ReadAtUtc { get; set; }
}

public sealed class Announcement : BaseEntity, IAuditableEntity
{
    public Guid? CycleId { get; set; }
    public FypCycle? Cycle { get; set; }

    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public Guid PublishedBy { get; set; }
    public DateTimeOffset PublishedAtUtc { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedBy { get; set; }
}

/// <summary>
/// Immutable audit trail entry (SRS v1.1 §7.3 & §10.4). Never update or delete rows.
/// </summary>
public sealed class AuditLog : BaseEntity
{
    public Guid? ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public AuditOutcome Outcome { get; set; } = AuditOutcome.Succeeded;
    public string CorrelationId { get; set; } = string.Empty;
    public string SafeChangeSummary { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; }
}
