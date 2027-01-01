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

function mockFetchUnauthenticated(systemInfoOk: boolean) {
  return vi.spyOn(globalThis, 'fetch').mockImplementation(async (input) => {
    const url = typeof input === 'string' ? input : input instanceof URL ? input.toString() : input.url
    if (url.includes('/users/me')) {
      return new Response(JSON.stringify({ title: 'Unauthorized', status: 401 }), { status: 401 })
    }
    if (url.includes('/system/info')) {
      if (!systemInfoOk) {
        throw new Error('Network offline')
      }
      return new Response(
        JSON.stringify({
          data: {
            name: 'University FYP & Project Management System (FYPMS)',
            version: '1.0.0',
            phase: 'All Phases (v1.0.0)',
            environment: 'Development',
            utcNow: '2027-01-01T00:00:00Z',
            roles: ['Student', 'Supervisor', 'FypCoordinator', 'HodAdmin', 'PanelEvaluator', 'SystemAdmin'],
          },
          traceId: 'trace-abc-123',
        }),
        { status: 200, headers: { 'Content-Type': 'application/json' } },
      )
    }
    return new Response(JSON.stringify({ title: 'Not Found', status: 404 }), { status: 404 })
  })
}

describe('FYPMS v1.0 Frontend', () => {
  afterEach(() => {
    vi.restoreAllMocks()
  })

  it('renders the layout shell with accessible landmarks and connected API status', async () => {
    mockFetchUnauthenticated(true)
    renderAt('/')

    expect(screen.getByRole('link', { name: 'Skip to main content' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { level: 1, name: /University FYP/i })).toBeInTheDocument()
    expect(screen.getByRole('note')).toHaveTextContent(/Non-production demo environment/i)

    await waitFor(() => {
      expect(screen.getByText('API Connected')).toBeInTheDocument()
    })
    expect(screen.getByText('1.0.0')).toBeInTheDocument()
    expect(screen.getByText('trace-abc-123')).toBeInTheDocument()
  })

  it('shows unreachable state gracefully when backend API fails', async () => {
    mockFetchUnauthenticated(false)
    renderAt('/')

    await waitFor(() => {
      expect(screen.getByText('API Unreachable')).toBeInTheDocument()
    })
    expect(screen.getByText(/Could not reach the API service/i)).toBeInTheDocument()
  })

  it('prompts sign-in on protected workspace routes when unauthenticated', async () => {
    mockFetchUnauthenticated(true)
    const user = userEvent.setup()

    renderAt('/')
    await user.click(screen.getByRole('link', { name: /Projects & Groups/i }))

    expect(screen.getByRole('heading', { level: 1, name: 'Projects & Groups' })).toBeInTheDocument()
    expect(screen.getByText(/Sign in to view scoped groups/i)).toBeInTheDocument()
  })

  it('validates login form fields, preserves input, and supports synthetic demo picker', async () => {
    mockFetchUnauthenticated(true)
    const user = userEvent.setup()
    renderAt('/login')

    await user.type(screen.getByLabelText('Email address'), 'invalid-email')
    await user.click(screen.getByRole('button', { name: 'Sign In' }))

    expect(screen.getByText('Enter a valid email address.')).toBeInTheDocument()
    expect(screen.getByText('Enter your password.')).toBeInTheDocument()
    expect(screen.getByLabelText('Email address')).toHaveValue('invalid-email')

    await user.click(screen.getByRole('button', { name: /FYP Coordinator/i }))
    expect(screen.getByLabelText('Email address')).toHaveValue('coordinator@fypms.demo')
  })

  it('renders 404 page for unknown routes', () => {
    mockFetchUnauthenticated(true)
    renderAt('/unknown-route')

    expect(screen.getByRole('heading', { level: 1, name: 'Page not found' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Return to System Overview' })).toBeInTheDocument()
  })
})
