param([switch]$NoDocker)
$ErrorActionPreference = 'Stop'
$workspaceRoot = Split-Path $PSScriptRoot -Parent
Push-Location $workspaceRoot
try {
    . (Join-Path $PSScriptRoot 'Project-Environment.ps1')
    if (-not $NoDocker) {
        docker compose up -d --no-build --wait
        if ($LASTEXITCODE -ne 0) { throw 'Start Docker Desktop, then run tools/Start-Backend.ps1 -Docker once.' }
    }
    & (Join-Path $PSScriptRoot 'Unity.ps1') -Task Open
} finally { Pop-Location }
