import { useState, type FormEvent } from 'react'
import { StatusBadge } from '../components/StatusBadge'

export function LoginPage() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errors, setErrors] = useState<{ email?: string; password?: string }>({})
  const [submittedNote, setSubmittedNote] = useState(false)

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const nextErrors: { email?: string; password?: string } = {}

    if (!email.trim()) {
      nextErrors.email = 'Enter your university or demo account email.'
    } else if (!email.includes('@')) {
      nextErrors.email = 'Enter a valid email address.'
    }

    if (!password) {
      nextErrors.password = 'Enter your password.'
    }

    setErrors(nextErrors)
    setSubmittedNote(Object.keys(nextErrors).length === 0)
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">Sign In</h1>
        <p className="page-description">
          Authentication uses ASP.NET Core Identity cookies with CSRF protection (SRS v1.1 §6.5).
        </p>
      </header>

      <section className="surface auth-card" aria-labelledby="signin-form-heading">
        <div className="status-row" style={{ marginBottom: '1rem' }}>
          <h2 id="signin-form-heading" className="section-heading" style={{ margin: 0 }}>
            Account Credentials
          </h2>
          <StatusBadge tone="warn" label="Backend Pending Phase 2" />
        </div>

        <form className="form-stack" onSubmit={handleSubmit} noValidate>
          <div className="field">
            <label htmlFor="login-email">Email address</label>
            <input
              id="login-email"
              name="email"
              type="email"
              autoComplete="username"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              aria-invalid={Boolean(errors.email)}
              aria-describedby={errors.email ? 'login-email-error' : undefined}
              placeholder="student@example.edu"
            />
            {errors.email && (
              <p id="login-email-error" className="field-error" role="alert">
                {errors.email}
              </p>
            )}
          </div>

          <div className="field">
            <label htmlFor="login-password">Password</label>
            <input
              id="login-password"
              name="password"
              type="password"
              autoComplete="current-password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              aria-invalid={Boolean(errors.password)}
              aria-describedby={errors.password ? 'login-password-error' : undefined}
            />
            {errors.password && (
              <p id="login-password-error" className="field-error" role="alert">
                {errors.password}
              </p>
            )}
          </div>

          <button type="submit" className="btn btn-primary">
            Sign In
          </button>

          {submittedNote && (
            <div className="callout" role="status">
              Form validation passed. Live sign-in via{' '}
              <span className="mono">POST /api/v1/auth/login</span> will be connected in
              Phase 2 (Work Item 07).
            </div>
          )}
        </form>
      </section>
    </>
  )
}
