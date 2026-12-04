# Requirements traceability

The [Wipro slides](sources/Wipro-Capstone.pptx) are the primary source. The [master prompt](sources/MASTER_PROMPT.md) adds engineering requirements. The [Phase 2 instruction](sources/PHASE_2_AUTHORIZATION.md) defines this milestone. The [Phase 1 checklist](evidence/PHASE_1_REQUIREMENTS.md) preserves individual foundation mappings and their original status.

| Check | Source and Phase 2 coverage | Status | Evidence |
|---|---|---|---|
| [x] P01 | Authorization §1, verify baseline and preserve solution | VERIFIED | 30 original tests before changes and inside full suite. Project, lockfile and source comparisons in report. |
| [x] P02 | Authorization §2, category CRUD, unique names and referential protection | VERIFIED | Category role, case-insensitive duplicate, search and in-use deletion integration test |
| [x] P03 | Slides 5–6, master §§6–7, authorization §3, event lifecycle and owner-scoped management | VERIFIED | Event validation theory, lifecycle/ownership/meeting visibility, pagination and attendance-after-start tests |
| [x] P04 | Slides 4–6, authorization §§4–5, register/cancel, history, admin/organiser management, duplicate prevention and capacity | VERIFIED | Live HTTP booking tests, SQL filtered uniqueness test, repeated-key and final-seat races |
| [x] P05 | Slides 5–6, master §7 and authorization §6, deterministic waitlist and automatic promotion | VERIFIED | Two concurrent cancellations, skipped ineligible waiter, registration deadline, increase/decrease capacity |
| [x] P06 | Slides 5–6, authorization §7, confirmed participants, attendance and summaries | VERIFIED | Ineligible target rejected, organiser marks and revises, report and CSV |
| [x] P07 | Slides 5–6, master §§4–5, authorization §8, users, roles, profile, deactivation, settings and password reset | VERIFIED | Admin search, role change and immediate token revocation, private-mailbox reset, expiry and replay, production SMTP guard |
| [x] P08 | Slide 6, master §§8–9, authorization §9, persistent notifications and upcoming reminders | VERIFIED | Booking and cancellation notices, concurrent reminder scans, scheduled tick, unread count and private read state |
| [x] P09 | Slides 5–6, master §9, authorization §10, role dashboards and reports | VERIFIED | SQL-driven aggregates compared before and after bookings, event-specific CSV scope and contents |
| [x] P10 | Slide 7 and master §§10,13, authorization §11, layering, validation, API rights and contracts | VERIFIED | IEventLedger transaction boundary, scoped services, typed DTOs, authorization tests and generated OpenAPI |
| [x] P11 | Master §12, authorization §12, additive upgrade | VERIFIED | Migrated pre-existing users and domain data, repeated update, model drift check |
| [x] P12 | Master §14, authorization §§13–15, automated and clean-extraction checks; preserve auth frontend | VERIFIED | [Verification report](VERIFICATION_REPORT.md), unchanged original tests and frontend |
| [ ] P13 | Authorization §16, Windows LocalDB and Windows PowerShell on student machine | IMPLEMENTED BUT NOT VERIFIED | [Local commands and Mark-of-the-Web fix](WINDOWS-UPGRADE.md) |
| [x] P14 | Authorization §§17–19, handoff and documentary evidence | VERIFIED | Five tracking files, updated README, API contracts, source archive and report |
| [ ] P15 | Actual external SMTP delivery when configured | IMPLEMENTED BUT NOT VERIFIED | Production transport exists. No configured provider exercised. |

## Full-capstone coverage

| Requirement | Status | Remaining scope |
|---|---|---|
| Slides 4–6 and master §§1–13, four-layer app, three roles and business capabilities | IN PROGRESS | Backend operations and account UI verified. Business workflows, dashboards and chart presentation in Phase 3. |
| Master §14, validation and integration testing | IN PROGRESS | Phase 1/2 tests run. Full cross-role browser journeys require the Phase 3 UI. |
| Slides 7–10, master §§15–17, personal GitHub, PRs, Actions and Azure | NOT STARTED | Later authorized work. No hosted run or deployment claimed. |
| Master §§18–20 and slides 11–12, local setup, documentation, explanation and demo | IN PROGRESS | Native laptop confirmation, release/deployment guide, final demo and viva material remain. |
| Master §§21–23 and slides 13–15, persistent project evidence and final submission | IN PROGRESS | Milestones 1 and 2 documented. Final acceptance, grading and submission remain. |

SQL lock hints, optional idempotency keys, private development reset mailbox, reminder poll interval, local port numbers and reporting windows are implementation decisions under the engineering specification. [Technical decisions](TECHNICAL_DECISIONS.md)
