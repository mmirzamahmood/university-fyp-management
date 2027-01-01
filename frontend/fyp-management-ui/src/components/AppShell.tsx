import { useState, type ReactNode } from 'react'
import { NavLink, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

interface NavItem {
  to: string
  label: string
  show?: boolean
}

const PAGE_LABELS: Record<string, string> = {
  '/': 'Dashboard',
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
  const navigate = useNavigate()
  const { user, logout, hasRole } = useAuth()

  const currentLabel = location.pathname.startsWith('/projects/')
    ? 'Project Detail'
    : PAGE_LABELS[location.pathname] ?? 'Not Found'

  const closeMenu = () => setMenuOpen(false)

  const handleLogout = async () => {
    await logout()
    navigate('/login')
  }

  const navItems: NavItem[] = [
    { to: '/', label: user ? 'Dashboard' : 'System Overview', show: true },
    { to: '/projects', label: 'Projects & Groups', show: true },
    { to: '/proposals', label: 'Proposals', show: true },
    { to: '/evaluations', label: 'Evaluations', show: !user || hasRole('FypCoordinator', 'HodAdmin', 'PanelEvaluator') },
    { to: '/reports', label: 'Reports & Audit', show: !user || hasRole('FypCoordinator', 'HodAdmin', 'SystemAdmin') },
    { to: '/admin', label: 'Administration', show: !user || hasRole('SystemAdmin', 'FypCoordinator', 'HodAdmin') },
  ]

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
          <span className="brand-code">FYPMS • v1.0</span>
          <p className="brand-title">FYP Management</p>
          <p className="brand-subtitle">Department Lifecycle Workspace</p>
        </div>

        <nav className="sidebar-nav" aria-label="Workspace modules">
          <span className="nav-section-label">Workspace</span>
          {navItems
            .filter((item) => item.show)
            .map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === '/'}
                className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
                onClick={closeMenu}
              >
                <span>{item.label}</span>
              </NavLink>
            ))}

          {!user && (
            <>
              <span className="nav-section-label">Account</span>
              <NavLink
                to="/login"
                className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
                onClick={closeMenu}
              >
                <span>Sign In</span>
              </NavLink>
            </>
          )}
        </nav>

        <div className="sidebar-footer">
          {user ? (
            <div>
              <div style={{ color: '#fff', fontWeight: 600 }}>{user.fullName}</div>
              <div>{user.roles.join(', ')}</div>
            </div>
          ) : (
            <div>
              <div>API contract: <code>/api/v1</code></div>
            </div>
          )}
        </div>
      </aside>

      <div className="app-main-column">
        <div className="demo-banner" role="note">
          <span>
            Non-production demo environment — synthetic data only (SRS v1.1 §10.3).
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
            {user ? (
              <button type="button" className="btn btn-secondary" onClick={() => void handleLogout()}>
                Sign Out
              </button>
            ) : (
              <NavLink to="/login" className="btn btn-secondary">
                Sign In
              </NavLink>
            )}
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
