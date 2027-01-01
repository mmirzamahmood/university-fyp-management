using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypManagement.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AcademicSessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                StartDateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EndDateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AcademicSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Action = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                EntityType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                EntityId = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Outcome = table.Column<int>(type: "int", nullable: false),
                CorrelationId = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                SafeChangeSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Departments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Departments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RecipientUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                RelatedEntityType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                RelatedEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ReadAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DegreePrograms",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DegreePrograms", x => x.Id);
                table.ForeignKey(
                    name: "FK_DegreePrograms_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "FypCycles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                MinGroupSize = table.Column<int>(type: "int", nullable: false),
                MaxGroupSize = table.Column<int>(type: "int", nullable: false),
                ProposalOpenUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ProposalCloseUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                AllowRejectedResubmission = table.Column<bool>(type: "bit", nullable: false),
                AllowCoSupervision = table.Column<bool>(type: "bit", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FypCycles", x => x.Id);
                table.ForeignKey(
                    name: "FK_FypCycles_AcademicSessions_SessionId",
                    column: x => x.SessionId,
                    principalTable: "AcademicSessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FypCycles_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProjectCategories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectCategories", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectCategories_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SupervisorProfiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ExpertiseSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                MaxCapacity = table.Column<int>(type: "int", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupervisorProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_SupervisorProfiles_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoleClaims_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserClaims_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_UserLogins_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserRoles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_UserRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserRoles_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserTokens",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_UserTokens_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "StudentProfiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StudentNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ProgramId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Cohort = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                ContactPhone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StudentProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_StudentProfiles_DegreePrograms_ProgramId",
                    column: x => x.ProgramId,
                    principalTable: "DegreePrograms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Announcements",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Body = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                PublishedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PublishedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Announcements", x => x.Id);
                table.ForeignKey(
                    name: "FK_Announcements_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Announcements_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EvaluationEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                EventDateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                AggregationPolicy = table.Column<int>(type: "int", nullable: false),
                PublishedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PublishedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvaluationEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_EvaluationEvents_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MilestoneTemplates",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                DueDateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SequenceOrder = table.Column<int>(type: "int", nullable: false),
                Weight = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MilestoneTemplates", x => x.Id);
                table.ForeignKey(
                    name: "FK_MilestoneTemplates_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SupervisorPreferences",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SupervisorProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                TopicNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                PreferenceRank = table.Column<int>(type: "int", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupervisorPreferences", x => x.Id);
                table.ForeignKey(
                    name: "FK_SupervisorPreferences_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SupervisorPreferences_ProjectCategories_ProjectCategoryId",
                    column: x => x.ProjectCategoryId,
                    principalTable: "ProjectCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SupervisorPreferences_SupervisorProfiles_SupervisorProfileId",
                    column: x => x.SupervisorProfileId,
                    principalTable: "SupervisorProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProjectGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                LeaderStudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectGroups_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ProjectGroups_StudentProfiles_LeaderStudentId",
                    column: x => x.LeaderStudentId,
                    principalTable: "StudentProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EvaluationPanels",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluationEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluatorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleInPanel = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvaluationPanels", x => x.Id);
                table.ForeignKey(
                    name: "FK_EvaluationPanels_EvaluationEvents_EvaluationEventId",
                    column: x => x.EvaluationEventId,
                    principalTable: "EvaluationEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RubricCriteria",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluationEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                MaxScore = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                Weight = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                Guidance = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                SequenceOrder = table.Column<int>(type: "int", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RubricCriteria", x => x.Id);
                table.ForeignKey(
                    name: "FK_RubricCriteria_EvaluationEvents_EvaluationEventId",
                    column: x => x.EvaluationEventId,
                    principalTable: "EvaluationEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GroupInvitations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Direction = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                RespondedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupInvitations", x => x.Id);
                table.ForeignKey(
                    name: "FK_GroupInvitations_ProjectGroups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "ProjectGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GroupInvitations_StudentProfiles_StudentId",
                    column: x => x.StudentId,
                    principalTable: "StudentProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GroupMembers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MembershipStatus = table.Column<int>(type: "int", nullable: false),
                JoinedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LeftAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupMembers", x => x.Id);
                table.ForeignKey(
                    name: "FK_GroupMembers_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GroupMembers_ProjectGroups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "ProjectGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GroupMembers_StudentProfiles_StudentId",
                    column: x => x.StudentId,
                    principalTable: "StudentProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CycleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Summary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
                table.ForeignKey(
                    name: "FK_Projects_FypCycles_CycleId",
                    column: x => x.CycleId,
                    principalTable: "FypCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Projects_ProjectCategories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "ProjectCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Projects_ProjectGroups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "ProjectGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ChangeRequests",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RequestedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Summary = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ReviewedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DecisionComments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                DecisionAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChangeRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_ChangeRequests_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EvaluationAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluationEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluatorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssignedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssignedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvaluationAssignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_EvaluationAssignments_EvaluationEvents_EvaluationEventId",
                    column: x => x.EvaluationEventId,
                    principalTable: "EvaluationEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EvaluationAssignments_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EvaluationScores",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluationEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RubricCriterionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvaluatorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Score = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                Comments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ModerationStatus = table.Column<int>(type: "int", nullable: false),
                ModeratedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ModerationComments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                SubmittedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvaluationScores", x => x.Id);
                table.ForeignKey(
                    name: "FK_EvaluationScores_EvaluationEvents_EvaluationEventId",
                    column: x => x.EvaluationEventId,
                    principalTable: "EvaluationEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EvaluationScores_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EvaluationScores_RubricCriteria_RubricCriterionId",
                    column: x => x.RubricCriterionId,
                    principalTable: "RubricCriteria",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProjectMilestones",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                SequenceOrder = table.Column<int>(type: "int", nullable: false),
                Weight = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                DueDateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                SubmittedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectMilestones", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectMilestones_MilestoneTemplates_TemplateId",
                    column: x => x.TemplateId,
                    principalTable: "MilestoneTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ProjectMilestones_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProposalVersions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VersionNumber = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Abstract = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                ProblemStatement = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Objectives = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Methodology = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                IsDraft = table.Column<bool>(type: "bit", nullable: false),
                SubmittedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                SubmittedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeadlineOverrideReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProposalVersions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProposalVersions_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SupervisorAllocations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SupervisorProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                AssignedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssignedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                DeactivatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CapacityOverrideReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ChangeReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupervisorAllocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_SupervisorAllocations_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SupervisorAllocations_SupervisorProfiles_SupervisorProfileId",
                    column: x => x.SupervisorProfileId,
                    principalTable: "SupervisorProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProgressSubmissions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectMilestoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SubmittedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                SubmittedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ReviewStatus = table.Column<int>(type: "int", nullable: false),
                ReviewedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Feedback = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ReviewedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProgressSubmissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProgressSubmissions_ProjectMilestones_ProjectMilestoneId",
                    column: x => x.ProjectMilestoneId,
                    principalTable: "ProjectMilestones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProposalReviews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProposalVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ReviewerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Decision = table.Column<int>(type: "int", nullable: false),
                Comments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                DecisionAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProposalReviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProposalReviews_ProposalVersions_ProposalVersionId",
                    column: x => x.ProposalVersionId,
                    principalTable: "ProposalVersions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Documents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProposalVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ProgressSubmissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                PreviousDocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                VersionNumber = table.Column<int>(type: "int", nullable: false),
                OriginalFileNameSanitized = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                StorageKey = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                Sha256Checksum = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                UploadedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UploadedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Documents", x => x.Id);
                table.CheckConstraint("CK_Documents_SingleSubContext", "[ProposalVersionId] IS NULL OR [ProgressSubmissionId] IS NULL");
                table.ForeignKey(
                    name: "FK_Documents_Documents_PreviousDocumentId",
                    column: x => x.PreviousDocumentId,
                    principalTable: "Documents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Documents_ProgressSubmissions_ProgressSubmissionId",
                    column: x => x.ProgressSubmissionId,
                    principalTable: "ProgressSubmissions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Documents_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Documents_ProposalVersions_ProposalVersionId",
                    column: x => x.ProposalVersionId,
                    principalTable: "ProposalVersions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "UX_AcademicSessions_Name",
            table: "AcademicSessions",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Announcements_CyclePublished",
            table: "Announcements",
            columns: new[] { "CycleId", "PublishedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Announcements_DepartmentId",
            table: "Announcements",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_Entity",
            table: "AuditLogs",
            columns: new[] { "EntityType", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_OccurredAtUtc",
            table: "AuditLogs",
            column: "OccurredAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_ChangeRequests_ProjectStatus",
            table: "ChangeRequests",
            columns: new[] { "ProjectId", "Status" });

        migrationBuilder.CreateIndex(
            name: "UX_DegreePrograms_DeptCode",
            table: "DegreePrograms",
            columns: new[] { "DepartmentId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UX_Departments_Code",
            table: "Departments",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Documents_PreviousDocumentId",
            table: "Documents",
            column: "PreviousDocumentId");

        migrationBuilder.CreateIndex(
            name: "IX_Documents_ProgressSubmissionId",
            table: "Documents",
            column: "ProgressSubmissionId");

        migrationBuilder.CreateIndex(
            name: "IX_Documents_ProjectId",
            table: "Documents",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_Documents_ProposalVersionId",
            table: "Documents",
            column: "ProposalVersionId");

        migrationBuilder.CreateIndex(
            name: "UX_Documents_StorageKey",
            table: "Documents",
            column: "StorageKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvaluationAssignments_Evaluator",
            table: "EvaluationAssignments",
            column: "EvaluatorUserId");

        migrationBuilder.CreateIndex(
            name: "IX_EvaluationAssignments_ProjectId",
            table: "EvaluationAssignments",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "UX_EvaluationAssignments_Unique",
            table: "EvaluationAssignments",
            columns: new[] { "EvaluationEventId", "ProjectId", "EvaluatorUserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvaluationEvents_CycleStatus",
            table: "EvaluationEvents",
            columns: new[] { "CycleId", "Status" });

        migrationBuilder.CreateIndex(
            name: "UX_EvaluationPanels_EventEvaluator",
            table: "EvaluationPanels",
            columns: new[] { "EvaluationEventId", "EvaluatorUserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvaluationScores_ProjectId",
            table: "EvaluationScores",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_EvaluationScores_RubricCriterionId",
            table: "EvaluationScores",
            column: "RubricCriterionId");

        migrationBuilder.CreateIndex(
            name: "UX_EvaluationScores_Unique",
            table: "EvaluationScores",
            columns: new[] { "EvaluationEventId", "ProjectId", "RubricCriterionId", "EvaluatorUserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FypCycles_DepartmentId",
            table: "FypCycles",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "IX_FypCycles_SessionId",
            table: "FypCycles",
            column: "SessionId");

        migrationBuilder.CreateIndex(
            name: "IX_FypCycles_Status",
            table: "FypCycles",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "UX_FypCycles_Code",
            table: "FypCycles",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GroupInvitations_Lookup",
            table: "GroupInvitations",
            columns: new[] { "GroupId", "StudentId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_GroupInvitations_StudentId",
            table: "GroupInvitations",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupMembers_GroupId",
            table: "GroupMembers",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupMembers_StudentId",
            table: "GroupMembers",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "UX_GroupMembers_ActivePerCycle",
            table: "GroupMembers",
            columns: new[] { "CycleId", "StudentId" },
            unique: true,
            filter: "[MembershipStatus] = 1");

        migrationBuilder.CreateIndex(
            name: "UX_MilestoneTemplates_CycleOrder",
            table: "MilestoneTemplates",
            columns: new[] { "CycleId", "SequenceOrder" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_Recipient",
            table: "Notifications",
            columns: new[] { "RecipientUserId", "ReadAtUtc", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_ProgressSubmissions_MilestoneId",
            table: "ProgressSubmissions",
            column: "ProjectMilestoneId");

        migrationBuilder.CreateIndex(
            name: "UX_ProjectCategories_DeptName",
            table: "ProjectCategories",
            columns: new[] { "DepartmentId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProjectGroups_LeaderStudentId",
            table: "ProjectGroups",
            column: "LeaderStudentId");

        migrationBuilder.CreateIndex(
            name: "UX_ProjectGroups_CycleCode",
            table: "ProjectGroups",
            columns: new[] { "CycleId", "GroupCode" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProjectMilestones_ProjectDue",
            table: "ProjectMilestones",
            columns: new[] { "ProjectId", "DueDateUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_ProjectMilestones_TemplateId",
            table: "ProjectMilestones",
            column: "TemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_CategoryId",
            table: "Projects",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_CycleStatus",
            table: "Projects",
            columns: new[] { "CycleId", "Status" });

        migrationBuilder.CreateIndex(
            name: "UX_Projects_GroupId",
            table: "Projects",
            column: "GroupId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UX_Projects_ProjectCode",
            table: "Projects",
            column: "ProjectCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProposalReviews_VersionId",
            table: "ProposalReviews",
            column: "ProposalVersionId");

        migrationBuilder.CreateIndex(
            name: "UX_ProposalVersions_ProjectVersion",
            table: "ProposalVersions",
            columns: new[] { "ProjectId", "VersionNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RoleClaims_RoleId",
            table: "RoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "Roles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "UX_RubricCriteria_EventOrder",
            table: "RubricCriteria",
            columns: new[] { "EvaluationEventId", "SequenceOrder" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StudentProfiles_ProgramId",
            table: "StudentProfiles",
            column: "ProgramId");

        migrationBuilder.CreateIndex(
            name: "UX_StudentProfiles_StudentNumber",
            table: "StudentProfiles",
            column: "StudentNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UX_StudentProfiles_UserId",
            table: "StudentProfiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SupervisorAllocations_SupervisorActive",
            table: "SupervisorAllocations",
            columns: new[] { "SupervisorProfileId", "IsActive" });

        migrationBuilder.CreateIndex(
            name: "UX_SupervisorAllocations_ActivePrimary",
            table: "SupervisorAllocations",
            column: "ProjectId",
            unique: true,
            filter: "[IsPrimary] = 1 AND [IsActive] = 1");

        migrationBuilder.CreateIndex(
            name: "IX_SupervisorPreferences_ProjectCategoryId",
            table: "SupervisorPreferences",
            column: "ProjectCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_SupervisorPreferences_SupervisorProfileId",
            table: "SupervisorPreferences",
            column: "SupervisorProfileId");

        migrationBuilder.CreateIndex(
            name: "UX_SupervisorPreferences_Rank",
            table: "SupervisorPreferences",
            columns: new[] { "CycleId", "SupervisorProfileId", "PreferenceRank" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SupervisorProfiles_DepartmentId",
            table: "SupervisorProfiles",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "UX_SupervisorProfiles_UserId",
            table: "SupervisorProfiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserClaims_UserId",
            table: "UserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserLogins_UserId",
            table: "UserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserRoles_RoleId",
            table: "UserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "Users",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "Users",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Announcements");

        migrationBuilder.DropTable(
            name: "AuditLogs");

        migrationBuilder.DropTable(
            name: "ChangeRequests");

        migrationBuilder.DropTable(
            name: "Documents");

        migrationBuilder.DropTable(
            name: "EvaluationAssignments");

        migrationBuilder.DropTable(
            name: "EvaluationPanels");

        migrationBuilder.DropTable(
            name: "EvaluationScores");

        migrationBuilder.DropTable(
            name: "GroupInvitations");

        migrationBuilder.DropTable(
            name: "GroupMembers");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "ProposalReviews");

        migrationBuilder.DropTable(
            name: "RoleClaims");

        migrationBuilder.DropTable(
            name: "SupervisorAllocations");

        migrationBuilder.DropTable(
            name: "SupervisorPreferences");

        migrationBuilder.DropTable(
            name: "UserClaims");

        migrationBuilder.DropTable(
            name: "UserLogins");

        migrationBuilder.DropTable(
            name: "UserRoles");

        migrationBuilder.DropTable(
            name: "UserTokens");

        migrationBuilder.DropTable(
            name: "ProgressSubmissions");

        migrationBuilder.DropTable(
            name: "RubricCriteria");

        migrationBuilder.DropTable(
            name: "ProposalVersions");

        migrationBuilder.DropTable(
            name: "SupervisorProfiles");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "ProjectMilestones");

        migrationBuilder.DropTable(
            name: "EvaluationEvents");

        migrationBuilder.DropTable(
            name: "MilestoneTemplates");

        migrationBuilder.DropTable(
            name: "Projects");

        migrationBuilder.DropTable(
            name: "ProjectCategories");

        migrationBuilder.DropTable(
            name: "ProjectGroups");

        migrationBuilder.DropTable(
            name: "FypCycles");

        migrationBuilder.DropTable(
            name: "StudentProfiles");

        migrationBuilder.DropTable(
            name: "AcademicSessions");

        migrationBuilder.DropTable(
            name: "DegreePrograms");

        migrationBuilder.DropTable(
            name: "Departments");
    }
}
