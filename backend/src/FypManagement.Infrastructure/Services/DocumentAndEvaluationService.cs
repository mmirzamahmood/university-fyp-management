using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Application.Services;
using FypManagement.Domain.Common;
using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;
using FypManagement.Domain.Services;
using FypManagement.Infrastructure.Configuration;
using FypManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FypManagement.Infrastructure.Services;

public sealed class DocumentAndEvaluationService(
    ApplicationDbContext db,
    ICurrentUser currentUser,
    IAuditWriter audit,
    ISystemClock clock,
    IFileStorageService fileStorage,
    IOptions<FileStorageOptions> fileStorageOptions) : IDocumentService, IEvaluationService
{
    public async Task<DocumentDto> UploadAsync(
        Guid projectId,
        Guid? proposalVersionId,
        Guid? progressSubmissionId,
        Guid? previousDocumentId,
        string originalFileName,
        string contentType,
        long sizeBytes,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        if (proposalVersionId.HasValue && progressSubmissionId.HasValue)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["context"] = ["A document may link to either ProposalVersionId or ProgressSubmissionId, not both."]
            });
        }

        var project = await db.Projects.AsNoTracking()
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .Include(p => p.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        await EnsureCanAccessProjectDocsAsync(project, cancellationToken);

        if (proposalVersionId.HasValue)
        {
            var belongs = await db.ProposalVersions.AsNoTracking().AnyAsync(v => v.Id == proposalVersionId.Value && v.ProjectId == projectId, cancellationToken);
            if (!belongs)
            {
                throw new ValidationFailedException(new Dictionary<string, string[]> { ["proposalVersionId"] = ["Referenced proposal version does not belong to this project."] });
            }
        }

        if (progressSubmissionId.HasValue)
        {
            var belongs = await db.ProgressSubmissions.AsNoTracking()
                .Include(s => s.ProjectMilestone)
                .AnyAsync(s => s.Id == progressSubmissionId.Value && s.ProjectMilestone!.ProjectId == projectId, cancellationToken);
            if (!belongs)
            {
                throw new ValidationFailedException(new Dictionary<string, string[]> { ["progressSubmissionId"] = ["Referenced progress submission does not belong to this project."] });
            }
        }

        await using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();
        var headerLen = Math.Min(16, bytes.Length);

        var (ext, safeFileName) = FileSignatureValidator.Validate(
            originalFileName,
            contentType,
            bytes.LongLength,
            fileStorageOptions.Value.MaxFileSizeBytes,
            bytes.AsSpan(0, headerLen));

        var versionNumber = 1;
        if (previousDocumentId.HasValue)
        {
            var prev = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Id == previousDocumentId.Value && d.ProjectId == projectId, cancellationToken)
                ?? throw new NotFoundException("Previous document not found.");
            versionNumber = prev.VersionNumber + 1;
        }

        buffer.Position = 0;
        var stored = await fileStorage.SaveAsync(buffer, ext, cancellationToken);

        var doc = new Document
        {
            ProjectId = projectId,
            ProposalVersionId = proposalVersionId,
            ProgressSubmissionId = progressSubmissionId,
            PreviousDocumentId = previousDocumentId,
            VersionNumber = versionNumber,
            OriginalFileNameSanitized = safeFileName,
            StorageKey = stored.StorageKey,
            ContentType = contentType.Split(';')[0].Trim(),
            SizeBytes = stored.SizeBytes,
            Sha256Checksum = stored.Sha256Checksum,
            UploadedBy = currentUser.UserId!.Value,
            UploadedAtUtc = clock.UtcNow
        };

        db.Documents.Add(doc);
        audit.Add("document.uploaded", "Document", doc.Id.ToString(), AuditOutcome.Succeeded, $"Uploaded '{safeFileName}' (v{versionNumber}, {stored.SizeBytes} bytes) to {project.ProjectCode}");
        await db.SaveChangesAsync(cancellationToken);

        return MapDoc(doc);
    }

    public async Task<DocumentDto> GetMetadataAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var doc = await LoadAuthorizedDocumentAsync(documentId, cancellationToken);
        return MapDoc(doc);
    }

    public async Task<(DocumentDto Metadata, Stream Content)> DownloadAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var doc = await LoadAuthorizedDocumentAsync(documentId, cancellationToken);
        var stream = await fileStorage.OpenReadAsync(doc.StorageKey, cancellationToken)
            ?? throw new NotFoundException("Document file content is unavailable.");

        audit.Add("document.downloaded", "Document", doc.Id.ToString(), AuditOutcome.Succeeded, $"Downloaded '{doc.OriginalFileNameSanitized}'");
        await db.SaveChangesAsync(cancellationToken);

        return (MapDoc(doc), stream);
    }

    // --- Evaluations ---
    public async Task<IReadOnlyList<EvaluationEventDto>> GetEventsAsync(Guid? cycleId, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var isDeptWide = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);
        var isEvaluator = currentUser.IsInRole(SystemRoles.PanelEvaluator);

        var query = db.EvaluationEvents.AsNoTracking()
            .Include(e => e.Cycle)
            .Include(e => e.Criteria)
            .Include(e => e.Assignments).ThenInclude(a => a.Project)
            .AsQueryable();

        if (cycleId.HasValue)
        {
            query = query.Where(e => e.CycleId == cycleId.Value);
        }

        if (!isDeptWide && isEvaluator)
        {
            query = query.Where(e => e.Assignments.Any(a => a.EvaluatorUserId == userId));
        }
        else if (!isDeptWide)
        {
            query = query.Where(e => e.Status == EvaluationEventStatus.Published);
        }

        var events = await query.OrderByDescending(e => e.EventDateUtc).ToListAsync(cancellationToken);
        var evaluatorIds = events.SelectMany(e => e.Assignments).Select(a => a.EvaluatorUserId).Distinct().ToArray();
        var evaluatorNames = await db.Users.AsNoTracking()
            .Where(u => evaluatorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return events.Select(e => MapEventDto(e, evaluatorNames, isDeptWide ? null : userId)).ToList();
    }

    public async Task<EvaluationEventDto> CreateEventAsync(CreateEvaluationEventRequest request, CancellationToken cancellationToken = default)
    {
        RequireCoordinatorOrHod();

        if (!await db.FypCycles.AnyAsync(c => c.Id == request.CycleId, cancellationToken))
        {
            throw new NotFoundException("FYP cycle not found.");
        }

        var ev = new EvaluationEvent
        {
            CycleId = request.CycleId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            EventDateUtc = request.EventDateUtc.ToUniversalTime(),
            AggregationPolicy = request.AggregationPolicy,
            Status = EvaluationEventStatus.Draft
        };
        db.EvaluationEvents.Add(ev);
        audit.Add("evaluation.event_created", "EvaluationEvent", ev.Id.ToString(), AuditOutcome.Succeeded, $"Created evaluation event '{ev.Title}'");
        await db.SaveChangesAsync(cancellationToken);

        return await ReloadEventDtoAsync(ev.Id, cancellationToken);
    }

    public async Task<EvaluationEventDto> UpdateRubricAsync(Guid eventId, UpdateRubricRequest request, CancellationToken cancellationToken = default)
    {
        RequireCoordinatorOrHod();

        var ev = await db.EvaluationEvents
            .Include(e => e.Criteria)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken)
            ?? throw new NotFoundException("Evaluation event not found.");

        if (ev.Status == EvaluationEventStatus.Published)
        {
            throw new DomainException("Published evaluation rubrics cannot be modified.", "evaluation_published");
        }

        EvaluationMath.ValidateRubricWeights(request.Criteria.Select(c => c.Weight));

        db.RubricCriteria.RemoveRange(ev.Criteria);
        foreach (var c in request.Criteria.OrderBy(c => c.SequenceOrder))
        {
            if (c.MaxScore <= 0m)
            {
                throw new DomainException("Criterion MaxScore must be greater than zero.", "invalid_max_score");
            }

            db.RubricCriteria.Add(new RubricCriterion
            {
                EvaluationEventId = ev.Id,
                Name = c.Name.Trim(),
                Description = c.Description.Trim(),
                MaxScore = decimal.Round(c.MaxScore, 2),
                Weight = decimal.Round(c.Weight, 2),
                Guidance = c.Guidance?.Trim(),
                SequenceOrder = c.SequenceOrder
            });
        }

        if (ev.Status == EvaluationEventStatus.Draft)
        {
            ev.Status = EvaluationEventStatus.Scheduled;
        }

        audit.Add("evaluation.rubric_updated", "EvaluationEvent", ev.Id.ToString(), AuditOutcome.Succeeded, $"Updated rubric with {request.Criteria.Count} criteria (sum=100.00).");
        await db.SaveChangesAsync(cancellationToken);

        return await ReloadEventDtoAsync(ev.Id, cancellationToken);
    }

    public async Task<EvaluationAssignmentDto> AssignEvaluatorAsync(Guid eventId, AssignEvaluatorRequest request, CancellationToken cancellationToken = default)
    {
        RequireCoordinatorOrHod();

        var ev = await db.EvaluationEvents.FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken)
            ?? throw new NotFoundException("Evaluation event not found.");

        var project = await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProjectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        var evaluator = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.EvaluatorUserId && u.IsActive, cancellationToken)
            ?? throw new NotFoundException("Evaluator user not found.");

        if (!await db.EvaluationPanels.AnyAsync(p => p.EvaluationEventId == eventId && p.EvaluatorUserId == evaluator.Id, cancellationToken))
        {
            db.EvaluationPanels.Add(new EvaluationPanel
            {
                EvaluationEventId = eventId,
                EvaluatorUserId = evaluator.Id,
                RoleInPanel = string.IsNullOrWhiteSpace(request.RoleInPanel) ? "Member" : request.RoleInPanel.Trim()
            });
        }

        var existing = await db.EvaluationAssignments
            .FirstOrDefaultAsync(a => a.EvaluationEventId == eventId && a.ProjectId == project.Id && a.EvaluatorUserId == evaluator.Id, cancellationToken);

        if (existing is not null)
        {
            return new EvaluationAssignmentDto(existing.Id, project.Id, project.ProjectCode, project.Title, evaluator.Id, evaluator.FullName, existing.AssignedAtUtc);
        }

        var assignment = new EvaluationAssignment
        {
            EvaluationEventId = eventId,
            ProjectId = project.Id,
            EvaluatorUserId = evaluator.Id,
            AssignedBy = currentUser.UserId!.Value,
            AssignedAtUtc = clock.UtcNow
        };
        db.EvaluationAssignments.Add(assignment);

        db.Notifications.Add(new Notification
        {
            RecipientUserId = evaluator.Id,
            Type = "evaluation.assigned",
            Title = $"Evaluation assigned: {project.ProjectCode}",
            Message = $"You are assigned to evaluate '{project.Title}' in '{ev.Title}'.",
            RelatedEntityType = "EvaluationEvent",
            RelatedEntityId = ev.Id,
            CreatedAtUtc = clock.UtcNow
        });

        audit.Add("evaluation.evaluator_assigned", "EvaluationAssignment", assignment.Id.ToString(), AuditOutcome.Succeeded, $"Assigned {evaluator.FullName} to {project.ProjectCode} for '{ev.Title}'");
        await db.SaveChangesAsync(cancellationToken);

        return new EvaluationAssignmentDto(assignment.Id, project.Id, project.ProjectCode, project.Title, evaluator.Id, evaluator.FullName, assignment.AssignedAtUtc);
    }

    public async Task SubmitScoresAsync(Guid eventId, Guid projectId, SubmitScoresRequest request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var isAssigned = await db.EvaluationAssignments.AsNoTracking()
            .AnyAsync(a => a.EvaluationEventId == eventId && a.ProjectId == projectId && a.EvaluatorUserId == userId, cancellationToken);

        if (!isAssigned)
        {
            // Strict 404 isolation for unassigned evaluators (SRS §11.1 Scenario 7).
            throw new NotFoundException("Evaluation assignment not found.");
        }

        var ev = await db.EvaluationEvents
            .Include(e => e.Criteria)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken)
            ?? throw new NotFoundException("Evaluation event not found.");

        if (ev.Status == EvaluationEventStatus.Published)
        {
            throw new DomainException("Scores cannot be modified after results are published.", "evaluation_published");
        }

        var criteriaMap = ev.Criteria.ToDictionary(c => c.Id);

        foreach (var entry in request.Scores)
        {
            if (!criteriaMap.TryGetValue(entry.RubricCriterionId, out var criterion))
            {
                throw new ValidationFailedException(new Dictionary<string, string[]> { ["rubricCriterionId"] = ["Criterion does not belong to this evaluation event."] });
            }

            EvaluationMath.ValidateScore(entry.Score, criterion.MaxScore);

            var existing = await db.EvaluationScores.FirstOrDefaultAsync(
                s => s.EvaluationEventId == eventId
                    && s.ProjectId == projectId
                    && s.RubricCriterionId == entry.RubricCriterionId
                    && s.EvaluatorUserId == userId,
                cancellationToken);

            if (existing is null)
            {
                db.EvaluationScores.Add(new EvaluationScore
                {
                    EvaluationEventId = eventId,
                    ProjectId = projectId,
                    RubricCriterionId = entry.RubricCriterionId,
                    EvaluatorUserId = userId,
                    Score = decimal.Round(entry.Score, 2),
                    Comments = entry.Comments?.Trim(),
                    ModerationStatus = EvaluationScoreStatus.Submitted,
                    SubmittedAtUtc = clock.UtcNow
                });
            }
            else
            {
                existing.Score = decimal.Round(entry.Score, 2);
                existing.Comments = entry.Comments?.Trim();
                existing.ModerationStatus = EvaluationScoreStatus.Submitted;
                existing.SubmittedAtUtc = clock.UtcNow;
            }
        }

        if (ev.Status is EvaluationEventStatus.Draft or EvaluationEventStatus.Scheduled)
        {
            ev.Status = EvaluationEventStatus.InProgress;
        }

        audit.Add("evaluation.scores_submitted", "EvaluationEvent", ev.Id.ToString(), AuditOutcome.Succeeded, $"Evaluator submitted {request.Scores.Count} rubric score(s) for project {projectId}");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ModerateScoreAsync(Guid eventId, ModerateScoreRequest request, CancellationToken cancellationToken = default)
    {
        RequireCoordinatorOrHod();

        var score = await db.EvaluationScores
            .Include(s => s.RubricCriterion)
            .Include(s => s.EvaluationEvent)
            .FirstOrDefaultAsync(s => s.Id == request.ScoreId && s.EvaluationEventId == eventId, cancellationToken)
            ?? throw new NotFoundException("Evaluation score not found.");

        if (score.EvaluationEvent!.Status == EvaluationEventStatus.Published)
        {
            throw new DomainException("Published scores cannot be moderated.", "evaluation_published");
        }

        EvaluationMath.ValidateScore(request.AdjustedScore, score.RubricCriterion!.MaxScore);

        var previous = score.Score;
        score.Score = decimal.Round(request.AdjustedScore, 2);
        score.ModerationStatus = EvaluationScoreStatus.Moderated;
        score.ModeratedBy = currentUser.UserId;
        score.ModerationComments = request.Comments.Trim();

        score.EvaluationEvent.Status = EvaluationEventStatus.Moderated;

        audit.Add("evaluation.score_moderated", "EvaluationScore", score.Id.ToString(), AuditOutcome.Succeeded, $"Moderated score from {previous:0.00} to {score.Score:0.00}");
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<EvaluationEventDto> PublishEventAsync(Guid eventId, PublishEvaluationRequest request, CancellationToken cancellationToken = default)
    {
        RequireCoordinatorOrHod();

        if (!request.ConfirmPublication)
        {
            throw new DomainException("Explicit confirmation is required to publish final evaluation results.", "confirmation_required");
        }

        var ev = await db.EvaluationEvents
            .Include(e => e.Criteria)
            .Include(e => e.Assignments)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken)
            ?? throw new NotFoundException("Evaluation event not found.");

        EvaluationMath.ValidateRubricWeights(ev.Criteria.Select(c => c.Weight));

        ev.Status = EvaluationEventStatus.Published;
        ev.PublishedAtUtc = clock.UtcNow;
        ev.PublishedBy = currentUser.UserId;

        var projectIds = ev.Assignments.Select(a => a.ProjectId).Distinct().ToArray();
        var memberUsers = await db.Projects.AsNoTracking()
            .Where(p => projectIds.Contains(p.Id))
            .SelectMany(p => p.Group!.Members.Where(m => m.MembershipStatus == GroupMembershipStatus.Active).Select(m => m.Student!.UserId))
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var recipientId in memberUsers)
        {
            db.Notifications.Add(new Notification
            {
                RecipientUserId = recipientId,
                Type = "evaluation.published",
                Title = $"Results published: {ev.Title}",
                Message = $"Final evaluation results for '{ev.Title}' are now available.",
                RelatedEntityType = "EvaluationEvent",
                RelatedEntityId = ev.Id,
                CreatedAtUtc = clock.UtcNow
            });
        }

        audit.Add("evaluation.published", "EvaluationEvent", ev.Id.ToString(), AuditOutcome.Succeeded, $"Published final results for '{ev.Title}'");
        await db.SaveChangesAsync(cancellationToken);

        return await ReloadEventDtoAsync(ev.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<ProjectEvaluationResultDto>> GetProjectResultsAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var project = await db.Projects.AsNoTracking()
            .Include(p => p.Group).ThenInclude(g => g!.Members)
            .Include(p => p.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        var userId = currentUser.UserId ?? throw new UnauthorizedAccessAppException();
        var isDeptWide = currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin);
        var isAssignedEvaluator = await db.EvaluationAssignments.AsNoTracking()
            .AnyAsync(a => a.ProjectId == projectId && a.EvaluatorUserId == userId, cancellationToken);
        var activeMemberIds = project.Group!.Members
            .Where(m => m.MembershipStatus == GroupMembershipStatus.Active)
            .Select(m => m.StudentId)
            .ToArray();
        var isStudentMember = activeMemberIds.Length > 0 && await db.StudentProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeMemberIds.Contains(s.Id), cancellationToken);

        if (!isDeptWide && !isAssignedEvaluator && !isStudentMember)
        {
            throw new NotFoundException("Project results not found.");
        }

        var eventsQuery = db.EvaluationEvents.AsNoTracking()
            .Include(e => e.Criteria)
            .Where(e => e.Assignments.Any(a => a.ProjectId == projectId));

        // Students can ONLY see published results (FR-EVAL-07).
        if (!isDeptWide && !isAssignedEvaluator)
        {
            eventsQuery = eventsQuery.Where(e => e.Status == EvaluationEventStatus.Published);
        }

        var events = await eventsQuery.OrderByDescending(e => e.EventDateUtc).ToListAsync(cancellationToken);
        var eventIds = events.Select(e => e.Id).ToArray();

        var allScores = await db.EvaluationScores.AsNoTracking()
            .Where(s => s.ProjectId == projectId && eventIds.Contains(s.EvaluationEventId))
            .ToListAsync(cancellationToken);

        var evaluatorIds = allScores.Select(s => s.EvaluatorUserId).Distinct().ToArray();
        var evaluatorNames = await db.Users.AsNoTracking()
            .Where(u => evaluatorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var results = new List<ProjectEvaluationResultDto>(events.Count);
        foreach (var ev in events)
        {
            var eventScores = allScores.Where(s => s.EvaluationEventId == ev.Id).ToList();
            var mathInputs = ev.Criteria.OrderBy(c => c.SequenceOrder)
                .Select(c => new CriterionScoreInput(
                    c.Id,
                    c.Name,
                    c.MaxScore,
                    c.Weight,
                    eventScores.Where(s => s.RubricCriterionId == c.Id).Select(s => s.Score).ToList()))
                .ToList();

            decimal finalScore = 0m;
            IReadOnlyList<ProjectResultBreakdownItem> breakdown = [];
            if (mathInputs.Count > 0 && mathInputs.Sum(x => x.Weight) == 100.00m)
            {
                var computed = EvaluationMath.ComputeWeightedTotal(mathInputs);
                finalScore = computed.FinalScoreOutOf100;
                breakdown = computed.Breakdown
                    .Select(b => new ProjectResultBreakdownItem(b.CriterionId, b.CriterionName, b.MaxScore, b.Weight, b.AverageScore, b.WeightedPercentage))
                    .ToList();
            }

            // Hide individual evaluator-private notes from students (FR-EVAL-07).
            var visibleScores = (isDeptWide || isAssignedEvaluator)
                ? eventScores
                    .Where(s => isDeptWide || s.EvaluatorUserId == userId)
                    .Select(s => new EvaluationScoreDetailDto(s.Id, s.RubricCriterionId, s.EvaluatorUserId, evaluatorNames.GetValueOrDefault(s.EvaluatorUserId, "Evaluator"), s.Score, s.Comments, s.ModerationStatus, s.ModerationComments, s.SubmittedAtUtc))
                    .ToList()
                : [];

            results.Add(new ProjectEvaluationResultDto(
                ev.Id,
                ev.Title,
                ev.Status,
                ev.Status == EvaluationEventStatus.Published,
                ev.PublishedAtUtc,
                finalScore,
                breakdown,
                visibleScores));
        }

        return results;
    }

    private void RequireCoordinatorOrHod()
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can manage evaluations.");
        }
    }

    private async Task<Document> LoadAuthorizedDocumentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var doc = await db.Documents.AsNoTracking()
            .Include(d => d.Project).ThenInclude(p => p!.Group).ThenInclude(g => g!.Members)
            .Include(d => d.Project).ThenInclude(p => p!.SupervisorAllocations).ThenInclude(a => a.SupervisorProfile)
            .FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken)
            ?? throw new NotFoundException("Document not found.");

        await EnsureCanAccessProjectDocsAsync(doc.Project!, cancellationToken);
        return doc;
    }

    private async Task EnsureCanAccessProjectDocsAsync(Project project, CancellationToken cancellationToken)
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
        var isMember = activeMemberIds.Length > 0 && await db.StudentProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeMemberIds.Contains(s.Id), cancellationToken);
        if (isMember)
        {
            return;
        }

        var activeSupervisorIds = project.SupervisorAllocations
            .Where(a => a.IsActive)
            .Select(a => a.SupervisorProfileId)
            .ToArray();
        var isSup = activeSupervisorIds.Length > 0 && await db.SupervisorProfiles.AsNoTracking()
            .AnyAsync(s => s.UserId == userId && activeSupervisorIds.Contains(s.Id), cancellationToken);
        if (isSup)
        {
            return;
        }

        var isEval = await db.EvaluationAssignments.AsNoTracking()
            .AnyAsync(a => a.ProjectId == project.Id && a.EvaluatorUserId == userId, cancellationToken);
        if (isEval)
        {
            return;
        }

        throw new NotFoundException("Document not found.");
    }

    private async Task<EvaluationEventDto> ReloadEventDtoAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var ev = await db.EvaluationEvents.AsNoTracking()
            .Include(e => e.Cycle)
            .Include(e => e.Criteria)
            .Include(e => e.Assignments).ThenInclude(a => a.Project)
            .FirstAsync(e => e.Id == eventId, cancellationToken);

        var evaluatorIds = ev.Assignments.Select(a => a.EvaluatorUserId).Distinct().ToArray();
        var evaluatorNames = await db.Users.AsNoTracking()
            .Where(u => evaluatorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return MapEventDto(ev, evaluatorNames, null);
    }

    private static EvaluationEventDto MapEventDto(EvaluationEvent e, Dictionary<Guid, string> evaluatorNames, Guid? filterToEvaluatorId) => new(
        e.Id,
        e.CycleId,
        e.Cycle?.Code ?? string.Empty,
        e.Title,
        e.Description,
        e.EventDateUtc,
        e.Status,
        e.AggregationPolicy,
        e.PublishedAtUtc,
        e.Criteria.OrderBy(c => c.SequenceOrder)
            .Select(c => new RubricCriterionDto(c.Id, c.Name, c.Description, c.MaxScore, c.Weight, c.Guidance, c.SequenceOrder))
            .ToList(),
        e.Assignments
            .Where(a => filterToEvaluatorId == null || a.EvaluatorUserId == filterToEvaluatorId.Value)
            .Select(a => new EvaluationAssignmentDto(a.Id, a.ProjectId, a.Project?.ProjectCode ?? string.Empty, a.Project?.Title ?? string.Empty, a.EvaluatorUserId, evaluatorNames.GetValueOrDefault(a.EvaluatorUserId, "Evaluator"), a.AssignedAtUtc))
            .ToList());

    private static DocumentDto MapDoc(Document d) => new(
        d.Id,
        d.ProjectId,
        d.ProposalVersionId,
        d.ProgressSubmissionId,
        d.PreviousDocumentId,
        d.VersionNumber,
        d.OriginalFileNameSanitized,
        d.ContentType,
        d.SizeBytes,
        d.Sha256Checksum,
        d.UploadedBy,
        d.UploadedAtUtc);
}
