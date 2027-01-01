# API Guide (`/api/v1`)

- OpenAPI specification is served in Development at `/openapi/v1.json`.
- Authentication uses Identity cookies (`FYPMS.Auth`) obtained from `POST /api/v1/auth/login`.
- State-changing requests (`POST`, `PUT`, `PATCH`, `DELETE`) require the `X-XSRF-TOKEN` header matching the `XSRF-TOKEN` cookie.
- Single-item responses return `{ data, traceId }`; paginated lists return `{ items, page, pageSize, totalCount, totalPages, traceId }`.
- Errors use RFC 9457 Problem Details (`application/problem+json`) with `traceId`.
- Report endpoints (`/api/v1/reports/*`) support `?format=csv` or `Accept: text/csv` with spreadsheet formula neutralization.
- Document uploads validate extension allow-list, declared MIME type, size limit, and magic bytes; downloads return `Content-Disposition: attachment` and `X-Content-Type-Options: nosniff`.
