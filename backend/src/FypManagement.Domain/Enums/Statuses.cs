namespace FypManagement.Domain.Enums;

/// <summary>
/// Lifecycle status for an FYP cycle (SRS v1.1 Appendix A).
/// </summary>
public enum FypCycleStatus
{
    Draft = 0,
    Open = 1,
    InProgress = 2,
    Closed = 3,
    Archived = 4
}

/// <summary>
/// Lifecycle status for a student project group (SRS v1.1 Appendix A).
/// </summary>
public enum GroupStatus
{
    Forming = 0,
    Submitted = 1,
    Approved = 2,
    Rejected = 3,
    Dissolved = 4
}

/// <summary>
/// Membership state of a student within a project group.
/// </summary>
public enum GroupMembershipStatus
{
    Active = 1,
    Left = 2,
    Removed = 3
}

/// <summary>
/// Direction of a group invitation or join request.
/// </summary>
public enum GroupInvitationDirection
{
    Invite = 0,
    JoinRequest = 1
}

/// <summary>
/// Status for a group invitation or join request (SRS v1.1 Appendix A).
/// </summary>
public enum GroupInvitationStatus
{
    Pending = 0,
    Accepted = 1,
    Declined = 2,
    Expired = 3,
    Cancelled = 4
}

/// <summary>
/// Lifecycle status for a project (SRS v1.1 Appendix A).
/// </summary>
public enum ProjectStatus
{
    Draft = 0,
    ProposalSubmitted = 1,
    UnderReview = 2,
    RevisionRequired = 3,
    Approved = 4,
    Active = 5,
    Completed = 6,
    Cancelled = 7,
    Rejected = 8
}

/// <summary>
/// Decision recorded on a proposal version review.
/// </summary>
public enum ProposalReviewDecision
{
    Approved = 0,
    Rejected = 1,
    RevisionRequired = 2
}

/// <summary>
/// Status for a post-approval change request (SRS v1.1 Appendix A).
/// </summary>
public enum ChangeRequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

/// <summary>
/// Persisted status for a project milestone (Overdue is derived at read time).
/// </summary>
public enum MilestoneStatus
{
    NotStarted = 0,
    InProgress = 1,
    Submitted = 2,
    ChangesRequested = 3,
    Approved = 4
}

/// <summary>
/// Review status of an individual progress submission.
/// </summary>
public enum ProgressReviewStatus
{
    Pending = 0,
    Approved = 1,
    ChangesRequested = 2
}

/// <summary>
/// Lifecycle status for an evaluation event (SRS v1.1 Appendix A).
/// </summary>
public enum EvaluationEventStatus
{
    Draft = 0,
    Scheduled = 1,
    InProgress = 2,
    Submitted = 3,
    Moderated = 4,
    Published = 5
}

/// <summary>
/// Score aggregation policy for an evaluation event.
/// </summary>
public enum EvaluationAggregationPolicy
{
    CriterionAverageWeighted = 0,
    EvaluatorTotalAverage = 1
}

/// <summary>
/// Submission state for an individual evaluation score (SRS v1.1 Appendix A).
/// </summary>
public enum EvaluationScoreStatus
{
    Draft = 0,
    Submitted = 1,
    Moderated = 2
}

/// <summary>
/// Outcome status recorded on an immutable audit entry.
/// </summary>
public enum AuditOutcome
{
    Succeeded = 0,
    Denied = 1,
    Failed = 2
}
