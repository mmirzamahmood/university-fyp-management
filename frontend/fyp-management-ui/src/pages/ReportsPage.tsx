import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, apiDownloadCsv, apiGet, apiGetRaw } from '../api/client'
import type {
  AuditLogItem,
  EvaluationReportRow,
  PagedResponse,
  ProjectStatusCount,
  SupervisorWorkloadRow,
} from '../api/types'
import { StatusBadge } from '../components/StatusBadge'
import { useAuth } from '../context/AuthContext'

export function ReportsPage() {
  const { user, hasRole } = useAuth()
  const [statusRows, setStatusRows] = useState<ProjectStatusCount[]>([])
  const [workloadRows, setWorkloadRows] = useState<SupervisorWorkloadRow[]>([])
  const [evalRows, setEvalRows] = useState<EvaluationReportRow[]>([])
  const [auditLogs, setAuditLogs] = useState<AuditLogItem[]>([])
  const [error, setError] = useState<string | null>(null)

  const loadData = useCallback(async () => {
    if (!user) return
    try {
      if (hasRole('FypCoordinator', 'HodAdmin')) {
        const [sRes, wRes, eRes] = await Promise.all([
          apiGet<ProjectStatusCount[]>('/reports/project-status'),
          apiGet<SupervisorWorkloadRow[]>('/reports/supervisor-workload'),
          apiGet<EvaluationReportRow[]>('/reports/evaluations'),
        ])
        setStatusRows(sRes.data)
        setWorkloadRows(wRes.data)
        setEvalRows(eRes.data)
      }
      if (hasRole('FypCoordinator', 'HodAdmin', 'SystemAdmin')) {
        const aRes = await apiGetRaw<PagedResponse<AuditLogItem>>('/audit-logs?page=1&pageSize=25')
        setAuditLogs(aRes.items)
      }
      setError(null)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Unable to load reports.')
    }
  }, [user, hasRole])

  useEffect(() => {
    const t = setTimeout(() => { void loadData() }, 0)
    return () => clearTimeout(t)
  }, [loadData])

  if (!user) {
    return <section className="surface"><h1 className="page-title">Reports &amp; Audit</h1><Link to="/login" className="btn btn-primary">Sign In</Link></section>
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">Reports &amp; Audit Trail</h1>
        <p className="page-description">Department analytics, injection-safe CSV exports, and immutable audit log inspection.</p>
      </header>

      {error && <div className="callout callout--warn" role="alert" style={{ marginBottom: '1rem' }}>{error}</div>}

      {hasRole('FypCoordinator', 'HodAdmin') && (
        <>
          <div className="grid-2">
            <section className="surface">
              <div className="status-row" style={{ marginBottom: '0.75rem' }}>
                <h2 className="section-heading" style={{ margin: 0 }}>Project Status</h2>
                <button type="button" className="btn btn-secondary" onClick={() => void apiDownloadCsv('/reports/project-status?format=csv', 'project-status.csv')}>
                  Export CSV
                </button>
              </div>
              <div className="table-wrap">
                <table className="data-table data-table--compact">
                  <thead><tr><th>Status</th><th>Count</th></tr></thead>
                  <tbody>
                    {statusRows.map((r) => <tr key={r.status}><td>{r.status}</td><td className="mono">{r.count}</td></tr>)}
                  </tbody>
                </table>
              </div>
            </section>

            <section className="surface">
              <div className="status-row" style={{ marginBottom: '0.75rem' }}>
                <h2 className="section-heading" style={{ margin: 0 }}>Supervisor Workload</h2>
                <button type="button" className="btn btn-secondary" onClick={() => void apiDownloadCsv('/reports/supervisor-workload?format=csv', 'supervisor-workload.csv')}>
                  Export CSV
                </button>
              </div>
              <div className="table-wrap">
                <table className="data-table data-table--compact">
                  <thead><tr><th>Supervisor</th><th>Load</th><th>Status</th></tr></thead>
                  <tbody>
                    {workloadRows.map((r) => (
                      <tr key={r.supervisorProfileId}>
                        <td>{r.fullName}</td>
                        <td className="mono">{r.activeProjects}/{r.maxCapacity}</td>
                        <td><StatusBadge tone={r.isOverCapacity ? 'error' : 'ok'} label={r.isOverCapacity ? 'Over Capacity' : 'Within Capacity'} /></td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </section>
          </div>

          <section className="surface section-block">
            <div className="status-row" style={{ marginBottom: '0.75rem' }}>
              <h2 className="section-heading" style={{ margin: 0 }}>Evaluation Summary</h2>
              <button type="button" className="btn btn-secondary" onClick={() => void apiDownloadCsv('/reports/evaluations?format=csv', 'evaluations.csv')}>
                Export CSV
              </button>
            </div>
            <div className="table-wrap">
              <table className="data-table">
                <thead><tr><th>Event</th><th>Project</th><th>Status</th><th>Score (/100)</th></tr></thead>
                <tbody>
                  {evalRows.map((r, i) => (
                    <tr key={`${r.projectCode}-${i}`}>
                      <td>{r.eventTitle}</td>
                      <td>{r.projectCode} — {r.projectTitle}</td>
                      <td>{r.eventStatus}</td>
                      <td className="mono">{r.finalScoreOutOf100.toFixed(2)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </section>
        </>
      )}

      <section className="surface section-block">
        <h2 className="section-heading">Audit Logs (Immutable)</h2>
        <div className="table-wrap">
          <table className="data-table">
            <thead><tr><th>Time (UTC)</th><th>Action</th><th>Entity</th><th>Outcome</th><th>Summary</th></tr></thead>
            <tbody>
              {auditLogs.map((a) => (
                <tr key={a.id}>
                  <td className="mono" style={{ whiteSpace: 'nowrap' }}>{new Date(a.occurredAtUtc).toISOString().replace('T', ' ').slice(0, 19)}</td>
                  <td className="mono">{a.action}</td>
                  <td>{a.entityType}</td>
                  <td><StatusBadge tone={a.outcome === 'Succeeded' ? 'ok' : 'error'} label={a.outcome} /></td>
                  <td>{a.safeChangeSummary}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </>
  )
}
