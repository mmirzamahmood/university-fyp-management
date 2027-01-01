import { useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import { useAuth } from '../context/AuthContext'

const DEMO_ACCOUNTS = [
  { role: 'FYP Coordinator', email: 'coordinator@fypms.demo' },
  { role: 'Student (Group 1)', email: 'student1@fypms.demo' },
  { role: 'Supervisor', email: 'supervisor1@fypms.demo' },
  { role: 'Panel Evaluator', email: 'evaluator1@fypms.demo' },
  { role: 'HOD / Dept Admin', email: 'hod@fypms.demo' },
  { role: 'System Admin', email: 'admin@fypms.demo' },
]

export function LoginPage() {
  const navigate = useNavigate()
  const { login } = useAuth()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errors, setErrors] = useState<{ email?: string; password?: string }>({})
  const [apiError, setApiError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setApiError(null)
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
    if (Object.keys(nextErrors).length > 0) return

    setSubmitting(true)
    try {
      await login(email.trim(), password)
      navigate('/')
    } catch (err) {
      setApiError(err instanceof ApiError ? err.message : 'Sign-in failed. Verify the API is running.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <>
      <header className="page-header">
        <h1 className="page-title">Sign In</h1>
        <p className="page-description">
          Authentication uses ASP.NET Core Identity HTTP-only cookies with CSRF protection (SRS v1.1 §6.5).
        </p>
      </header>

      <div className="grid-2">
        <section className="surface" aria-labelledby="signin-form-heading">
          <h2 id="signin-form-heading" className="section-heading">
            Account Credentials
          </h2>

          <form className="form-stack" onSubmit={(e) => void handleSubmit(e)} noValidate>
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
                placeholder="coordinator@fypms.demo"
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

            {apiError && (
              <div className="callout callout--warn" role="alert">
                {apiError}
              </div>
            )}

            <button type="submit" className="btn btn-primary" disabled={submitting}>
              {submitting ? 'Signing In…' : 'Sign In'}
            </button>
          </form>
        </section>

        <section className="surface" aria-labelledby="demo-accounts-heading">
          <h2 id="demo-accounts-heading" className="section-heading">
            Synthetic Local Demo Accounts
          </h2>
          <p style={{ fontSize: '0.875rem', color: 'var(--color-ink-secondary)', marginTop: 0 }}>
            Seeded automatically in local Development / Docker Compose environments. Select a role to fill its email; enter the password configured in <span className="mono">Seed__DemoPassword</span>.
          </p>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.5rem' }}>
            {DEMO_ACCOUNTS.map((acct) => (
              <button
                key={acct.email}
                type="button"
                className="btn btn-secondary"
                style={{ justifyContent: 'space-between' }}
                onClick={() => setEmail(acct.email)}
              >
                <span>{acct.role}</span>
                <span className="mono">{acct.email}</span>
              </button>
            ))}
          </div>
        </section>
      </div>
    </>
  )
}
