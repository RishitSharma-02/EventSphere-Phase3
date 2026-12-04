# Requirements traceability checklist

The attached slides are the Wipro source. The byte-preserved master prompt adds engineering requirements. The separate Phase 1 authorization sets the current boundary. Exact source documents are in `docs/sources`. A checked item has evidence for the scope in its own row. The verification report lists commands, observed outcomes and files.

## Current phase

| Check | Requirement and attribution | Implementation status | Evidence |
|---|---|---|---|
| [x] F01 | Inspect environment and verify dependency compatibility · authorization §1, master §2 | VERIFIED | SDK/runtime inspection, official registries, strict npm install, locked restore and builds |
| [x] F02 | Solution and four-layer DI architecture · slides 7,8,11, master §10 | VERIFIED | EventHub.sln, csproj references, DependencyInjection.cs, Release build |
| [x] F03 | React/Vite/JavaScript foundation · master §§2,3,11 | VERIFIED | Feature-oriented auth routes, Bootstrap and Lucide components, Vite build, browser journeys |
| [x] F04 | Users, roles, membership, events, categories, bookings and notifications · slides 5,7,11,14, master §12 | VERIFIED | SQL Server catalog, Identity and domain mappings, migration and ER diagram |
| [x] F05 | Key relationships, indexes, constraints, migration and repeatable initialization · master §§7,12 | VERIFIED | InitialFoundation applied, repeated, no model drift, constraint tests against SQL Server |
| [x] F06 | Identity registration/login and secure hashing · slides 5–7,11 | VERIFIED | HTTP integration tests and browser account flows; stored Identity password hash verified |
| [x] F07 | Unique email and atomic Participant-only public signup · master §§4,5, authorization §4 | VERIFIED | Concurrent duplicate requests, extra role field rejection and correct stored membership |
| [x] F08 | JWT validation, expiry and protected HTTP endpoints · slides 6,14, master §§4,5 | VERIFIED | Invalid signatures, issuer, audience, expiry and anonymous requests rejected |
| [x] F09 | Exact three role names and backend rights · slides 5,6 | VERIFIED | SQL role catalog and all nine combinations of identity and area |
| [x] F10 | Protected frontend, logout, deactivation enforcement, lockout · master §§5,11 | VERIFIED | Session invalidation, account lockout and browser journey tests |
| [x] F11 | Secure development bootstrap · authorization §4, master §12 | VERIFIED | Explicit opt-in, generated/supplied credentials, idempotence, production seed rejection, collision protection |
| [x] F12 | Swagger with bearer support, validation, consistent errors, CORS, environment settings, liveness and readiness · authorization §5, master §13 | VERIFIED | Swagger document/HTTP probes, status codes, Problem Details tests, origin checks and readiness |
| [x] F13 | Source structure, .gitignore, README, five persistent records and complete master · slide 8, authorization §6 | VERIFIED | Shipped source inventory, original attachments, cross-linked docs |
| [x] F14 | Execute phase verification and preserve dependency lockfiles · protocol | VERIFIED | Five NuGet lockfiles and one npm lockfile, Release/xUnit/Vite/browser evidence |
| [ ] F15 | Native Windows LocalDB startup on the student's laptop · master §18 | IMPLEMENTED BUT NOT VERIFIED | PowerShell scripts ran on Linux with SQL Server. Native Windows check is NOT VERIFIED. Exact commands in README |

## Remaining Wipro project requirements

| Check | Wipro source | Full-project requirement | Status and planned work |
|---|---|---|---|
| [ ] W01 | Slides 1–3,14,15 | Individual ownership, personal GitHub repository, genuine history, PRs and Azure ownership | NOT STARTED · student-owned external repository and cloud evidence |
| [ ] W02 | Slides 4–6 | Central platform replacing Excel/Teams, duplicate registrations and seat-allocation control | IN PROGRESS · schema and authentication exist; event/booking transactions in Phase 2 |
| [ ] W03 | Slides 5,6 | Admin user/role management, configuration, all reports and system access | IN PROGRESS · admin role and entry policy work; business APIs/UI pending |
| [ ] W04 | Slides 5,6 | Organiser create/edit/delete/publish/cancel events, classification, participant management, lifecycle and capacity | NOT STARTED · Phase 2 APIs and Phase 3 UI |
| [ ] W05 | Slides 5,6 | Participant browse, register, cancel, waitlist, history and capacity validation | NOT STARTED · Phase 2 APIs and Phase 3 UI |
| [ ] W06 | Slide 6 | Password reset and profile update | NOT STARTED · remaining full-project account operations |
| [ ] W07 | Slide 6 | Booking confirmations, reminders, cancellation alerts, dashboard APIs and attendance reports | NOT STARTED · Phase 2 services and Phase 3 presentation |
| [ ] W08 | Slides 3,7,8 | Suggested architecture/stack, branch/PR hygiene, issues or optional project board, README including deployment | IN PROGRESS · structure and local guide exist; GitHub and deployment evidence pending |
| [ ] W09 | Slide 9 | Push/PR restore, Release build, tests and failure propagation; optional artifacts/coverage/Docker | NOT STARTED · hosted CI needs later scope |
| [ ] W10 | Slides 7,10 | App Service/cloud, SQL configuration and migrations, secrets/CORS/identity, monitoring, deployment method and staging concepts | NOT STARTED · cloud phase; local groundwork appears in F04/F12 |
| [ ] W11 | Slides 11,12,14 | Milestones, runnable complete journeys, architecture notes, CI, live or previously live deployment, 5–10 minute demo | IN PROGRESS · Phase 1 account journey, architecture notes and test evidence delivered |
| [ ] W12 | Slide 13 | Evaluation: functionality 30%, architecture/code 25%, GitHub 15%, Actions 15%, Azure 15% | NOT STARTED · final evaluation belongs to Wipro; no score assigned |

## Master prompt coverage

| Master sections | Coverage and engineering additions | Status |
|---|---|---|
| §§1–3 | Project scope and stack preserved. Phase 1 uses genuine account data and responsive form design. Full application shell, tables, charts and states are later work. | IN PROGRESS |
| §§4–5 | Three account types, authentication, logout, deactivation/lockout and server authorization delivered. Recovery, profile editing, organiser ownership and account administration remain. | IN PROGRESS |
| §§6–9 | Event lifecycle, transactions, capacity, FIFO waitlist, attendance, notifications/reminders, reports, CSV and analytics retained. Only their authorized schema foundation exists. | NOT STARTED |
| §§10–13 | Modular architecture, auth frontend, database mapping/ER diagram, initial REST endpoints and Problem Details exist. Business APIs/UI and optional sample events are deferred. | IN PROGRESS |
| §14 | SQL-backed auth/schema tests and browser journeys exist. Last-seat races and event/booking workflow tests depend on the relevant services. | IN PROGRESS |
| §§15–17 | Repository-ready source and branch guidance exist. Personal repo activity, Actions, Azure provisioning, deployment and evidence are future work. | IN PROGRESS |
| §§18–19 | Windows setup, run and test scripts and coding conventions are included. Native laptop run is outstanding. | IMPLEMENTED BUT NOT VERIFIED |
| §20 | Phase 1 API, database and architecture decisions documented. Deployment, complete project explanation, viva and full demo remain. | IN PROGRESS |
| §§21–23 | Persistent records, source delivery and milestone evidence maintained. Full-product acceptance/deliverables require later phases. | IN PROGRESS |

Before changing a status, read the original requirement and attach file, test or environment evidence. Update all five tracking documents after each phase.
