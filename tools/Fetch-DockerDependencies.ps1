param()
$ErrorActionPreference = 'Stop'
$dockerDependencyRoot = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
$dockerWheelhouse = Join-Path $dockerDependencyRoot 'dependencies/python/linux-cp310'
$dockerLock = Join-Path $dockerDependencyRoot 'backend/requirements-full-linux.lock.txt'
New-Item -ItemType Directory -Path $dockerWheelhouse -Force | Out-Null
# Resolve inside Linux/Python 3.10, so Windows wheels cannot enter the Docker wheelhouse.
# Existing files are reused; a failed/partial download makes this command fail.
& docker run --rm --platform linux/amd64 `
    --mount "type=bind,source=$dockerWheelhouse,target=/wheelhouse" `
    --mount "type=bind,source=$dockerLock,target=/requirements.lock.txt,readonly" `
    --env PIP_DISABLE_PIP_VERSION_CHECK=1 --env PIP_NO_CACHE_DIR=1 `
    python:3.10-slim python -m pip download --only-binary=:all: --dest /wheelhouse -r /requirements.lock.txt
if ($LASTEXITCODE -ne 0) {
    throw 'Linux Docker dependency download failed. Check Docker Desktop and Internet, then run tools/Fetch-DockerDependencies.ps1 again.'
}
