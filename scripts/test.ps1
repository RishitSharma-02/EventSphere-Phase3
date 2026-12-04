[CmdletBinding()]
param()
. "$PSScriptRoot/common.ps1"
Push-Location $ProjectRoot
try {
    Run-Step 'Restore backend lockfiles' { dotnet restore EventHub.sln --locked-mode -m:1 }
    Run-Step 'Build Release' { dotnet build EventHub.sln -c Release --no-restore -m:1 }
    Run-Step 'Run xUnit tests against disposable SQL Server test databases' {
        dotnet test EventHub.sln -c Release --no-build -m:1
    }
    Set-Location $WebProject
    Run-Step 'Install frontend lockfile' { & $NpmCommand ci --strict-peer-deps }
    Run-Step 'Run frontend unit tests' { & $NpmCommand test }
    Run-Step 'Build frontend' { & $NpmCommand run build }
} finally { Pop-Location }
