param([switch]$IncludeML,[switch]$Offline)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
Push-Location $projectRoot
try {
    if (-not (Test-Path '.venv/Scripts/python.exe')) { python -m venv .venv; if($LASTEXITCODE -ne 0){throw 'Cannot create backend virtual environment.'} }
    $pipInstallArgs=@('install','-r','backend/requirements.lock.txt')
    if($Offline){$pipInstallArgs+=@('--no-index','--find-links',(Join-Path $projectRoot 'dependencies/python/windows-cp310'))}
    & './.venv/Scripts/python.exe' -m pip @pipInstallArgs
    if($LASTEXITCODE -ne 0){throw 'Backend dependency install failed.'}
    if($IncludeML) {
        if(-not (Test-Path '.venv-ml/Scripts/python.exe')) { python -m venv .venv-ml; if($LASTEXITCODE -ne 0){throw 'Cannot create ML virtual environment.'} }
        $fullInstallArgs=@('install','-r','backend/requirements-full-windows.lock.txt')
        if($Offline){$fullInstallArgs+=@('--no-index','--find-links',(Join-Path $projectRoot 'dependencies/python/windows-cp310'))}
        & './.venv-ml/Scripts/python.exe' -m pip @fullInstallArgs
        if($LASTEXITCODE -ne 0){throw 'ML dependency install failed.'}
    }
} finally { Pop-Location }
