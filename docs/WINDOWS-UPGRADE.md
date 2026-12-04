# Upgrade EventHub on Windows

The project uses the existing EventHub database and .NET development secret store. Keep the Phase 1 folder as a backup. If you changed files locally, compare or merge them before using the updated source. For a database with valuable records, use your usual SQL Server backup before applying the migration.

## Extract a trusted download

Stop the old API and Vite processes with Ctrl+C in their own terminals. In PowerShell, start in the folder containing the downloaded ZIP. Review the source and origin before unblocking it.

```powershell
Set-Location "$HOME\Downloads"
Unblock-File -LiteralPath '.\EventHub-Phase2.zip'
Expand-Archive -LiteralPath '.\EventHub-Phase2.zip' -DestinationPath '.\EventHub-Phase2'
Set-Location '.\EventHub-Phase2\EventHub'
dotnet --version
node --version
npm.cmd --version
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

Use a fresh extraction destination. The ZIP contains the project folder named EventHub. If you already extracted it and EF tool restore reported that the manifest came from another computer, review that manifest and unblock that specific file. If PowerShell identified a particular trusted script too, run the same command on that script. Leave system-wide security settings in place. [Microsoft Unblock-File documentation](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/unblock-file)

```powershell
Get-Content -LiteralPath '.\dotnet-tools.json'
Unblock-File -LiteralPath '.\dotnet-tools.json'
dotnet tool restore
```

## Apply and verify

For an existing initialized installation, use the first command. If your Phase 1 attempt stopped at tool restore **before accounts were created**, use the second command **instead**. It prompts for three local development passwords. If you supplied a custom connection through an environment variable in Phase 1, set it again in this terminal before setup.

```powershell
.\scripts\setup.ps1
# First-time initialization with development accounts
.\scripts\setup.ps1 -SeedAccounts
```

The script applies pending migrations against the configured SQL database. The same user-secrets identifier and default database name are retained. Repeating setup on an existing installation preserves user accounts. Inspect migration history and run the SQL-backed tests from this folder.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef migrations list --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build
.\scripts\test.ps1
```

Start each service in its own terminal from the extracted EventHub folder. Open the development Swagger page to sign in and try the Phase 2 APIs. The existing browser UI covers sign-up, sign-in, account and sign-out.

```powershell
.\scripts\start.ps1 -Service Api
```

```powershell
.\scripts\start.ps1 -Service Web
```

[Swagger](http://localhost:5080/swagger) · [Frontend](http://localhost:5173) · [Database readiness](http://localhost:5080/health/ready)

For troubleshooting, alternate SQL Server connections, optional browser checks and installation instructions, see [README](../README.md). Native Windows and LocalDB execution are **NOT VERIFIED**. The verification report records the run under PowerShell on Linux against SQL Server 2022 Express.
