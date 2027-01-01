# Contributing to ProMent

Thank you for contributing to ProMent — the University FYP & Project Management System. Please follow these guidelines to keep the repository maintainable, secure, and portfolio-ready.

## Branching & Workflow

- Keep `main` protected and always releasable.
- Branch from `main` using short-lived descriptive branches:
  - `feature/<short-name>` (e.g., `feature/proposal-versioning`)
  - `fix/<short-name>` (e.g., `fix/group-cycle-uniqueness`)
  - `docs/<short-name>` (e.g., `docs/erd-update`)
  - `chore/<short-name>` (e.g., `chore/ci-setup`)
- Open a pull request for every change; wait for review and green CI checks before merging.

## Commit Messages

Use [Conventional Commits](https://www.conventionalcommits.org/):

- `feat: add proposal version submission`
- `fix: enforce single active group per student per cycle`
- `docs: update API response envelope examples`
- `test: add negative authorization test for unrelated supervisor`
- `chore: add .env.example and .gitignore`

## Architecture & Security Rules

- Respect Clean Architecture layering: `FypManagement.Domain` must **not** depend on EF Core, ASP.NET Core, or UI packages.
- Keep controllers thin; enforce business rules in Domain/Application layers.
- Enforce server-side RBAC **and** resource-level authorization checks (`404` for unauthorized resource ID lookups, `403` for missing role capabilities).
- Never commit secrets, `.env` files, build outputs, local databases, or real student/personal data. Use synthetic data only.

## Definition of Done

Every pull request must satisfy [Appendix C – Definition of Done](docs/requirements/srs.md#appendix-c--definition-of-done):

- Linked to an issue/requirement (`FR-*` ID where applicable)
- Follows layer, DTO, validation, error (`Problem Details`), and audit conventions
- Includes relevant automated tests (happy path + failure/authorization paths)
- Updates docs/OpenAPI when behavior changes
- Introduces no secrets or real-world personal data
