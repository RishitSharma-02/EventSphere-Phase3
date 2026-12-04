# EventHub · Phase 1 verification report

**1 December 2026 · VERIFIED on the tested stack.** The solution restored and built, SQL Server accepted the initial migration, all 30 xUnit cases passed, and both desktop and mobile Playwright cases passed. The full source is in the companion EventHub Phase 1 ZIP. Native Windows/LocalDB execution is the outstanding platform check.

## Delivered and exercised

| Area | Observed result |
|---|---|
| Clean Architecture foundation | Four .NET 10 production projects plus a test project compile in Release. DI connects the controllers to Identity-backed account services and EF Core. |
| Database | SQL Server 2022 Express 16.0.4325.4 reported compatibility level 160. Migration `20261201084224_InitialFoundation` applied. A second update applied zero migrations. EF reported no pending model changes. |
| Schema | Direct catalog query returned seven Identity tables, Categories, Events, Bookings, Notifications and EF history. The three exact role names and the active-booking filtered unique index were present. Database tests exercised the capacity constraint, rowversion and active-registration uniqueness. |
| Public registration | Input validation, 201 response, hash persistence, Participant membership, rejection of a submitted role and a concurrent mixed-case duplicate signup were exercised. The concurrent signup produced one 201 and one 409. |
| Authentication | Login and /me succeeded for valid users. Tests exercised bad credentials, five-attempt lockout, expiry, signing key, issuer, audience, account deactivation and invalidation after stored role change. Logout revoked two separately issued tokens. |
| Authorization | All nine role/entry-point combinations were tested. Each role received 204 in its own area and 403 in the other two. Anonymous protected requests returned 401. |
| API and UI | Swagger UI and its live OpenAPI document were reachable. Operation metadata includes bearer auth and the registration/logout success codes. CORS returned an allow-origin header for the configured origin and omitted it for an unlisted origin. Liveness and database/role readiness returned 200. |
| Browser journeys | Real browser → Vite → ASP.NET API → SQL Server. Desktop 1366×768 and mobile viewport 390×844 both completed registration, sign-in, protected account details and logout. Two additional browser checks exercised seeded Super Admin and Event Organiser sign-in, area access and logout. Mobile was emulated in Chromium. |
| Safe initialization | Repeated bootstrap preserved roles and accounts. Tests checked production rejection of development seeding and that an existing participant cannot acquire the admin role through a seed email collision. |
| Setup and tracking | Setup, test and both startup commands executed under PowerShell 7 on Linux. Five tracking files, Windows instructions, an ER diagram, API documentation, original specification and per-project dependency locks are included. |

## Environment and dependency verification

| Component | Actual version or observation |
|---|---|
| Host | Debian 13, Linux x64. Node and npm were available initially. No installed .NET SDK, SQL Server service, Docker daemon or Windows LocalDB was available at intake. |
| SDK and runtimes | Installed the official SHA-512-checked .NET SDK 10.0.404 into the temporary workspace. Microsoft.NETCore.App and Microsoft.AspNetCore.App 10.0.15. `dotnet nuget --version` reported the SDK-bundled `7.9.0-rc.3019+2ab2854867733112c84ac12c4273d7970ac3afdf.2ab2854867733112c84ac12c4273d7970ac3afdf`. The SDK and direct project packages used stable releases. |
| NuGet | Identity EF, EF SQL Server, EF Design, JWT bearer, MVC testing and local dotnet-ef 10.0.15. Swashbuckle 9.0.6, xunit 2.9.3, VS adapter 3.1.5, Microsoft.NET.Test.Sdk 18.12.0. NuGet.org restore and locked restore succeeded. Dependency scan reported no known vulnerable packages in these graphs at verification time. |
| Database | Local isolated instance from Microsoft's SQL Server 2022 image, free Express edition, loopback only. Checks used the real EF SQL Server provider. Disposable test databases were separate from the local browser demo database. |
| Frontend | Node 24.22.3, npm 11.19.1, Vite 8.4.0, React/React DOM 19.3.1, React Router DOM 7.18.7, Bootstrap 5.3.9, lucide-react 1.85.0, React Vite plugin 6.3.0. Checked npm manifests and installed with strict peers. npm audit reported zero known advisories in the final graph. |
| Verification tools | Playwright Test 1.65.1, Chrome for Testing headless shell 159.0.8154.6, PowerShell 7.6.10, Git 2.56.1. |

Official source URLs are recorded in `docs/TECHNICAL_DECISIONS.md`. Verification includes both metadata checks and actual compilation/execution with the locked graphs.

## Commands actually executed

The following commands were executed directly or by the shipped scripts. Commands are shown relative to the solution folder unless stated. Temporary tool installation paths and transient private configuration values are omitted. SQL authentication and the signing key were passed to the processes outside the source tree.

```bash
dotnet --info
dotnet --version
dotnet nuget --version
node -v
npm -v
git --version
dotnet new sln --format sln --name EventHub
dotnet new tool-manifest
dotnet sln add src/*/*.csproj tests/*/*.csproj
dotnet tool install dotnet-ef --version 10.0.15
dotnet restore EventHub.sln --disable-parallel -m:1 --verbosity normal
dotnet restore EventHub.sln --locked-mode -m:1
dotnet tool restore
dotnet build EventHub.sln -c Release --no-restore -m:1
dotnet list EventHub.sln package --vulnerable --include-transitive --no-restore

# Bash array used for the EF checks
efargs=(--project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build)
dotnet ef migrations add InitialFoundation "${efargs[@]}" --output-dir Migrations
dotnet ef migrations has-pending-model-changes "${efargs[@]}"
dotnet ef migrations script --idempotent "${efargs[@]}" --output /tmp/eventhub-initial.sql
dotnet ef database update "${efargs[@]}"
dotnet ef database update "${efargs[@]}"
dotnet run --project src/EventHub.API -c Release --no-build --no-launch-profile -- --initialize
dotnet run --project src/EventHub.API -c Release --no-build --no-launch-profile -- --initialize
dotnet test -c Release --no-build -m:1 --logger 'console;verbosity=normal'
dotnet test EventHub.sln -c Release --no-build -m:1

# In frontend/
npm install --strict-peer-deps --fetch-retries=2 --no-fund
npm install --save-dev --save-exact @playwright/test@1.65.1 --strict-peer-deps --no-fund
npm ci --strict-peer-deps
npm run build
npm audit --json
npm run test:e2e

# Under PowerShell 7 on the Linux host
pwsh -NoLogo -NoProfile -File scripts/setup.ps1
pwsh -NoLogo -NoProfile -File scripts/test.ps1
pwsh -NoProfile -File scripts/start.ps1 -Service Api
pwsh -NoProfile -File scripts/start.ps1 -Service Web
```

A direct `sqlcmd` query against the migrated database read server edition/version, compatibility level, `__EFMigrationsHistory`, `sys.tables`, `AspNetRoles` and the index filter from `sys.indexes`. Additional live HTTP/browser checks used `node /tmp/eventhub-extra.mjs` in the verification workspace. The core regression suites are shipped under `tests/EventHub.Tests` and `frontend/tests`. Selected command output is retained in `docs/evidence/phase1.txt`.

## Actual results and recovery

| Check | Final outcome | Evidence |
|---|---|---|
| Backend restore and build | VERIFIED | Locked restore succeeded. Final Release build: 0 warnings, 0 errors. |
| xUnit | VERIFIED | 30 passed, 0 failed, 0 skipped. Four parameterized unit cases check token configuration. The other 26 use the HTTP host or the real SQL Server database. |
| Frontend install/build | VERIFIED | Final `npm ci` installed 29 packages. Vite transformed 2,213 modules and emitted HTML, CSS and JS. |
| Migration / repeated migration / initialized roles | VERIFIED | Database history and the catalog matched the migration. Reapplying it left the schema current. |
| Automated browser tests | VERIFIED | Final Playwright run: 2 passed in 3.8 s. Separate privileged browser smoke checks also passed. |
| Windows laptop, installer and LocalDB startup | IMPLEMENTED BUT NOT VERIFIED | **Execution result: NOT VERIFIED.** The native OS and LocalDB were unavailable. Use the Windows steps below. |

**Recovered environment failures.** The first multi-node solution restore exited unsuccessfully. The single-node restore and subsequent locked restore passed. An initial database update and 24 then-existing tests could not connect across isolated workspace network namespaces. Running the SQL Server process, API and tests in one namespace resolved the issue. The Playwright download CDN returned HTTP 403, so browser checks used the matching headless shell from Google's Chrome for Testing distribution. The local image layers were Zstandard-compressed and were extracted accordingly. No migration or test failure was carried forward from those attempts.

**Non-failing diagnostics.** The npm runtime warned about a workspace proxy setting. VSTest reported fallback to a temporary artifacts directory. The Linux development host also reported a local ASP.NET Data Protection key without an at-rest encryptor. These logs belong to the temporary development environment. Production key management and deployment are later work.

**Clean extraction check.** Extracted the ZIP into a separate directory, restored from its lockfiles and ran the shipped test script there. The extracted source built with 0 warnings and 0 errors, all 30 xUnit cases passed with 0 skipped, and Vite built successfully. The delivered archive was also checked for CRC errors and compared byte-for-byte against its source inventory.

## Windows setup and outstanding check

Install the .NET 10 SDK, Node LTS and SQL Server 2022 Express LocalDB. Extract the archive and open the folder containing `EventHub.sln` in VS Code. Keep the terminals open. See README.md for installation commands, named instances, credentials and troubleshooting.

```powershell
# Terminal 1, solution folder
sqllocaldb start MSSQLLocalDB
.\scripts\setup.ps1 -SeedAccounts
.\scripts\test.ps1
.\scripts\start.ps1 -Service Api

# Terminal 2, solution folder
.\scripts\start.ps1 -Service Web

# Terminal 3, while both are running
Invoke-RestMethod http://localhost:5080/health/ready
cd frontend
npx.cmd playwright install chromium --only-shell
npm.cmd run test:e2e
```

Open `http://localhost:5173`. The expected readiness response has `status` equal to `ready`. Setup prompts for optional development passwords; it supplies no universal admin password. LocalDB uses Windows authentication. A native Windows run is the remaining manual platform check.

## Known issues, scope and Phase 2 readiness

No unresolved functional bug was observed in the tested Phase 1 flows. In-memory tokens require sign-in after refresh. Logout invalidates all sessions for that account. The Linux test run does not establish native Windows behavior or production security and availability. No cloud verification was performed.

The original PPT and complete master prompt are preserved byte-for-byte. Requirements and their phase assignments are in `docs/REQUIREMENTS.md`. Password recovery, profile editing and admin account management remain full-project requirements. Event/booking workflows, capacity allocation, waitlist promotion, reminder dispatch, dashboards, reports, CI/CD and deployment remain future work. Only their authorized schema foundations are present. Phase 2 is ready for approval on this same codebase.

## Project structure and file inventory

All listed files are new in this milestone, including the copied original specifications. This initial workspace contained the two attachments. The source ZIP excludes build products, downloaded dependencies, live databases, credentials and machine-specific settings. Paths below are relative to `EventHub/`.

```text
.gitignore
Directory.Build.props
EventHub.sln
README.md
docs/API.md
docs/DATABASE.md
docs/IMPLEMENTATION_PLAN.md
docs/PROJECT_STATUS.md
docs/REQUIREMENTS.md
docs/TECHNICAL_DECISIONS.md
docs/VERIFICATION_REPORT.md
docs/evidence/phase1.txt
docs/sources/MASTER_PROMPT.md
docs/sources/PHASE_1_AUTHORIZATION.md
docs/sources/Wipro-Capstone.pptx
dotnet-tools.json
frontend/index.html
frontend/package-lock.json
frontend/package.json
frontend/playwright.config.js
frontend/src/App.jsx
frontend/src/components/PasswordField.jsx
frontend/src/context/AuthContext.jsx
frontend/src/layouts/Shell.jsx
frontend/src/main.jsx
frontend/src/pages/auth/AccountPage.jsx
frontend/src/pages/auth/AuthPage.jsx
frontend/src/services/api.js
frontend/src/styles/app.css
frontend/tests/account.spec.js
frontend/vite.config.js
global.json
scripts/common.ps1
scripts/setup.ps1
scripts/start.ps1
scripts/test.ps1
src/EventHub.API/Configuration/SwaggerConfiguration.cs
src/EventHub.API/Controllers/AccessController.cs
src/EventHub.API/Controllers/AuthController.cs
src/EventHub.API/EventHub.API.csproj
src/EventHub.API/Middleware/ApiExceptionHandler.cs
src/EventHub.API/Program.cs
src/EventHub.API/Properties/launchSettings.json
src/EventHub.API/appsettings.Development.json
src/EventHub.API/appsettings.json
src/EventHub.API/packages.lock.json
src/EventHub.Application/Authentication/AccountException.cs
src/EventHub.Application/Authentication/Contracts.cs
src/EventHub.Application/EventHub.Application.csproj
src/EventHub.Application/packages.lock.json
src/EventHub.Domain/Constants/Roles.cs
src/EventHub.Domain/Entities/Booking.cs
src/EventHub.Domain/Entities/Category.cs
src/EventHub.Domain/Entities/Event.cs
src/EventHub.Domain/Entities/Notification.cs
src/EventHub.Domain/Enums/EventStates.cs
src/EventHub.Domain/EventHub.Domain.csproj
src/EventHub.Domain/packages.lock.json
src/EventHub.Infrastructure/Authentication/JwtSettings.cs
src/EventHub.Infrastructure/Authentication/TokenIssuer.cs
src/EventHub.Infrastructure/Data/EventHubDbContext.cs
src/EventHub.Infrastructure/DependencyInjection.cs
src/EventHub.Infrastructure/EventHub.Infrastructure.csproj
src/EventHub.Infrastructure/Identity/AccountService.cs
src/EventHub.Infrastructure/Identity/AppUser.cs
src/EventHub.Infrastructure/Identity/IdentityBootstrap.cs
src/EventHub.Infrastructure/Migrations/20261201084224_InitialFoundation.Designer.cs
src/EventHub.Infrastructure/Migrations/20261201084224_InitialFoundation.cs
src/EventHub.Infrastructure/Migrations/EventHubDbContextModelSnapshot.cs
src/EventHub.Infrastructure/packages.lock.json
tests/EventHub.Tests/AuthenticationTests.cs
tests/EventHub.Tests/DatabaseFoundationTests.cs
tests/EventHub.Tests/EventHub.Tests.csproj
tests/EventHub.Tests/JwtSettingsTests.cs
tests/EventHub.Tests/SqlApiFixture.cs
tests/EventHub.Tests/packages.lock.json
```
