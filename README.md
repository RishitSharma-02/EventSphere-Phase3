# EventHub

EventHub manages events for XYZ Events Pvt Ltd. The Phase 2 backend supports event publication, seat-limited registration, FIFO waitlists, attendance, notifications, account administration and reports. The existing React UI supports the account journey. Use Swagger to try the business APIs.

**Upgrading from Phase 1 on Windows?** Follow the [Windows upgrade and EF manifest instructions](docs/WINDOWS-UPGRADE.md), including the setup option for a first installation interrupted during EF tool restore.

**Phase 2 references** · [Verification report](docs/VERIFICATION_REPORT.md) · [Requirements](docs/REQUIREMENTS.md) · [API contracts](docs/API.md) · [Booking and waitlist behavior](docs/CORE_BACKEND.md)

## Run on Windows in VS Code

1. Install the .NET 10 SDK (10.0.404 or a compatible later .NET 10 SDK) and Node.js LTS (22.12 or newer). Open PowerShell and run the following, then reopen the terminal.

   ```powershell
   winget install --id Microsoft.DotNet.SDK.10 --exact
   winget install --id OpenJS.NodeJS.LTS --exact
   dotnet --list-sdks
   node --version
   npm.cmd --version
   ```

2. Install SQL Server 2022 Express **LocalDB**. Download the SQL Server 2022 Express installer from Microsoft, choose **Download Media → LocalDB** and run the downloaded `SqlLocalDB.msi`. If your college already uses SQL Server Express, see “Use an existing instance” below. [Microsoft download](https://www.microsoft.com/en-us/download/details.aspx?id=108838) · [LocalDB installation](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)

   ```powershell
   sqllocaldb versions
   sqllocaldb start MSSQLLocalDB
   ```

   If that automatic instance has never been created and start fails, run `sqllocaldb create MSSQLLocalDB -s`.

3. Unblock the trusted downloaded ZIP as described in the upgrade guide, then extract it. Open the **EventHub** folder that contains `EventHub.sln` in VS Code. Use its integrated PowerShell terminal. Run setup there so that any error stays visible.

   ```powershell
   .\scripts\setup.ps1 -SeedAccounts
   ```

   Setup restores locked dependencies, builds, generates a random signing key, migrates the local database and initializes the three Identity roles. With `-SeedAccounts` it prompts for three passwords that you choose. Use 12–128 characters including uppercase, lowercase, a digit and a symbol. The three development emails are `admin@eventhub.test`, `organiser@eventhub.test` and `participant@eventhub.test`. Record the chosen passwords in your own password manager. Repeating setup preserves existing passwords and roles. Omit the switch for roles only. There is no default password.

4. In the first terminal, start the API. In a **second** terminal in the same folder, start the frontend.

   ```powershell
   .\scripts\start.ps1 -Service Api
   ```

   ```powershell
   .\scripts\start.ps1 -Service Web
   ```

   Open the [frontend](http://localhost:5173), [development Swagger UI](http://localhost:5080/swagger) or [database readiness check](http://localhost:5080/health/ready). Use Ctrl+C in each terminal to stop. A browser refresh requires signing in again. Sign-out revokes all active tokens for that account.

5. Try **Create an account → Sign in → Your account → Sign out of all sessions**. A new account should display **Participant**. Sign in separately with the organiser and admin emails to check their roles.

## Verify locally

From the solution folder, run `.\scripts\test.ps1`. This builds both workspaces and runs xUnit. Each integration fixture creates its own `EventHubTest_<random>` database and deletes only that database when the fixture completes. LocalDB uses your Windows account. An alternate test connection needs permission to create and drop test databases.

To repeat the desktop and mobile browser journeys, start the API and web as in step 4 and use a third terminal. The browser tests register fresh participants in the running **development** database.

```powershell
cd frontend
npx.cmd playwright install chromium --only-shell
npm.cmd run test:e2e
```

## Use an existing instance

For local Windows integrated authentication, set these values in each terminal that starts the API or runs setup/tests. Replace the instance name if needed. The test fixture chooses its own new database name.

```powershell
$env:ConnectionStrings__EventHub = 'Server=.\SQLEXPRESS;Database=EventHub;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
$env:EVENTHUB_TEST_SQL = $env:ConnectionStrings__EventHub
```

For the default LocalDB setup, the connection and generated signing key are saved outside the repository by .NET user-secrets. This is a development store under your Windows profile; restrict access to that profile. Environment variables override local settings. Keep database passwords and signing keys out of scripts, terminal history, screenshots, frontend variables and Git. Trusting the local server certificate is a development-only setting. Use a trusted certificate and `TrustServerCertificate=False` for a deployed SQL Server. Future hosting will need an HTTPS endpoint and a managed secret store.

## If setup stops

| Symptom | Action |
|---|---|
| SDK selection fails | Run `dotnet --list-sdks` and install the .NET 10 SDK listed in `global.json` or a compatible higher .NET 10 SDK. |
| PowerShell blocks a downloaded script | Review the scripts. Right-click the downloaded ZIP → Properties → Unblock if available, then extract again. Use an integrated terminal. On your own computer, if the local default policy still blocks scripts, invoke the reviewed script with `powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\setup.ps1 -SeedAccounts`. Use the same invocation pattern for start/test. Follow any college machine policy. |
| Cannot connect to SQL Server | Check `sqllocaldb info MSSQLLocalDB` or confirm that your named Express service is running. Use one instance consistently across terminals. |
| Database exists but the API is not ready | Rerun setup against the same database. A ready response requires all three roles. |
| Seed password or account conflict | Follow the displayed password rules. A conflicting account cannot be promoted by seeding. Choose distinct unused development emails via the initialization command and configuration described in `docs/API.md`. |
| Browser cannot reach API | Run both terminals. Check port 5080 and `/health/ready`. Vite proxies `/api` locally. Check the port 5173 web server. |
| Port is occupied | Stop the previous EventHub process with Ctrl+C in its own terminal, then start again. |
| NuGet or npm restore fails | Check network access to NuGet.org and the npm registry. Rerun setup with the supplied lockfiles. |
| Login fails after several attempts | Identity locks that account for 15 minutes after five failed password attempts. |
| Browser binary download is blocked | Install the matching Chrome for Testing headless shell from Google's official distribution or use a compatible local Chromium. Set `$env:EVENTHUB_CHROMIUM` to its executable before running the browser tests. |

## Code and phase records

| Location | Purpose |
|---|---|
| `src/EventHub.Domain` | Event, category, booking and notification entities, status enums, role names |
| `src/EventHub.Application` | Account contracts, event and booking workflows, validation and DTOs |
| `src/EventHub.Infrastructure` | Identity, JWT validation, SQL Server context, both migrations, report queries and transactional storage |
| `src/EventHub.API` | Controllers, authorization, health, OpenAPI, exception responses and configuration |
| `frontend/src` | React form components, account routes, authentication state, API client and styles |
| `tests/EventHub.Tests`, `frontend/tests` | xUnit and Playwright suites |
| `scripts` | PowerShell setup, startup and verification |
| `docs/sources` | Original presentation, complete master prompt and both phase authorizations |
| `docs` | Requirements, plan, status, decisions, API, schema and evidence |
 
Start with [verification](docs/VERIFICATION_REPORT.md), [requirements](docs/REQUIREMENTS.md) and [project status](docs/PROJECT_STATUS.md). The [implementation plan](docs/IMPLEMENTATION_PLAN.md) records the approval boundary. For the student-owned repository, use a feature branch such as `feature/authentication`, review into `develop`, and release from `main`. Record only real work under your own account.
