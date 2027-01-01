using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;
using FypManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FypManagement.Infrastructure.Services;

/// <summary>
/// Idempotent synthetic demo data seeder for local development and automated testing (SRS v1.1 §10.3, Work Item 09).
/// Zero real student records or production credentials.
/// </summary>
public sealed class SeedDataService(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IConfiguration configuration,
    ILogger<SeedDataService> logger)
{
    public async Task SeedAsync(bool isDevelopmentOrTest, CancellationToken cancellationToken = default)
    {
        // Always ensure the 6 canonical roles exist.
        foreach (var role in SystemRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        var demoPassword = configuration["Seed:DemoPassword"];
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            if (!isDevelopmentOrTest)
            {
                logger.LogInformation("Skipping synthetic demo user seeding outside Development/Test (Seed:DemoPassword not set).");
                return;
            }

            demoPassword = "DemoPassword!2027";
        }

        if (await db.Departments.AnyAsync(d => d.Code == "CS", cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;

        var dept = new Department { Code = "CS", Name = "Department of Computer Science", IsActive = true };
        var bscs = new DegreeProgram { DepartmentId = dept.Id, Code = "BSCS", Name = "BS Computer Science", IsActive = true };
        var bsse = new DegreeProgram { DepartmentId = dept.Id, Code = "BSSE", Name = "BS Software Engineering", IsActive = true };

        var catAi = new ProjectCategory { DepartmentId = dept.Id, Name = "AI & Data Science", Description = "Applied ML, NLP, and analytics projects." };
        var catSys = new ProjectCategory { DepartmentId = dept.Id, Name = "Distributed Systems", Description = "Cloud, APIs, and scalable web architectures." };
        var catSec = new ProjectCategory { DepartmentId = dept.Id, Name = "Cybersecurity", Description = "AppSec, privacy, and threat detection." };

        var session = new AcademicSession
        {
            Name = "2026-2027",
            StartDateUtc = new DateTimeOffset(2026, 9, 1, 0, 0, 0, TimeSpan.Zero),
            EndDateUtc = new DateTimeOffset(2027, 6, 30, 0, 0, 0, TimeSpan.Zero),
            IsActive = true
        };

        var cycle = new FypCycle
        {
            SessionId = session.Id,
            DepartmentId = dept.Id,
            Code = "FYP-2026-CS",
            Name = "CS Capstone Cycle 2026–2027",
            MinGroupSize = 2,
            MaxGroupSize = 3,
            ProposalOpenUtc = now.AddDays(-30),
            ProposalCloseUtc = now.AddDays(60),
            AllowRejectedResubmission = true,
            AllowCoSupervision = true,
            Status = FypCycleStatus.Open
        };

        db.Departments.Add(dept);
        db.DegreePrograms.AddRange(bscs, bsse);
        db.ProjectCategories.AddRange(catAi, catSys, catSec);
        db.AcademicSessions.Add(session);
        db.FypCycles.Add(cycle);
        await db.SaveChangesAsync(cancellationToken);

        // Milestone Templates
        var m1 = new MilestoneTemplate { CycleId = cycle.Id, Name = "Proposal Defense", Description = "Present scope, problem statement, and methodology.", DueDateUtc = now.AddDays(14), SequenceOrder = 1, Weight = 20.00m };
        var m2 = new MilestoneTemplate { CycleId = cycle.Id, Name = "Architecture & Prototype", Description = "Demonstrate core architecture and working vertical slice.", DueDateUtc = now.AddDays(45), SequenceOrder = 2, Weight = 30.00m };
        var m3 = new MilestoneTemplate { CycleId = cycle.Id, Name = "Final Report & Defense", Description = "Submit final thesis, source repository, and panel defense.", DueDateUtc = now.AddDays(90), SequenceOrder = 3, Weight = 50.00m };
        db.MilestoneTemplates.AddRange(m1, m2, m3);

        // Synthetic Users (all 6 roles)
        var adminUser = await EnsureUserAsync("admin@fypms.demo", "Amina Tariq (Admin)", demoPassword, SystemRoles.SystemAdmin);
        var coordUser = await EnsureUserAsync("coordinator@fypms.demo", "Dr. Salman Qureshi", demoPassword, SystemRoles.FypCoordinator);
        _ = await EnsureUserAsync("hod@fypms.demo", "Prof. Nadia Farooq", demoPassword, SystemRoles.HodAdmin);
        var sup1User = await EnsureUserAsync("supervisor1@fypms.demo", "Dr. Bilal Ahmed", demoPassword, SystemRoles.Supervisor);
        var sup2User = await EnsureUserAsync("supervisor2@fypms.demo", "Dr. Hira Siddiqui", demoPassword, SystemRoles.Supervisor);
        var eval1User = await EnsureUserAsync("evaluator1@fypms.demo", "Dr. Usman Raza", demoPassword, SystemRoles.PanelEvaluator);
        var stu1User = await EnsureUserAsync("student1@fypms.demo", "Ali Hassan", demoPassword, SystemRoles.Student);
        var stu2User = await EnsureUserAsync("student2@fypms.demo", "Sara Mahmood", demoPassword, SystemRoles.Student);
        var stu3User = await EnsureUserAsync("student3@fypms.demo", "Zainab Khan", demoPassword, SystemRoles.Student);
        var stu4User = await EnsureUserAsync("student4@fypms.demo", "Omar Malik", demoPassword, SystemRoles.Student);

        var sp1 = new SupervisorProfile { UserId = sup1User.Id, DepartmentId = dept.Id, FullName = sup1User.FullName, Email = sup1User.Email!, ExpertiseSummary = "Distributed systems, cloud engineering, software architecture.", MaxCapacity = 3 };
        var sp2 = new SupervisorProfile { UserId = sup2User.Id, DepartmentId = dept.Id, FullName = sup2User.FullName, Email = sup2User.Email!, ExpertiseSummary = "Machine learning, NLP, and privacy-preserving analytics.", MaxCapacity = 2 };

        var st1 = new StudentProfile { UserId = stu1User.Id, StudentNumber = "CS-2023-001", FullName = stu1User.FullName, Email = stu1User.Email!, ProgramId = bscs.Id, Cohort = "Fall 2023" };
        var st2 = new StudentProfile { UserId = stu2User.Id, StudentNumber = "CS-2023-002", FullName = stu2User.FullName, Email = stu2User.Email!, ProgramId = bscs.Id, Cohort = "Fall 2023" };
        var st3 = new StudentProfile { UserId = stu3User.Id, StudentNumber = "SE-2023-011", FullName = stu3User.FullName, Email = stu3User.Email!, ProgramId = bsse.Id, Cohort = "Fall 2023" };
        var st4 = new StudentProfile { UserId = stu4User.Id, StudentNumber = "SE-2023-012", FullName = stu4User.FullName, Email = stu4User.Email!, ProgramId = bsse.Id, Cohort = "Fall 2023" };

        db.SupervisorProfiles.AddRange(sp1, sp2);
        db.StudentProfiles.AddRange(st1, st2, st3, st4);
        await db.SaveChangesAsync(cancellationToken);

        // Active demo Group 1 + Project + Proposal + Allocation + Milestones
        var g1 = new ProjectGroup { CycleId = cycle.Id, GroupCode = "GRP-2026-001", Name = "Campus Grid Team", LeaderStudentId = st1.Id, Status = GroupStatus.Approved };
        db.ProjectGroups.Add(g1);
        db.GroupMembers.AddRange(
            new GroupMember { GroupId = g1.Id, CycleId = cycle.Id, StudentId = st1.Id, MembershipStatus = GroupMembershipStatus.Active, JoinedAtUtc = now.AddDays(-20) },
            new GroupMember { GroupId = g1.Id, CycleId = cycle.Id, StudentId = st2.Id, MembershipStatus = GroupMembershipStatus.Active, JoinedAtUtc = now.AddDays(-19) });

        var p1 = new Project
        {
            GroupId = g1.Id,
            CycleId = cycle.Id,
            CategoryId = catSys.Id,
            ProjectCode = "FYP-2026-001",
            Title = "Smart Campus Timetable & Room Scheduler",
            Summary = "Constraint-aware scheduling platform optimizing room utilization and faculty conflict detection.",
            Status = ProjectStatus.Active
        };
        db.Projects.Add(p1);

        var pv1 = new ProposalVersion
        {
            ProjectId = p1.Id,
            VersionNumber = 1,
            Title = p1.Title,
            Abstract = "Automated university timetable generation using constraint satisfaction.",
            ProblemStatement = "Manual scheduling causes classroom conflicts and under-utilized labs.",
            Objectives = "Build web planner, constraint solver, and conflict notifications.",
            Methodology = "Iterative agile delivery with ASP.NET Core, React, and benchmark tests.",
            IsDraft = false,
            SubmittedAtUtc = now.AddDays(-15),
            SubmittedBy = stu1User.Id
        };
        db.ProposalVersions.Add(pv1);
        db.ProposalReviews.Add(new ProposalReview
        {
            ProposalVersionId = pv1.Id,
            ReviewerUserId = coordUser.Id,
            Decision = ProposalReviewDecision.Approved,
            Comments = "Clear scope and strong engineering plan. Approved to proceed.",
            DecisionAtUtc = now.AddDays(-12)
        });

        db.SupervisorAllocations.Add(new SupervisorAllocation
        {
            ProjectId = p1.Id,
            SupervisorProfileId = sp1.Id,
            IsPrimary = true,
            IsActive = true,
            AssignedBy = coordUser.Id,
            AssignedAtUtc = now.AddDays(-10)
        });

        db.ProjectMilestones.AddRange(
            new ProjectMilestone { ProjectId = p1.Id, TemplateId = m1.Id, Name = m1.Name, Description = m1.Description, SequenceOrder = 1, Weight = m1.Weight, DueDateUtc = m1.DueDateUtc, Status = MilestoneStatus.Approved, SubmittedAtUtc = now.AddDays(-8), CompletedAtUtc = now.AddDays(-6) },
            new ProjectMilestone { ProjectId = p1.Id, TemplateId = m2.Id, Name = m2.Name, Description = m2.Description, SequenceOrder = 2, Weight = m2.Weight, DueDateUtc = m2.DueDateUtc, Status = MilestoneStatus.InProgress },
            new ProjectMilestone { ProjectId = p1.Id, TemplateId = m3.Id, Name = m3.Name, Description = m3.Description, SequenceOrder = 3, Weight = m3.Weight, DueDateUtc = m3.DueDateUtc, Status = MilestoneStatus.NotStarted });

        // Evaluation Event + Rubric summing to 100.00 + Assignment
        var ev1 = new EvaluationEvent
        {
            CycleId = cycle.Id,
            Title = "Mid-Term Prototype Defense",
            Description = "Evaluates architecture soundness, working prototype, and technical clarity.",
            EventDateUtc = now.AddDays(40),
            Status = EvaluationEventStatus.Scheduled,
            AggregationPolicy = EvaluationAggregationPolicy.CriterionAverageWeighted
        };
        db.EvaluationEvents.Add(ev1);
        db.RubricCriteria.AddRange(
            new RubricCriterion { EvaluationEventId = ev1.Id, Name = "Problem Formulation", Description = "Clarity of requirements and objectives.", MaxScore = 20.00m, Weight = 20.00m, SequenceOrder = 1 },
            new RubricCriterion { EvaluationEventId = ev1.Id, Name = "System Architecture", Description = "Clean modular design and data integrity.", MaxScore = 30.00m, Weight = 30.00m, SequenceOrder = 2 },
            new RubricCriterion { EvaluationEventId = ev1.Id, Name = "Working Prototype", Description = "End-to-end functionality and demo quality.", MaxScore = 30.00m, Weight = 30.00m, SequenceOrder = 3 },
            new RubricCriterion { EvaluationEventId = ev1.Id, Name = "Presentation & Q&A", Description = "Clarity and technical defense.", MaxScore = 20.00m, Weight = 20.00m, SequenceOrder = 4 });
        db.EvaluationPanels.Add(new EvaluationPanel { EvaluationEventId = ev1.Id, EvaluatorUserId = eval1User.Id, RoleInPanel = "External Reviewer" });
        db.EvaluationAssignments.Add(new EvaluationAssignment { EvaluationEventId = ev1.Id, ProjectId = p1.Id, EvaluatorUserId = eval1User.Id, AssignedBy = coordUser.Id, AssignedAtUtc = now.AddDays(-5) });

        // Submitted Group 2 awaiting Coordinator review
        var g2 = new ProjectGroup { CycleId = cycle.Id, GroupCode = "GRP-2026-002", Name = "SecureVault Labs", LeaderStudentId = st3.Id, Status = GroupStatus.Submitted };
        db.ProjectGroups.Add(g2);
        db.GroupMembers.AddRange(
            new GroupMember { GroupId = g2.Id, CycleId = cycle.Id, StudentId = st3.Id, MembershipStatus = GroupMembershipStatus.Active, JoinedAtUtc = now.AddDays(-14) },
            new GroupMember { GroupId = g2.Id, CycleId = cycle.Id, StudentId = st4.Id, MembershipStatus = GroupMembershipStatus.Active, JoinedAtUtc = now.AddDays(-13) });

        var p2 = new Project
        {
            GroupId = g2.Id,
            CycleId = cycle.Id,
            CategoryId = catSec.Id,
            ProjectCode = "FYP-2026-002",
            Title = "Zero-Trust Lab Asset Access Gateway",
            Summary = "Role-based proxy gateway with short-lived session credentials for campus labs.",
            Status = ProjectStatus.ProposalSubmitted
        };
        db.Projects.Add(p2);
        db.ProposalVersions.Add(new ProposalVersion
        {
            ProjectId = p2.Id,
            VersionNumber = 1,
            Title = p2.Title,
            Abstract = "Secures campus lab hardware access with audited short-lived sessions.",
            ProblemStatement = "Shared lab passwords lack traceability and revocation.",
            Objectives = "Implement identity gateway, audit logging, and revocation dashboard.",
            Methodology = "Threat modeling, prototype proxy, and automated security tests.",
            IsDraft = false,
            SubmittedAtUtc = now.AddDays(-2),
            SubmittedBy = stu3User.Id
        });

        db.Announcements.Add(new Announcement
        {
            CycleId = cycle.Id,
            DepartmentId = dept.Id,
            Title = "Welcome to CS Capstone Cycle 2026–2027",
            Body = "This is a synthetic demo environment. Please ensure all proposal drafts are finalized before the cycle window closes.",
            PublishedBy = coordUser.Id,
            PublishedAtUtc = now.AddDays(-1)
        });

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = adminUser.Id,
            Action = "system.seed_completed",
            EntityType = "FypCycle",
            EntityId = cycle.Id.ToString(),
            Outcome = AuditOutcome.Succeeded,
            CorrelationId = "seed-init",
            SafeChangeSummary = "Seeded synthetic FYP-2026-CS demo data across all 6 roles.",
            OccurredAtUtc = now
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<ApplicationUser> EnsureUserAsync(string email, string fullName, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            NormalizedUserName = email.ToUpperInvariant(),
            EmailConfirmed = true,
            FullName = fullName,
            IsActive = true,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to seed synthetic user '{email}': {string.Join("; ", result.Errors.Select(e => e.Description))}");
        }

        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
