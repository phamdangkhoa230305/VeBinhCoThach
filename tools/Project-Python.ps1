# Keep both environments on the interpreter version used by the checked-in wheels.
function Initialize-ProjectPython([string]$EnvironmentFolder) {
    $pythonWorkspaceRoot = Split-Path $PSScriptRoot -Parent
    $pythonEnvironmentPath = Join-Path $pythonWorkspaceRoot $EnvironmentFolder
    $pythonEnvironmentExe = Join-Path $pythonEnvironmentPath 'Scripts/python.exe'
    if (-not (Test-Path -LiteralPath $pythonEnvironmentExe)) {
        if (Get-Command py -ErrorAction SilentlyContinue) {
            & py -3.10 -m venv $pythonEnvironmentPath
        } else {
            $pythonPrerequisite = & python -c 'import sys; print(sys.version_info[:2] == (3,10) and sys.maxsize > 2**32)'
            if ($LASTEXITCODE -ne 0 -or $pythonPrerequisite -ne 'True') { throw 'Install Python 3.10 64-bit with Python Launcher, then run setup again. No global settings were changed.' }
            & python -m venv $pythonEnvironmentPath
        }
        if ($LASTEXITCODE -ne 0) { throw 'Cannot create the local Python 3.10 environment. Install Python 3.10 64-bit first.' }
    }
    $pythonEnvironmentValid = & $pythonEnvironmentExe -c 'import sys; print(sys.version_info[:2] == (3,10) and sys.maxsize > 2**32)'
    if ($LASTEXITCODE -ne 0 -or $pythonEnvironmentValid -ne 'True') {
        throw "The existing environment $EnvironmentFolder must use Python 3.10 64-bit. It was kept intact; recreate it with Python 3.10 before setup."
    }
}
