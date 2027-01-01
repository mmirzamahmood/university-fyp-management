using FypManagement.Application.Common;
using FypManagement.Domain.Common;
using FypManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FypManagement.Infrastructure.Persistence;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ISystemClock? clock = null,
    ICurrentUser? currentUser = null)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DegreeProgram> DegreePrograms => Set<DegreeProgram>();
    public DbSet<ProjectCategory> ProjectCategories => Set<ProjectCategory>();
    public DbSet<AcademicSession> AcademicSessions => Set<AcademicSession>();
    public DbSet<FypCycle> FypCycles => Set<FypCycle>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<SupervisorProfile> SupervisorProfiles => Set<SupervisorProfile>();
    public DbSet<SupervisorPreference> SupervisorPreferences => Set<SupervisorPreference>();
    public DbSet<ProjectGroup> ProjectGroups => Set<ProjectGroup>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<GroupInvitation> GroupInvitations => Set<GroupInvitation>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProposalVersion> ProposalVersions => Set<ProposalVersion>();
    public DbSet<ProposalReview> ProposalReviews => Set<ProposalReview>();
    public DbSet<ChangeRequest> ChangeRequests => Set<ChangeRequest>();
    public DbSet<SupervisorAllocation> SupervisorAllocations => Set<SupervisorAllocation>();
    public DbSet<MilestoneTemplate> MilestoneTemplates => Set<MilestoneTemplate>();
    public DbSet<ProjectMilestone> ProjectMilestones => Set<ProjectMilestone>();
    public DbSet<ProgressSubmission> ProgressSubmissions => Set<ProgressSubmission>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<EvaluationEvent> EvaluationEvents => Set<EvaluationEvent>();
    public DbSet<EvaluationPanel> EvaluationPanels => Set<EvaluationPanel>();
    public DbSet<EvaluationAssignment> EvaluationAssignments => Set<EvaluationAssignment>();
    public DbSet<RubricCriterion> RubricCriteria => Set<RubricCriterion>();
    public DbSet<EvaluationScore> EvaluationScores => Set<EvaluationScore>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Clean Identity table names
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(160).IsRequired();
        });

        builder.Entity<Department>(e =>
        {
            e.ToTable("Departments");
            e.Property(x => x.Code).HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.HasIndex(x => x.Code).IsUnique().HasDatabaseName("UX_Departments_Code");
        });

        builder.Entity<DegreeProgram>(e =>
        {
            e.ToTable("DegreePrograms");
            e.Property(x => x.Code).HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.HasIndex(x => new { x.DepartmentId, x.Code }).IsUnique().HasDatabaseName("UX_DegreePrograms_DeptCode");
            e.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProjectCategory>(e =>
        {
            e.ToTable("ProjectCategories");
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500);
            e.HasIndex(x => new { x.DepartmentId, x.Name }).IsUnique().HasDatabaseName("UX_ProjectCategories_DeptName");
            e.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AcademicSession>(e =>
        {
            e.ToTable("AcademicSessions");
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique().HasDatabaseName("UX_AcademicSessions_Name");
        });

        builder.Entity<FypCycle>(e =>
        {
            e.ToTable("FypCycles");
            e.Property(x => x.Code).HasMaxLength(40).IsRequired();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => x.Code).IsUnique().HasDatabaseName("UX_FypCycles_Code");
            e.HasIndex(x => x.Status).HasDatabaseName("IX_FypCycles_Status");
            e.HasOne(x => x.Session).WithMany().HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<StudentProfile>(e =>
        {
            e.ToTable("StudentProfiles");
            e.Property(x => x.StudentNumber).HasMaxLength(40).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(160).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.Cohort).HasMaxLength(40).IsRequired();
            e.Property(x => x.ContactPhone).HasMaxLength(40);
            e.HasIndex(x => x.StudentNumber).IsUnique().HasDatabaseName("UX_StudentProfiles_StudentNumber");
            e.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("UX_StudentProfiles_UserId");
            e.HasOne(x => x.Program).WithMany().HasForeignKey(x => x.ProgramId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SupervisorProfile>(e =>
        {
            e.ToTable("SupervisorProfiles");
            e.Property(x => x.FullName).HasMaxLength(160).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.ExpertiseSummary).HasMaxLength(1000).IsRequired();
            e.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("UX_SupervisorProfiles_UserId");
            e.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SupervisorPreference>(e =>
        {
            e.ToTable("SupervisorPreferences");
            e.Property(x => x.TopicNotes).HasMaxLength(500);
            e.HasIndex(x => new { x.CycleId, x.SupervisorProfileId, x.PreferenceRank }).IsUnique().HasDatabaseName("UX_SupervisorPreferences_Rank");
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.SupervisorProfile).WithMany().HasForeignKey(x => x.SupervisorProfileId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProjectCategory).WithMany().HasForeignKey(x => x.ProjectCategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProjectGroup>(e =>
        {
            e.ToTable("ProjectGroups");
            e.Property(x => x.GroupCode).HasMaxLength(40).IsRequired();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => new { x.CycleId, x.GroupCode }).IsUnique().HasDatabaseName("UX_ProjectGroups_CycleCode");
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.LeaderStudent).WithMany().HasForeignKey(x => x.LeaderStudentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<GroupMember>(e =>
        {
            e.ToTable("GroupMembers");
            // Filtered unique index enforcing FR-GRP-03 atomically (one Active group per student per cycle).
            e.HasIndex(x => new { x.CycleId, x.StudentId })
                .IsUnique()
                .HasFilter("[MembershipStatus] = 1")
                .HasDatabaseName("UX_GroupMembers_ActivePerCycle");
            e.HasIndex(x => x.GroupId).HasDatabaseName("IX_GroupMembers_GroupId");
            e.HasOne(x => x.Group).WithMany(g => g.Members).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<GroupInvitation>(e =>
        {
            e.ToTable("GroupInvitations");
            e.Property(x => x.Message).HasMaxLength(500);
            e.HasIndex(x => new { x.GroupId, x.StudentId, x.Status }).HasDatabaseName("IX_GroupInvitations_Lookup");
            e.HasOne(x => x.Group).WithMany(g => g.Invitations).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Project>(e =>
        {
            e.ToTable("Projects");
            e.Property(x => x.ProjectCode).HasMaxLength(40).IsRequired();
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Summary).HasMaxLength(2000).IsRequired();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => x.ProjectCode).IsUnique().HasDatabaseName("UX_Projects_ProjectCode");
            e.HasIndex(x => new { x.CycleId, x.Status }).HasDatabaseName("IX_Projects_CycleStatus");
            e.HasIndex(x => x.GroupId).IsUnique().HasDatabaseName("UX_Projects_GroupId");
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProposalVersion>(e =>
        {
            e.ToTable("ProposalVersions");
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Abstract).HasMaxLength(3000).IsRequired();
            e.Property(x => x.ProblemStatement).HasMaxLength(4000).IsRequired();
            e.Property(x => x.Objectives).HasMaxLength(4000).IsRequired();
            e.Property(x => x.Methodology).HasMaxLength(4000).IsRequired();
            e.Property(x => x.DeadlineOverrideReason).HasMaxLength(500);
            e.HasIndex(x => new { x.ProjectId, x.VersionNumber }).IsUnique().HasDatabaseName("UX_ProposalVersions_ProjectVersion");
            e.HasOne(x => x.Project).WithMany(p => p.ProposalVersions).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProposalReview>(e =>
        {
            e.ToTable("ProposalReviews");
            e.Property(x => x.Comments).HasMaxLength(2000).IsRequired();
            e.HasIndex(x => x.ProposalVersionId).HasDatabaseName("IX_ProposalReviews_VersionId");
            e.HasOne(x => x.ProposalVersion).WithMany(v => v.Reviews).HasForeignKey(x => x.ProposalVersionId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ChangeRequest>(e =>
        {
            e.ToTable("ChangeRequests");
            e.Property(x => x.Summary).HasMaxLength(250).IsRequired();
            e.Property(x => x.Details).HasMaxLength(2000).IsRequired();
            e.Property(x => x.DecisionComments).HasMaxLength(1000);
            e.HasIndex(x => new { x.ProjectId, x.Status }).HasDatabaseName("IX_ChangeRequests_ProjectStatus");
            e.HasOne(x => x.Project).WithMany(p => p.ChangeRequests).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SupervisorAllocation>(e =>
        {
            e.ToTable("SupervisorAllocations");
            e.Property(x => x.CapacityOverrideReason).HasMaxLength(500);
            e.Property(x => x.ChangeReason).HasMaxLength(500);
            e.Property(x => x.RowVersion).IsRowVersion();
            // Filtered unique index ensuring at most one active primary supervisor per project (SRS §7.2).
            e.HasIndex(x => x.ProjectId)
                .IsUnique()
                .HasFilter("[IsPrimary] = 1 AND [IsActive] = 1")
                .HasDatabaseName("UX_SupervisorAllocations_ActivePrimary");
            e.HasIndex(x => new { x.SupervisorProfileId, x.IsActive }).HasDatabaseName("IX_SupervisorAllocations_SupervisorActive");
            e.HasOne(x => x.Project).WithMany(p => p.SupervisorAllocations).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.SupervisorProfile).WithMany().HasForeignKey(x => x.SupervisorProfileId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<MilestoneTemplate>(e =>
        {
            e.ToTable("MilestoneTemplates");
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            e.Property(x => x.Weight).HasPrecision(5, 2);
            e.HasIndex(x => new { x.CycleId, x.SequenceOrder }).IsUnique().HasDatabaseName("UX_MilestoneTemplates_CycleOrder");
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProjectMilestone>(e =>
        {
            e.ToTable("ProjectMilestones");
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            e.Property(x => x.Weight).HasPrecision(5, 2);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => new { x.ProjectId, x.DueDateUtc }).HasDatabaseName("IX_ProjectMilestones_ProjectDue");
            e.HasOne(x => x.Project).WithMany(p => p.Milestones).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Template).WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProgressSubmission>(e =>
        {
            e.ToTable("ProgressSubmissions");
            e.Property(x => x.Notes).HasMaxLength(3000).IsRequired();
            e.Property(x => x.Feedback).HasMaxLength(2000);
            e.HasIndex(x => x.ProjectMilestoneId).HasDatabaseName("IX_ProgressSubmissions_MilestoneId");
            e.HasOne(x => x.ProjectMilestone).WithMany(m => m.Submissions).HasForeignKey(x => x.ProjectMilestoneId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Document>(e =>
        {
            e.ToTable("Documents", t =>
                t.HasCheckConstraint("CK_Documents_SingleSubContext", "[ProposalVersionId] IS NULL OR [ProgressSubmissionId] IS NULL"));
            e.Property(x => x.OriginalFileNameSanitized).HasMaxLength(200).IsRequired();
            e.Property(x => x.StorageKey).HasMaxLength(120).IsRequired();
            e.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
            e.Property(x => x.Sha256Checksum).HasMaxLength(64).IsRequired();
            e.HasIndex(x => x.StorageKey).IsUnique().HasDatabaseName("UX_Documents_StorageKey");
            e.HasIndex(x => x.ProjectId).HasDatabaseName("IX_Documents_ProjectId");
            e.HasOne(x => x.Project).WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProposalVersion).WithMany().HasForeignKey(x => x.ProposalVersionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProgressSubmission).WithMany().HasForeignKey(x => x.ProgressSubmissionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.PreviousDocument).WithMany().HasForeignKey(x => x.PreviousDocumentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<EvaluationEvent>(e =>
        {
            e.ToTable("EvaluationEvents");
            e.Property(x => x.Title).HasMaxLength(160).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => new { x.CycleId, x.Status }).HasDatabaseName("IX_EvaluationEvents_CycleStatus");
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<EvaluationPanel>(e =>
        {
            e.ToTable("EvaluationPanels");
            e.Property(x => x.RoleInPanel).HasMaxLength(60).IsRequired();
            e.HasIndex(x => new { x.EvaluationEventId, x.EvaluatorUserId }).IsUnique().HasDatabaseName("UX_EvaluationPanels_EventEvaluator");
            e.HasOne(x => x.EvaluationEvent).WithMany(ev => ev.PanelMembers).HasForeignKey(x => x.EvaluationEventId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<EvaluationAssignment>(e =>
        {
            e.ToTable("EvaluationAssignments");
            e.HasIndex(x => new { x.EvaluationEventId, x.ProjectId, x.EvaluatorUserId }).IsUnique().HasDatabaseName("UX_EvaluationAssignments_Unique");
            e.HasIndex(x => x.EvaluatorUserId).HasDatabaseName("IX_EvaluationAssignments_Evaluator");
            e.HasOne(x => x.EvaluationEvent).WithMany(ev => ev.Assignments).HasForeignKey(x => x.EvaluationEventId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Project).WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RubricCriterion>(e =>
        {
            e.ToTable("RubricCriteria");
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            e.Property(x => x.Guidance).HasMaxLength(1000);
            e.Property(x => x.MaxScore).HasPrecision(7, 2);
            e.Property(x => x.Weight).HasPrecision(5, 2);
            e.HasIndex(x => new { x.EvaluationEventId, x.SequenceOrder }).IsUnique().HasDatabaseName("UX_RubricCriteria_EventOrder");
            e.HasOne(x => x.EvaluationEvent).WithMany(ev => ev.Criteria).HasForeignKey(x => x.EvaluationEventId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<EvaluationScore>(e =>
        {
            e.ToTable("EvaluationScores");
            e.Property(x => x.Score).HasPrecision(7, 2);
            e.Property(x => x.Comments).HasMaxLength(2000);
            e.Property(x => x.ModerationComments).HasMaxLength(1000);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => new { x.EvaluationEventId, x.ProjectId, x.RubricCriterionId, x.EvaluatorUserId })
                .IsUnique()
                .HasDatabaseName("UX_EvaluationScores_Unique");
            e.HasOne(x => x.EvaluationEvent).WithMany().HasForeignKey(x => x.EvaluationEventId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Project).WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.RubricCriterion).WithMany().HasForeignKey(x => x.RubricCriterionId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Notification>(e =>
        {
            e.ToTable("Notifications");
            e.Property(x => x.Type).HasMaxLength(80).IsRequired();
            e.Property(x => x.Title).HasMaxLength(160).IsRequired();
            e.Property(x => x.Message).HasMaxLength(1000).IsRequired();
            e.Property(x => x.RelatedEntityType).HasMaxLength(80);
            e.HasIndex(x => new { x.RecipientUserId, x.ReadAtUtc, x.CreatedAtUtc }).HasDatabaseName("IX_Notifications_Recipient");
        });

        builder.Entity<Announcement>(e =>
        {
            e.ToTable("Announcements");
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Body).HasMaxLength(4000).IsRequired();
            e.HasIndex(x => new { x.CycleId, x.PublishedAtUtc }).HasDatabaseName("IX_Announcements_CyclePublished");
            e.HasOne(x => x.Cycle).WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AuditLog>(e =>
        {
            e.ToTable("AuditLogs");
            e.Property(x => x.Action).HasMaxLength(120).IsRequired();
            e.Property(x => x.EntityType).HasMaxLength(80).IsRequired();
            e.Property(x => x.EntityId).HasMaxLength(120).IsRequired();
            e.Property(x => x.CorrelationId).HasMaxLength(120).IsRequired();
            e.Property(x => x.SafeChangeSummary).HasMaxLength(1000).IsRequired();
            e.HasIndex(x => x.OccurredAtUtc).HasDatabaseName("IX_AuditLogs_OccurredAtUtc");
            e.HasIndex(x => new { x.EntityType, x.EntityId }).HasDatabaseName("IX_AuditLogs_Entity");
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditAndImmutabilityRules();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAuditAndImmutabilityRules();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditAndImmutabilityRules()
    {
        var now = clock?.UtcNow ?? DateTimeOffset.UtcNow;
        var actorId = currentUser?.UserId;

        foreach (var entry in ChangeTracker.Entries<AuditLog>())
        {
            if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                throw new InvalidOperationException("AuditLog entries are immutable and cannot be modified or deleted.");
            }
        }

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = entry.Entity.CreatedAtUtc == default ? now : entry.Entity.CreatedAtUtc;
                entry.Entity.CreatedBy ??= actorId;
                entry.Entity.UpdatedAtUtc = now;
                entry.Entity.UpdatedBy ??= actorId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = now;
                entry.Entity.UpdatedBy = actorId;
            }
        }
    }
}
