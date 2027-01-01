## Summary
<!-- Briefly explain what this PR changes and why. -->

## Linked Issue / Requirement
- Issue: #
- Requirement ID(s): `FR-...`

## Definition of Done Checklist
- [ ] Follows Clean Architecture layering (`Domain` stays dependency-free)
- [ ] Server-side validation, resource-level authorization (`403`/`404`), and Problem Details error handling applied
- [ ] Critical actions emit sanitized `AuditLog` entries with correlation ID (if applicable)
- [ ] Automated tests added/updated (including failure/authorization paths) and pass locally
- [ ] OpenAPI / UI / documentation updated where behavior changed
- [ ] No secrets, `.env` values, build outputs, or real personal data introduced
- [ ] Demonstrable locally using synthetic seed data

## Verification
<!-- List the exact commands run and their results. -->
