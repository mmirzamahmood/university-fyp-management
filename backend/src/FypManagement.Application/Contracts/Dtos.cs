using FypManagement.Domain.Enums;

namespace FypManagement.Application.Contracts;

// --- Auth & Users ---
public sealed record LoginRequest(string Email, string Password);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ForgotPasswordResponse(string Message, string? DevResetToken);
public sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);

public sealed record CurrentUserDto(
    Guid Id,
    string Email,
    string FullName,
    bool IsActive,
    IReadOnlyList<string> Roles,
    StudentProfileDto? StudentProfile,
    SupervisorProfileDto? SupervisorProfile);

public sealed record UpdateMyProfileRequest(
    string? FullName,
    string? ContactPhone,
    string? ExpertiseSummary);

public sealed record AdminUserDto(
    Guid Id,
    string Email,
    string FullName,
    bool IsActive,
    IReadOnlyList<string> Roles,
    DateTimeOffset CreatedAtUtc);

public sealed record UpdateUserStatusRequest(bool IsActive, string? Reason);
public sealed record UpdateUserRolesRequest(IReadOnlyList<string> Roles, string? Reason);

// --- Academic Config ---
public sealed record DepartmentDto(Guid Id, string Code, string Name, bool IsActive);
public sealed record CreateDepartmentRequest(string Code, string Name);

public sealed record DegreeProgramDto(Guid Id, Guid DepartmentId, string Code, string Name, bool IsActive);
public sealed record CreateDegreeProgramRequest(Guid DepartmentId, string Code, string Name);

public sealed record ProjectCategoryDto(Guid Id, Guid DepartmentId, string Name, string? Description, bool IsActive);
public sealed record CreateProjectCategoryRequest(Guid DepartmentId, string Name, string? Description);

public sealed record AcademicSessionDto(Guid Id, string Name, DateTimeOffset StartDateUtc, DateTimeOffset EndDateUtc, bool IsActive);
public sealed record CreateAcademicSessionRequest(string Name, DateTimeOffset StartDateUtc, DateTimeOffset EndDateUtc);

public sealed record FypCycleDto(
    Guid Id,
    Guid SessionId,
    string SessionName,
    Guid DepartmentId,
    string DepartmentName,
    string Code,
    string Name,
    int MinGroupSize,
    int MaxGroupSize,
    DateTimeOffset ProposalOpenUtc,
    DateTimeOffset ProposalCloseUtc,
    bool AllowRejectedResubmission,
    bool AllowCoSupervision,
    FypCycleStatus Status,
    string RowVersionBase64);

public sealed record CreateFypCycleRequest(
    Guid SessionId,
    Guid DepartmentId,
    string Code,
    string Name,
    int MinGroupSize,
    int MaxGroupSize,
    DateTimeOffset ProposalOpenUtc,
    DateTimeOffset ProposalCloseUtc,
    bool AllowRejectedResubmission,
    bool AllowCoSupervision);

public sealed record UpdateFypCycleRequest(
    string? Name,
    int? MinGroupSize,
    int? MaxGroupSize,
    DateTimeOffset? ProposalOpenUtc,
    DateTimeOffset? ProposalCloseUtc,
    bool? AllowRejectedResubmission,
    bool? AllowCoSupervision,
    FypCycleStatus? Status,
    string? RowVersionBase64);

// --- Profiles ---
public sealed record StudentProfileDto(
    Guid Id,
    Guid UserId,
    string StudentNumber,
    string FullName,
    string Email,
    Guid ProgramId,
    string ProgramCode,
    string Cohort,
    string? ContactPhone);

public sealed record SupervisorProfileDto(
    Guid Id,
    Guid UserId,
    Guid DepartmentId,
    string DepartmentName,
    string FullName,
    string Email,
    string ExpertiseSummary,
    int MaxCapacity,
    int ActiveProjectCount);

public sealed record SupervisorPreferenceItem(Guid? ProjectCategoryId, string? TopicNotes, int PreferenceRank);
public sealed record UpdateSupervisorPreferencesRequest(Guid CycleId, IReadOnlyList<SupervisorPreferenceItem> Preferences);
public sealed record SupervisorPreferenceDto(Guid Id, Guid CycleId, Guid? ProjectCategoryId, string? CategoryName, string? TopicNotes, int PreferenceRank);

// --- Groups & Invitations ---
public sealed record GroupMemberDto(
    Guid StudentId,
    Guid UserId,
    string StudentNumber,
    string FullName,
    string Email,
    bool IsLeader,
    GroupMembershipStatus MembershipStatus,
    DateTimeOffset JoinedAtUtc);

public sealed record GroupInvitationDto(
    Guid Id,
    Guid GroupId,
    string GroupCode,
    Guid StudentId,
    string StudentName,
    string StudentNumber,
    GroupInvitationDirection Direction,
    GroupInvitationStatus Status,
    string? Message,
    DateTimeOffset ExpiresAtUtc,
    DateTimeOffset? RespondedAtUtc);

public sealed record ProjectGroupDto(
    Guid Id,
    Guid CycleId,
    string CycleCode,
    string GroupCode,
    string Name,
    Guid LeaderStudentId,
    GroupStatus Status,
    IReadOnlyList<GroupMemberDto> Members,
    IReadOnlyList<GroupInvitationDto> PendingInvitations,
    Guid? ProjectId,
    string RowVersionBase64);

public sealed record CreateGroupRequest(Guid CycleId, string Name);
public sealed record CreateGroupInvitationRequest(string StudentNumberOrEmail, GroupInvitationDirection Direction, string? Message);
public sealed record RespondInvitationRequest(bool Accept);
public sealed record RemoveGroupMemberRequest(string? OverrideReason);
public sealed record TransferLeadershipRequest(Guid NewLeaderStudentId, string? Reason);

// --- Projects, Proposals, Reviews & Change Requests ---
public sealed record ProposalReviewDto(
    Guid Id,
    Guid ReviewerUserId,
    string ReviewerName,
    ProposalReviewDecision Decision,
    string Comments,
    DateTimeOffset DecisionAtUtc);

public sealed record ProposalVersionDto(
    Guid Id,
    Guid ProjectId,
    int VersionNumber,
    string Title,
    string Abstract,
    string ProblemStatement,
    string Objectives,
    string Methodology,
    bool IsDraft,
    DateTimeOffset? SubmittedAtUtc,
    string? DeadlineOverrideReason,
    IReadOnlyList<ProposalReviewDto> Reviews);

public sealed record ChangeRequestDto(
    Guid Id,
    Guid ProjectId,
    Guid RequestedBy,
    string Summary,
    string Details,
    ChangeRequestStatus Status,
    Guid? ReviewedBy,
    string? DecisionComments,
    DateTimeOffset? DecisionAtUtc,
    DateTimeOffset CreatedAtUtc);

public sealed record SupervisorAllocationDto(
    Guid Id,
    Guid ProjectId,
    Guid SupervisorProfileId,
    string SupervisorName,
    string SupervisorEmail,
    bool IsPrimary,
    bool IsActive,
    DateTimeOffset AssignedAtUtc,
    DateTimeOffset? DeactivatedAtUtc,
    string? CapacityOverrideReason,
    string? ChangeReason);

public sealed record ProjectSummaryDto(
    Guid Id,
    string ProjectCode,
    string Title,
    Guid GroupId,
    string GroupCode,
    Guid CycleId,
    string CycleCode,
    Guid CategoryId,
    string CategoryName,
    ProjectStatus Status,
    string? PrimarySupervisorName,
    int ProposalVersionCount,
    int MemberCount,
    DateTimeOffset UpdatedAtUtc);

public sealed record ProjectDetailDto(
    Guid Id,
    string ProjectCode,
    string Title,
    string Summary,
    Guid GroupId,
    string GroupCode,
    Guid CycleId,
    string CycleCode,
    Guid CategoryId,
    string CategoryName,
    ProjectStatus Status,
    IReadOnlyList<GroupMemberDto> Members,
    IReadOnlyList<SupervisorAllocationDto> Allocations,
    IReadOnlyList<ProposalVersionDto> ProposalVersions,
    IReadOnlyList<ChangeRequestDto> ChangeRequests,
    IReadOnlyList<DocumentDto> Documents,
    string RowVersionBase64);

public sealed record CreateProjectRequest(Guid GroupId, Guid CategoryId, string Title, string Summary);
public sealed record UpdateProjectRequest(string? Title, string? Summary, Guid? CategoryId, string? RowVersionBase64);

public sealed record SubmitProposalVersionRequest(
    string Title,
    string Abstract,
    string ProblemStatement,
    string Objectives,
    string Methodology,
    bool SaveAsDraft,
    string? DeadlineOverrideReason);

public sealed record ReviewProposalRequest(
    ProposalReviewDecision Decision,
    string Comments,
    bool BeginReviewOnly = false);

public sealed record CreateChangeRequestInput(string Summary, string Details);
public sealed record DecideChangeRequestInput(bool Approve, string Comments);

public sealed record AllocateSupervisorRequest(
    Guid SupervisorProfileId,
    bool IsPrimary,
    bool AcknowledgeOverCapacity,
    string? CapacityOverrideReason,
    string? ChangeReason);

public sealed record AllocationResponseDto(
    SupervisorAllocationDto Allocation,
    bool CapacityExceeded,
    int ActiveCountAfterAllocation,
    int SupervisorMaxCapacity,
    string? Warning);

// --- Milestones & Progress ---
public sealed record MilestoneTemplateDto(
    Guid Id,
    Guid CycleId,
    string Name,
    string Description,
    DateTimeOffset DueDateUtc,
    int SequenceOrder,
    decimal Weight);

public sealed record CreateMilestoneTemplateRequest(
    string Name,
    string Description,
    DateTimeOffset DueDateUtc,
    int SequenceOrder,
    decimal Weight);

public sealed record ProgressSubmissionDto(
    Guid Id,
    Guid ProjectMilestoneId,
    Guid SubmittedBy,
    string SubmittedByName,
    string Notes,
    DateTimeOffset SubmittedAtUtc,
    ProgressReviewStatus ReviewStatus,
    Guid? ReviewedBy,
    string? Feedback,
    DateTimeOffset? ReviewedAtUtc);

public sealed record ProjectMilestoneDto(
    Guid Id,
    Guid ProjectId,
    Guid? TemplateId,
    string Name,
    string Description,
    int SequenceOrder,
    decimal Weight,
    MilestoneStatus Status,
    bool IsOverdue,
    DateTimeOffset DueDateUtc,
    DateTimeOffset? SubmittedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    IReadOnlyList<ProgressSubmissionDto> Submissions);

public sealed record CreateProgressSubmissionRequest(string Notes);
public sealed record ReviewProgressSubmissionRequest(ProgressReviewStatus Decision, string Feedback);

// --- Documents ---
public sealed record DocumentDto(
    Guid Id,
    Guid ProjectId,
    Guid? ProposalVersionId,
    Guid? ProgressSubmissionId,
    Guid? PreviousDocumentId,
    int VersionNumber,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    string Sha256Checksum,
    Guid UploadedBy,
    DateTimeOffset UploadedAtUtc);

// --- Evaluations ---
public sealed record RubricCriterionInput(string Name, string Description, decimal MaxScore, decimal Weight, string? Guidance, int SequenceOrder);
public sealed record RubricCriterionDto(Guid Id, string Name, string Description, decimal MaxScore, decimal Weight, string? Guidance, int SequenceOrder);

public sealed record EvaluationAssignmentDto(
    Guid Id,
    Guid ProjectId,
    string ProjectCode,
    string ProjectTitle,
    Guid EvaluatorUserId,
    string EvaluatorName,
    DateTimeOffset AssignedAtUtc);

public sealed record EvaluationEventDto(
    Guid Id,
    Guid CycleId,
    string CycleCode,
    string Title,
    string? Description,
    DateTimeOffset EventDateUtc,
    EvaluationEventStatus Status,
    EvaluationAggregationPolicy AggregationPolicy,
    DateTimeOffset? PublishedAtUtc,
    IReadOnlyList<RubricCriterionDto> Criteria,
    IReadOnlyList<EvaluationAssignmentDto> Assignments);

public sealed record CreateEvaluationEventRequest(
    Guid CycleId,
    string Title,
    string? Description,
    DateTimeOffset EventDateUtc,
    EvaluationAggregationPolicy AggregationPolicy);

public sealed record UpdateRubricRequest(IReadOnlyList<RubricCriterionInput> Criteria);
public sealed record AssignEvaluatorRequest(Guid ProjectId, Guid EvaluatorUserId, string? RoleInPanel);

public sealed record CriterionScoreEntry(Guid RubricCriterionId, decimal Score, string? Comments);
public sealed record SubmitScoresRequest(IReadOnlyList<CriterionScoreEntry> Scores);

public sealed record ModerateScoreRequest(Guid ScoreId, decimal AdjustedScore, string Comments);
public sealed record PublishEvaluationRequest(bool ConfirmPublication);

public sealed record ProjectResultBreakdownItem(
    Guid CriterionId,
    string CriterionName,
    decimal MaxScore,
    decimal Weight,
    decimal AverageScore,
    decimal WeightedPercentage);

public sealed record ProjectEvaluationResultDto(
    Guid EvaluationEventId,
    string EventTitle,
    EvaluationEventStatus EventStatus,
    bool IsPublished,
    DateTimeOffset? PublishedAtUtc,
    decimal FinalScoreOutOf100,
    IReadOnlyList<ProjectResultBreakdownItem> CriteriaBreakdown,
    IReadOnlyList<EvaluationScoreDetailDto> EvaluatorScores);

public sealed record EvaluationScoreDetailDto(
    Guid ScoreId,
    Guid RubricCriterionId,
    Guid EvaluatorUserId,
    string EvaluatorName,
    decimal Score,
    string? Comments,
    EvaluationScoreStatus ModerationStatus,
    string? ModerationComments,
    DateTimeOffset SubmittedAtUtc);

// --- Notifications & Announcements ---
public sealed record NotificationDto(
    Guid Id,
    string Type,
    string Title,
    string Message,
    string? RelatedEntityType,
    Guid? RelatedEntityId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ReadAtUtc);

public sealed record AnnouncementDto(
    Guid Id,
    Guid? CycleId,
    Guid? DepartmentId,
    string Title,
    string Body,
    DateTimeOffset PublishedAtUtc,
    DateTimeOffset? ExpiresAtUtc);

public sealed record CreateAnnouncementRequest(
    Guid? CycleId,
    Guid? DepartmentId,
    string Title,
    string Body,
    DateTimeOffset? ExpiresAtUtc);

// --- Reports, Dashboards & Audit ---
public sealed record ProjectStatusCountDto(string Status, int Count);
public sealed record SupervisorWorkloadReportRowDto(
    Guid SupervisorProfileId,
    string FullName,
    string DepartmentName,
    int ActiveProjects,
    int MaxCapacity,
    bool IsOverCapacity);

public sealed record EvaluationReportRowDto(
    string EventTitle,
    string ProjectCode,
    string ProjectTitle,
    string EventStatus,
    decimal FinalScoreOutOf100,
    DateTimeOffset? PublishedAtUtc);

public sealed record AuditLogDto(
    Guid Id,
    Guid? ActorUserId,
    string Action,
    string EntityType,
    string EntityId,
    AuditOutcome Outcome,
    string CorrelationId,
    string SafeChangeSummary,
    DateTimeOffset OccurredAtUtc);

public sealed record DashboardSummaryDto(
    string PrimaryRole,
    int TotalProjects,
    int PendingProposalReviews,
    int OverdueMilestones,
    int ActiveSupervisionCount,
    int PendingEvaluationAssignments,
    int UnreadNotifications,
    IReadOnlyList<AnnouncementDto> RecentAnnouncements,
    IReadOnlyList<ProjectStatusCountDto> ProjectsByStatus);
