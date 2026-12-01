param([switch]$CheckOnly)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
$secretPath = Join-Path $projectRoot '.env.adafruit'
$headers = @{}
$failureReason = 'Could not read the local key.'
if ($CheckOnly) {
    if (-not (Test-Path -LiteralPath $secretPath)) { throw 'Run Setup-Adafruit.ps1 first to enter your key locally.' }
    foreach ($line in [IO.File]::ReadAllLines($secretPath)) {
        if ($line.StartsWith('ADAFRUIT_IO_KEY=')) { $headers['X-AIO-Key'] = $line.Substring(16) }
        if ($line.StartsWith('ADAFRUIT_IO_USERNAME=')) { $configuredUser = $line.Substring(21) }
    }
} else {
    Write-Host 'Paste your Adafruit IO Key here. Input is hidden; the key is never sent to chat or Git.'
    $secureKey = Read-Host 'Adafruit IO Key' -AsSecureString
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureKey)
    try { $headers['X-AIO-Key'] = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer).Trim() }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer); $secureKey.Dispose() }
}
try {
    $failureReason = 'Key format is invalid. Copy Active Key (usually starts with aio_), not Username or the sample code.'
    if ($headers['X-AIO-Key'] -notmatch '^[a-zA-Z0-9_\-]{20,128}$') { throw 'Invalid key format.' }
    $failureReason = 'Could not reach Adafruit over HTTPS.'
    $account = Invoke-RestMethod 'https://io.adafruit.com/api/v2/user' -Headers $headers -TimeoutSec 15
    if ($account.user) { $account = $account.user }
    $failureReason = 'Adafruit returned an unexpected account response.'
    $accountName = [string]$account.username
    if ($accountName -notmatch '^[a-zA-Z0-9_\-]+$') { throw 'Unexpected username returned by Adafruit.' }
    if ($CheckOnly -and $configuredUser -ne $accountName) { $failureReason = 'Key does not match the saved username.'; throw 'Account mismatch.' }
    if (-not $CheckOnly) {
        $failureReason = 'Account verified, but the local configuration file could not be saved.'
        $content = "ADAFRUIT_IO_USERNAME=$accountName`nADAFRUIT_IO_KEY=$($headers['X-AIO-Key'])`n"
        [IO.File]::WriteAllText($secretPath, $content, (New-Object Text.UTF8Encoding($false)))
        $content = $null
    }
    Write-Host "Account verified: $accountName. Credentials saved only in D:/CNM/.env.adafruit (ignored by Git)."
} catch {
    # Never print server bodies, headers or exception details which may contain credentials.
    if ($_.Exception.Response) {
        $httpStatus = [int]$_.Exception.Response.StatusCode
        $failureReason = switch ($httpStatus) {
            401 { 'HTTP 401: Adafruit rejected this key. Copy the current Active Key from My Key, then try again.' }
            403 { 'HTTP 403: this key/account does not have access to Adafruit IO.' }
            429 { 'HTTP 429: Adafruit rate limit. Wait one minute before retrying.' }
            default { "Adafruit returned HTTP $httpStatus. No response body or key was printed." }
        }
    }
    Write-Host "Adafruit setup failed: $failureReason" -ForegroundColor Red
    exit 1
} finally { $headers.Clear(); $headers = $null }
