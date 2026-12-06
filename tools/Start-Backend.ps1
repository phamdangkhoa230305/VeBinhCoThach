param([switch]$Docker,[switch]$WithModel)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
Push-Location $projectRoot
try {
    if($Docker) { docker compose up -d --build --wait }
    else {
        $cloudConfig = Join-Path $projectRoot '.env.adafruit'
        if (Test-Path -LiteralPath $cloudConfig) {
            foreach ($line in [IO.File]::ReadAllLines($cloudConfig)) {
                if ($line -match '^(ADAFRUIT_IO_USERNAME|ADAFRUIT_IO_KEY|ADAFRUIT_DASHBOARD_PROFILE)=(.*)$') {
                    [Environment]::SetEnvironmentVariable($Matches[1], $Matches[2], 'Process')
                }
            }
        }
        $pythonExecutable=if($WithModel){'./.venv-ml/Scripts/python.exe'}else{'./.venv/Scripts/python.exe'}
        & $pythonExecutable -m uvicorn app.main:app --app-dir backend --host 127.0.0.1 --port 18801
    }
    if($LASTEXITCODE -ne 0){throw 'Backend startup failed. Check Docker Desktop or run Setup-Python.ps1.'}
} finally { Pop-Location }
