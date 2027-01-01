import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { apiGet, apiGetRaw, apiPost, fetchSystemInfo, getApiBaseUrl, type SystemInfo } from '../api/client'
import type { DashboardSummary, NotificationItem, PagedResponse } from '../api/types'
import { StatusBadge } from '../components/StatusBadge'
import { useAuth } from '../context/AuthContext'

type ConnectionState =
  | { kind: 'loading' }
  | { kind: 'connected'; info: SystemInfo; traceId: string }
  | { kind: 'offline'; message: string }

export function OverviewPage() {
  const { user } = useAuth()
  const [connection, setConnection] = useState<ConnectionState>({ kind: 'loading' })
  const [refreshCount, setRefreshCount] = useState(0)
  const [dashboard, setDashboard] = useState<DashboardSummary | null>(null)
  const [notifications, setNotifications] = useState<NotificationItem[]>([])

  const handleRetry = useCallback(() => {
    setConnection({ kind: 'loading' })
    setRefreshCount((c) => c + 1)
  }, [])

  useEffect(() => {
    const controller = new AbortController()
    fetchSystemInfo(controller.signal)
      .then((res) => {
        if (!controller.signal.aborted) {
          setConnection({ kind: 'connected', info: res.data, traceId: res.traceId })
        }
      })
      .catch((error: unknown) => {
        if (!controller.signal.aborted) {
          setConnection({
            kind: 'offline',
            message: error instanceof Error ? error.message : 'Unable to reach the backend API.',
          })
        }
      })
    return () => controller.abort()
  }, [refreshCount])

  useEffect(() => {
    if (!user) return
    const controller = new AbortController()
    apiGet<DashboardSummary>('/dashboard/summary', controller.signal)
      .then((res) => {
        if (!controller.signal.aborted) setDashboard(res.data)
      })
      .catch(() => {})
    apiGetRaw<PagedResponse<NotificationItem>>('/notifications?page=1&pageSize=10', controller.signal)
      .then((res) => {
        if (!controller.signal.aborted) setNotifications(res.items)
      })
      .catch(() => {})
    return () => controller.abort()
  }, [user, refreshCount])

  const markRead = async (id: string) => {
    await apiPost(`/notifications/${id}/read`)
    setRefreshCount((c) => c + 1)
  }

  const markAllRead = async () => {
    await apiPost('/notifications/read-all')
    setRefreshCount((c) => c + 1)
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">
          {user ? `${user.fullName} — ${dashboard?.primaryRole ?? user.roles[0]} Dashboard` : 'ProMent — University FYP & Project Management System'}
        </h1>
        <p className="page-description">
          {user
            ? 'Live overview of your assigned projects, deadlines, announcements, and notifications.'
            : 'Complete role-based academic platform covering student groups, proposal versioning, supervisor allocation, milestones, documents, rubric-based evaluations, and reporting.'}
        </p>
      </header>

      {user && dashboard ? (
        <>
          <section className="grid-3" aria-label="Key metrics">
            <article className="surface">
              <div style={{ fontSize: '0.82rem', color: 'var(--color-ink-muted)' }}>Visible Projects</div>
              <div style={{ fontSize: '2rem', fontWeight: 700, marginTop: 4 }}>{dashboard.totalProjects}</div>
            </article>
            <article className="surface">
              <div style={{ fontSize: '0.82rem', color: 'var(--color-ink-muted)' }}>Pending Proposal Reviews</div>
              <div style={{ fontSize: '2rem', fontWeight: 700, marginTop: 4 }}>{dashboard.pendingProposalReviews}</div>
            </article>
            <article className="surface">
              <div style={{ fontSize: '0.82rem', color: 'var(--color-ink-muted)' }}>Overdue Milestones</div>
              <div style={{ fontSize: '2rem', fontWeight: 700, marginTop: 4 }}>{dashboard.overdueMilestones}</div>
            </article>
          </section>

          <div className="grid-2 section-block">
            <section className="surface" aria-labelledby="announcements-heading">
              <h2 id="announcements-heading" className="section-heading">Announcements</h2>
              {dashboard.recentAnnouncements.length === 0 ? (
                <p style={{ color: 'var(--color-ink-muted)', margin: 0 }}>No active announcements.</p>
              ) : (
                <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                  {dashboard.recentAnnouncements.map((a) => (
                    <article key={a.id} style={{ borderBottom: '1px solid var(--color-border)', paddingBottom: '0.75rem' }}>
                      <strong>{a.title}</strong>
                      <p style={{ margin: '0.25rem 0 0', fontSize: '0.875rem', color: 'var(--color-ink-secondary)' }}>{a.body}</p>
                    </article>
                  ))}
                </div>
              )}
            </section>

            <section className="surface" aria-labelledby="notifications-heading">
              <div className="status-row" style={{ marginBottom: '0.75rem' }}>
                <h2 id="notifications-heading" className="section-heading" style={{ margin: 0 }}>
                  Notifications ({dashboard.unreadNotifications} unread)
                </h2>
                {dashboard.unreadNotifications > 0 && (
                  <button type="button" className="btn btn-secondary" onClick={() => void markAllRead()}>
                    Mark all read
                  </button>
                )}
              </div>
              {notifications.length === 0 ? (
                <p style={{ color: 'var(--color-ink-muted)', margin: 0 }}>You are all caught up.</p>
              ) : (
                <div style={{ display: 'flex', flexDirection: 'column', gap: '0.6rem' }}>
                  {notifications.map((n) => (
                    <div key={n.id} style={{ display: 'flex', justifyContent: 'space-between', gap: '0.75rem', borderBottom: '1px solid var(--color-border)', paddingBottom: '0.5rem' }}>
                      <div>
                        <strong style={{ fontSize: '0.9rem' }}>{n.title}</strong>
                        <p style={{ margin: '0.15rem 0 0', fontSize: '0.82rem', color: 'var(--color-ink-secondary)' }}>{n.message}</p>
                      </div>
                      {!n.readAtUtc && (
                        <button type="button" className="btn btn-secondary" onClick={() => void markRead(n.id)}>
                          Read
                        </button>
                      )}
                    </div>
                  ))}
                </div>
              )}
            </section>
          </div>
        </>
      ) : null}

      <section className="surface section-block" aria-labelledby="api-status-heading">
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
            {connection.kind === 'loading' && <StatusBadge tone="info" label="Checking API…" />}
            {connection.kind === 'connected' && <StatusBadge tone="ok" label="API Connected" />}
            {connection.kind === 'offline' && <StatusBadge tone="error" label="API Unreachable" />}
            <button type="button" className="btn btn-secondary" onClick={handleRetry} disabled={connection.kind === 'loading'}>
              Retry
            </button>
          </div>
        </div>

        <div aria-live="polite">
          {connection.kind === 'connected' && (
            <dl className="meta-list">
              <dt>Release</dt>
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
              Could not reach the API service ({connection.message}). Start the stack with{' '}
              <span className="mono">docker compose up --build</span> and select Retry.
            </div>
          )}
          {!user && (
            <div style={{ marginTop: '1rem' }}>
              <Link to="/login" className="btn btn-primary">
                Sign In to Workspace
              </Link>
            </div>
          )}
        </div>
      </section>
    </>
  )
}
