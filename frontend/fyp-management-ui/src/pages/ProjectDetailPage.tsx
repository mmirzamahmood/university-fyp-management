import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ApiError, apiGet, apiPost, getApiBaseUrl } from '../api/client'
import type {
  ProjectDetail,
  ProjectEvaluationResult,
  ProjectMilestone,
  SupervisorProfile,
} from '../api/types'
import { StatusBadge } from '../components/StatusBadge'
import { useAuth } from '../context/AuthContext'

export function ProjectDetailPage() {
  const { id } = useParams<{ id: string }>()
  const { user, hasRole } = useAuth()
  const [project, setProject] = useState<ProjectDetail | null>(null)
  const [milestones, setMilestones] = useState<ProjectMilestone[]>([])
  const [results, setResults] = useState<ProjectEvaluationResult[]>([])
  const [supervisors, setSupervisors] = useState<SupervisorProfile[]>([])
  const [error, setError] = useState<string | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  const [proposalTitle, setProposalTitle] = useState('')
  const [proposalAbstract, setProposalAbstract] = useState('')
  const [problemStatement, setProblemStatement] = useState('')
  const [objectives, setObjectives] = useState('')
  const [methodology, setMethodology] = useState('')
  const [reviewComments, setReviewComments] = useState('')
  const [selectedSupId, setSelectedSupId] = useState('')
  const [ackOverCap, setAckOverCap] = useState(false)
  const [capReason, setCapReason] = useState('')
  const [progressNotes, setProgressNotes] = useState<Record<string, string>>({})
  const [feedbackNotes, setFeedbackNotes] = useState<Record<string, string>>({})
  const [uploadFile, setUploadFile] = useState<File | null>(null)

  const loadAll = useCallback(async () => {
    if (!user || !id) return
    try {
      const [pRes, mRes, rRes] = await Promise.all([
        apiGet<ProjectDetail>(`/projects/${id}`),
        apiGet<ProjectMilestone[]>(`/projects/${id}/milestones`),
        apiGet<ProjectEvaluationResult[]>(`/projects/${id}/results`).catch(() => ({ data: [] as ProjectEvaluationResult[] })),
      ])
      setProject(pRes.data)
      setProposalTitle(pRes.data.title)
      setMilestones(mRes.data)
      setResults(rRes.data)
      if (hasRole('FypCoordinator', 'HodAdmin')) {
        const sRes = await apiGet<SupervisorProfile[]>('/supervisors')
        setSupervisors(sRes.data)
        if (!selectedSupId && sRes.data[0]) setSelectedSupId(sRes.data[0].id)
      }
      setError(null)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Unable to load project.')
    }
  }, [user, id, hasRole, selectedSupId])

  useEffect(() => {
    const t = setTimeout(() => { void loadAll() }, 0)
    return () => clearTimeout(t)
  }, [loadAll])

  const submitProposal = async (saveAsDraft: boolean) => {
    if (!id) return
    setError(null); setNotice(null)
    try {
      await apiPost(`/projects/${id}/proposal-versions`, {
        title: proposalTitle,
        abstract: proposalAbstract,
        problemStatement,
        objectives,
        methodology,
        saveAsDraft,
      })
      setNotice(saveAsDraft ? 'Proposal draft saved.' : 'Proposal submitted.')
      await loadAll()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Proposal submission failed.')
    }
  }

  const reviewProposal = async (versionId: string, decision: 'Approved' | 'Rejected' | 'RevisionRequired') => {
    setError(null); setNotice(null)
    try {
      await apiPost(`/proposal-versions/${versionId}/reviews`, { decision, comments: reviewComments || `${decision} by reviewer.` })
      setReviewComments('')
      setNotice(`Proposal marked ${decision}.`)
      await loadAll()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Review failed.')
    }
  }

  const allocateSupervisor = async (e: FormEvent) => {
    e.preventDefault()
    if (!id || !selectedSupId) return
    setError(null); setNotice(null)
    try {
      const res = await apiPost<{ warning?: string }>(`/projects/${id}/supervisor-allocations`, {
        supervisorProfileId: selectedSupId,
        isPrimary: true,
        acknowledgeOverCapacity: ackOverCap,
        capacityOverrideReason: capReason || undefined,
      })
      setNotice(res.data.warning ? `Allocated with warning: ${res.data.warning}` : 'Supervisor allocated.')
      await loadAll()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Allocation failed.')
    }
  }

  const submitProgress = async (milestoneId: string) => {
    setError(null); setNotice(null)
    try {
      await apiPost(`/milestones/${milestoneId}/submissions`, { notes: progressNotes[milestoneId] ?? '' })
      setProgressNotes((prev) => ({ ...prev, [milestoneId]: '' }))
      setNotice('Milestone progress submitted.')
      await loadAll()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Progress submission failed.')
    }
  }

  const reviewSubmission = async (submissionId: string, decision: 'Approved' | 'ChangesRequested') => {
    setError(null); setNotice(null)
    try {
      await apiPost(`/progress-submissions/${submissionId}/review`, { decision, feedback: feedbackNotes[submissionId] ?? `${decision}.` })
      setNotice(`Progress marked ${decision}.`)
      await loadAll()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Progress review failed.')
    }
  }

  const handleUpload = async (e: FormEvent) => {
    e.preventDefault()
    if (!uploadFile || !id) return
    setError(null); setNotice(null)
    const form = new FormData()
    form.append('projectId', id)
    form.append('file', uploadFile)
    try {
      await apiPost('/documents', form)
      setUploadFile(null)
      setNotice('Document uploaded securely.')
      await loadAll()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Upload failed.')
    }
  }

  if (!user) {
    return <section className="surface"><h1 className="page-title">Sign In Required</h1><Link to="/login" className="btn btn-primary">Sign In</Link></section>
  }

  if (!project) {
    return (
      <section className="surface">
        <h1 className="page-title">Project Detail</h1>
        {error ? <div className="callout callout--warn" role="alert">{error}</div> : <p>Loading…</p>}
        <div style={{ marginTop: '1rem' }}><Link to="/projects" className="btn btn-secondary">Back to Projects</Link></div>
      </section>
    )
  }

  return (
    <>
      <header className="page-header">
        <div className="status-row">
          <div>
            <span className="mono" style={{ color: 'var(--color-ink-muted)', fontSize: '0.85rem' }}>{project.projectCode} • {project.cycleCode}</span>
            <h1 className="page-title" style={{ marginTop: 4 }}>{project.title}</h1>
          </div>
          <StatusBadge tone={project.status === 'Active' || project.status === 'Approved' ? 'ok' : project.status === 'RevisionRequired' ? 'warn' : 'info'} label={project.status} />
        </div>
        <p className="page-description">{project.summary}</p>
      </header>

      {error && <div className="callout callout--warn" role="alert" style={{ marginBottom: '1rem' }}>{error}</div>}
      {notice && <div className="callout" role="status" style={{ marginBottom: '1rem' }}>{notice}</div>}

      <div className="grid-2">
        <section className="surface">
          <h2 className="section-heading">Group Members ({project.groupCode})</h2>
          <ul>
            {project.members.map((m) => (
              <li key={m.studentId}>{m.fullName} (<span className="mono">{m.studentNumber}</span>){m.isLeader ? ' — Leader' : ''}</li>
            ))}
          </ul>
        </section>

        <section className="surface">
          <h2 className="section-heading">Supervisor Allocation</h2>
          {project.allocations.filter((a) => a.isActive).length === 0 ? (
            <p style={{ color: 'var(--color-ink-muted)' }}>No active supervisor assigned.</p>
          ) : (
            <ul>
              {project.allocations.filter((a) => a.isActive).map((a) => (
                <li key={a.id}>
                  <strong>{a.supervisorName}</strong> ({a.isPrimary ? 'Primary' : 'Co-supervisor'})
                  {a.capacityOverrideReason && <span> — Override: {a.capacityOverrideReason}</span>}
                </li>
              ))}
            </ul>
          )}

          {hasRole('FypCoordinator', 'HodAdmin') && (project.status === 'Approved' || project.status === 'Active') && (
            <form className="form-stack" style={{ marginTop: '1rem' }} onSubmit={(e) => void allocateSupervisor(e)}>
              <div className="field">
                <label htmlFor="alloc-sup">Assign Primary Supervisor</label>
                <select id="alloc-sup" value={selectedSupId} onChange={(e) => setSelectedSupId(e.target.value)}>
                  {supervisors.map((s) => (
                    <option key={s.id} value={s.id}>{s.fullName} ({s.activeProjectCount}/{s.maxCapacity})</option>
                  ))}
                </select>
              </div>
              <label style={{ fontSize: '0.85rem', display: 'flex', gap: 6, alignItems: 'center' }}>
                <input type="checkbox" checked={ackOverCap} onChange={(e) => setAckOverCap(e.target.checked)} />
                Acknowledge soft capacity warning if exceeded
              </label>
              {ackOverCap && (
                <div className="field">
                  <label htmlFor="cap-reason">Override reason</label>
                  <input id="cap-reason" value={capReason} onChange={(e) => setCapReason(e.target.value)} />
                </div>
              )}
              <button type="submit" className="btn btn-primary">Allocate Supervisor</button>
            </form>
          )}
        </section>
      </div>

      <section className="surface section-block">
        <h2 className="section-heading">Proposals &amp; Reviews ({project.proposalVersions.length} version(s))</h2>
        {project.proposalVersions.map((v) => (
          <article key={v.id} style={{ borderTop: '1px solid var(--color-border)', paddingTop: '0.75rem', marginTop: '0.75rem' }}>
            <div className="status-row">
              <strong>Version {v.versionNumber}: {v.title}</strong>
              <StatusBadge tone={v.isDraft ? 'warn' : 'info'} label={v.isDraft ? 'Draft' : 'Submitted'} />
            </div>
            <p style={{ fontSize: '0.875rem', color: 'var(--color-ink-secondary)' }}>{v.abstract}</p>
            {v.reviews.map((r) => (
              <div key={r.id} className="callout" style={{ marginTop: 6 }}>
                <strong>{r.decision}</strong> by {r.reviewerName}: {r.comments}
              </div>
            ))}
            {!v.isDraft && hasRole('FypCoordinator', 'HodAdmin') && (
              <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap', marginTop: 8 }}>
                <input placeholder="Review comments" value={reviewComments} onChange={(e) => setReviewComments(e.target.value)} style={{ flex: 1, minWidth: 200, padding: '0.35rem 0.6rem' }} />
                <button type="button" className="btn btn-primary" onClick={() => void reviewProposal(v.id, 'Approved')}>Approve</button>
                <button type="button" className="btn btn-secondary" onClick={() => void reviewProposal(v.id, 'RevisionRequired')}>Request Revision</button>
                <button type="button" className="btn btn-secondary" onClick={() => void reviewProposal(v.id, 'Rejected')}>Reject</button>
              </div>
            )}
          </article>
        ))}

        {hasRole('Student') && ['Draft', 'RevisionRequired', 'Rejected'].includes(project.status) && (
          <div className="form-stack" style={{ marginTop: '1.25rem', borderTop: '1px solid var(--color-border)', paddingTop: '1rem' }}>
            <h3 style={{ margin: 0, fontSize: '1rem' }}>Submit New Proposal Version</h3>
            <div className="field"><label htmlFor="prop-title">Title</label><input id="prop-title" value={proposalTitle} onChange={(e) => setProposalTitle(e.target.value)} /></div>
            <div className="field"><label htmlFor="prop-abs">Abstract</label><input id="prop-abs" value={proposalAbstract} onChange={(e) => setProposalAbstract(e.target.value)} /></div>
            <div className="field"><label htmlFor="prop-prob">Problem Statement</label><input id="prop-prob" value={problemStatement} onChange={(e) => setProblemStatement(e.target.value)} /></div>
            <div className="field"><label htmlFor="prop-obj">Objectives</label><input id="prop-obj" value={objectives} onChange={(e) => setObjectives(e.target.value)} /></div>
            <div className="field"><label htmlFor="prop-meth">Methodology</label><input id="prop-meth" value={methodology} onChange={(e) => setMethodology(e.target.value)} /></div>
            <div style={{ display: 'flex', gap: '0.5rem' }}>
              <button type="button" className="btn btn-secondary" onClick={() => void submitProposal(true)}>Save Draft</button>
              <button type="button" className="btn btn-primary" onClick={() => void submitProposal(false)}>Submit Proposal</button>
            </div>
          </div>
        )}
      </section>

      <section className="surface section-block">
        <h2 className="section-heading">Milestones &amp; Progress</h2>
        {milestones.length === 0 ? (
          <p style={{ color: 'var(--color-ink-muted)' }}>Milestones will appear once the proposal is approved.</p>
        ) : milestones.map((m) => (
          <article key={m.id} style={{ borderTop: '1px solid var(--color-border)', paddingTop: '0.75rem', marginTop: '0.75rem' }}>
            <div className="status-row">
              <strong>{m.sequenceOrder}. {m.name} ({m.weight}%)</strong>
              <StatusBadge tone={m.status === 'Approved' ? 'ok' : m.isOverdue ? 'error' : 'info'} label={m.isOverdue ? `${m.status} (Overdue)` : m.status} />
            </div>
            <p style={{ fontSize: '0.85rem', color: 'var(--color-ink-secondary)', margin: '4px 0' }}>{m.description}</p>
            {m.submissions.map((s) => (
              <div key={s.id} style={{ background: 'var(--color-surface-subtle)', padding: '0.5rem 0.75rem', borderRadius: 6, marginTop: 6 }}>
                <div style={{ fontSize: '0.85rem' }}><strong>{s.submittedByName}:</strong> {s.notes} — <em>{s.reviewStatus}</em></div>
                {s.feedback && <div style={{ fontSize: '0.82rem', color: 'var(--color-ink-secondary)' }}>Feedback: {s.feedback}</div>}
                {hasRole('Supervisor') && s.reviewStatus === 'Pending' && (
                  <div style={{ display: 'flex', gap: 6, marginTop: 6, flexWrap: 'wrap' }}>
                    <input placeholder="Supervisor feedback" value={feedbackNotes[s.id] ?? ''} onChange={(e) => setFeedbackNotes((p) => ({ ...p, [s.id]: e.target.value }))} />
                    <button type="button" className="btn btn-primary" onClick={() => void reviewSubmission(s.id, 'Approved')}>Approve</button>
                    <button type="button" className="btn btn-secondary" onClick={() => void reviewSubmission(s.id, 'ChangesRequested')}>Request Changes</button>
                  </div>
                )}
              </div>
            ))}
            {hasRole('Student') && m.status !== 'Approved' && (
              <div style={{ display: 'flex', gap: 6, marginTop: 6 }}>
                <input placeholder="Progress update notes" value={progressNotes[m.id] ?? ''} onChange={(e) => setProgressNotes((p) => ({ ...p, [m.id]: e.target.value }))} style={{ flex: 1, padding: '0.35rem 0.6rem' }} />
                <button type="button" className="btn btn-primary" onClick={() => void submitProgress(m.id)}>Submit Update</button>
              </div>
            )}
          </article>
        ))}
      </section>

      <div className="grid-2 section-block">
        <section className="surface">
          <h2 className="section-heading">Documents</h2>
          {project.documents.length === 0 ? <p style={{ color: 'var(--color-ink-muted)' }}>No documents uploaded.</p> : (
            <ul>
              {project.documents.map((d) => (
                <li key={d.id}>
                  <a href={`${getApiBaseUrl()}/documents/${d.id}/download`} target="_blank" rel="noreferrer">{d.originalFileName}</a>{' '}
                  <span className="mono" style={{ fontSize: '0.8rem' }}>(v{d.versionNumber}, {(d.sizeBytes / 1024).toFixed(1)} KB)</span>
                </li>
              ))}
            </ul>
          )}
          <form onSubmit={(e) => void handleUpload(e)} style={{ display: 'flex', gap: 8, marginTop: '0.75rem', flexWrap: 'wrap' }}>
            <input type="file" accept=".pdf,.docx,.pptx,.png,.jpg,.jpeg" onChange={(e) => setUploadFile(e.target.files?.[0] ?? null)} aria-label="Upload document" />
            <button type="submit" className="btn btn-secondary" disabled={!uploadFile}>Upload</button>
          </form>
        </section>

        <section className="surface">
          <h2 className="section-heading">Evaluation Results</h2>
          {results.length === 0 ? (
            <p style={{ color: 'var(--color-ink-muted)' }}>No published results available yet.</p>
          ) : results.map((r) => (
            <div key={r.evaluationEventId} style={{ marginBottom: '0.75rem' }}>
              <div className="status-row">
                <strong>{r.eventTitle}</strong>
                <StatusBadge tone={r.isPublished ? 'ok' : 'warn'} label={r.isPublished ? `Published: ${r.finalScoreOutOf100.toFixed(2)}/100` : `${r.eventStatus}: ${r.finalScoreOutOf100.toFixed(2)}/100`} />
              </div>
            </div>
          ))}
        </section>
      </div>
    </>
  )
}
