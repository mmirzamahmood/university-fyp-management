# User Guide & Synthetic Demo Accounts

All seeded accounts are **synthetic** and strictly for local development or demo environments.

| Role | Email | Key Capabilities |
| :--- | :--- | :--- |
| **System Admin** | `admin@fypms.demo` | Activate/deactivate users, manage roles (cannot self-grant academic roles), inspect audit logs |
| **FYP Coordinator** | `coordinator@fypms.demo` | Configure cycles, review proposals, allocate supervisors, manage evaluation events/rubrics/publication, announcements, reports |
| **HOD / Dept Admin** | `hod@fypms.demo` | Department oversight, reports, CSV exports, audit logs, overrides |
| **Supervisor** | `supervisor1@fypms.demo`, `supervisor2@fypms.demo` | View assigned projects only, review milestone progress submissions, provide feedback |
| **Panel Evaluator** | `evaluator1@fypms.demo` | Score assigned projects against weighted rubrics |
| **Student** | `student1@fypms.demo` – `student4@fypms.demo` | Create groups/invitations, draft/submit proposals, upload documents, submit milestone updates, view published results |

Password is set via `Seed__DemoPassword` in `.env` (see `.env.example`; default local dev placeholder: `DemoPassword!2027`).
