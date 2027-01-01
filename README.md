# University FYP & Project Management System (FYPMS)

A role-based academic web application for managing the full undergraduate Final Year Project lifecycle — from academic cycle setup and student groups through proposal versioning, supervisor allocation, milestones, secure document management, rubric-based evaluation, and reporting.

> **Portfolio / Demo Notice:** This project uses **synthetic/demo data only**. Do not commit or deploy real student records, grades, credentials, or confidential university materials.

## Status

**Current phase:** Phase 0/1 — Specification baseline (`v1.1`) and repository foundation.  
See the full [System Development Specification (v1.1)](docs/requirements/srs.md).

## Planned Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Frontend** | React + TypeScript + Vite |
| **Backend API** | ASP.NET Core Web API (pinned LTS) |
| **Architecture** | Modular monolith with Clean Architecture layering |
| **Data** | EF Core + SQL Server |
| **Auth** | ASP.NET Core Identity (`HttpOnly` + `Secure` + `SameSite=Lax` cookies + CSRF protection) |
| **Testing** | xUnit, WebApplicationFactory, Vitest + React Testing Library, Playwright |
| **CI/CD** | GitHub Actions, Docker |

## Core Roles

- **Student** — manage profile, groups/invitations, proposal drafts, milestones, and submissions (own group only)
- **Supervisor** — expertise profile, optional preferences, review assigned projects and milestones
- **FYP Coordinator** — configure cycles/rubrics, review proposals, allocate supervisors and evaluation panels
- **HOD / Department Admin** — department oversight, approved overrides, consolidated reporting
- **Panel Evaluator** — score assigned projects against configured rubrics
- **System Administrator** — account lifecycle, role assignments, and platform configuration (no unilateral academic decisions)

## Repository Structure

```text
university-fyp-management/
├── backend/
│   ├── FypManagement.sln
│   ├── src/
│   │   ├── FypManagement.Api/
│   │   ├── FypManagement.Application/
│   │   ├── FypManagement.Domain/
│   │   └── FypManagement.Infrastructure/
│   └── tests/
│       ├── FypManagement.UnitTests/
│       └── FypManagement.IntegrationTests/
├── frontend/
│   └── fyp-management-ui/
├── database/
│   ├── scripts/
│   └── seed/
├── docs/
│   ├── requirements/
│   ├── architecture/
│   ├── database/
│   ├── api/
│   ├── screenshots/
│   └── user-guide/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   ├── pull_request_template.md
│   └── workflows/
├── .env.example
├── .gitignore
├── CHANGELOG.md
├── CONTRIBUTING.md
├── LICENSE
└── README.md
```

## Documentation

- [System Development Specification (v1.1)](docs/requirements/srs.md)
- [Contributing Guidelines](CONTRIBUTING.md)
- [Changelog](CHANGELOG.md)

## Quick Start (Coming in Phase 1)

1. Copy `.env.example` to `.env` and fill in local-only placeholder values.
2. Start local services once `docker-compose.yml`, `backend/`, and `frontend/` are scaffolded.
3. Seed synthetic demo data (documented under `database/seed/`).

## Demo Credentials Policy

All future seed accounts and credentials will be synthetic and strictly for local/demo environments. Never reuse real institutional accounts or passwords.

## License

Released under the [MIT License](LICENSE).
