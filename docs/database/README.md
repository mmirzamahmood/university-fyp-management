# Database Guide

## Migrations & Idempotent Script

- EF Core migrations live under `backend/src/FypManagement.Infrastructure/Persistence/Migrations/`.
- Reviewed idempotent SQL script: `database/scripts/001_initial_schema.sql`.
- Apply automatically in local development / Docker Compose via `Database__AutoMigrateAndSeed=true`.

## Key Integrity Guarantees (SRS v1.1 §7.3)

- Filtered unique index `UX_GroupMembers_ActivePerCycle` on `GroupMembers (CycleId, StudentId) WHERE [MembershipStatus] = 1` enforces one active group per student per cycle atomically.
- Filtered unique index `UX_SupervisorAllocations_ActivePrimary` enforces at most one active primary supervisor per project.
- `CK_Documents_SingleSubContext` check constraint ensures a document links to either `ProposalVersionId` or `ProgressSubmissionId`, never both.
- `RowVersion` (`rowversion`) protects mutable aggregate roots (`FypCycle`, `ProjectGroup`, `Project`, `SupervisorAllocation`, `ProjectMilestone`, `EvaluationEvent`, `EvaluationScore`).
- `AuditLogs` is immutable (updates and deletes rejected in `ApplicationDbContext`).
