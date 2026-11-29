$ErrorActionPreference = 'Stop'
$workspaceRoot = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
Push-Location $workspaceRoot
try {
    docker load -i dependencies/docker/ve-binh-api-cpu.tar.gz
    if ($LASTEXITCODE -ne 0) { throw 'Cannot load the workspace Docker archive.' }
    docker compose up -d --no-build --wait
    if ($LASTEXITCODE -ne 0) { throw 'Cannot start the workspace API.' }
} finally { Pop-Location }
