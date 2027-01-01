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
    Cancelled = 7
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
/// Submission state for an individual evaluation score (SRS v1.1 Appendix A).
/// </summary>
public enum EvaluationScoreStatus
{
    Draft = 0,
    Submitted = 1,
    Moderated = 2
}
