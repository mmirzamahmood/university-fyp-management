using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Domain.Enums;

namespace FypManagement.Application.Services;

public interface IAuthService
{
    Task<CurrentUserDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(CancellationToken cancellationToken = default);
    Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
    Task<CurrentUserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default);
    Task<CurrentUserDto> UpdateMyProfileAsync(UpdateMyProfileRequest request, CancellationToken cancellationToken = default);
    Task<PagedResponse<AdminUserDto>> ListUsersAsync(PaginationQuery query, string? search, CancellationToken cancellationToken = default);
    Task<AdminUserDto> UpdateUserStatusAsync(Guid userId, UpdateUserStatusRequest request, CancellationToken cancellationToken = default);
    Task<AdminUserDto> UpdateUserRolesAsync(Guid userId, UpdateUserRolesRequest request, CancellationToken cancellationToken = default);
}

public interface IAcademicConfigService
{
    Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default);
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DegreeProgramDto>> GetProgramsAsync(Guid? departmentId, CancellationToken cancellationToken = default);
    Task<DegreeProgramDto> CreateProgramAsync(CreateDegreeProgramRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectCategoryDto>> GetCategoriesAsync(Guid? departmentId, CancellationToken cancellationToken = default);
    Task<ProjectCategoryDto> CreateCategoryAsync(CreateProjectCategoryRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AcademicSessionDto>> GetSessionsAsync(CancellationToken cancellationToken = default);
    Task<AcademicSessionDto> CreateSessionAsync(CreateAcademicSessionRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FypCycleDto>> GetCyclesAsync(CancellationToken cancellationToken = default);
    Task<FypCycleDto> GetCycleByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FypCycleDto> CreateCycleAsync(CreateFypCycleRequest request, CancellationToken cancellationToken = default);
    Task<FypCycleDto> UpdateCycleAsync(Guid id, UpdateFypCycleRequest request, CancellationToken cancellationToken = default);
}

public interface IGroupService
{
    Task<PagedResponse<ProjectGroupDto>> GetGroupsAsync(Guid? cycleId, PaginationQuery query, CancellationToken cancellationToken = default);
    Task<ProjectGroupDto> GetGroupByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProjectGroupDto> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken = default);
    Task<GroupInvitationDto> CreateInvitationAsync(Guid groupId, CreateGroupInvitationRequest request, CancellationToken cancellationToken = default);
    Task<ProjectGroupDto> RespondInvitationAsync(Guid invitationId, RespondInvitationRequest request, CancellationToken cancellationToken = default);
    Task<ProjectGroupDto> RemoveMemberAsync(Guid groupId, Guid studentId, RemoveGroupMemberRequest request, CancellationToken cancellationToken = default);
    Task<ProjectGroupDto> TransferLeadershipAsync(Guid groupId, TransferLeadershipRequest request, CancellationToken cancellationToken = default);
}

public interface IProjectProposalService
{
    Task<PagedResponse<ProjectSummaryDto>> SearchProjectsAsync(
        Guid? cycleId,
        ProjectStatus? status,
        Guid? categoryId,
        Guid? supervisorProfileId,
        string? search,
        PaginationQuery query,
        CancellationToken cancellationToken = default);

    Task<ProjectDetailDto> GetProjectByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProjectDetailDto> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);
    Task<ProjectDetailDto> UpdateProjectAsync(Guid id, UpdateProjectRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProposalVersionDto>> GetProposalVersionsAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<ProposalVersionDto> SubmitProposalVersionAsync(Guid projectId, SubmitProposalVersionRequest request, CancellationToken cancellationToken = default);
    Task<ProposalReviewDto> ReviewProposalVersionAsync(Guid versionId, ReviewProposalRequest request, CancellationToken cancellationToken = default);
    Task<ChangeRequestDto> CreateChangeRequestAsync(Guid projectId, CreateChangeRequestInput request, CancellationToken cancellationToken = default);
    Task<ChangeRequestDto> DecideChangeRequestAsync(Guid changeRequestId, DecideChangeRequestInput request, CancellationToken cancellationToken = default);
}

public interface ISupervisorService
{
    Task<IReadOnlyList<SupervisorProfileDto>> GetSupervisorsAsync(Guid? departmentId, CancellationToken cancellationToken = default);
    Task<SupervisorWorkloadReportRowDto> GetWorkloadAsync(Guid supervisorProfileId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SupervisorPreferenceDto>> GetMyPreferencesAsync(Guid? cycleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SupervisorPreferenceDto>> UpdateMyPreferencesAsync(UpdateSupervisorPreferencesRequest request, CancellationToken cancellationToken = default);
    Task<AllocationResponseDto> AllocateSupervisorAsync(Guid projectId, AllocateSupervisorRequest request, CancellationToken cancellationToken = default);
}

public interface IMilestoneService
{
    Task<IReadOnlyList<MilestoneTemplateDto>> GetTemplatesAsync(Guid cycleId, CancellationToken cancellationToken = default);
    Task<MilestoneTemplateDto> CreateTemplateAsync(Guid cycleId, CreateMilestoneTemplateRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectMilestoneDto>> GetProjectMilestonesAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<ProgressSubmissionDto> SubmitProgressAsync(Guid milestoneId, CreateProgressSubmissionRequest request, CancellationToken cancellationToken = default);
    Task<ProgressSubmissionDto> ReviewProgressAsync(Guid submissionId, ReviewProgressSubmissionRequest request, CancellationToken cancellationToken = default);
}

public interface IDocumentService
{
    Task<DocumentDto> UploadAsync(
        Guid projectId,
        Guid? proposalVersionId,
        Guid? progressSubmissionId,
        Guid? previousDocumentId,
        string originalFileName,
        string contentType,
        long sizeBytes,
        Stream content,
        CancellationToken cancellationToken = default);

    Task<DocumentDto> GetMetadataAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task<(DocumentDto Metadata, Stream Content)> DownloadAsync(Guid documentId, CancellationToken cancellationToken = default);
}

public interface IEvaluationService
{
    Task<IReadOnlyList<EvaluationEventDto>> GetEventsAsync(Guid? cycleId, CancellationToken cancellationToken = default);
    Task<EvaluationEventDto> CreateEventAsync(CreateEvaluationEventRequest request, CancellationToken cancellationToken = default);
    Task<EvaluationEventDto> UpdateRubricAsync(Guid eventId, UpdateRubricRequest request, CancellationToken cancellationToken = default);
    Task<EvaluationAssignmentDto> AssignEvaluatorAsync(Guid eventId, AssignEvaluatorRequest request, CancellationToken cancellationToken = default);
    Task SubmitScoresAsync(Guid eventId, Guid projectId, SubmitScoresRequest request, CancellationToken cancellationToken = default);
    Task ModerateScoreAsync(Guid eventId, ModerateScoreRequest request, CancellationToken cancellationToken = default);
    Task<EvaluationEventDto> PublishEventAsync(Guid eventId, PublishEvaluationRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectEvaluationResultDto>> GetProjectResultsAsync(Guid projectId, CancellationToken cancellationToken = default);
}

public interface INotificationAndReportService
{
    Task<PagedResponse<NotificationDto>> GetMyNotificationsAsync(PaginationQuery query, CancellationToken cancellationToken = default);
    Task MarkNotificationReadAsync(Guid notificationId, CancellationToken cancellationToken = default);
    Task MarkAllNotificationsReadAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AnnouncementDto>> GetAnnouncementsAsync(Guid? cycleId, CancellationToken cancellationToken = default);
    Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementRequest request, CancellationToken cancellationToken = default);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectStatusCountDto>> GetProjectStatusReportAsync(Guid? cycleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SupervisorWorkloadReportRowDto>> GetSupervisorWorkloadReportAsync(Guid? departmentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EvaluationReportRowDto>> GetEvaluationReportAsync(Guid? cycleId, CancellationToken cancellationToken = default);
    Task<PagedResponse<AuditLogDto>> GetAuditLogsAsync(string? entityType, string? action, PaginationQuery query, CancellationToken cancellationToken = default);
}
