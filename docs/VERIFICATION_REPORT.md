# EventHub Phase 2 verification report

**2 December 2026 (India) · Phase 2 backend VERIFIED on Linux with SQL Server 2022 Express.** The Release build succeeded with zero warnings and errors. All 52 xUnit cases passed, including the 30 original cases and 22 new ones. Both Playwright account journeys passed. Native Windows/LocalDB and delivery to an external email inbox are **NOT VERIFIED**.

The linked evidence and guides are inside EventHub-Phase2.zip. Open docs/VERIFICATION_REPORT.md in the extracted project to follow the relative links.

## What changed

| Delivered area | What was exercised |
|---|---|
| Categories and events | Admin category management, case-insensitive duplicate rejection, in-use deletion protection, owner-scoped creation and editing, date/capacity/type validation, draft deletion, publishing, cancellation, completion and private meeting links |
| Seats and waiting list | Real SQL transactions and one event-key lock per write. Registration, waitlisting, duplicate prevention, cancellation, FIFO promotion, capacity changes, keyed replay and preserved history |
| Attendance | Confirmed bookings only, owner/admin access, start-time boundary, marks and corrections, counts and CSV |
| Accounts | Admin user search, organiser creation, profile editing, role replacement and activation, immediate JWT rejection after role changes/deactivation, expiring password reset and replay rejection |
| Notifications | Stored booking, waitlist, promotion, cancellation and reminder notices. Private inbox, read state, duplicate prevention and a live scheduled scan |
| Reporting | Role-specific calculations from SQL, event summaries, registration and attendance CSVs, scoped participant details, quoted CSV cells and formula-prefix handling |
| Existing project | Original solution, frontend, authentication endpoints, 30 baseline tests, initial migration, dependency lockfiles, slide deck and full master specification retained |

## Actual results

| Executed check | Observed outcome |
|---|---|
| Original foundation before editing | Locked restore, Release build, initial EF migration and frontend build succeeded. SQL-backed xUnit baseline passed 30/30. |
| Runtime and provider | .NET SDK 10.0.404, ASP.NET Core/.NET runtime 10.0.15, EF CLI 10.0.15, Node 22.14.0, npm 11.3.0, PowerShell 7.6.10. SQL Server Express 16.0.4325.4, database compatibility 160. |
| Release compile | All four production projects and test project built. 0 warnings, 0 errors in the clean build. |
| xUnit | 52 passed, 0 failed, 0 skipped. Test hosts used disposable **SQL Server** databases. The upgrade test started with the original schema. |
| Last available seat | At capacity 1, 12 simultaneous HTTP requests produced exactly 1 confirmed row and 11 waitlisted rows for 12 distinct participants. |
| Concurrent cancellations | At capacity 2 with 4 waiting, two different cancellations plus a repeated cancellation promoted the first two waiters. Two stayed waitlisted. Exactly two promotion notices were stored. |
| Duplicate and edit races | Eight same-key attempts yielded one booking ID. A delayed replay after cancellation returned its historical row. Seven registrations racing with capacity growth to 3 finished with 3 confirmed and 4 waiting. |
| Repeatability of races | Re-ran all four concurrency tests in fresh SQL fixtures **three additional times**. Each run passed 4/4. |
| Database upgrade | Applied 20261201192508_CoreOperations on top of 20261201084224_InitialFoundation. Reapplying reported no migrations to apply. No pending model changes. EF generated an idempotent SQL script. |
| Preservation | The checksum over IDs, normalized emails, password hashes, security stamps and creation times matched before/after the upgrade on the seeded database. A separate populated upgrade test retained an existing user, category, event, booking and notification and verified the new defaults. |
| Live HTTP and reminders | Readiness returned 200 and the live development Swagger document contained 51 operations across 45 paths, including 42 new operations. A live event received exactly one persisted reminder at the first observed natural scan, 58.4 seconds after the booking. No manual trigger was used for that check. |
| React and browser | Locked npm install succeeded. Vite 8.4.0 transformed 2,213 modules and built the production bundle. Playwright passed 2/2 against the running API and SQL database (desktop and mobile viewport). |
| Clean extraction | PowerShell setup and test scripts ran from a newly extracted project without bin, obj, node_modules or dist. Setup restored, built, applied pending migrations and initialized roles. The test script passed 52/52 and rebuilt Vite. |

[Selected command output, including the SQL schema and concurrency results](evidence/phase2.txt) · [Exact file change list](evidence/PHASE_2_FILES.md)

## Commands executed

The following commands show the project-relative invocations. The PowerShell executable was pwsh on Linux. The SQL connection, JWT key and development seed credentials were supplied at runtime. Equivalent Windows launch and setup commands are in [the upgrade guide](WINDOWS-UPGRADE.md).

```text
dotnet --version
dotnet --list-runtimes
dotnet ef --version
node --version
npm --version
dotnet restore EventHub.sln --locked-mode -m:1
dotnet tool restore
dotnet build EventHub.sln -c Release --no-restore -m:1
dotnet test EventHub.sln -c Release --no-build -m:1 --logger "console;verbosity=detailed"
dotnet test tests/EventHub.Tests -c Release --no-build --filter "FullyQualifiedName~CoreApiTests.Concurrent" --logger "console;verbosity=detailed"
dotnet ef migrations add CoreOperations --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build --output-dir Migrations
dotnet ef migrations has-pending-model-changes --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build
dotnet ef database update --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build
dotnet run --project src/EventHub.API -c Release --no-build --launch-profile EventHub.API
curl -fsS http://localhost:5080/health/ready
curl -fsS http://localhost:5091/swagger/v1/swagger.json
pwsh -NoProfile -File scripts/setup.ps1
pwsh -NoProfile -File scripts/test.ps1
```

The migration script command was `dotnet ef migrations script --idempotent` with the same project, startup project, configuration and no-build options, plus an output path in the verification workspace. The database update was run twice. SQL queries inspected migration history and filtered unique indexes. The clean setup command reused the configured upgraded database. xUnit independently exercised creation and upgrade of isolated databases. The four concurrency cases were also run as the filtered suite above.

From frontend, the executed commands included `npm ci --strict-peer-deps`, `npm run build`, `npm run dev` and `npm run test:e2e`. The two browser cases registered a fresh participant, signed in, verified role and account details, signed out all sessions and checked the protected route. Mobile used a browser viewport. The reminder probe used real HTTP calls to sign in, create a category and an offline event, publish, register, then poll the inbox. No passwords, raw tokens or signed connection strings are included in the evidence.

## Project map and Windows use

| Folder | Contents |
|---|---|
| src/EventHub.Domain | Persistent entities, lifecycle enums and role constants |
| src/EventHub.Application | Authentication contracts, business rules, event and booking workflows and event transaction interface |
| src/EventHub.Infrastructure | Identity, SQL Server, EF mappings/migrations, transactional repository, account administration, queries and reminder worker |
| src/EventHub.API | HTTP routes, validation, authorization, Problem Details, CORS, health and Swagger |
| tests/EventHub.Tests | Original 30 cases and new relational integration coverage |
| frontend | Preserved React/Vite JavaScript auth UI and Playwright account checks |
| scripts | Windows-friendly setup, start and test commands |
| docs | Requirements, plan, decisions, status, verification, API/schema guides, archived specifications and evidence |

For a **trusted** ZIP, unblock before extraction. From the extracted EventHub folder, run `.\scripts\setup.ps1 -SeedAccounts` if your Phase 1 installation stopped before creating accounts. For an initialized installation, run `.\scripts\setup.ps1`. Then run `.\scripts\test.ps1`. Start `.\scripts\start.ps1 -Service Api` and `.\scripts\start.ps1 -Service Web` in separate terminals. The full guide includes exact commands to fix the blocked dotnet-tools.json manifest. [Windows upgrade](WINDOWS-UPGRADE.md) · [README](../README.md)

## Limitations and next phase

- Native Windows PowerShell, NTFS Mark-of-the-Web handling and the student's LocalDB instance are **NOT VERIFIED**. The tested PowerShell environment was Linux with SQL Server Express.
- Development mailbox reset, token expiry, one-time use, JWT revocation and the production missing-SMTP response were verified. Delivery through a real SMTP provider is **NOT VERIFIED**.
- The reminder scheduler runs inside the API process and catches up only for events still inside their upcoming window. Ongoing availability and production-scale load were outside the observed tests.
- An initial test build reported three xUnit analyzer warnings. The assertions were corrected. The clean Release build had zero warnings. npm printed a runner-specific proxy-configuration warning, and VSTest printed an artifacts-directory fallback notice. Both commands completed successfully.
- No known unresolved defect was observed on the tested business paths. GitHub Actions, Azure, deployment and full role-based frontend journeys belong to later phases.

**Phase 3 readiness:** The SQL-backed APIs, authorization rules, CSVs and documented contracts are ready for frontend integration after approval. Phase 3 is **NOT STARTED**.

[Requirements checklist](REQUIREMENTS.md) · [API contract](API.md) · [OpenAPI](openapi.json) · [Booking and concurrency design](CORE_BACKEND.md)
