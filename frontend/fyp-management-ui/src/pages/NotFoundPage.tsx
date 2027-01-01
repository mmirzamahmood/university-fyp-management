import { Link } from 'react-router-dom'

export function NotFoundPage() {
  return (
    <section className="surface">
      <h1 className="page-title">Page not found</h1>
      <p className="page-description" style={{ marginBottom: '1.25rem' }}>
        The route you requested does not exist in the ProMent workspace.
      </p>
      <Link to="/" className="btn btn-primary">
        Return to System Overview
      </Link>
    </section>
  )
}
