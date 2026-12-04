# Implementation plan

| Phase | Outcome | Status |
|---|---|---|
| 1. Foundation and authentication | Four .NET projects, SQL Server schema, Identity/JWT, React account journey and setup | VERIFIED |
| 2. Core backend | Extend the existing foundation with transactional booking, queueing, event/attendance operations, account administration, persistent notifications and scoped reports | VERIFIED |
| 3. Full frontend | Connect role-specific React journeys, search/filters, dashboards, attendance, notifications, reports and recovery to the documented APIs | NOT STARTED |
| 4. Final verification and delivery | Complete cross-role journeys, authorized CI, Azure deployment and final capstone evidence | NOT STARTED |

For Phase 2, establish a Phase 1 baseline first. Extend the existing application and migration chain, exercise all API groups on SQL Server, repeat simultaneous requests, test an upgrade with stored data, then build and test a fresh extraction. Execution outcomes and limitations are in [the report](VERIFICATION_REPORT.md).

Before another phase, read the five tracking documents, the existing code and migrations, the PPT, the full master specification and that phase's authorization. Use the same EventHub codebase. The remaining Windows/SMTP checks are recorded in [project status](PROJECT_STATUS.md). Phase 3 requires approval.
