param([switch]$Online,[switch]$VerifyUnity,[switch]$SkipDocker)
$ErrorActionPreference = 'Stop'
$workspaceRoot = Split-Path $PSScriptRoot -Parent
Push-Location $workspaceRoot
try {
    . (Join-Path $PSScriptRoot 'Project-Environment.ps1')
    if (-not (Test-Path -LiteralPath './.venv/Scripts/python.exe')) {
        python -m venv .venv
        if ($LASTEXITCODE -ne 0) { throw 'Cannot create the project backend venv.' }
    }
    if ($Online) {
        & (Join-Path $PSScriptRoot 'Fetch-Dependencies.ps1') -PythonOnly
        if ($LASTEXITCODE -ne 0) { throw 'Dependency download failed.' }
        & (Join-Path $PSScriptRoot 'Setup-Python.ps1') -IncludeML
    } else {
        & (Join-Path $PSScriptRoot 'Setup-Python.ps1') -IncludeML -Offline
    }
    if ($LASTEXITCODE -ne 0) { throw 'Python setup failed.' }
    if ($VerifyUnity) {
        & (Join-Path $PSScriptRoot 'Unity.ps1') -Task Verify
        if ($LASTEXITCODE -ne 0) { throw 'Unity verification failed.' }
    }
    if (-not $SkipDocker) {
        & (Join-Path $PSScriptRoot 'Start-Backend.ps1') -Docker
        if ($LASTEXITCODE -ne 0) { throw 'Docker startup failed.' }
    }
    $checkArgs = @('tools/check_workspace.py')
    if ($SkipDocker) { $checkArgs += '--skip-docker' }
    & './.venv/Scripts/python.exe' @checkArgs
    if ($LASTEXITCODE -ne 0) { throw 'Workspace verification failed; see evidence/Setup/workspace-readiness.json.' }
} finally { Pop-Location }
