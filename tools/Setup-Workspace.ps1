param([switch]$Online,[switch]$VerifyUnity,[switch]$SkipDocker)
$ErrorActionPreference = 'Stop'
$workspaceRoot = Split-Path $PSScriptRoot -Parent
Push-Location $workspaceRoot
try {
    . (Join-Path $PSScriptRoot 'Project-Environment.ps1')
    . (Join-Path $PSScriptRoot 'Project-Python.ps1')
    Initialize-ProjectPython '.venv'
    if ($Online) {
        & (Join-Path $PSScriptRoot 'Fetch-Dependencies.ps1') -PythonOnly
        if ($LASTEXITCODE -ne 0) { throw 'Dependency download failed.' }
        & (Join-Path $PSScriptRoot 'Setup-Python.ps1') -IncludeML
        if ($LASTEXITCODE -ne 0) { throw 'Python setup failed.' }
        if (-not $SkipDocker) {
            & (Join-Path $PSScriptRoot 'Fetch-DockerDependencies.ps1')
            if ($LASTEXITCODE -ne 0) { throw 'Docker dependency download failed.' }
        }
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
