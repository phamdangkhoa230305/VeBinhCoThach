param([switch]$PythonOnly)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
Push-Location $projectRoot
try {
    $wheelFolder=Join-Path $projectRoot 'dependencies/python/windows-cp310'
    New-Item -ItemType Directory -Path $wheelFolder -Force | Out-Null
    # One wheelhouse for both local environments: shared packages download once.
    & './.venv/Scripts/python.exe' -m pip download --no-cache-dir --only-binary=:all: --dest $wheelFolder -r backend/requirements-full-windows.lock.txt
    if($LASTEXITCODE -ne 0){throw 'Windows Python dependency download incomplete.'}
    if(-not $PythonOnly){ & './.venv/Scripts/python.exe' tools/package_unity_dependencies.py; if($LASTEXITCODE -ne 0){throw 'Unity dependency archive incomplete.'} }
} finally { Pop-Location }
