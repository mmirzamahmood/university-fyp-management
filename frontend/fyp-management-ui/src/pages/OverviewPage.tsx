import { useCallback, useEffect, useState } from 'react'
import { fetchSystemInfo, getApiBaseUrl, type SystemInfo } from '../api/client'
import { StatusBadge } from '../components/StatusBadge'

interface RoleSummary {
  role: string
  scope: string
}

const ROLE_SUMMARIES: RoleSummary[] = [
  {
    role: 'Student',
    scope: 'Manage own profile, project group, invitations, proposal drafts, and milestone updates.',
  },
  {
    role: 'Supervisor',
    scope: 'Review assigned projects, record milestone feedback, and manage expertise capacity.',
  },
  {
    role: 'FYP Coordinator',
    scope: 'Configure cycles and rubrics, review proposals, allocate supervisors and panels.',
  },
  {
    role: 'HOD / Department Admin',
    scope: 'Oversee department progress, authorize overrides, and view consolidated reports.',
  },
  {
    role: 'Panel Evaluator',
    scope: 'Score assigned projects against configured rubrics with weighted decimal marks.',
  },
  {
    role: 'System Administrator',
    scope: 'Manage accounts, role assignments, and platform configuration without grading authority.',
  },
]

const DELIVERY_PHASES = [
  { phase: 'Phase 1', scope: 'Solution shell, UI routing, Docker Compose, CI pipeline', status: 'In Progress', tone: 'info' as const },
  { phase: 'Phase 2', scope: 'EF Core, Identity cookie + CSRF auth, 6 roles, cycles, synthetic seed', status: 'Planned', tone: 'warn' as const },
  { phase: 'Phase 3', scope: 'Student groups, invitations, cycle uniqueness, proposal versioning', status: 'Planned', tone: 'warn' as const },
  { phase: 'Phase 4', scope: 'Supervisor allocation, capacity warnings, milestones & feedback', status: 'Planned', tone: 'warn' as const },
  { phase: 'Phase 5', scope: 'Secure documents, evaluation panels, rubrics & publication', status: 'Planned', tone: 'warn' as const },
  { phase: 'Phase 6', scope: 'Dashboards, notifications, search, CSV exports & audit viewer', status: 'Planned', tone: 'warn' as const },
]

type ConnectionState =
  | { kind: 'loading' }
  | { kind: 'connected'; info: SystemInfo; traceId: string }
  | { kind: 'offline'; message: string }

export function OverviewPage() {
  const [connection, setConnection] = useState<ConnectionState>({ kind: 'loading' })
  const [refreshCount, setRefreshCount] = useState(0)

  const handleRetry = useCallback(() => {
    setConnection({ kind: 'loading' })
    setRefreshCount((count) => count + 1)
  }, [])

  useEffect(() => {
    const controller = new AbortController()

    fetchSystemInfo(controller.signal)
      .then((result) => {
        if (!controller.signal.aborted) {
          setConnection({ kind: 'connected', info: result.data, traceId: result.traceId })
        }
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted) {
          return
        }
        const message =
          error instanceof Error ? error.message : 'Unable to reach the backend API.'
        setConnection({ kind: 'offline', message })
      })

    return () => controller.abort()
  }, [refreshCount])

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">University FYP &amp; Project Management System</h1>
        <p className="page-description">
          Role-based platform foundation for coordinating student groups, proposals,
          supervision, milestones, documents, and rubric-based evaluations across the
          department FYP lifecycle.
        </p>
      </header>

      <section className="surface" aria-labelledby="api-status-heading">
        <div className="status-row">
          <div>
            <h2 id="api-status-heading" className="section-heading" style={{ marginBottom: 4 }}>
              Backend API Connectivity
            </h2>
            <div style={{ fontSize: '0.875rem', color: 'var(--color-ink-muted)' }}>
              Endpoint: <span className="mono">{getApiBaseUrl()}/system/info</span>
            </div>
          </div>

          <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
            {connection.kind === 'loading' && (
              <StatusBadge tone="info" label="Checking API…" />
            )}
            {connection.kind === 'connected' && (
              <StatusBadge tone="ok" label="API Connected" />
            )}
            {connection.kind === 'offline' && (
              <StatusBadge tone="error" label="API Unreachable" />
            )}
            <button
              type="button"
              className="btn btn-secondary"
              onClick={handleRetry}
              disabled={connection.kind === 'loading'}
            >
              Retry
            </button>
          </div>
        </div>

        <div aria-live="polite">
          {connection.kind === 'connected' && (
            <dl className="meta-list">
              <dt>Phase</dt>
              <dd>{connection.info.phase}</dd>
              <dt>Version</dt>
              <dd className="mono">{connection.info.version}</dd>
              <dt>Environment</dt>
              <dd>{connection.info.environment}</dd>
              <dt>Server Time (UTC)</dt>
              <dd className="mono">{connection.info.utcNow}</dd>
              <dt>Trace ID</dt>
              <dd className="mono">{connection.traceId}</dd>
            </dl>
          )}

          {connection.kind === 'offline' && (
            <div className="callout callout--warn" style={{ marginTop: '1rem' }}>
              Could not reach the API service ({connection.message}). Start the backend with{' '}
              <span className="mono">docker compose up</span> or{' '}
              <span className="mono">dotnet run --project backend/src/FypManagement.Api</span>{' '}
              and select Retry.
            </div>
          )}
        </div>
      </section>

      <section className="section-block" aria-labelledby="roles-heading">
        <h2 id="roles-heading" className="section-heading">
          Defined Actor Roles (SRS v1.1 §3)
        </h2>
        <div className="grid-3">
          {ROLE_SUMMARIES.map((item) => (
            <article key={item.role} className="role-item">
              <h3>{item.role}</h3>
              <p>{item.scope}</p>
            </article>
          ))}
        </div>
      </section>

      <section className="section-block" aria-labelledby="roadmap-heading">
        <h2 id="roadmap-heading" className="section-heading">
          Delivery Phases (SRS v1.1 §14)
        </h2>
        <div className="table-wrap">
          <table className="data-table">
            <thead>
              <tr>
                <th scope="col">Phase</th>
                <th scope="col">Scope</th>
                <th scope="col">Status</th>
              </tr>
            </thead>
            <tbody>
              {DELIVERY_PHASES.map((row) => (
                <tr key={row.phase}>
                  <td>
                    <strong>{row.phase}</strong>
                  </td>
                  <td>{row.scope}</td>
                  <td>
                    <StatusBadge tone={row.tone} label={row.status} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </>
  )
}
