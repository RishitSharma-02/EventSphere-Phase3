[CmdletBinding()]
param([Parameter(Mandatory)][ValidateSet('Api','Web')][string] $Service)
. "$PSScriptRoot/common.ps1"
Push-Location $ProjectRoot
try {
    if ($Service -eq 'Api') {
        Run-Step 'Start API at http://localhost:5080' {
            dotnet run --project $ApiProject --configuration Release --no-build --launch-profile EventHub.API
        }
    } else {
        Set-Location $WebProject
        Run-Step 'Start frontend at http://localhost:5173' { & $NpmCommand run dev }
    }
} finally { Pop-Location }
