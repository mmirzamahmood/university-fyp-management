# Architecture Overview

ProMent is implemented as a modular monolith following Clean Architecture boundaries defined in [SRS v1.1 §6](../requirements/srs.md#6-solution-architecture-and-technology-decisions).

## Layer Dependencies

- `FypManagement.Domain` — Entities, enums, role constants, lifecycle state machines, and decimal `EvaluationMath`. **Zero external dependencies.**
- `FypManagement.Application` — DTOs, service interfaces, standardized envelopes (`ApiResponse<T>`, `PagedResponse<T>`), `FileSignatureValidator`, and `CsvFormulaSanitizer`. Depends only on `Domain`.
- `FypManagement.Infrastructure` — EF Core SQL Server `ApplicationDbContext`, ASP.NET Core Identity, migrations, `SeedDataService`, private local file storage, console email adapter, and concrete module services.
- `FypManagement.Api` — Thin `/api/v1` endpoints, cookie auth + CSRF antiforgery middleware, rate limiting, security headers, correlation IDs, RFC 9457 Problem Details exception handler, health checks, and OpenAPI (Development).
- `frontend/fyp-management-ui` — React 19 + TypeScript + Vite SPA with Vanilla CSS design tokens, cookie+CSRF client, and role-aware workspace routes.

## Locked Baseline Decisions

- **PKs:** UUIDv7 (`Guid.CreateVersion7()`)
- **Auth:** `HttpOnly`, `SameSite=Lax`, `Secure` (non-dev) Identity cookies + `X-XSRF-TOKEN` CSRF protection
- **Anti-enumeration:** `404 Not Found` for unauthorized specific resource ID lookups; `403 Forbidden` for missing role capability
- **Grades:** `decimal(7,2)` marks and `decimal(5,2)` weights
