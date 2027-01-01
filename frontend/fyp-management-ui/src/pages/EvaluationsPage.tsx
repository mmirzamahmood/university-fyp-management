import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, apiGet, apiPost, apiPut } from '../api/client'
import type { EvaluationEvent, FypCycle } from '../api/types'
import { StatusBadge } from '../components/StatusBadge'
import { useAuth } from '../context/AuthContext'

export function EvaluationsPage() {
  const { user, hasRole } = useAuth()
  const [events, setEvents] = useState<EvaluationEvent[]>([])
  const [cycles, setCycles] = useState<FypCycle[]>([])
  const [title, setTitle] = useState('')
  const [cycleId, setCycleId] = useState('')
  const [eventDate, setEventDate] = useState('2027-05-15')
  const [scores, setScores] = useState<Record<string, string>>({})
  const [error, setError] = useState<string | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  const loadData = useCallback(async () => {
    if (!user) return
    try {
      const [evRes, cycRes] = await Promise.all([
        apiGet<EvaluationEvent[]>('/evaluation-events'),
        apiGet<FypCycle[]>('/fyp-cycles'),
      ])
      setEvents(evRes.data)
      setCycles(cycRes.data)
      if (!cycleId && cycRes.data[0]) setCycleId(cycRes.data[0].id)
      setError(null)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Unable to load evaluation events.')
    }
  }, [user, cycleId])

  useEffect(() => {
    const t = setTimeout(() => { void loadData() }, 0)
    return () => clearTimeout(t)
  }, [loadData])

  const createEvent = async (e: FormEvent) => {
    e.preventDefault()
    setError(null); setNotice(null)
    try {
      await apiPost('/evaluation-events', {
        cycleId,
        title,
        eventDateUtc: new Date(`${eventDate}T09:00:00Z`).toISOString(),
        aggregationPolicy: 'CriterionAverageWeighted',
      })
      setTitle('')
      setNotice('Evaluation event created.')
      await loadData()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to create evaluation event.')
    }
  }

  const submitScores = async (ev: EvaluationEvent, projectId: string) => {
    setError(null); setNotice(null)
    try {
      const entries = ev.criteria.map((c) => ({
        rubricCriterionId: c.id,
        score: Number(scores[`${ev.id}:${projectId}:${c.id}`] ?? 0),
        comments: 'Submitted via Evaluation Workspace.',
      }))
      await apiPut(`/evaluation-events/${ev.id}/projects/${projectId}/scores`, { scores: entries })
      setNotice('Scores submitted successfully.')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Score submission failed.')
    }
  }

  const publishEvent = async (eventId: string) => {
    if (!window.confirm('Publish final evaluation results to students? This action cannot be undone.')) {
      return
    }
    setError(null); setNotice(null)
    try {
      await apiPost(`/evaluation-events/${eventId}/publish`, { confirmPublication: true })
      setNotice('Evaluation results published.')
      await loadData()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to publish event.')
    }
  }

  if (!user) {
    return <section className="surface"><h1 className="page-title">Evaluations</h1><Link to="/login" className="btn btn-primary">Sign In</Link></section>
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">Evaluations &amp; Grading</h1>
        <p className="page-description">Manage evaluation events, weighted rubrics (decimal precision), assigned project scoring, and confirmed result publication.</p>
      </header>

      {error && <div className="callout callout--warn" role="alert" style={{ marginBottom: '1rem' }}>{error}</div>}
      {notice && <div className="callout" role="status" style={{ marginBottom: '1rem' }}>{notice}</div>}

      {hasRole('FypCoordinator', 'HodAdmin') && (
        <section className="surface" style={{ marginBottom: '1.5rem' }}>
          <h2 className="section-heading">Create Evaluation Event</h2>
          <form onSubmit={(e) => void createEvent(e)} style={{ display: 'flex', gap: '0.75rem', flexWrap: 'wrap', alignItems: 'flex-end' }}>
            <div className="field">
              <label htmlFor="ev-cycle">Cycle</label>
              <select id="ev-cycle" value={cycleId} onChange={(e) => setCycleId(e.target.value)}>
                {cycles.map((c) => <option key={c.id} value={c.id}>{c.code}</option>)}
              </select>
            </div>
            <div className="field" style={{ flex: 1, minWidth: 200 }}>
              <label htmlFor="ev-title">Title</label>
              <input id="ev-title" value={title} onChange={(e) => setTitle(e.target.value)} required placeholder="Final Capstone Defense" />
            </div>
            <div className="field">
              <label htmlFor="ev-date">Date</label>
              <input id="ev-date" type="date" value={eventDate} onChange={(e) => setEventDate(e.target.value)} required />
            </div>
            <button type="submit" className="btn btn-primary">Create Event</button>
          </form>
        </section>
      )}

      {events.length === 0 ? (
        <section className="surface"><p style={{ color: 'var(--color-ink-muted)', margin: 0 }}>No evaluation events visible for your role.</p></section>
      ) : events.map((ev) => (
        <section key={ev.id} className="surface section-block">
          <div className="status-row">
            <div>
              <h2 className="section-heading" style={{ marginBottom: 2 }}>{ev.title}</h2>
              <span className="mono" style={{ fontSize: '0.82rem', color: 'var(--color-ink-muted)' }}>{ev.cycleCode} • {new Date(ev.eventDateUtc).toLocaleDateString()}</span>
            </div>
            <div style={{ display: 'flex', gap: '0.5rem', alignItems: 'center' }}>
              <StatusBadge tone={ev.status === 'Published' ? 'ok' : 'info'} label={ev.status} />
              {hasRole('FypCoordinator', 'HodAdmin') && ev.status !== 'Published' && (
                <button type="button" className="btn btn-primary" onClick={() => void publishEvent(ev.id)}>
                  Publish Results
                </button>
              )}
            </div>
          </div>

          <h3 style={{ fontSize: '0.9rem', marginTop: '1rem' }}>Rubric Criteria</h3>
          <div className="table-wrap">
            <table className="data-table">
              <thead><tr><th>Criterion</th><th>Max Score</th><th>Weight (%)</th></tr></thead>
              <tbody>
                {ev.criteria.map((c) => (
                  <tr key={c.id}>
                    <td>{c.name}</td>
                    <td className="mono">{c.maxScore.toFixed(2)}</td>
                    <td className="mono">{c.weight.toFixed(2)}%</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {ev.assignments.length > 0 && (
            <div style={{ marginTop: '1rem' }}>
              <h3 style={{ fontSize: '0.9rem' }}>Assigned Projects</h3>
              {ev.assignments.map((a) => (
                <div key={a.id} style={{ borderTop: '1px solid var(--color-border)', paddingTop: '0.75rem', marginTop: '0.5rem' }}>
                  <strong>{a.projectCode} — {a.projectTitle}</strong> (Evaluator: {a.evaluatorName})
                  {user.id === a.evaluatorUserId && ev.status !== 'Published' && (
                    <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap', marginTop: 8, alignItems: 'flex-end' }}>
                      {ev.criteria.map((c) => (
                        <div className="field" key={c.id}>
                          <label htmlFor={`sc-${a.id}-${c.id}`} style={{ fontSize: '0.75rem' }}>{c.name} (/{c.maxScore})</label>
                          <input
                            id={`sc-${a.id}-${c.id}`}
                            type="number"
                            step="0.01"
                            min={0}
                            max={c.maxScore}
                            style={{ width: 90 }}
                            value={scores[`${ev.id}:${a.projectId}:${c.id}`] ?? ''}
                            onChange={(e) => setScores((p) => ({ ...p, [`${ev.id}:${a.projectId}:${c.id}`]: e.target.value }))}
                          />
                        </div>
                      ))}
                      <button type="button" className="btn btn-primary" onClick={() => void submitScores(ev, a.projectId)}>
                        Save Scores
                      </button>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </section>
      ))}
    </>
  )
}
