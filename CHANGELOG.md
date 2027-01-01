# Changelog

All notable changes to this project will be documented in this file.

## [1.0.0] - 2027-01-01
### Added
- **Phases 2–4 (MVP):** EF Core + SQL Server `ApplicationDbContext` covering all 30 SRS v1.1 entities, `InitialCreate` migration and idempotent SQL script (`database/scripts/001_initial_schema.sql`), ASP.NET Core Identity cookie + CSRF authentication, 6 roles with separation-of-duties enforcement, academic configuration APIs, synthetic demo seed (`SeedDataService`), groups/invitations with atomic cycle uniqueness index, versioned proposal lifecycle with reviews and change requests, supervisor allocation with soft capacity warnings and history, milestone templates/instantiation/progress review loop, and immutable `AuditLog`.
- **Phases 5–6:** Secure private document upload/download with extension/MIME/size/magic-byte validation and version lineage, evaluation events/panels/assignments/rubrics (decimal precision, sum=100 validation)/moderation/confirmed publication, notifications, announcements, role-aware dashboard summary, project search, injection-safe CSV reports, and scoped audit viewer.
- **Frontend & Docs:** Connected React 19 + TypeScript + Vite SPA workspaces (`Dashboard`, `Login`, `Projects & Groups`, `Project Detail`, `Evaluations`, `Reports & Audit`, `Administration`), architecture/database/API/user-guide docs, and real SQL Server 2022 CI integration tests.

## [0.1.0-foundation] - 2027-01-01
### Added
- Phase 1 foundation (PR #1): `backend/FypManagement.sln`, `frontend/fyp-management-ui/`, `docker-compose.yml`, `global.json`, `.nvmrc`, and `.github/workflows/ci.yml`.
