import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { AppRoutes } from './App'

function renderAt(initialRoute: string) {
  return render(
    <MemoryRouter initialEntries={[initialRoute]}>
      <AppRoutes />
    </MemoryRouter>,
  )
}

describe('FYPMS Phase 1 Frontend Shell', () => {
  afterEach(() => {
    vi.restoreAllMocks()
  })

  it('renders the layout shell with accessible landmarks and connected API status', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValueOnce(
      new Response(
        JSON.stringify({
          data: {
            name: 'University FYP & Project Management System (FYPMS)',
            version: '0.1.0-foundation',
            phase: 'Phase 1 — Foundation',
            environment: 'Development',
            utcNow: '2027-01-01T00:00:00Z',
            roles: ['Student', 'Supervisor', 'FypCoordinator', 'HodAdmin', 'PanelEvaluator', 'SystemAdmin'],
          },
          traceId: 'trace-abc-123',
        }),
        { status: 200, headers: { 'Content-Type': 'application/json' } },
      ),
    )

    renderAt('/')

    expect(screen.getByRole('link', { name: 'Skip to main content' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { level: 1, name: /University FYP/i })).toBeInTheDocument()
    expect(screen.getByRole('note')).toHaveTextContent(/Non-production development shell/i)

    await waitFor(() => {
      expect(screen.getByText('API Connected')).toBeInTheDocument()
    })
    expect(screen.getByText('0.1.0-foundation')).toBeInTheDocument()
    expect(screen.getByText('trace-abc-123')).toBeInTheDocument()
  })

  it('shows unreachable state gracefully when backend API fails', async () => {
    vi.spyOn(globalThis, 'fetch').mockRejectedValueOnce(new Error('Network offline'))

    renderAt('/')

    await waitFor(() => {
      expect(screen.getByText('API Unreachable')).toBeInTheDocument()
    })
    expect(screen.getByText(/Could not reach the API service/i)).toBeInTheDocument()
  })

  it('navigates to planned module routes and shows mapped SRS requirements', async () => {
    vi.spyOn(globalThis, 'fetch').mockRejectedValueOnce(new Error('Offline'))
    const user = userEvent.setup()

    renderAt('/')
    await user.click(screen.getByRole('link', { name: /Proposals/i }))

    expect(screen.getByRole('heading', { level: 1, name: 'Proposals & Reviews' })).toBeInTheDocument()
    expect(screen.getByText('FR-PROP-01')).toBeInTheDocument()
  })

  it('validates login form fields and preserves user input', async () => {
    const user = userEvent.setup()
    renderAt('/login')

    await user.type(screen.getByLabelText('Email address'), 'invalid-email')
    await user.click(screen.getByRole('button', { name: 'Sign In' }))

    expect(screen.getByText('Enter a valid email address.')).toBeInTheDocument()
    expect(screen.getByText('Enter your password.')).toBeInTheDocument()
    expect(screen.getByLabelText('Email address')).toHaveValue('invalid-email')
  })

  it('renders 404 page for unknown routes', () => {
    renderAt('/unknown-route')

    expect(screen.getByRole('heading', { level: 1, name: 'Page not found' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Return to System Overview' })).toBeInTheDocument()
  })
})
