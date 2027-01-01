IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [AcademicSessions] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [StartDateUtc] datetimeoffset NOT NULL,
        [EndDateUtc] datetimeoffset NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_AcademicSessions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] uniqueidentifier NOT NULL,
        [ActorUserId] uniqueidentifier NULL,
        [Action] nvarchar(120) NOT NULL,
        [EntityType] nvarchar(80) NOT NULL,
        [EntityId] nvarchar(120) NOT NULL,
        [Outcome] int NOT NULL,
        [CorrelationId] nvarchar(120) NOT NULL,
        [SafeChangeSummary] nvarchar(1000) NOT NULL,
        [OccurredAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Departments] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] uniqueidentifier NOT NULL,
        [RecipientUserId] uniqueidentifier NOT NULL,
        [Type] nvarchar(80) NOT NULL,
        [Title] nvarchar(160) NOT NULL,
        [Message] nvarchar(1000) NOT NULL,
        [RelatedEntityType] nvarchar(80) NULL,
        [RelatedEntityId] uniqueidentifier NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [ReadAtUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(160) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [DegreePrograms] (
        [Id] uniqueidentifier NOT NULL,
        [DepartmentId] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_DegreePrograms] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DegreePrograms_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [FypCycles] (
        [Id] uniqueidentifier NOT NULL,
        [SessionId] uniqueidentifier NOT NULL,
        [DepartmentId] uniqueidentifier NOT NULL,
        [Code] nvarchar(40) NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [MinGroupSize] int NOT NULL,
        [MaxGroupSize] int NOT NULL,
        [ProposalOpenUtc] datetimeoffset NOT NULL,
        [ProposalCloseUtc] datetimeoffset NOT NULL,
        [AllowRejectedResubmission] bit NOT NULL,
        [AllowCoSupervision] bit NOT NULL,
        [Status] int NOT NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_FypCycles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FypCycles_AcademicSessions_SessionId] FOREIGN KEY ([SessionId]) REFERENCES [AcademicSessions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_FypCycles_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ProjectCategories] (
        [Id] uniqueidentifier NOT NULL,
        [DepartmentId] uniqueidentifier NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [Description] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ProjectCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProjectCategories_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [SupervisorProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [DepartmentId] uniqueidentifier NOT NULL,
        [FullName] nvarchar(160) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [ExpertiseSummary] nvarchar(1000) NOT NULL,
        [MaxCapacity] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_SupervisorProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupervisorProfiles_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [UserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [UserTokens] (
        [UserId] uniqueidentifier NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [StudentProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [StudentNumber] nvarchar(40) NOT NULL,
        [FullName] nvarchar(160) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [ProgramId] uniqueidentifier NOT NULL,
        [Cohort] nvarchar(40) NOT NULL,
        [ContactPhone] nvarchar(40) NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_StudentProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_StudentProfiles_DegreePrograms_ProgramId] FOREIGN KEY ([ProgramId]) REFERENCES [DegreePrograms] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Announcements] (
        [Id] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NULL,
        [DepartmentId] uniqueidentifier NULL,
        [Title] nvarchar(200) NOT NULL,
        [Body] nvarchar(4000) NOT NULL,
        [PublishedBy] uniqueidentifier NOT NULL,
        [PublishedAtUtc] datetimeoffset NOT NULL,
        [ExpiresAtUtc] datetimeoffset NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_Announcements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Announcements_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Announcements_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [EvaluationEvents] (
        [Id] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NOT NULL,
        [Title] nvarchar(160) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [EventDateUtc] datetimeoffset NOT NULL,
        [Status] int NOT NULL,
        [AggregationPolicy] int NOT NULL,
        [PublishedAtUtc] datetimeoffset NULL,
        [PublishedBy] uniqueidentifier NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluationEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluationEvents_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [MilestoneTemplates] (
        [Id] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [DueDateUtc] datetimeoffset NOT NULL,
        [SequenceOrder] int NOT NULL,
        [Weight] decimal(5,2) NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_MilestoneTemplates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MilestoneTemplates_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [SupervisorPreferences] (
        [Id] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NOT NULL,
        [SupervisorProfileId] uniqueidentifier NOT NULL,
        [ProjectCategoryId] uniqueidentifier NULL,
        [TopicNotes] nvarchar(500) NULL,
        [PreferenceRank] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_SupervisorPreferences] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupervisorPreferences_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupervisorPreferences_ProjectCategories_ProjectCategoryId] FOREIGN KEY ([ProjectCategoryId]) REFERENCES [ProjectCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupervisorPreferences_SupervisorProfiles_SupervisorProfileId] FOREIGN KEY ([SupervisorProfileId]) REFERENCES [SupervisorProfiles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ProjectGroups] (
        [Id] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NOT NULL,
        [GroupCode] nvarchar(40) NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [LeaderStudentId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ProjectGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProjectGroups_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProjectGroups_StudentProfiles_LeaderStudentId] FOREIGN KEY ([LeaderStudentId]) REFERENCES [StudentProfiles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [EvaluationPanels] (
        [Id] uniqueidentifier NOT NULL,
        [EvaluationEventId] uniqueidentifier NOT NULL,
        [EvaluatorUserId] uniqueidentifier NOT NULL,
        [RoleInPanel] nvarchar(60) NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluationPanels] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluationPanels_EvaluationEvents_EvaluationEventId] FOREIGN KEY ([EvaluationEventId]) REFERENCES [EvaluationEvents] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [RubricCriteria] (
        [Id] uniqueidentifier NOT NULL,
        [EvaluationEventId] uniqueidentifier NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [MaxScore] decimal(7,2) NOT NULL,
        [Weight] decimal(5,2) NOT NULL,
        [Guidance] nvarchar(1000) NULL,
        [SequenceOrder] int NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_RubricCriteria] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RubricCriteria_EvaluationEvents_EvaluationEventId] FOREIGN KEY ([EvaluationEventId]) REFERENCES [EvaluationEvents] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [GroupInvitations] (
        [Id] uniqueidentifier NOT NULL,
        [GroupId] uniqueidentifier NOT NULL,
        [StudentId] uniqueidentifier NOT NULL,
        [Direction] int NOT NULL,
        [Status] int NOT NULL,
        [Message] nvarchar(500) NULL,
        [ExpiresAtUtc] datetimeoffset NOT NULL,
        [RespondedAtUtc] datetimeoffset NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_GroupInvitations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GroupInvitations_ProjectGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [ProjectGroups] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_GroupInvitations_StudentProfiles_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [StudentProfiles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [GroupMembers] (
        [Id] uniqueidentifier NOT NULL,
        [GroupId] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NOT NULL,
        [StudentId] uniqueidentifier NOT NULL,
        [MembershipStatus] int NOT NULL,
        [JoinedAtUtc] datetimeoffset NOT NULL,
        [LeftAtUtc] datetimeoffset NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_GroupMembers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GroupMembers_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_GroupMembers_ProjectGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [ProjectGroups] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_GroupMembers_StudentProfiles_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [StudentProfiles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Projects] (
        [Id] uniqueidentifier NOT NULL,
        [GroupId] uniqueidentifier NOT NULL,
        [CycleId] uniqueidentifier NOT NULL,
        [CategoryId] uniqueidentifier NOT NULL,
        [ProjectCode] nvarchar(40) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Summary] nvarchar(2000) NOT NULL,
        [Status] int NOT NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_Projects] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Projects_FypCycles_CycleId] FOREIGN KEY ([CycleId]) REFERENCES [FypCycles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Projects_ProjectCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ProjectCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Projects_ProjectGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [ProjectGroups] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ChangeRequests] (
        [Id] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [RequestedBy] uniqueidentifier NOT NULL,
        [Summary] nvarchar(250) NOT NULL,
        [Details] nvarchar(2000) NOT NULL,
        [Status] int NOT NULL,
        [ReviewedBy] uniqueidentifier NULL,
        [DecisionComments] nvarchar(1000) NULL,
        [DecisionAtUtc] datetimeoffset NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ChangeRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ChangeRequests_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [EvaluationAssignments] (
        [Id] uniqueidentifier NOT NULL,
        [EvaluationEventId] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [EvaluatorUserId] uniqueidentifier NOT NULL,
        [AssignedBy] uniqueidentifier NOT NULL,
        [AssignedAtUtc] datetimeoffset NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluationAssignments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluationAssignments_EvaluationEvents_EvaluationEventId] FOREIGN KEY ([EvaluationEventId]) REFERENCES [EvaluationEvents] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EvaluationAssignments_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [EvaluationScores] (
        [Id] uniqueidentifier NOT NULL,
        [EvaluationEventId] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [RubricCriterionId] uniqueidentifier NOT NULL,
        [EvaluatorUserId] uniqueidentifier NOT NULL,
        [Score] decimal(7,2) NOT NULL,
        [Comments] nvarchar(2000) NULL,
        [ModerationStatus] int NOT NULL,
        [ModeratedBy] uniqueidentifier NULL,
        [ModerationComments] nvarchar(1000) NULL,
        [SubmittedAtUtc] datetimeoffset NOT NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluationScores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluationScores_EvaluationEvents_EvaluationEventId] FOREIGN KEY ([EvaluationEventId]) REFERENCES [EvaluationEvents] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EvaluationScores_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EvaluationScores_RubricCriteria_RubricCriterionId] FOREIGN KEY ([RubricCriterionId]) REFERENCES [RubricCriteria] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ProjectMilestones] (
        [Id] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [TemplateId] uniqueidentifier NULL,
        [Name] nvarchar(160) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [SequenceOrder] int NOT NULL,
        [Weight] decimal(5,2) NOT NULL,
        [Status] int NOT NULL,
        [DueDateUtc] datetimeoffset NOT NULL,
        [SubmittedAtUtc] datetimeoffset NULL,
        [CompletedAtUtc] datetimeoffset NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ProjectMilestones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProjectMilestones_MilestoneTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [MilestoneTemplates] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProjectMilestones_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ProposalVersions] (
        [Id] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [VersionNumber] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Abstract] nvarchar(3000) NOT NULL,
        [ProblemStatement] nvarchar(4000) NOT NULL,
        [Objectives] nvarchar(4000) NOT NULL,
        [Methodology] nvarchar(4000) NOT NULL,
        [IsDraft] bit NOT NULL,
        [SubmittedAtUtc] datetimeoffset NULL,
        [SubmittedBy] uniqueidentifier NULL,
        [DeadlineOverrideReason] nvarchar(500) NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ProposalVersions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProposalVersions_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [SupervisorAllocations] (
        [Id] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [SupervisorProfileId] uniqueidentifier NOT NULL,
        [IsPrimary] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [AssignedBy] uniqueidentifier NOT NULL,
        [AssignedAtUtc] datetimeoffset NOT NULL,
        [DeactivatedAtUtc] datetimeoffset NULL,
        [CapacityOverrideReason] nvarchar(500) NULL,
        [ChangeReason] nvarchar(500) NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_SupervisorAllocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupervisorAllocations_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SupervisorAllocations_SupervisorProfiles_SupervisorProfileId] FOREIGN KEY ([SupervisorProfileId]) REFERENCES [SupervisorProfiles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ProgressSubmissions] (
        [Id] uniqueidentifier NOT NULL,
        [ProjectMilestoneId] uniqueidentifier NOT NULL,
        [SubmittedBy] uniqueidentifier NOT NULL,
        [Notes] nvarchar(3000) NOT NULL,
        [SubmittedAtUtc] datetimeoffset NOT NULL,
        [ReviewStatus] int NOT NULL,
        [ReviewedBy] uniqueidentifier NULL,
        [Feedback] nvarchar(2000) NULL,
        [ReviewedAtUtc] datetimeoffset NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ProgressSubmissions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProgressSubmissions_ProjectMilestones_ProjectMilestoneId] FOREIGN KEY ([ProjectMilestoneId]) REFERENCES [ProjectMilestones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [ProposalReviews] (
        [Id] uniqueidentifier NOT NULL,
        [ProposalVersionId] uniqueidentifier NOT NULL,
        [ReviewerUserId] uniqueidentifier NOT NULL,
        [Decision] int NOT NULL,
        [Comments] nvarchar(2000) NOT NULL,
        [DecisionAtUtc] datetimeoffset NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_ProposalReviews] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProposalReviews_ProposalVersions_ProposalVersionId] FOREIGN KEY ([ProposalVersionId]) REFERENCES [ProposalVersions] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE TABLE [Documents] (
        [Id] uniqueidentifier NOT NULL,
        [ProjectId] uniqueidentifier NOT NULL,
        [ProposalVersionId] uniqueidentifier NULL,
        [ProgressSubmissionId] uniqueidentifier NULL,
        [PreviousDocumentId] uniqueidentifier NULL,
        [VersionNumber] int NOT NULL,
        [OriginalFileNameSanitized] nvarchar(200) NOT NULL,
        [StorageKey] nvarchar(120) NOT NULL,
        [ContentType] nvarchar(120) NOT NULL,
        [SizeBytes] bigint NOT NULL,
        [Sha256Checksum] nvarchar(64) NOT NULL,
        [UploadedBy] uniqueidentifier NOT NULL,
        [UploadedAtUtc] datetimeoffset NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [CreatedBy] uniqueidentifier NULL,
        [UpdatedAtUtc] datetimeoffset NULL,
        [UpdatedBy] uniqueidentifier NULL,
        CONSTRAINT [PK_Documents] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Documents_SingleSubContext] CHECK ([ProposalVersionId] IS NULL OR [ProgressSubmissionId] IS NULL),
        CONSTRAINT [FK_Documents_Documents_PreviousDocumentId] FOREIGN KEY ([PreviousDocumentId]) REFERENCES [Documents] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_ProgressSubmissions_ProgressSubmissionId] FOREIGN KEY ([ProgressSubmissionId]) REFERENCES [ProgressSubmissions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_ProposalVersions_ProposalVersionId] FOREIGN KEY ([ProposalVersionId]) REFERENCES [ProposalVersions] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_AcademicSessions_Name] ON [AcademicSessions] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Announcements_CyclePublished] ON [Announcements] ([CycleId], [PublishedAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Announcements_DepartmentId] ON [Announcements] ([DepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Entity] ON [AuditLogs] ([EntityType], [EntityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_OccurredAtUtc] ON [AuditLogs] ([OccurredAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChangeRequests_ProjectStatus] ON [ChangeRequests] ([ProjectId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_DegreePrograms_DeptCode] ON [DegreePrograms] ([DepartmentId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_Departments_Code] ON [Departments] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_PreviousDocumentId] ON [Documents] ([PreviousDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_ProgressSubmissionId] ON [Documents] ([ProgressSubmissionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_ProjectId] ON [Documents] ([ProjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_ProposalVersionId] ON [Documents] ([ProposalVersionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_Documents_StorageKey] ON [Documents] ([StorageKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EvaluationAssignments_Evaluator] ON [EvaluationAssignments] ([EvaluatorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EvaluationAssignments_ProjectId] ON [EvaluationAssignments] ([ProjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_EvaluationAssignments_Unique] ON [EvaluationAssignments] ([EvaluationEventId], [ProjectId], [EvaluatorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EvaluationEvents_CycleStatus] ON [EvaluationEvents] ([CycleId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_EvaluationPanels_EventEvaluator] ON [EvaluationPanels] ([EvaluationEventId], [EvaluatorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EvaluationScores_ProjectId] ON [EvaluationScores] ([ProjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EvaluationScores_RubricCriterionId] ON [EvaluationScores] ([RubricCriterionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_EvaluationScores_Unique] ON [EvaluationScores] ([EvaluationEventId], [ProjectId], [RubricCriterionId], [EvaluatorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FypCycles_DepartmentId] ON [FypCycles] ([DepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FypCycles_SessionId] ON [FypCycles] ([SessionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FypCycles_Status] ON [FypCycles] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_FypCycles_Code] ON [FypCycles] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GroupInvitations_Lookup] ON [GroupInvitations] ([GroupId], [StudentId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GroupInvitations_StudentId] ON [GroupInvitations] ([StudentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GroupMembers_GroupId] ON [GroupMembers] ([GroupId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GroupMembers_StudentId] ON [GroupMembers] ([StudentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_GroupMembers_ActivePerCycle] ON [GroupMembers] ([CycleId], [StudentId]) WHERE [MembershipStatus] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_MilestoneTemplates_CycleOrder] ON [MilestoneTemplates] ([CycleId], [SequenceOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_Recipient] ON [Notifications] ([RecipientUserId], [ReadAtUtc], [CreatedAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProgressSubmissions_MilestoneId] ON [ProgressSubmissions] ([ProjectMilestoneId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_ProjectCategories_DeptName] ON [ProjectCategories] ([DepartmentId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProjectGroups_LeaderStudentId] ON [ProjectGroups] ([LeaderStudentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_ProjectGroups_CycleCode] ON [ProjectGroups] ([CycleId], [GroupCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProjectMilestones_ProjectDue] ON [ProjectMilestones] ([ProjectId], [DueDateUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProjectMilestones_TemplateId] ON [ProjectMilestones] ([TemplateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Projects_CategoryId] ON [Projects] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Projects_CycleStatus] ON [Projects] ([CycleId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_Projects_GroupId] ON [Projects] ([GroupId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_Projects_ProjectCode] ON [Projects] ([ProjectCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProposalReviews_VersionId] ON [ProposalReviews] ([ProposalVersionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_ProposalVersions_ProjectVersion] ON [ProposalVersions] ([ProjectId], [VersionNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_RubricCriteria_EventOrder] ON [RubricCriteria] ([EvaluationEventId], [SequenceOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StudentProfiles_ProgramId] ON [StudentProfiles] ([ProgramId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_StudentProfiles_StudentNumber] ON [StudentProfiles] ([StudentNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_StudentProfiles_UserId] ON [StudentProfiles] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SupervisorAllocations_SupervisorActive] ON [SupervisorAllocations] ([SupervisorProfileId], [IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_SupervisorAllocations_ActivePrimary] ON [SupervisorAllocations] ([ProjectId]) WHERE [IsPrimary] = 1 AND [IsActive] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SupervisorPreferences_ProjectCategoryId] ON [SupervisorPreferences] ([ProjectCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SupervisorPreferences_SupervisorProfileId] ON [SupervisorPreferences] ([SupervisorProfileId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_SupervisorPreferences_Rank] ON [SupervisorPreferences] ([CycleId], [SupervisorProfileId], [PreferenceRank]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SupervisorProfiles_DepartmentId] ON [SupervisorProfiles] ([DepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_SupervisorProfiles_UserId] ON [SupervisorProfiles] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [UserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [UserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20270101085802_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20270101085802_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

