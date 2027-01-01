import { StatusBadge } from '../components/StatusBadge'

interface PlannedModulePageProps {
  title: string
  description: string
  phase: string
  workItems: string
  requirements: string[]
}

export function PlannedModulePage({
  title,
  description,
  phase,
  workItems,
  requirements,
}: PlannedModulePageProps) {
  return (
    <>
      <header className="page-header">
        <h1 className="page-title">{title}</h1>
        <p className="page-description">{description}</p>
      </header>

      <section className="surface" aria-labelledby="module-status-heading">
        <div className="status-row">
          <h2 id="module-status-heading" className="section-heading" style={{ margin: 0 }}>
            Module Readiness
          </h2>
          <StatusBadge tone="warn" label={`Scheduled for ${phase}`} />
        </div>

        <p style={{ marginTop: '0.75rem', color: 'var(--color-ink-secondary)' }}>
          This workspace route is scaffolded as part of the Phase 1 navigation shell.
          Backing API endpoints, authorization policies, and data workflows are tracked under{' '}
          <strong>{workItems}</strong> in <span className="mono">docs/requirements/srs.md</span>.
        </p>

        <h3 style={{ margin: '1.25rem 0 0.25rem', fontSize: '0.9rem', color: 'var(--color-ink)' }}>
          Mapped Requirements
        </h3>
        <ul className="pill-list" aria-label="Mapped SRS requirement IDs">
          {requirements.map((req) => (
            <li key={req} className="req-tag">
              {req}
            </li>
          ))}
        </ul>
      </section>
    </>
  )
}
