[CmdletBinding()]
param([switch] $SeedAccounts)
. "$PSScriptRoot/common.ps1"
Push-Location $ProjectRoot
$priorEnvironment = @{}
function Set-TemporaryEnvironment([string] $Name, [string] $Value) {
    $priorEnvironment[$Name] = [Environment]::GetEnvironmentVariable($Name, 'Process')
    [Environment]::SetEnvironmentVariable($Name, $Value, 'Process')
}
try {
    Run-Step 'Restore pinned .NET packages' { dotnet restore EventHub.sln --locked-mode -m:1 }
    if ($env:OS -eq 'Windows_NT') {
        $manifest = Join-Path $ProjectRoot 'dotnet-tools.json'
        if (Get-Item -LiteralPath $manifest -Stream Zone.Identifier -ErrorAction SilentlyContinue) {
            throw "Windows marked the downloaded EF tool manifest. Inspect dotnet-tools.json and, if trusted, run Unblock-File -LiteralPath '.\dotnet-tools.json' from the project folder. Then rerun setup."
        }
    }
    Run-Step 'Restore EF migration tool' { dotnet tool restore }
    Run-Step 'Build the solution' { dotnet build EventHub.sln -c Release --no-restore -m:1 }
    Push-Location $WebProject
    try {
        Run-Step 'Install pinned frontend packages' { & $NpmCommand ci --strict-peer-deps }
        Run-Step 'Build the frontend' { & $NpmCommand run build }
    } finally { Pop-Location }

    # Inspect names in memory. The output may include secrets and must never be displayed.
    $configured = @(dotnet user-secrets list --project $ApiProject)
    if ($LASTEXITCODE -ne 0) { throw 'Unable to read local development settings.' }
    $changes = @{}
    if (!$env:Jwt__SigningKey -and !($configured -match '^Jwt:SigningKey = ')) {
        $bytes = New-Object byte[] 48
        $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
        try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
        $changes['Jwt:SigningKey'] = [Convert]::ToBase64String($bytes)
    }
    if (!$env:ConnectionStrings__EventHub -and !($configured -match '^ConnectionStrings:EventHub = ')) {
        $changes['ConnectionStrings:EventHub'] = 'Server=(localdb)\MSSQLLocalDB;Database=EventHub;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
    }
    if ($changes.Count -gt 0) {
        $changes | ConvertTo-Json -Compress | dotnet user-secrets set --project $ApiProject
        if ($LASTEXITCODE -ne 0) { throw 'Unable to save local development settings.' }
    }

    Set-TemporaryEnvironment 'ASPNETCORE_ENVIRONMENT' 'Development'
    Set-TemporaryEnvironment 'DOTNET_ENVIRONMENT' 'Development'
    Run-Step 'Apply pending SQL Server migrations' {
        dotnet ef database update --project src/EventHub.Infrastructure --startup-project $ApiProject --configuration Release --no-build
    }
    Set-TemporaryEnvironment 'DevelopmentSeed__Enabled' $SeedAccounts.IsPresent.ToString()
    if ($SeedAccounts) {
        foreach ($slot in 'Admin','Organiser','Participant') {
            $email = $slot.ToLowerInvariant() + '@eventhub.test'
            $secret = Read-Host "Choose a password for $email (12+ characters, uppercase, lowercase, digit and symbol)" -AsSecureString
            $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secret)
            try {
                Set-TemporaryEnvironment "DevelopmentSeed__${slot}__Password" ([Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer))
            } finally {
                [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
                $secret.Dispose()
            }
            Set-TemporaryEnvironment "DevelopmentSeed__${slot}__Email" $email
        }
    }
    Run-Step 'Initialize Identity roles and requested development accounts' {
        dotnet run --project $ApiProject --configuration Release --no-build --no-launch-profile -- --initialize
    }
    Write-Host 'Setup complete. Run scripts/start.ps1 -Service Api and -Service Web in separate terminals.'
} finally {
    foreach ($name in $priorEnvironment.Keys) {
        [Environment]::SetEnvironmentVariable($name, $priorEnvironment[$name], 'Process')
    }
    Pop-Location
}
