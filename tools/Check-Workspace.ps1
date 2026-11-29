param([switch]$SkipDocker)
$ErrorActionPreference = 'Stop'
$workspaceRoot = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
Push-Location $workspaceRoot
try {
    $checkArgs = @('tools/check_workspace.py')
    if ($SkipDocker) { $checkArgs += '--skip-docker' }
    & './.venv/Scripts/python.exe' @checkArgs
    if ($LASTEXITCODE -ne 0) { throw 'Some checks failed; see evidence/Setup/workspace-readiness.json.' }
} finally { Pop-Location }
