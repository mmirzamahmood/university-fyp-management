import { useState, type ReactNode } from 'react'
import { NavLink, useLocation } from 'react-router-dom'

interface NavItem {
  to: string
  label: string
  phase?: string
}

const NAV_ITEMS: NavItem[] = [
  { to: '/', label: 'System Overview' },
  { to: '/projects', label: 'Projects & Groups', phase: 'P3–4' },
  { to: '/proposals', label: 'Proposals', phase: 'P3' },
  { to: '/evaluations', label: 'Evaluations', phase: 'P5' },
  { to: '/reports', label: 'Reports & Audit', phase: 'P6' },
  { to: '/admin', label: 'Administration', phase: 'P2' },
]

const PAGE_LABELS: Record<string, string> = {
  '/': 'System Overview',
  '/projects': 'Projects & Groups',
  '/proposals': 'Proposals',
  '/evaluations': 'Evaluations',
  '/reports': 'Reports & Audit',
  '/admin': 'Administration',
  '/login': 'Sign In',
}

interface AppShellProps {
  children: ReactNode
}

export function AppShell({ children }: AppShellProps) {
  const [menuOpen, setMenuOpen] = useState(false)
  const location = useLocation()
  const currentLabel = PAGE_LABELS[location.pathname] ?? 'Not Found'

  const closeMenu = () => setMenuOpen(false)

  return (
    <div className="app-layout">
      <a className="skip-link" href="#main-content">
        Skip to main content
      </a>

      <div
        className={`mobile-backdrop${menuOpen ? ' open' : ''}`}
        aria-hidden="true"
        onClick={closeMenu}
      />

      <aside
        id="primary-sidebar"
        className={`sidebar${menuOpen ? ' open' : ''}`}
        aria-label="Primary navigation"
      >
        <div className="sidebar-brand">
          <span className="brand-code">FYPMS • v1.1 SRS</span>
          <p className="brand-title">FYP Management</p>
          <p className="brand-subtitle">Department Lifecycle Workspace</p>
        </div>

        <nav className="sidebar-nav" aria-label="Workspace modules">
          <span className="nav-section-label">Workspace</span>
          {NAV_ITEMS.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.to === '/'}
              className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
              onClick={closeMenu}
            >
              <span>{item.label}</span>
              {item.phase ? <span className="nav-link-phase">{item.phase}</span> : null}
            </NavLink>
          ))}

          <span className="nav-section-label">Account</span>
          <NavLink
            to="/login"
            className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
            onClick={closeMenu}
          >
            <span>Sign In</span>
            <span className="nav-link-phase">P2</span>
          </NavLink>
        </nav>

        <div className="sidebar-footer">
          <div>
            Phase 1 Foundation Shell
          </div>
          <div>
            API contract: <code>/api/v1</code>
          </div>
        </div>
      </aside>

      <div className="app-main-column">
        <div className="demo-banner" role="note">
          <span>
            Non-production development shell — synthetic demo data only (SRS v1.1 §10.3).
          </span>
        </div>

        <header className="topbar">
          <div className="topbar-left">
            <button
              type="button"
              className="menu-toggle"
              aria-expanded={menuOpen}
              aria-controls="primary-sidebar"
              onClick={() => setMenuOpen((prev) => !prev)}
            >
              Menu
            </button>

            <nav className="breadcrumb" aria-label="Breadcrumb">
              <span>FYPMS</span>
              <span aria-hidden="true">/</span>
              <span className="breadcrumb-current" aria-current="page">
                {currentLabel}
              </span>
            </nav>
          </div>

          <div className="topbar-actions">
            <NavLink to="/login" className="btn btn-secondary">
              Sign In
            </NavLink>
          </div>
        </header>

        <main id="main-content" className="main-content" tabIndex={-1}>
          {children}
        </main>

        <footer className="app-footer">
          <span>University FYP &amp; Project Management System (FYPMS)</span>
          <span>Specification baseline: SRS v1.1 • MIT License</span>
        </footer>
      </div>
    </div>
  )
}
