import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, apiGet, apiGetRaw, apiPatch, apiPost } from '../api/client'
import type { AdminUser, FypCycle, PagedResponse } from '../api/types'
import { StatusBadge } from '../components/StatusBadge'
import { useAuth } from '../context/AuthContext'

export function AdminPage() {
  const { user, hasRole } = useAuth()
  const [users, setUsers] = useState<AdminUser[]>([])
  const [cycles, setCycles] = useState<FypCycle[]>([])
  const [annTitle, setAnnTitle] = useState('')
  const [annBody, setAnnBody] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  const loadData = useCallback(async () => {
    if (!user) return
    try {
      const cycRes = await apiGet<FypCycle[]>('/fyp-cycles')
      setCycles(cycRes.data)
      if (hasRole('SystemAdmin', 'HodAdmin')) {
        const uRes = await apiGetRaw<PagedResponse<AdminUser>>('/admin/users?page=1&pageSize=50')
        setUsers(uRes.items)
      }
      setError(null)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Unable to load administration data.')
    }
  }, [user, hasRole])

  useEffect(() => {
    const t = setTimeout(() => { void loadData() }, 0)
    return () => clearTimeout(t)
  }, [loadData])

  const toggleUserStatus = async (u: AdminUser) => {
    if (!window.confirm(`${u.isActive ? 'Deactivate' : 'Activate'} account ${u.email}?`)) return
    setError(null); setNotice(null)
    try {
      await apiPatch(`/admin/users/${u.id}/status`, { isActive: !u.isActive, reason: 'Admin console toggle.' })
      setNotice(`Account ${u.email} updated.`)
      await loadData()
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to update account.')
    }
  }

  const publishAnnouncement = async (e: FormEvent) => {
    e.preventDefault()
    setError(null); setNotice(null)
    try {
      await apiPost('/announcements', { title: annTitle, body: annBody })
      setAnnTitle(''); setAnnBody('')
      setNotice('Announcement published.')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Failed to publish announcement.')
    }
  }

  if (!user) {
    return <section className="surface"><h1 className="page-title">Administration</h1><Link to="/login" className="btn btn-primary">Sign In</Link></section>
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">Administration &amp; Cycles</h1>
        <p className="page-description">Account lifecycle management, FYP cycle configuration, and department announcements.</p>
      </header>

      {error && <div className="callout callout--warn" role="alert" style={{ marginBottom: '1rem' }}>{error}</div>}
      {notice && <div className="callout" role="status" style={{ marginBottom: '1rem' }}>{notice}</div>}

      <section className="surface">
        <h2 className="section-heading">FYP Cycles</h2>
        <div className="table-wrap">
          <table className="data-table">
            <thead><tr><th>Code</th><th>Name</th><th>Group Size</th><th>Proposal Window</th><th>Status</th></tr></thead>
            <tbody>
              {cycles.map((c) => (
                <tr key={c.id}>
                  <td className="mono">{c.code}</td>
                  <td>{c.name}</td>
                  <td className="mono">{c.minGroupSize}–{c.maxGroupSize}</td>
                  <td className="mono">{new Date(c.proposalOpenUtc).toLocaleDateString()} – {new Date(c.proposalCloseUtc).toLocaleDateString()}</td>
                  <td><StatusBadge tone={c.status === 'Open' ? 'ok' : 'info'} label={c.status} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      {hasRole('FypCoordinator', 'HodAdmin') && (
        <section className="surface section-block">
          <h2 className="section-heading">Publish Announcement</h2>
          <form className="form-stack" onSubmit={(e) => void publishAnnouncement(e)}>
            <div className="field"><label htmlFor="ann-title">Title</label><input id="ann-title" value={annTitle} onChange={(e) => setAnnTitle(e.target.value)} required /></div>
            <div className="field"><label htmlFor="ann-body">Message</label><input id="ann-body" value={annBody} onChange={(e) => setAnnBody(e.target.value)} required /></div>
            <div><button type="submit" className="btn btn-primary">Publish</button></div>
          </form>
        </section>
      )}

      {hasRole('SystemAdmin', 'HodAdmin') && (
        <section className="surface section-block">
          <h2 className="section-heading">Users &amp; Roles</h2>
          <div className="table-wrap">
            <table className="data-table">
              <thead><tr><th>Name</th><th>Email</th><th>Roles</th><th>Status</th><th>Action</th></tr></thead>
              <tbody>
                {users.map((u) => (
                  <tr key={u.id}>
                    <td>{u.fullName}</td>
                    <td className="mono">{u.email}</td>
                    <td>{u.roles.join(', ')}</td>
                    <td><StatusBadge tone={u.isActive ? 'ok' : 'error'} label={u.isActive ? 'Active' : 'Inactive'} /></td>
                    <td>
                      {hasRole('SystemAdmin') && (
                        <button type="button" className="btn btn-secondary" onClick={() => void toggleUserStatus(u)}>
                          {u.isActive ? 'Deactivate' : 'Activate'}
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      )}
    </>
  )
}
