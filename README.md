# ProMent — University FYP & Project Management System

A role-based academic web application for managing the full undergraduate Final Year Project lifecycle — from academic cycle setup and student groups through proposal versioning, supervisor allocation, milestones, secure document management, rubric-based evaluation, and reporting.

> **Portfolio / Demo Notice:** This project uses **synthetic/demo data only**. Do not commit or deploy real student records, grades, credentials, or confidential university materials.

## Status

**Current phase:** **v1.0.0 Complete (Phases 1–7)** — full backend API (30 entities, EF Core migrations, Identity cookie + CSRF auth, 6 roles, proposals, allocation, milestones, secure documents, evaluations, notifications, CSV reports, audit logs), connected React + TypeScript UI, Docker Compose, and SQL Server 2022 CI pipeline.  
See the full [System Development Specification (v1.1)](docs/requirements/srs.md), [Architecture Overview](docs/architecture/overview.md), [Database Guide](docs/database/README.md), [API Guide](docs/api/README.md), and [User Guide](docs/user-guide/README.md).

## Planned Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Frontend** | React + TypeScript + Vite |
| **Backend API** | ASP.NET Core Web API (.NET 10 LTS, pinned via `global.json`) |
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
│   ├── Directory.Build.props
│   ├── .editorconfig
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
│       └── ci.yml
├── global.json
├── .nvmrc
├── .env.example
├── .gitignore
├── docker-compose.yml
├── CHANGELOG.md
├── CONTRIBUTING.md
├── LICENSE
└── README.md
```

## Documentation

- [System Development Specification (v1.1)](docs/requirements/srs.md)
- [Contributing Guidelines](CONTRIBUTING.md)
- [Changelog](CHANGELOG.md)

## Quick Start (Phase 1 Foundation)

1. Copy `.env.example` to `.env` and set a strong local-only `MSSQL_SA_PASSWORD`.
2. Run the full stack with Docker Compose:
   ```bash
   docker compose up --build
   ```
   - Frontend: `http://localhost:5173`
   - Backend API: `http://localhost:5080/api/v1/system/info`
   - Health checks: `http://localhost:5080/health/live` and `http://localhost:5080/health/ready`
3. Or run services and checks locally:
   ```bash
   # Backend (.NET 10 SDK)
   dotnet build backend/FypManagement.sln --configuration Release
   dotnet test backend/FypManagement.sln --configuration Release
   dotnet run --project backend/src/FypManagement.Api

   # Frontend (Node 22 LTS)
   cd frontend/fyp-management-ui
   npm ci
   npm run lint && npm run typecheck && npm run test && npm run build
   npm run dev
   ```

## Screenshots (Synthetic Demo Data)

| Sign In | Coordinator Dashboard |
| :---: | :---: |
| ![Sign In](docs/screenshots/01-login.png) | ![Dashboard](docs/screenshots/02-dashboard.png) |

| Projects & Groups | Project Detail |
| :---: | :---: |
| ![Projects & Groups](docs/screenshots/03-projects-groups.png) | ![Project Detail](docs/screenshots/04-project-detail.png) |

| Evaluations & Grading | Reports & Audit Trail |
| :---: | :---: |
| ![Evaluations](docs/screenshots/05-evaluations.png) | ![Reports & Audit](docs/screenshots/06-reports-audit.png) |

## Demo Credentials Policy

All future seed accounts and credentials will be synthetic and strictly for local/demo environments. Never reuse real institutional accounts or passwords.

## License

Released under the [MIT License](LICENSE).
