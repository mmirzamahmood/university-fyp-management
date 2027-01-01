import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, apiGet, apiGetRaw, apiPost } from '../api/client'
import type { FypCycle, PagedResponse, ProjectCategory, ProjectGroup, ProjectSummary } from '../api/types'
import { StatusBadge } from '../components/StatusBadge'
import { useAuth } from '../context/AuthContext'

export function ProjectsPage() {
  const { user, hasRole } = useAuth()
  const [projects, setProjects] = useState<ProjectSummary[]>([])
  const [groups, setGroups] = useState<ProjectGroup[]>([])
  const [cycles, setCycles] = useState<FypCycle[]>([])
  const [categories, setCategories] = useState<ProjectCategory[]>([])
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [newGroupName, setNewGroupName] = useState('')
  const [selectedCycleId, setSelectedCycleId] = useState('')
  const [newProjTitle, setNewProjTitle] = useState('')
  const [newProjSummary, setNewProjSummary] = useState('')
  const [selectedGroupId, setSelectedGroupId] = useState('')
  const [selectedCatId, setSelectedCatId] = useState('')
  const [message, setMessage] = useState<string | null>(null)

  const loadData = useCallback(async () => {
    if (!user) return
    try {
      const qs = new URLSearchParams()
      if (search.trim()) qs.set('search', search.trim())
      if (statusFilter) qs.set('status', statusFilter)
      const [projRes, grpRes, cycRes, catRes] = await Promise.all([
        apiGetRaw<PagedResponse<ProjectSummary>>(`/projects?${qs.toString()}`),
        apiGetRaw<PagedResponse<ProjectGroup>>('/groups'),
        apiGet<FypCycle[]>('/fyp-cycles'),
        apiGet<ProjectCategory[]>('/categories'),
      ])
      setProjects(projRes.items)
      setGroups(grpRes.items)
      setCycles(cycRes.data)
      setCategories(catRes.data)
      if (!selectedCycleId && cycRes.data[0]) setSelectedCycleId(cycRes.data[0].id)
      if (!selectedCatId && catRes.data[0]) setSelectedCatId(catRes.data[0].id)
      const grpWithoutProj = grpRes.items.find((g) => !g.projectId)
      if (!selectedGroupId && grpWithoutProj) setSelectedGroupId(grpWithoutProj.id)
      setError(null)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Unable to load projects.')
    }
  }, [user, search, statusFilter, selectedCycleId, selectedCatId, selectedGroupId])

  useEffect(() => {
    const id = setTimeout(() => { void loadData() }, 0)
    return () => clearTimeout(id)
  }, [loadData])

  const handleCreateGroup = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)
    setMessage(null)
    try {
      await apiPost('/groups', { cycleId: selectedCycleId, name: newGroupName })
      setNewGroupName('')
      setMessage('Group created.')
      await loadData()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to create group.')
    }
  }

  const handleCreateProject = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)
    setMessage(null)
    try {
      await apiPost('/projects', {
        groupId: selectedGroupId,
        categoryId: selectedCatId,
        title: newProjTitle,
        summary: newProjSummary,
      })
      setNewProjTitle('')
      setNewProjSummary('')
      setMessage('Project draft created.')
      await loadData()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to create project.')
    }
  }

  const handleRespondInvite = async (invitationId: string, accept: boolean) => {
    try {
      await apiPost(`/group-invitations/${invitationId}/respond`, { accept })
      setMessage(accept ? 'Invitation accepted.' : 'Invitation declined.')
      await loadData()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to respond to invitation.')
    }
  }

  if (!user) {
    return (
      <section className="surface">
        <h1 className="page-title">Projects &amp; Groups</h1>
        <p className="page-description" style={{ marginBottom: '1rem' }}>
          Sign in to view scoped groups, proposals, milestones, and project records.
        </p>
        <Link to="/login" className="btn btn-primary">Sign In</Link>
      </section>
    )
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">Projects &amp; Groups</h1>
        <p className="page-description">Search scoped projects, manage group membership, and open full project workspaces.</p>
      </header>

      {error && <div className="callout callout--warn" role="alert" style={{ marginBottom: '1rem' }}>{error}</div>}
      {message && <div className="callout" role="status" style={{ marginBottom: '1rem' }}>{message}</div>}

      <section className="surface">
        <div className="status-row" style={{ marginBottom: '1rem' }}>
          <h2 className="section-heading" style={{ margin: 0 }}>Projects</h2>
          <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap' }}>
            <input
              type="search"
              placeholder="Search title or code…"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              aria-label="Search projects"
              style={{ padding: '0.4rem 0.65rem', border: '1px solid var(--color-border-strong)', borderRadius: 4 }}
            />
            <select
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
              aria-label="Filter by status"
              style={{ padding: '0.4rem 0.65rem', border: '1px solid var(--color-border-strong)', borderRadius: 4 }}
            >
              <option value="">All statuses</option>
              <option value="Draft">Draft</option>
              <option value="ProposalSubmitted">ProposalSubmitted</option>
              <option value="UnderReview">UnderReview</option>
              <option value="RevisionRequired">RevisionRequired</option>
              <option value="Approved">Approved</option>
              <option value="Active">Active</option>
              <option value="Completed">Completed</option>
            </select>
          </div>
        </div>

        <div className="table-wrap">
          <table className="data-table">
            <thead>
              <tr>
                <th>Code</th>
                <th>Title</th>
                <th>Group</th>
                <th>Supervisor</th>
                <th>Status</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
              {projects.length === 0 ? (
                <tr><td colSpan={6} style={{ color: 'var(--color-ink-muted)' }}>No visible projects match your filter.</td></tr>
              ) : projects.map((p) => (
                <tr key={p.id}>
                  <td className="mono">{p.projectCode}</td>
                  <td>{p.title}</td>
                  <td className="mono">{p.groupCode}</td>
                  <td>{p.primarySupervisorName ?? 'Unassigned'}</td>
                  <td><StatusBadge tone={p.status === 'Active' || p.status === 'Approved' ? 'ok' : p.status === 'RevisionRequired' ? 'warn' : 'info'} label={p.status} /></td>
                  <td><Link to={`/projects/${p.id}`} className="btn btn-secondary">Open</Link></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      <section className="surface section-block">
        <h2 className="section-heading">Groups ({groups.length})</h2>
        <div className="table-wrap">
          <table className="data-table">
            <thead>
              <tr>
                <th>Code</th>
                <th>Name</th>
                <th>Cycle</th>
                <th>Members</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {groups.map((g) => (
                <tr key={g.id}>
                  <td className="mono">{g.groupCode}</td>
                  <td>
                    <div>{g.name}</div>
                    {g.pendingInvitations.map((inv) => (
                      <div key={inv.id} style={{ fontSize: '0.8rem', marginTop: 4, display: 'flex', gap: 6, alignItems: 'center' }}>
                        <span>Pending {inv.direction}: {inv.studentName}</span>
                        <button type="button" className="btn btn-secondary" onClick={() => void handleRespondInvite(inv.id, true)}>Accept</button>
                        <button type="button" className="btn btn-secondary" onClick={() => void handleRespondInvite(inv.id, false)}>Decline</button>
                      </div>
                    ))}
                  </td>
                  <td className="mono">{g.cycleCode}</td>
                  <td>{g.members.map((m) => `${m.fullName}${m.isLeader ? ' ★' : ''}`).join(', ')}</td>
                  <td><StatusBadge tone="info" label={g.status} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      {hasRole('Student') && (
        <div className="grid-2 section-block">
          <section className="surface">
            <h2 className="section-heading">Create Group</h2>
            <form className="form-stack" onSubmit={(e) => void handleCreateGroup(e)}>
              <div className="field">
                <label htmlFor="cycle-select">Cycle</label>
                <select id="cycle-select" value={selectedCycleId} onChange={(e) => setSelectedCycleId(e.target.value)}>
                  {cycles.map((c) => <option key={c.id} value={c.id}>{c.code} — {c.name}</option>)}
                </select>
              </div>
              <div className="field">
                <label htmlFor="group-name">Group Name</label>
                <input id="group-name" value={newGroupName} onChange={(e) => setNewGroupName(e.target.value)} required />
              </div>
              <button type="submit" className="btn btn-primary">Create Group</button>
            </form>
          </section>

          <section className="surface">
            <h2 className="section-heading">Create Project Draft</h2>
            <form className="form-stack" onSubmit={(e) => void handleCreateProject(e)}>
              <div className="field">
                <label htmlFor="proj-group">Group</label>
                <select id="proj-group" value={selectedGroupId} onChange={(e) => setSelectedGroupId(e.target.value)}>
                  <option value="">Select group without project</option>
                  {groups.filter((g) => !g.projectId).map((g) => <option key={g.id} value={g.id}>{g.groupCode} — {g.name}</option>)}
                </select>
              </div>
              <div className="field">
                <label htmlFor="proj-cat">Category</label>
                <select id="proj-cat" value={selectedCatId} onChange={(e) => setSelectedCatId(e.target.value)}>
                  {categories.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
                </select>
              </div>
              <div className="field">
                <label htmlFor="proj-title">Title</label>
                <input id="proj-title" value={newProjTitle} onChange={(e) => setNewProjTitle(e.target.value)} required />
              </div>
              <div className="field">
                <label htmlFor="proj-summary">Summary</label>
                <input id="proj-summary" value={newProjSummary} onChange={(e) => setNewProjSummary(e.target.value)} required />
              </div>
              <button type="submit" className="btn btn-primary" disabled={!selectedGroupId}>Create Project</button>
            </form>
          </section>
        </div>
      )}
    </>
  )
}
