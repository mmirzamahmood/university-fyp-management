import { BrowserRouter, Route, Routes } from 'react-router-dom'
import { AppShell } from './components/AppShell'
import { LoginPage } from './pages/LoginPage'
import { NotFoundPage } from './pages/NotFoundPage'
import { OverviewPage } from './pages/OverviewPage'
import { PlannedModulePage } from './pages/PlannedModulePage'

export function AppRoutes() {
  return (
    <AppShell>
      <Routes>
        <Route path="/" element={<OverviewPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route
          path="/projects"
          element={
            <PlannedModulePage
              title="Projects & Groups"
              description="Student profiles, group formation, invitations, cycle uniqueness enforcement, supervisor allocation, and milestone tracking."
              phase="Phases 3–4"
              workItems="Work Items 09–11, 14–16"
              requirements={['FR-GRP-00', 'FR-GRP-01', 'FR-GRP-03', 'FR-SUP-03', 'FR-MILE-01']}
            />
          }
        />
        <Route
          path="/proposals"
          element={
            <PlannedModulePage
              title="Proposals & Reviews"
              description="Versioned proposal submissions, review window checks, reviewer decisions, and post-approval change requests."
              phase="Phase 3"
              workItems="Work Items 11–13"
              requirements={['FR-PROP-01', 'FR-PROP-02', 'FR-PROP-03', 'FR-PROP-04', 'FR-PROP-06']}
            />
          }
        />
        <Route
          path="/evaluations"
          element={
            <PlannedModulePage
              title="Evaluations & Grading"
              description="Evaluation events, panels, project assignments, weighted rubrics, moderation, and confirmed final result publication."
              phase="Phase 5"
              workItems="Work Items 22–23"
              requirements={['FR-EVAL-01', 'FR-EVAL-02', 'FR-EVAL-04', 'FR-EVAL-05', 'FR-EVAL-07']}
            />
          }
        />
        <Route
          path="/reports"
          element={
            <PlannedModulePage
              title="Reports & Audit"
              description="Role-scoped project search, filtered administrative summaries, injection-safe CSV exports, and immutable audit trail inspection."
              phase="Phase 6"
              workItems="Work Item 25"
              requirements={['FR-SRCH-01', 'FR-RPT-01', 'FR-RPT-02', 'FR-AUD-01']}
            />
          }
        />
        <Route
          path="/admin"
          element={
            <PlannedModulePage
              title="Administration & Cycles"
              description="Account lifecycle, role assignments with separation of duties, departments, degree programs, academic sessions, and FYP cycles."
              phase="Phase 2"
              workItems="Work Items 07–08"
              requirements={['FR-AUTH-03', 'FR-CFG-01', 'FR-CFG-02', 'FR-CFG-03', 'FR-CFG-04']}
            />
          }
        />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </AppShell>
  )
}

export default function App() {
  return (
    <BrowserRouter>
      <AppRoutes />
    </BrowserRouter>
  )
}
