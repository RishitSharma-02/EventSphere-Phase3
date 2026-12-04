[CmdletBinding()]
param()
. "$PSScriptRoot/common.ps1"
Push-Location $WebProject
$temporary = @{}
try {
    foreach ($slot in 'Admin', 'Organiser') {
        $emailKey = "DevelopmentSeed__${slot}__Email"
        $passwordKey = "DevelopmentSeed__${slot}__Password"
        if (![Environment]::GetEnvironmentVariable($emailKey, 'Process')) {
            $temporary[$emailKey] = $null
            $email = Read-Host "Email of your development $slot account (Enter for default)"
            if (!$email) { $email = $slot.ToLowerInvariant() + '@eventhub.test' }
            [Environment]::SetEnvironmentVariable($emailKey, $email, 'Process')
        }
        if (![Environment]::GetEnvironmentVariable($passwordKey, 'Process')) {
            $temporary[$passwordKey] = $null
            $secret = Read-Host "Password of your development $slot account" -AsSecureString
            $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secret)
            try {
                [Environment]::SetEnvironmentVariable($passwordKey, [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer), 'Process')
            } finally {
                [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
                $secret.Dispose()
            }
        }
    }
    Run-Step 'Run browser tests against the local development application' { & $NpmCommand run test:e2e }
} finally {
    foreach ($key in $temporary.Keys) { [Environment]::SetEnvironmentVariable($key, $null, 'Process') }
    Pop-Location
}
