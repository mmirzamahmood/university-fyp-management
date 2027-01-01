# University FYP & Project Management System (FYPMS)

**System Development Specification**
*Software Requirements Specification • Solution Architecture • Data Design • Delivery Plan*

| Document Information | Details |
| :--- | :--- |
| **Document version** | 1.1 – Cleaned baseline (reconciled from v1.0) |
| **Date** | 1 January 2027 |
| **Previous baseline** | 1.0 – 27 December 2026 |
| **Project type** | Portfolio-grade academic management web application |
| **Proposed stack** | ASP.NET Core Web API (pinned LTS), React + TypeScript + Vite, SQL Server (EF Core) |
| **Architecture** | Modular monolith with Clean Architecture-inspired layered separation |
| **Intended audience** | Project owner, developers, reviewers, and testers |

> [!NOTE]
> **Purpose:** Define the functional, technical, security, data, testing, and deployment requirements needed to design, build, verify, and publish a complete university Final Year Project management application.

---

## Document Control

| Item | Description |
| :--- | :--- |
| **Status** | Cleaned baseline specification (v1.1); validate academic policy decisions in [Appendix D](#appendix-d--open-decisions-to-confirm-before-production) before production use. |
| **Scope** | Department-level FYP lifecycle from student/group setup through proposal review, supervision, milestones, documents, evaluation, and reporting. |
| **Primary users** | Students, supervisors, FYP coordinator, HOD / department admin, evaluation panel members, and system administrators. |
| **Out of scope (initial release)** | University-wide ERP/SIS integration, fee collection, biometric attendance, native mobile apps, automated plagiarism detection, and paid SMS gateways. |
| **Assumptions** | Single Computer Science department or campus as the initial tenant; academic sessions, project cycles, limits, and rubrics are configurable. |
| **Data protection** | Use synthetic/demo data in all public repositories, screenshots, and demos. Never commit or publish real student records or confidential university material. |

### Revision History (Changes from v1.0 → v1.1)

| Area | Change Summary |
| :--- | :--- |
| **TOC & numbering** | Reconciled Table of Contents to match all 16 sections and Appendices A–D. |
| **Repository layout** | Unified `6.2` and `13.1` on a single layout (`backend/FypManagement.sln`, `backend/src/`, `backend/tests/`, `frontend/fyp-management-ui/`). |
| **Permission matrix** | Added missing **System Administrator** column in `3.2`; clarified role-assignment separation of duties and anti-escalation rule. |
| **Requirements IDs** | Added `FR-NOTIF-*`, `FR-DASH-*`, `FR-SRCH-*`, `FR-RPT-*`, and `FR-AUD-*` IDs with priorities; added `Could` items where appropriate. |
| **Workflow rules** | Added explicit rules for group exit/dissolution, proposal resubmission after revision/rejection, over-capacity warning acknowledgment, and evaluation score aggregation/weights. |
| **Data model** | Added `Department`, `DegreeProgram`, `ProjectCategory`, `GroupInvitation`, `SupervisorPreference`, `Announcement`, `ChangeRequest`, and `EvaluationAssignment`; added `CycleId` on `GroupMember`; replaced polymorphic `Document` reference with explicit nullable FKs; added `IsPrimary` on `SupervisorAllocation` and moderation/publication fields on evaluation entities. |
| **Baseline decisions** | Locked v1.1 defaults for PK strategy (`GUID` / UUIDv7), cookie-based SPA auth with CSRF protection, `404`-over-`403` anti-enumeration policy, pagination response envelope, and upload magic-byte/header hardening. |
| **NFRs & backlog** | Made performance targets measurable; relabeled items `01–20` as MVP Backlog (Phases 1–4 + Alpha) and added items `21–26` for Phases 5–6 and `v1.0.0`. |

---

## Table of Contents

1. [Executive Summary and Product Vision](#1-executive-summary-and-product-vision)
2. [Goals, Scope, and Success Criteria](#2-goals-scope-and-success-criteria)
3. [Stakeholders, Actors, and Permissions](#3-stakeholders-actors-and-permissions)
4. [Functional Requirements and Workflows](#4-functional-requirements-and-workflows)
5. [Non-Functional Requirements](#5-non-functional-requirements)
6. [Solution Architecture and Technology Decisions](#6-solution-architecture-and-technology-decisions)
7. [Data Model and Database Requirements](#7-data-model-and-database-requirements)
8. [API Design and Integration Conventions](#8-api-design-and-integration-conventions)
9. [User Interface and Accessibility Requirements](#9-user-interface-and-accessibility-requirements)
10. [Security, Privacy, and Audit Requirements](#10-security-privacy-and-audit-requirements)
11. [Testing and Quality Assurance Strategy](#11-testing-and-quality-assurance-strategy)
12. [Deployment, Operations, and CI/CD](#12-deployment-operations-and-cicd)
13. [Documentation and GitHub Repository Standards](#13-documentation-and-github-repository-standards)
14. [Delivery Phases and Acceptance Criteria](#14-delivery-phases-and-acceptance-criteria)
15. [Risks, Dependencies, and Mitigations](#15-risks-dependencies-and-mitigations)
16. [Implementation Backlog](#16-implementation-backlog)
- [Appendix A – Status Model](#appendix-a--status-model)
- [Appendix B – Key Workflow Summary](#appendix-b--key-workflow-summary)
- [Appendix C – Definition of Done](#appendix-c--definition-of-done)
- [Appendix D – Open Decisions to Confirm Before Production](#appendix-d--open-decisions-to-confirm-before-production)

---

## 1. Executive Summary and Product Vision

The **University FYP & Project Management System (FYPMS)** is a role-based web application for coordinating the academic and administrative lifecycle of undergraduate capstone projects. It replaces fragmented spreadsheets, email threads, and manual document tracking with a consistent workflow, traceable decisions, and consolidated reporting.

The first release targets a single Computer Science department or campus. The architecture keeps organizational units (`Department`, `DegreeProgram`, `AcademicSession`, `FypCycle`) first-class so future expansion to multiple departments or campuses does not require a rewrite.

### 1.1 Product Vision

Provide a secure, transparent, and auditable platform where students understand their project obligations, supervisors guide and assess progress, coordinators administer project cycles, and department leadership monitors outcomes.

### 1.2 Guiding Principles

- **Workflow clarity:** Every project displays a clear status, owner, next action, and due date.
- **Least privilege:** Users access only the records and actions required by their role and assignment.
- **Traceability:** Critical submissions, approvals, evaluations, overrides, and administrative changes produce immutable audit records.
- **Maintainability:** Business rules reside in the Domain/Application layers, outside controllers and React components.
- **Responsible demo data:** All public demonstrations, seeds, and screenshots use synthetic users and projects.
- **Incremental delivery:** Ship a dependable core MVP before layering on documents, evaluation, and reporting enhancements.

---

## 2. Goals, Scope, and Success Criteria

### 2.1 Business Goals

- Centralize FYP registration, proposal review, supervision, progress monitoring, and final evaluation.
- Reduce manual coordination and duplicated data entry.
- Make deadlines, project ownership, and pending actions visible to every role.
- Provide consistent evaluation rubrics and consolidated, reproducible results.
- Maintain a reliable history of academic decisions and administrative actions.

### 2.2 Initial Release Scope

| Included | Deferred / Excluded |
| :--- | :--- |
| User accounts and role-based + resource-level access | Single sign-on (SSO) with institutional identity provider |
| Academic sessions, departments/programs, and FYP cycles | Full university ERP/SIS integration |
| Student profiles, project groups, and invitations/join requests | Native mobile applications |
| Proposal submission, versioning, and review | Automated similarity/plagiarism scoring |
| Supervisor profiles, preferences, and allocation | Complex optimization-based allocation engine |
| Milestones, progress reports, and supervisor feedback | Real-time video meetings |
| Document upload, validation, authorization, and version metadata | External cloud document editing |
| Evaluation events, panels, project assignments, rubrics, and results | Automated grade import into student information systems |
| Dashboards, notifications, search, CSV export, and audit trail | SMS gateway and paid notification providers |

### 2.3 Success Criteria

| ID | Measurable Acceptance Target |
| :--- | :--- |
| **SC-01** | An eligible student can create or join a project group and submit a proposal within an open cycle window. |
| **SC-02** | A coordinator can review a proposal and record `Approved`, `Rejected`, or `RevisionRequired` decisions with comments; revisions preserve prior versions. |
| **SC-03** | An authorized coordinator can allocate a supervisor to an approved project, receiving a warning if capacity would be exceeded. |
| **SC-04** | An assigned supervisor can review milestone submissions and record dated feedback. |
| **SC-05** | An assigned evaluation panel member can submit rubric scores solely for their assigned projects, validated against configured bounds and weights. |
| **SC-06** | Users cannot access or modify another group's or unassigned project's restricted records by altering a URL or API identifier. |
| **SC-07** | All critical business and administrative actions produce immutable audit records with correlation IDs. |
| **SC-08** | A clean checkout builds, runs, and seeds synthetic demo data using only the documented setup guide. |
| **SC-09** | CI builds backend and frontend, runs lint/formatting checks, and executes automated tests on every pull request. |

---

## 3. Stakeholders, Actors, and Permissions

| Actor | Responsibilities | Typical Access Scope |
| :--- | :--- | :--- |
| **Student** | Manage own profile, group membership/invitations, proposal drafts, milestones, and submissions. | Own group and own permitted records only. |
| **Supervisor** | Manage expertise profile and optional preferences; review assigned projects, give feedback, assess progress. | Projects formally assigned to the supervisor. |
| **FYP Coordinator** | Configure cycles, categories, milestones, and evaluation events; review proposals; allocate supervisors and panels. | Department projects within assigned cycle(s). |
| **HOD / Department Admin** | Oversee department activity, approve/override academic decisions where permitted, view consolidated reports. | Department-wide academic/administrative access. |
| **Panel Evaluator** | Review assigned projects and submit rubric scores and comments. | Only projects and evaluation events assigned to that evaluator. |
| **System Administrator** | Manage technical configuration, account lifecycle (activation/deactivation), role assignments, and platform operations. | Platform administration; **no unilateral academic decisions** (proposal approval, grading, result release). |

### 3.1 Authorization Model

Use **RBAC for broad capabilities** combined with **resource-level authorization checks** for ownership and assignment. Role membership alone must never grant access to every project:
- A **Student** reads/writes only records belonging to their active group/project in the relevant cycle.
- A **Supervisor** reads/reviews only projects with an active `SupervisorAllocation` referencing them.
- A **Panel Evaluator** reads/scores only projects with an active `EvaluationAssignment` linking them to the project and event.
- **Separation of duties:** `System Administrator` cannot self-grant academic review/grading decisions; role elevation changes require `System Administrator` (or designated multi-role approval in production) and always emit an audit record. Academic roles cannot assign or modify their own or other users' roles.

### 3.2 Permission Matrix

| Capability | Student | Supervisor | FYP Coordinator | HOD / Dept Admin | Panel Evaluator | System Admin |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| View/edit own profile | Yes | Yes | Yes | Yes | Yes | Yes |
| Activate/deactivate accounts & assign roles | No | No | No | Read-only (dept) | No | Yes |
| Manage system/platform configuration | No | No | No | No | No | Yes |
| Configure sessions, cycles, rubrics & templates | No | No | Yes | View/Override | No | No |
| Create/manage group & invitations | Yes\* | No | Override | Override | No | No |
| Submit proposal | Yes\* | No | Review | View | No | No |
| Review proposal | No | Optional | Yes | View/Override | No | No |
| Allocate supervisor | No | No | Yes | Override | No | No |
| Update milestone feedback | No | Assigned | View | View | No | No |
| Submit evaluation scores | No | If configured | Manage | View/Override | Assigned | No |
| Release/publish final results | No | No | Yes (with confirm) | View/Override | No | No |
| Department reports & CSV exports | No | Assigned scope | Yes | Yes | Assigned scope | No |
| View audit logs | No | No | Cycle scope | Dept scope | No | Platform scope |

*\* Student actions are subject to group eligibility, leadership rules (where applicable), open cycle dates, and configured rules.*

---

## 4. Functional Requirements and Workflows

**Priority definitions:**
- **Must:** Required for the first complete release (note: `14.1` defines an earlier MVP checkpoint).
- **Should:** Important capability that follows the core workflow.
- **Could:** Valuable enhancement deferred until after Must/Should items stabilize.

### 4.1 Authentication and Account Management

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-AUTH-01** | Users shall sign in using email/username and password managed by ASP.NET Core Identity. | Must |
| **FR-AUTH-02** | The system shall support secure password reset using a time-limited, single-use token. | Must |
| **FR-AUTH-03** | System Administrators shall activate, deactivate, and assign roles to accounts; role changes shall be audited and academic roles cannot self-escalate. | Must |
| **FR-AUTH-04** | The system shall enforce authentication and authorization on the server for every protected endpoint and resource. | Must |
| **FR-AUTH-05** | The system shall support user sign-out that invalidates the server-side authentication cookie/session. | Must |
| **FR-AUTH-06** | The system should support optional multi-factor authentication (TOTP). | Should |
| **FR-AUTH-07** | The system should support invitation-based account provisioning for demo or pilot use. | Should |

### 4.2 Academic Configuration

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-CFG-01** | Coordinator shall create and manage academic sessions and FYP cycles with start/end dates and lifecycle status. | Must |
| **FR-CFG-02** | Coordinator shall configure group size limits (`MinGroupSize`, `MaxGroupSize`), proposal deadlines, and milestone templates per cycle. | Must |
| **FR-CFG-03** | Coordinator shall configure project categories, departments, and degree programs. | Should |
| **FR-CFG-04** | The system shall block submissions outside an open submission window unless an authorized deadline override is recorded with a reason and audit entry. | Must |

### 4.3 Student and Group Management

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-GRP-00** (`FR-STU-01`) | Students shall maintain a profile with student identifier, name, program, cohort, and contact details. | Must |
| **FR-GRP-01** | Eligible students shall create a group, invite eligible classmates, or request to join an existing group. | Must |
| **FR-GRP-02** | Each group shall have exactly one designated leader and stay within configured minimum/maximum size rules at submission time. | Must |
| **FR-GRP-03** | The system shall prevent a student from holding active membership in multiple groups within the same FYP cycle (enforced by database constraint and application validation). | Must |
| **FR-GRP-04** | Members may leave a group only while status is `Forming` or `Rejected`. If the leader leaves, leadership must transfer to another remaining member or the group becomes `Dissolved`. | Must |
| **FR-GRP-05** | Membership changes after proposal approval require Coordinator/HOD override with a mandatory audit reason. | Should |

### 4.4 Proposal Lifecycle

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-PROP-01** | A group leader (or authorized member) shall save drafts and submit a proposal with title, abstract, problem statement, objectives, methodology, category, and optional attachment. | Must |
| **FR-PROP-02** | Each submitted proposal snapshot shall receive a monotonically increasing version number and UTC submission timestamp. | Must |
| **FR-PROP-03** | Authorized reviewers shall record `Approved`, `Rejected`, or `RevisionRequired` decisions with comments; `UnderReview` transitions occur when review begins. | Must |
| **FR-PROP-04** | Submitting a revision after `RevisionRequired` shall create a new `ProposalVersion`, preserve all prior versions and review history, and transition project status back to `ProposalSubmitted`. | Must |
| **FR-PROP-05** | A `Rejected` group may submit a new proposal only if allowed by cycle configuration and before the submission window closes (or with coordinator override). | Should |
| **FR-PROP-06** | Approved proposals shall be locked from direct edits except through an approved `ChangeRequest`. | Should |

### 4.5 Supervisor Management and Allocation

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-SUP-01** | Supervisor profiles shall include expertise areas, department, and configurable project capacity. | Must |
| **FR-SUP-02** | Supervisors may record project-interest preferences for a cycle. | Should |
| **FR-SUP-03** | Coordinator shall assign a primary supervisor (and optional co-supervisor if enabled) to an approved project, moving the project to `Active` upon activation criteria. | Must |
| **FR-SUP-04** | The system shall warn the coordinator when an allocation exceeds supervisor capacity; overriding the soft limit requires explicit acknowledgment and a recorded reason. | Must |
| **FR-SUP-05** | All allocation changes shall preserve history (`IsActive = false` on prior record), require a reason, and create an audit record. | Must |

### 4.6 Milestones and Progress Tracking

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-MILE-01** | Coordinator shall configure milestone templates with names, descriptions, due dates, sequence order, and weighting. | Must |
| **FR-MILE-02** | Instantiating a cycle/project shall create `ProjectMilestone` records from templates (allowing cycle-scoped overrides). | Must |
| **FR-MILE-03** | Students shall submit milestone progress updates and supporting documents. | Must |
| **FR-MILE-04** | Assigned supervisors shall mark submissions `Approved` or `ChangesRequested` and provide dated feedback. | Must |
| **FR-MILE-05** | Dashboards shall classify milestones as upcoming, overdue (derived from due date and non-final state), or completed. | Must |
| **FR-MILE-06** | The system should display a dated chronological progress timeline per project. | Should |

### 4.7 Document Management

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-DOC-01** | Authorized users shall upload permitted project documents linked to a specific project, proposal version, or progress submission. | Must |
| **FR-DOC-02** | The server shall validate file extension, declared MIME type, file signature (magic bytes), size limit, and generate a random storage key. | Must |
| **FR-DOC-03** | Uploaded files shall be stored outside the public web root or in private object storage. | Must |
| **FR-DOC-04** | Every download shall pass resource-level authorization checks, return safe download headers, and log access where required. | Must |
| **FR-DOC-05** | The system should retain document metadata and version lineage (`VersionNumber`, `PreviousDocumentId`). | Should |

### 4.8 Evaluation and Grading

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-EVAL-01** | Coordinator shall create evaluation events, assign evaluators to panels, assign specific projects to panel/evaluators, and configure rubrics. | Must |
| **FR-EVAL-02** | A rubric shall define criteria, maximum marks, decimal weights, and optional guidance. Active rubrics for an event must validate configured weight rules (default: weights sum to `100.00`). | Must |
| **FR-EVAL-03** | Evaluators shall submit scores and comments solely for their assigned projects. | Must |
| **FR-EVAL-04** | The server shall validate score ranges (`0` to `MaxScore`), store authoritative values as `decimal`, and compute weighted totals according to the configured aggregation policy (default: average across assigned evaluators per criterion, weighted by criterion weight; confirm rounding in Appendix D). | Must |
| **FR-EVAL-05** | Final result publication shall require an explicit, confirmed release action by an authorized coordinator/HOD and record `PublishedAtUtc` and `PublishedBy`. | Must |
| **FR-EVAL-06** | The system should support moderation or second-review workflows before publication. | Should |
| **FR-EVAL-07** | Students shall view only their own project's published results (never unpublished scores or evaluator-private notes unless configured). | Must |

### 4.9 Notifications, Announcements, and Dashboards

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-NOTIF-01** | The system shall generate in-app notifications for proposal decisions, milestone feedback, supervisor allocations, group invitations, and upcoming deadlines. | Must |
| **FR-NOTIF-02** | Users shall mark individual or all in-app notifications as read. | Must |
| **FR-NOTIF-03** | Email notifications shall be abstracted behind an `INotificationSender` interface configurable by environment (no-op/log adapter in local dev). | Should |
| **FR-NOTIF-04** | Coordinator/HOD should be able to publish cycle-scoped announcements visible on role dashboards. | Should |
| **FR-DASH-01** | Student dashboard: group status, proposal state, supervisor, milestone timeline, pending actions, and announcements. | Must |
| **FR-DASH-02** | Supervisor dashboard: assigned projects, pending reviews, upcoming deadlines, and capacity/workload summary. | Must |
| **FR-DASH-03** | Coordinator dashboard: proposal review queue, allocation status, overdue milestones, evaluation completion, and cycle summary. | Must |
| **FR-DASH-04** | HOD dashboard: aggregate project counts, status distribution, supervisor workload, and outcome summaries. | Should |
| **FR-DASH-05** | Panel Evaluator dashboard: assigned evaluation events, assigned projects, and pending/submitted score status. | Must |

### 4.10 Search, Reporting, and Export

| ID | Requirement | Priority |
| :--- | :--- | :--- |
| **FR-SRCH-01** | Authorized users shall search/filter projects by title, project code, cycle, status, supervisor, and category, strictly scoped by resource-level authorization. | Must |
| **FR-RPT-01** | Provide filtered reports for proposals, supervisor allocations, milestone progress, and evaluations. | Should |
| **FR-RPT-02** | Support CSV export for authorized administrative reports, applying identical row-level authorization as on-screen views and preventing formula injection (neutralize leading `=`, `+`, `-`, `@`). | Should |
| **FR-RPT-03** | Provide PDF summary report generation for final published evaluation sheets. | Could |
| **FR-AUD-01** | Authorized staff shall filter and inspect audit log entries within their permitted scope (cycle/department/platform) without exposing secrets or full document contents. | Should |

---

## 5. Non-Functional Requirements

| Category | Requirement / Measurable Target |
| :--- | :--- |
| **Performance** | For paginated API reads under a baseline load of 50 concurrent users on 500 seeded projects, p95 latency ≤ **500 ms** (and p99 ≤ **1 s**). Heavy reports/exports complete ≤ **5 s** synchronously or execute asynchronously. |
| **Scalability** | Support a department-scale dataset (up to 5,000 students / 1,500 projects per cycle history) using server-side pagination, covering indexes, and projection queries (`AsNoTracking`). |
| **Availability & Recovery** | Document backup and restore procedures before production. Hosting availability SLA and RPO/RTO targets must be agreed with the institution prior to pilot launch. |
| **Reliability** | Wrap multi-step state transitions and academic actions in database transactions; enforce critical invariants (uniqueness, FKs, decimal precision, row versions) in SQL Server. |
| **Maintainability** | Layered Clean Architecture boundaries, dependency injection, automated unit/integration/E2E tests, pinned toolchain versions (`global.json`, `.nvmrc`), and PR reviews. |
| **Usability** | Responsive desktop/tablet/mobile layouts; explicit status text + badges; field-level validation; clear empty/loading/error/success states. |
| **Accessibility** | Target **WCAG 2.2 AA**: keyboard operability, semantic HTML, associated labels, color contrast, visible focus indicators, and screen-reader announcements for status changes. |
| **Compatibility** | Current stable versions of Chrome, Edge, Firefox, and Safari. |
| **Localization & Time** | Keep UI strings externalization-ready. Store all timestamps in **UTC**; format in configured local timezone on the client. |
| **Observability** | Structured logs (e.g., Serilog-compatible), correlation/trace IDs echoed in API responses, `/health/live` and `/health/ready` endpoints without leaking config, and safe error handling. |
| **Portability** | Provide `docker-compose.yml` for local SQL Server + API + UI setup alongside documented prerequisite steps. |

---

## 6. Solution Architecture and Technology Decisions

### 6.1 Technology Stack (Pinned Per Environment)

Pin exact patch versions in `global.json`, `.nvmrc` / `package.json`, and container image tags to guarantee reproducible CI and local builds.

| Layer | Technology | Purpose |
| :--- | :--- | :--- |
| **Frontend** | React + TypeScript + Vite | Responsive single-page application (SPA). |
| **UI System** | Accessible component library or design system | Consistent forms, tables, dialogs, focus management, and status badges. |
| **API** | ASP.NET Core Web API (pinned supported LTS) | HTTP endpoints, validation, authorization, antiforgery, and OpenAPI. |
| **Application** | C# application services / use cases | Orchestrate workflows, enforce business rules, manage transactions, emit audit events. |
| **Domain** | C# domain entities, enums, and value objects | Core academic invariants and state transitions. **Zero dependency on EF Core, ASP.NET Core, or UI.** |
| **Infrastructure** | EF Core, SQL Server, private file storage, email adapter | Persistence, migrations, external adapters, background jobs. |
| **Authentication** | ASP.NET Core Identity (cookie-based SPA auth) | Password hashing, roles, sign-in/out cookies, reset tokens. |
| **Testing** | xUnit, WebApplicationFactory, Vitest + RTL, Playwright | Unit, integration, component, and E2E testing. |
| **Delivery** | GitHub Actions, Docker | Automated CI checks, container builds, reproducible deployment. |

### 6.2 Architectural Style & Layer Dependencies

```mermaid
flowchart LR
    UI["React + TypeScript SPA"] --> API["FypManagement.Api"]
    API --> APP["FypManagement.Application"]
    API --> INFRA["FypManagement.Infrastructure"]
    APP --> DOM["FypManagement.Domain"]
    INFRA --> APP
    INFRA --> DOM
```

**Canonical repository & solution layout** (reconciled with [Section 13.1](#131-canonical-repository-structure)):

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
│   ├── architecture/
│   ├── database/
│   ├── api/
│   ├── screenshots/
│   └── user-guide/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   └── workflows/
├── global.json
├── .nvmrc
├── .env.example
├── .gitignore
├── docker-compose.yml
├── LICENSE
├── README.md
├── CONTRIBUTING.md
└── CHANGELOG.md
```

### 6.3 Backend Feature Modules

1. Identity & Access
2. Academic Configuration (Departments, Programs, Categories, Sessions, Cycles)
3. Students, Groups & Invitations
4. Supervisors & Preferences
5. Proposals, Reviews & Change Requests
6. Project Allocation
7. Milestones & Progress
8. Documents
9. Evaluations, Panels & Moderation
10. Notifications & Announcements
11. Reporting, Search & Audit

### 6.4 Design Conventions

- Expose **DTOs** at API boundaries; never serialize EF Core entities directly.
- Use `async`/`await` with `CancellationToken` for all database and file I/O.
- Validate request shapes at API boundaries; enforce domain/business invariants in Domain and Application layers.
- Require server-side pagination and an allow-listed stable sort order for list endpoints.
- Apply optimistic concurrency (`rowversion` / `byte[] RowVersion`) on mutable aggregate roots (`FypCycle`, `ProjectGroup`, `Project`, `SupervisorAllocation`, `ProjectMilestone`, `EvaluationEvent`, `EvaluationScore`).
- Handle exceptions centrally and emit RFC 9457 **Problem Details** responses with `traceId`.
- Keep controllers thin and avoid embedding business rules inside React components.

### 6.5 Locked v1.1 Baseline Technical Decisions

| Decision | v1.1 Baseline Choice | Rationale |
| :--- | :--- | :--- |
| **Primary keys** | `Guid` (sequential/UUIDv7 where supported) consistently across domain entities | Avoids enumerable sequential IDs in URLs/API, simplifies distributed seeding and client-side reference tests. |
| **SPA Authentication** | `HttpOnly`, `Secure`, `SameSite=Lax` cookies via ASP.NET Core Identity + CSRF antiforgery token | Simpler and safer than browser-stored bearer/refresh tokens for a same-site SPA. Revisit with short-lived JWT + refresh rotation only if native/third-party clients are added later. |
| **Unauthorized resource status** | `404 Not Found` for disallowed access to a specific resource ID; `403 Forbidden` when caller lacks a role-level capability | Prevents resource-ID enumeration while keeping role failures clear. |
| **Authoritative numeric type** | `decimal(7,2)` for marks and `decimal(5,2)` for weights | Eliminates binary floating-point rounding drift in grades. |

---

## 7. Data Model and Database Requirements

### 7.1 Core Entity Catalogue

| Entity | Purpose / Key Attributes |
| :--- | :--- |
| **User** | Identity account (`Id`, `NormalizedEmail`, `UserName`, `IsActive`). |
| **Role / UserRole** | Roles: `Student`, `Supervisor`, `FypCoordinator`, `HodAdmin`, `PanelEvaluator`, `SystemAdmin`. |
| **Department** | Organizational unit (`Id`, `Code`, `Name`, `IsActive`). |
| **DegreeProgram** | Academic program (`Id`, `DepartmentId`, `Code`, `Name`, `IsActive`). |
| **ProjectCategory** | Configurable topic category (`Id`, `DepartmentId`, `Name`, `IsActive`). |
| **AcademicSession** | Term/year span (`Id`, `Name`, `StartDateUtc`, `EndDateUtc`, `IsActive`). |
| **FypCycle** | Cycle config (`Id`, `SessionId`, `DepartmentId`, `Name`, `Code`, `MinGroupSize`, `MaxGroupSize`, `ProposalOpenUtc`, `ProposalCloseUtc`, `AllowRejectedResubmission`, `AllowCoSupervision`, `Status`, `RowVersion`). |
| **StudentProfile** | Student details (`Id`, `UserId`, `StudentNumber`, `ProgramId`, `Cohort`, `ContactPhone`). |
| **SupervisorProfile** | Supervisor details (`Id`, `UserId`, `DepartmentId`, `ExpertiseSummary`, `MaxCapacity`). |
| **SupervisorPreference** | Optional cycle interest (`Id`, `CycleId`, `SupervisorProfileId`, `ProjectCategoryId` / `TopicNotes`, `PreferenceRank`). |
| **ProjectGroup** | Group aggregate (`Id`, `CycleId`, `GroupCode`, `LeaderStudentId`, `Status`, `RowVersion`). |
| **GroupMember** | Membership (`Id`, `GroupId`, `CycleId`, `StudentId`, `MembershipStatus`, `JoinedAtUtc`, `LeftAtUtc`). `CycleId` enables DB-level active uniqueness. |
| **GroupInvitation** | Invite / join request (`Id`, `GroupId`, `StudentId`, `Direction` [`Invite`/`JoinRequest`], `Status`, `CreatedBy`, `ExpiresAtUtc`, `RespondedAtUtc`). |
| **Project** | Core project (`Id`, `GroupId`, `CycleId`, `CategoryId`, `ProjectCode`, `Title`, `Status`, `RowVersion`). |
| **ProposalVersion** | Versioned proposal (`Id`, `ProjectId`, `VersionNumber`, `Abstract`, `ProblemStatement`, `Objectives`, `Methodology`, `SubmittedAtUtc`, `SubmittedBy`). |
| **ProposalReview** | Review decision (`Id`, `ProposalVersionId`, `ReviewerUserId`, `Decision`, `Comments`, `DecisionAtUtc`). |
| **ChangeRequest** | Controlled post-approval edit request (`Id`, `ProjectId`, `RequestedBy`, `Summary`, `Status`, `ReviewedBy`, `DecisionComments`, `DecisionAtUtc`). |
| **SupervisorAllocation** | Assignment history (`Id`, `ProjectId`, `SupervisorProfileId`, `IsPrimary`, `IsActive`, `AssignedBy`, `AssignedAtUtc`, `CapacityOverrideReason`, `ChangeReason`). |
| **MilestoneTemplate** | Cycle milestone blueprint (`Id`, `CycleId`, `Name`, `Description`, `DueDateUtc`, `SequenceOrder`, `Weight`). |
| **ProjectMilestone** | Project milestone instance (`Id`, `ProjectId`, `TemplateId`, `Status`, `DueDateUtc`, `SubmittedAtUtc`, `CompletedAtUtc`, `RowVersion`). |
| **ProgressSubmission** | Student update (`Id`, `ProjectMilestoneId`, `SubmittedBy`, `Notes`, `SubmittedAtUtc`, `ReviewStatus`, `ReviewedBy`, `Feedback`, `ReviewedAtUtc`). |
| **Document** | Private file metadata (`Id`, `ProjectId`, `ProposalVersionId?`, `ProgressSubmissionId?`, `PreviousDocumentId?`, `VersionNumber`, `OriginalFileNameSanitized`, `StorageKey`, `ContentType`, `SizeBytes`, `Sha256Checksum`, `UploadedBy`, `UploadedAtUtc`). |
| **EvaluationEvent** | Evaluation event (`Id`, `CycleId`, `Title`, `EventDateUtc`, `Status`, `AggregationPolicy`, `PublishedAtUtc?`, `PublishedBy?`, `RowVersion`). |
| **EvaluationPanel** | Panel membership (`Id`, `EvaluationEventId`, `EvaluatorUserId`, `RoleInPanel`). |
| **EvaluationAssignment** | Project-to-evaluator mapping (`Id`, `EvaluationEventId`, `ProjectId`, `EvaluatorUserId`, `AssignedBy`, `AssignedAtUtc`). |
| **RubricCriterion** | Grading criterion (`Id`, `EvaluationEventId`, `Name`, `Description`, `MaxScore`, `Weight`, `Guidance`, `SequenceOrder`). |
| **EvaluationScore** | Individual score (`Id`, `EvaluationEventId`, `ProjectId`, `RubricCriterionId`, `EvaluatorUserId`, `Score`, `Comments`, `ModerationStatus`, `ModeratedBy?`, `ModerationComments?`, `SubmittedAtUtc`, `RowVersion`). |
| **Notification** | In-app notification (`Id`, `RecipientUserId`, `Type`, `Title`, `Message`, `RelatedEntityType?`, `RelatedEntityId?`, `CreatedAtUtc`, `ReadAtUtc?`). |
| **Announcement** | Cycle/dept notice (`Id`, `CycleId?`, `DepartmentId?`, `Title`, `Body`, `PublishedBy`, `PublishedAtUtc`, `ExpiresAtUtc?`). |
| **AuditLog** | Immutable audit entry (`Id`, `ActorUserId?`, `Action`, `EntityType`, `EntityId`, `Outcome`, `CorrelationId`, `SafeChangeSummary`, `OccurredAtUtc`). |

### 7.2 Key Relationships

```mermaid
erDiagram
    AcademicSession ||--o{ FypCycle : contains
    Department ||--o{ FypCycle : owns
    FypCycle ||--o{ ProjectGroup : scopes
    FypCycle ||--o{ Project : scopes
    ProjectGroup ||--o{ GroupMember : has
    StudentProfile ||--o{ GroupMember : joins
    ProjectGroup ||--o{ GroupInvitation : tracks
    ProjectGroup ||--o{ Project : owns
    Project ||--o{ ProposalVersion : versions
    ProposalVersion ||--o{ ProposalReview : reviewed_by
    Project ||--o{ SupervisorAllocation : assigned_via
    SupervisorProfile ||--o{ SupervisorAllocation : supervises
    FypCycle ||--o{ MilestoneTemplate : defines
    Project ||--o{ ProjectMilestone : tracks
    ProjectMilestone ||--o{ ProgressSubmission : receives
    FypCycle ||--o{ EvaluationEvent : schedules
    EvaluationEvent ||--o{ RubricCriterion : defines
    EvaluationEvent ||--o{ EvaluationPanel : staffs
    EvaluationEvent ||--o{ EvaluationAssignment : assigns
    Project ||--o{ EvaluationAssignment : evaluated_by
    Project ||--o{ EvaluationScore : scored_for
    RubricCriterion ||--o{ EvaluationScore : measures
```

- Enforce **one active primary `SupervisorAllocation`** per project (filtered unique index on `(ProjectId)` where `IsPrimary = 1 AND IsActive = 1`).
- Enforce **one active `Project`** per group per cycle unless project replacement history is explicitly enabled.
- **`Document` FK rule:** `ProjectId` is required; optional contextual FKs (`ProposalVersionId`, `ProgressSubmissionId`) must reference rows belonging to the same `ProjectId` (enforced via application check and optional composite FK / check constraint ensuring at most one sub-context FK is populated when scoped).

### 7.3 Data Integrity Rules

- Enforce primary keys and foreign keys for all relational entities (avoid generic unverified polymorphic IDs except read-only `AuditLog`/`Notification` pointers).
- Unique constraints / indexes:
  - `User.NormalizedEmail`
  - `StudentProfile.StudentNumber`
  - `FypCycle.Code`, `ProjectGroup (CycleId, GroupCode)`, `Project.ProjectCode`
  - **Filtered unique index** on `GroupMember (CycleId, StudentId) WHERE MembershipStatus = 'Active'` (enforces `FR-GRP-03` atomically).
  - **Filtered unique index** on `EvaluationScore (EvaluationEventId, ProjectId, RubricCriterionId, EvaluatorUserId)`.
  - Unique constraint on `EvaluationAssignment (EvaluationEventId, ProjectId, EvaluatorUserId)`.
- Use `decimal(7,2)` for marks and `decimal(5,2)` for weights; never use `float`/`double` for authoritative grades.
- Store all timestamps in UTC (`datetime2`) with explicit audit columns (`CreatedAtUtc`, `CreatedBy`, `UpdatedAtUtc`, `UpdatedBy`) on mutable tables.
- Do not soft-delete `AuditLog` entries; apply soft deletion only where retention/recovery requires it.

### 7.4 Database Conventions

| Concern | Convention |
| :--- | :--- |
| **Primary keys** | `Guid` (`uniqueidentifier`, sequential/UUIDv7 generated in app layer). |
| **Naming** | PascalCase entity, table, and column names; consistent `FK_`/`IX_`/`UX_` constraint prefixes. |
| **Concurrency** | SQL Server `rowversion` (`IsRowVersion()`) on mutable aggregate roots. |
| **Indexes** | Index all foreign keys, `CycleId`, `Status`, `DueDateUtc`, and common search keys. |
| **Migrations** | Commit EF Core migrations under `FypManagement.Infrastructure`; inspect idempotent SQL scripts before applying to shared environments. |

---

## 8. API Design and Integration Conventions

### 8.1 Conventions

- Base route: `/api/v1`.
- Use plural, resource-oriented nouns (`GET` read, `POST` create/command actions, `PUT`/`PATCH` update, `DELETE` only where permitted).
- Query parameters for collections: `page` (1-based, default `1`), `pageSize` (default `20`, max `100`), `sortBy` (allow-listed), `sortDirection` (`asc` | `desc`).
- Document all endpoints and schemas via OpenAPI/Swagger (exposed in non-production or authenticated environments).
- Server-side validation is authoritative; frontend validation exists purely for UX.

### 8.2 Endpoint Catalogue

| Area | Endpoints |
| :--- | :--- |
| **Authentication** | `POST /api/v1/auth/login` • `POST /api/v1/auth/logout` • `POST /api/v1/auth/forgot-password` • `POST /api/v1/auth/reset-password` |
| **Users & Admin** | `GET /api/v1/users/me` • `PATCH /api/v1/users/me/profile` • `GET /api/v1/admin/users` • `PATCH /api/v1/admin/users/{id}/status` • `PUT /api/v1/admin/users/{id}/roles` |
| **Configuration** | `GET/POST /api/v1/academic-sessions` • `GET/POST /api/v1/fyp-cycles` • `GET/PATCH /api/v1/fyp-cycles/{id}` • `GET/POST /api/v1/categories` |
| **Groups & Invitations** | `GET/POST /api/v1/groups` • `GET /api/v1/groups/{id}` • `POST /api/v1/groups/{id}/invitations` • `POST /api/v1/group-invitations/{id}/respond` • `DELETE /api/v1/groups/{id}/members/{studentId}` • `POST /api/v1/groups/{id}/transfer-leadership` |
| **Projects** | `GET/POST /api/v1/projects` • `GET/PATCH /api/v1/projects/{id}` • `POST /api/v1/projects/{id}/change-requests` |
| **Proposals** | `GET/POST /api/v1/projects/{id}/proposal-versions` • `POST /api/v1/proposal-versions/{versionId}/reviews` |
| **Supervisors & Allocation** | `GET /api/v1/supervisors` • `GET /api/v1/supervisors/{id}/workload` • `PUT /api/v1/supervisors/me/preferences` • `POST /api/v1/projects/{id}/supervisor-allocations` |
| **Milestones** | `GET/POST /api/v1/fyp-cycles/{cycleId}/milestone-templates` • `GET /api/v1/projects/{id}/milestones` • `POST /api/v1/milestones/{id}/submissions` • `POST /api/v1/progress-submissions/{id}/review` |
| **Documents** | `POST /api/v1/documents` • `GET /api/v1/documents/{id}` • `GET /api/v1/documents/{id}/download` |
| **Evaluations** | `GET/POST /api/v1/evaluation-events` • `PUT /api/v1/evaluation-events/{id}/rubric` • `POST /api/v1/evaluation-events/{id}/assignments` • `PUT /api/v1/evaluation-events/{id}/projects/{projectId}/scores` • `POST /api/v1/evaluation-events/{id}/moderate` • `POST /api/v1/evaluation-events/{id}/publish` • `GET /api/v1/projects/{id}/results` |
| **Notifications & Announcements** | `GET /api/v1/notifications` • `POST /api/v1/notifications/{id}/read` • `POST /api/v1/notifications/read-all` • `GET/POST /api/v1/announcements` |
| **Reports & Audit** | `GET /api/v1/reports/project-status` • `GET /api/v1/reports/supervisor-workload` • `GET /api/v1/reports/evaluations` (supports `?format=csv` or `Accept: text/csv`) • `GET /api/v1/audit-logs` |
| **Health** | `GET /health/live` • `GET /health/ready` |

### 8.3 Standardized Response Envelopes

**Single-item success (`200` / `201`):**
```json
{
  "data": { "id": "0195c1e0-...", "status": "ProposalSubmitted" },
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-..."
}
```

**Paginated list success (`200`):**
```json
{
  "items": [ { "id": "0195c1e0-...", "title": "Smart Campus Scheduler" } ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 142,
  "totalPages": 8,
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-..."
}
```

**Validation / business error (`400` / `404` / `409` / `422`, RFC 9457 Problem Details):**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Validation failed",
  "status": 400,
  "detail": "One or more fields are invalid.",
  "errors": { "title": ["Title is required."] },
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-..."
}
```

---

## 9. User Interface and Accessibility Requirements

### 9.1 Main Screens

| Screen | Primary Content |
| :--- | :--- |
| **Login / Forgot / Reset Password** | Sign-in, password reset flow, rate-limit feedback, and clear security messaging. |
| **Student Dashboard** | Group status, proposal state, supervisor, milestone timeline, pending actions, and announcements. |
| **Group Workspace** | Members, group leader badge, invitations/join requests, leave/transfer actions, and project link. |
| **Proposal Editor** | Structured fields, draft save, validation, submit, version switcher, and review feedback history. |
| **Supervisor Workspace** | Assigned projects, review queue, preference form, feedback editor, and capacity indicator. |
| **Coordinator Workspace** | Cycle setup, proposal queue, supervisor allocation (with capacity warnings), milestone templates, and evaluation setup. |
| **Project Detail** | Summary, people, status history, milestones, documents, reviews, change requests, and published results. |
| **Evaluation Workspace** | Assigned projects, rubric criteria, decimal score entry, validation, moderation view, and publish confirmation dialog. |
| **Reports & Audit** | Filtered summaries, tables, authorized CSV export, and scoped audit viewer. |
| **Administration** | Users, account status, role assignments, departments/programs, and system settings. |

### 9.2 UX & Accessibility Requirements

- Consistent navigation, page titles, breadcrumbs, and role-aware menus.
- Display status as **text + icon/badge + color** (never color alone).
- Require explicit confirmation dialogs for consequential/irreversible actions (e.g., publishing final results, dissolving a group, deactivating accounts, overriding deadlines/capacity).
- Preserve user form input on recoverable validation or network errors; show field-level messages.
- Provide explicit empty, loading, success, and error states for every view.
- Keyboard-operable controls, visible focus rings, associated `<label>` elements, and meaningful `alt` text (target **WCAG 2.2 AA**).
- Responsive data tables using stacked cards or horizontal scroll containers on smaller viewports.

---

## 10. Security, Privacy, and Audit Requirements

### 10.1 Security Baseline

- Enforce **HTTPS** (and HSTS) in all hosted environments.
- Hash passwords via **ASP.NET Core Identity**; enforce strong password and lockout policies.
- Use `HttpOnly`, `Secure`, `SameSite=Lax` cookies with **antiforgery/CSRF token protection** on state-changing endpoints.
- Enforce server-side RBAC + resource-level authorization on every endpoint; return `404` for unauthorized resource ID lookups.
- Parameterize all database queries via EF Core; never concatenate untrusted input into SQL.
- Apply **rate limiting** to authentication, password reset, upload, and export endpoints.
- Protect against OWASP Top 10 risks (broken access control, injection, XSS, CSRF, insecure upload, sensitive data disclosure).
- Store secrets exclusively in user-secrets / environment variables / managed secret stores; never commit credentials to Git.
- Enable dependency vulnerability scanning (e.g., NuGet audit, `npm audit`, Dependabot) and secret scanning in GitHub.

### 10.2 File Upload & Download Controls

- Maintain a strict allow-list of permitted extensions and MIME types (e.g., `.pdf`, `.docx`, `.pptx`, `.png`, `.jpg` — finalized per Appendix D).
- Validate **file signatures (magic bytes)** server-side; never trust client filename or `Content-Type` header alone.
- Explicitly reject active/executable content (`.html`, `.htm`, `.svg`, `.js`, `.exe`, scripts, macros if disallowed).
- Enforce configurable maximum upload size and request body limits.
- Store files using random generated `StorageKey` values outside the web root or in private object storage; store only sanitized original filenames as metadata.
- Serve downloads through an authorized API endpoint with `Content-Disposition: attachment` and `X-Content-Type-Options: nosniff`.
- Plan malware scanning (e.g., ClamAV / cloud scanner) before institutional production deployment.

### 10.3 Privacy and Data Minimization

- Collect only data necessary for academic project administration.
- Use **synthetic names, IDs, emails, and projects** in all public seeds, screenshots, and demos.
- Never commit grades, contact details, disciplinary notes, or private student files to the public repository.
- Define retention, archival, and deletion policies with the institution prior to production launch.
- Sanitize CSV exports against spreadsheet formula injection (`=`, `+`, `-`, `@` prefixes).
- Display a clear privacy notice and "non-production demo" banner on public demo instances.

### 10.4 Audit Events

Record `ActorUserId`, `Action`, `EntityType`, `EntityId`, `Outcome`, `CorrelationId`, `OccurredAtUtc`, and a sanitized `SafeChangeSummary` for:
- Sign-in lockouts, account activation/deactivation, and role assignments.
- Deadline and capacity overrides.
- Group leadership transfers, membership overrides, and dissolutions.
- Proposal submissions, review decisions, and change-request decisions.
- Supervisor allocations and reassignments.
- Document uploads and restricted downloads.
- Evaluation assignments, score submissions, moderation edits, and final result publication.
- Administrative report exports.

**Never** log passwords, tokens, antiforgery values, full document bytes, or unnecessary personal data.

---

## 11. Testing and Quality Assurance Strategy

| Test Level | Scope | Tools |
| :--- | :--- | :--- |
| **Domain / Unit** | Group rules, cycle dates, status transitions, weight/score calculations, rounding, CSV sanitization. | xUnit |
| **Application** | Use-case orchestration, authorization decisions, override rules, audit log emission. | xUnit, fakes/mocks |
| **API Integration** | HTTP contracts, Problem Details, EF Core migrations/constraints (including filtered unique indexes), cookie+CSRF auth, `403`/`404` checks. | `WebApplicationFactory`, SQL Server test container/DB |
| **Frontend Component** | Form validation, state preservation, role-aware menus, empty/error states, accessibility assertions. | Vitest, React Testing Library |
| **End-to-End** | Full Student → Coordinator → Supervisor → Evaluator → Student results lifecycle. | Playwright |
| **Security** | IDOR/horizontal privilege tests, upload spoofing/magic-byte rejection, rate limits, CSRF, dependency audit. | Automated tests + OWASP checklist |
| **Performance** | Baseline read latency (p95 ≤ 500 ms at 50 VUs / 500 projects) and report export timing. | k6 |

### 11.1 Critical Acceptance Scenarios

1. Student signs in, creates a group, and invites an eligible classmate; duplicate active membership in the same cycle is rejected by the database.
2. Group submits a proposal within an open window; submission outside the window is blocked unless overridden and audited.
3. Coordinator requests revisions; group submits `v2` while `v1` and its review remain accessible to authorized reviewers.
4. Coordinator approves proposal and allocates a supervisor (triggering a soft capacity warning when applicable).
5. Assigned supervisor views the project and submits milestone feedback; an unrelated supervisor receives `404`.
6. Student uploads a valid PDF and downloads it safely; disguised executable/HTML files are rejected.
7. Evaluator views only assigned projects, submits rubric scores within bounds, and cannot access unassigned projects (`404`).
8. Coordinator confirms and publishes final results; students see only their own published results.
9. Audit history records every critical action above with matching `traceId` / `CorrelationId` and zero secret leakage.

### 11.2 Definition of Test Completion

- All critical workflow tests (unit, integration, E2E) pass in CI.
- Zero open critical or high security defects.
- Negative authorization tests cover every sensitive role/resource combination.
- Clean checkout builds, migrates, and seeds reproducibly.
- Known limitations are documented in release notes.

---

## 12. Deployment, Operations, and CI/CD

### 12.1 Environments

| Environment | Purpose | Data Policy |
| :--- | :--- | :--- |
| **Local development** | Individual developer work | Synthetic seed data only. |
| **CI** | Build and automated checks on PRs/commits | Ephemeral test data (Testcontainers/SQL Server). |
| **Staging / Demo** | Release candidate verification & portfolio demo | Synthetic/anonymized data only; labelled non-production. |
| **Production / Pilot** | Real institutional use after sign-off | Institutionally governed, encrypted backups, restricted access. |

### 12.2 Deployment Design

- **Frontend:** Static hosting or containerized web server (Nginx) serving built Vite assets.
- **Backend:** Containerized ASP.NET Core Web API behind TLS-terminating reverse proxy.
- **Database:** SQL Server with restricted network access, automated backups, and reviewed migration scripts.
- **File storage:** Private persistent volume or private object storage (never publicly readable).
- **Secrets:** Managed environment variables or cloud secret manager; zero secrets in Git or container layers.
- **Health & logs:** `/health/live` and `/health/ready` endpoints; structured logs with retention and access controls.

### 12.3 CI Pipeline (GitHub Actions)

1. Checkout source and install pinned .NET and Node toolchains (`global.json`, `.nvmrc`).
2. Restore NuGet and npm packages (using lockfiles).
3. Run formatting, linting, and static checks (`dotnet format --verify-no-changes`, ESLint, `tsc --noEmit`).
4. Build backend and frontend.
5. Run unit, integration (against ephemeral SQL Server), and component tests.
6. Run dependency/vulnerability audit checks.
7. Build container images where configured and publish test/coverage artifacts.
8. Deploy only via a protected, authorized release workflow after review.

### 12.4 Backup and Recovery

Before any production pilot, document database backup frequency, retention, encryption at rest, restore owner, and RPO/RTO. Private file storage must be backed up consistently with `Document` database metadata. **A backup is not verified until an end-to-end restore test succeeds.**

---

## 13. Documentation and GitHub Repository Standards

### 13.1 Canonical Repository Structure

Matches [Section 6.2](#62-architectural-style--layer-dependencies) verbatim (`backend/FypManagement.sln`, `backend/src/`, `backend/tests/`, `frontend/fyp-management-ui/`, `database/`, `docs/`, `.github/`, `global.json`, `.nvmrc`, `.env.example`, `docker-compose.yml`, `LICENSE`, `README.md`, `CONTRIBUTING.md`, `CHANGELOG.md`).

### 13.2 Required Documentation

- **README:** Overview, features, stack, architecture diagram, screenshots, quick start, test commands, and synthetic demo credentials policy.
- **Requirements:** This cleaned specification (`docs/requirements/srs.md`) plus approved change log.
- **Architecture:** Context, component, and deployment diagrams plus ADRs (Architecture Decision Records).
- **Database:** ERD, data dictionary, migration guide, and synthetic seed explanation.
- **API:** OpenAPI spec export and auth/CSRF/error-handling notes.
- **User Guide:** Task-based guides per role.
- **Operations:** Configuration keys, deployment steps, backup/restore runbook, and troubleshooting.
- **Security:** Threat assumptions, controls, upload/export hardening, and known limitations.

### 13.3 Git Workflow

- Keep `main` protected and always releasable (require PR reviews + passing CI checks).
- Use short-lived feature branches (e.g., `feature/proposal-versioning`, `fix/group-cycle-uniqueness`).
- Use descriptive Conventional Commit messages (e.g., `feat: add proposal version submission`).
- Tag releases (`v0.1.0-alpha`, `v0.5.0-beta`, `v1.0.0`).
- Never commit build outputs, local DB files, `.env`/secrets, real personal data, or uploaded files.

### 13.4 Suggested Repository Topics

`aspnet-core`, `dotnet`, `react`, `typescript`, `sql-server`, `entity-framework-core`, `university-management`, `project-management`, `fyp`, `clean-architecture`, `full-stack`

---

## 14. Delivery Phases and Acceptance Criteria

| Phase | Deliverables | Exit Criteria |
| :--- | :--- | :--- |
| **0. Discovery** | Validated v1.1 SRS, personas, open decisions prioritized. | First-release workflow and baseline choices agreed. |
| **1. Foundation** | GitHub repo, branch protection, pinned toolchains, solution/React skeletons, Docker Compose, CI skeleton. | Clean checkout builds and passes basic CI checks. |
| **2. Identity & Config** | Identity cookie+CSRF auth, 6 roles, departments/programs/sessions/cycles, synthetic seed. | Role/separation-of-duties and cycle rules pass tests. |
| **3. Groups & Proposals** | Student profiles, groups, invitations, cycle uniqueness, proposal versions, reviews. | End-to-end proposal lifecycle passes tests. |
| **4. Allocation & Progress** | Supervisor profiles/preferences, allocation with capacity warning, milestones, feedback. | Assigned supervision workflow and `404` isolation pass. |
| **5. Documents & Evaluation** | Secure upload/download, events, panels, project assignments, rubrics, scores, moderation, release. | File security and grading math tests pass. |
| **6. Reporting & Polish** | Full dashboards, announcements, search, CSV export, audit viewer, WCAG/UX polish, k6 check. | Reports respect row-level authorization & NFR targets. |
| **7. Release** | Full docs, demo deployment, screenshots, Playwright suite, `v1.0.0` tag. | Acceptance checklist passes; known limitations noted. |

### 14.1 MVP Boundary

The initial **Alpha / MVP release (`v0.1.0-alpha`)** covers **Phases 1–4**: authentication, RBAC + resource isolation, academic cycles, student groups & invitations, proposal submission/review, supervisor allocation, milestones/feedback, basic dashboards, audit logging, and CI. Documents, Evaluation, Notifications, and Reports/Exports ship in **Phases 5–6** toward `v1.0.0`, though their entities and FKs are modeled upfront.

### 14.2 Release Acceptance Checklist

- [ ] All `Must` requirements implemented (or explicitly deferred with recorded approval).
- [ ] All critical acceptance scenarios (`11.1`) pass in a clean environment.
- [ ] Negative authorization tests cover every sensitive role/resource pair (`403`/`404`).
- [ ] Migrations and synthetic seed scripts run idempotently.
- [ ] Zero secrets or real student records exist in Git history or repository.
- [ ] README, setup guide, API docs, and role user guides are up to date.
- [ ] CI checks pass; release notes document known limitations.
- [ ] Public demo environment is visibly labelled as non-production.

---

## 15. Risks, Dependencies, and Mitigations

| Risk | Impact | Mitigation |
| :--- | :--- | :--- |
| Requirements drift during build | Rework and scope creep | Baseline v1.1 MVP, track changes via issues, enforce `Must` priority first. |
| AI-generated code introduces defects | Security, reliability, or layering bugs | Human review, strict layering tests, static analysis, and incremental PRs. |
| Sensitive data enters public repo | Privacy breach | Synthetic-only seed policy, secret scanning, PR reviews, `.gitignore`. |
| Authorization / IDOR gaps | Cross-group data exposure | Centralized policy/handler checks, `404` anti-enumeration, negative integration tests. |
| File upload abuse | Malicious or oversized files | Allow-list, magic-byte check, blocklist active formats, private storage, safe download headers. |
| Over-engineering | Delayed delivery | Modular monolith; defer microservices, SSO, and ERP integration. |
| Hosting cost / availability | Demo unavailable | Reproducible local `docker-compose.yml` plus low-cost/optional cloud hosting. |
| Unclear institutional policy | Workflow mismatch | Keep group limits, deadlines, co-supervision, rubrics, and rounding configurable. |

---

## 16. Implementation Backlog

### 16.1 MVP Backlog – Items 01–20 (Phases 1–4 + `v0.1.0-alpha`)

| Order | Work Item | Output |
| :---: | :--- | :--- |
| **01** | Create GitHub repository, configure branch protection on `main`, and add issue/PR templates. | Repository baseline |
| **02** | Add `README.md`, `LICENSE`, `.gitignore`, `CONTRIBUTING.md`, `global.json`, and `.nvmrc`. | Documentation & toolchain shell |
| **03** | Create `backend/FypManagement.sln` and layered .NET projects (`Api`, `Application`, `Domain`, `Infrastructure`, tests). | Backend skeleton |
| **04** | Create `frontend/fyp-management-ui` (React + TypeScript + Vite) and routing/layout shell. | Frontend skeleton |
| **05** | Add `.env.example`, `docker-compose.yml` (SQL Server + app), and safe config loading. | Local dev environment |
| **06** | Configure EF Core, `Guid` PK convention, UTC auditing, `RowVersion`, and initial migrations. | Database connectivity |
| **07** | Implement ASP.NET Core Identity cookie+CSRF auth, 6 roles, sign-out, and password reset flow. | Authentication foundation |
| **08** | Implement Departments, Programs, Categories, Academic Sessions, and FYP Cycles. | Cycle configuration |
| **09** | Implement Student and Supervisor profiles plus synthetic seed script. | Domain profiles & seed data |
| **10** | Implement Project Groups, `GroupInvitation`/join requests, `CycleId` uniqueness, leave/transfer rules. | Group management |
| **11** | Implement Project, `ProposalVersion`, `ProposalReview`, and `ChangeRequest` entities. | Proposal domain |
| **12** | Implement proposal draft/submit/versioning workflow with window checks. | Student proposal workflow |
| **13** | Implement proposal review decisions (`Approved`/`Rejected`/`RevisionRequired`) and history. | Coordinator review workflow |
| **14** | Implement supervisor capacity tracking, optional preferences, and allocation history with warnings. | Allocation workflow |
| **15** | Implement milestone templates and project milestone instantiation. | Progress tracking model |
| **16** | Implement progress submission and supervisor feedback review loop. | Supervisor feedback workflow |
| **17** | Build role-aware MVP dashboards (Student, Supervisor, Coordinator, Admin). | Core frontend screens |
| **18** | Implement immutable `AuditLog`, `403`/`404` resource handlers, and negative auth tests. | Security baseline |
| **19** | Add GitHub Actions CI pipeline (format, lint, build, unit/integration tests, audit). | Automated quality gate |
| **20** | Complete setup/MVP docs and tag `v0.1.0-alpha`. | Portfolio-ready alpha milestone |

### 16.2 Post-MVP Backlog – Items 21–26 (Phases 5–7 + `v1.0.0`)

| Order | Work Item | Output |
| :---: | :--- | :--- |
| **21** | Implement private `Document` upload/download with magic-byte validation, headers, and versioning. | Secure document management |
| **22** | Implement `EvaluationEvent`, `EvaluationPanel`, `EvaluationAssignment`, `RubricCriterion`, and `EvaluationScore`. | Evaluation domain & rubrics |
| **23** | Implement evaluator scoring, aggregation math, optional moderation, and confirmed result publication. | Evaluation & grading workflow |
| **24** | Implement in-app `Notification` service, email abstraction, and cycle `Announcement`s. | Notifications & announcements |
| **25** | Implement project search, HOD/Evaluator dashboards, filtered reports, CSV export (injection-safe), and audit viewer. | Reporting & observability |
| **26** | Run Playwright E2E, k6 baseline check, WCAG 2.2 AA pass, finalize docs/screenshots, and tag `v1.0.0`. | Full release |

---

## Appendix A – Status Model

| Object | Statuses | Notes |
| :--- | :--- | :--- |
| **FYP Cycle** | `Draft`, `Open`, `InProgress`, `Closed`, `Archived` | Only Coordinator / HOD Admin changes cycle state. |
| **Group** | `Forming`, `Submitted`, `Approved`, `Rejected`, `Dissolved` | Membership locked after proposal approval unless overridden. |
| **Group Invitation** | `Pending`, `Accepted`, `Declined`, `Expired`, `Cancelled` | Expired invitations cannot be accepted. |
| **Project** | `Draft`, `ProposalSubmitted`, `UnderReview`, `RevisionRequired`, `Approved`, `Active`, `Completed`, `Cancelled` | All state transitions validated in Domain layer. |
| **Change Request** | `Pending`, `Approved`, `Rejected` | Applies to approved proposals (`FR-PROP-06`). |
| **Milestone** | `NotStarted`, `InProgress`, `Submitted`, `ChangesRequested`, `Approved` *(+ derived `Overdue`)* | `Overdue` computed when `DueDateUtc < now` and status != `Approved`. |
| **Evaluation Event** | `Draft`, `Scheduled`, `InProgress`, `Submitted`, `Moderated`, `Published` | `Published` requires explicit authorized confirmation. |
| **Evaluation Score** | `Draft`, `Submitted`, `Moderated` | Individual evaluator submission state. |

---

## Appendix B – Key Workflow Summary

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> ProposalSubmitted : Submit (open window)
    ProposalSubmitted --> UnderReview : Begin review
    UnderReview --> RevisionRequired : Request changes
    RevisionRequired --> ProposalSubmitted : Submit new version
    UnderReview --> Rejected : Reject
    UnderReview --> Approved : Approve
    Approved --> Active : Allocate supervisor
    Active --> Completed : Complete milestones & publish evaluation
    Active --> Cancelled : Cancel (authorized reason)
```

- **Evaluation flow:** `Draft` → `Scheduled` → `InProgress` → `Submitted` → `Moderated` *(optional)* → `Published` *(confirmed action)*.
- **Progress milestone flow:** `NotStarted` → `InProgress` → `Submitted` → `Approved` *(or `ChangesRequested` → `Submitted`)*.

---

## Appendix C – Definition of Done

- [ ] Linked to a tracked GitHub issue or accepted user story (referencing `FR-*` ID).
- [ ] Follows Clean Architecture layer boundaries and naming/DTO conventions.
- [ ] Server-side validation, resource-level authorization, error handling (`Problem Details`), and audit logging are implemented.
- [ ] Relevant automated tests (unit/integration/component/E2E) are added and pass.
- [ ] No secrets, personal data, or unapproved dependencies are introduced.
- [ ] OpenAPI/UI/user documentation is updated where behavior changed.
- [ ] Reviewed and merged via pull request with green CI checks.
- [ ] Demonstrable in local or staging environment using synthetic seed data.

---

## Appendix D – Open Decisions to Confirm Before Production

1. **Official group size range** (`MinGroupSize` / `MaxGroupSize`) and exception approval rules.
2. **Supervisor selection policy:** coordinator-only allocation vs. student preferences vs. supervisor interest bids.
3. **Co-supervision policy:** single primary supervisor vs. optional co-supervisors.
4. **Proposal review authority:** coordinator-only, committee review, or optional supervisor pre-review.
5. **Milestone schedule:** exact names, due dates, deliverables, and weight percentages.
6. **Evaluation panel policy:** panel size, conflict-of-interest rules, rubric weights (must sum to `100%`?), and moderation triggers.
7. **Grade calculation & publication rules:** cross-evaluator aggregation (mean/weighted/consensus), decimal rounding point, and what detail students see after publication.
8. **Document rules:** exact allowed extensions, max file sizes, malware scanning vendor, and retention period.
9. **Institutional governance:** SSO/IdP timeline, privacy notice text, data residency, backup RPO/RTO, and restore ownership.
10. **Multi-department rollout:** confirm whether release 1 serves strictly one department or multiple departments/campuses from day one.

---

*End of specification (v1.1). Validate academic rules, privacy obligations, security controls, hosting, backups, and institutional approvals before using with real university records.*
