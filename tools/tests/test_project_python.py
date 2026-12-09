"""Exercise the real Windows PowerShell 5.1 argument path, not a mocked Python probe."""
from pathlib import Path
import os
import subprocess
import sys

import pytest


@pytest.mark.skipif(sys.platform != 'win32' or sys.version_info[:2] != (3, 10),
                    reason='Windows Python 3.10 bootstrap integration')
def test_existing_environment_is_verified_by_windows_powershell_without_recreating_it(tmp_path):
    workspace = tmp_path / 'workspace with spaces'
    tools = workspace / 'tools'
    tools.mkdir(parents=True)
    source = Path(__file__).parents[1] / 'Project-Python.ps1'
    (tools / source.name).write_bytes(source.read_bytes())
    environment = workspace / '.venv'
    subprocess.run([sys.executable, '-m', 'venv', '--without-pip', str(environment)],
                   check=True, capture_output=True, timeout=60)
    original = (environment / 'pyvenv.cfg').read_bytes()
    runner = workspace / 'verify.ps1'
    runner.write_text("$ErrorActionPreference='Stop'\n"
                      ". (Join-Path $PSScriptRoot 'tools/Project-Python.ps1')\n"
                      "Initialize-ProjectPython '.venv'\n"
                      "Write-Output 'environment-verified'\n", encoding='utf-8')
    powershell = Path(os.environ['SystemRoot']) / 'System32/WindowsPowerShell/v1.0/powershell.exe'
    result = subprocess.run([str(powershell), '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', str(runner)],
                            capture_output=True, text=True, timeout=60)
    assert result.returncode == 0, result.stderr
    assert 'environment-verified' in result.stdout
    assert (environment / 'pyvenv.cfg').read_bytes() == original
