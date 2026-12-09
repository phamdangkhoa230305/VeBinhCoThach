param()
$ErrorActionPreference = 'Stop'
$windowsRoot = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
$windowsBuild = Join-Path $windowsRoot 'Unity/VeBinhCoThach/Builds/Windows'
$windowsExe = Join-Path $windowsBuild 'VeBinhCoThach.exe'
$windowsLogs = Join-Path $windowsRoot '.cache/game-windows'
New-Item -ItemType Directory -Path $windowsLogs -Force | Out-Null
$launcherLog = Join-Path $windowsLogs 'launcher.log'
function Write-GameLauncherLog([string]$message) {
    ('[' + [DateTime]::Now.ToString('s') + '] ' + $message) | Add-Content -LiteralPath $launcherLog -Encoding UTF8
}
try {
    if (-not (Test-Path -LiteralPath $windowsExe)) { throw 'Chưa có bản Windows. Cần build VeBinhCoThach.exe trước.' }
    if (-not (Test-Path -LiteralPath (Join-Path $windowsBuild 'VeBinhCoThach_Data'))) { throw 'Thiếu thư mục dữ liệu đi kèm game. Không tách riêng file EXE.' }
    $alreadyRunning = @(Get-Process -Name VeBinhCoThach -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $windowsExe })
    if ($alreadyRunning.Count -gt 0) { Write-GameLauncherLog 'Game is already running.'; return }
    $windowsBuildInfo = Join-Path $windowsBuild 'build-info.json'
    $windowsHosted = $false
    if (Test-Path -LiteralPath $windowsBuildInfo) {
        $windowsEndpoint = (Get-Content -LiteralPath $windowsBuildInfo -Raw | ConvertFrom-Json).apiBaseUrl
        $windowsHosted = $windowsEndpoint -like 'https://*'
    }
    Push-Location $windowsRoot
    try {
        if ($windowsHosted) {
            Write-GameLauncherLog 'This build uses hosted HTTPS recognition; no local backend is needed.'
        } else {
          try {
            # Only the backend child process receives local cloud credentials; never print them.
            $localCloudConfig = Join-Path $windowsRoot '.env.adafruit'
            if (Test-Path -LiteralPath $localCloudConfig) {
                foreach ($configLine in [IO.File]::ReadAllLines($localCloudConfig)) {
                    if ($configLine -match '^(ADAFRUIT_IO_USERNAME|ADAFRUIT_IO_KEY)=(.*)$') {
                        [Environment]::SetEnvironmentVariable($Matches[1], $Matches[2], 'Process')
                    }
                }
            }
            & (Join-Path $PSScriptRoot 'Start-Gesture-Demo.ps1') | Out-Null
            Write-GameLauncherLog 'Gesture model is ready on localhost.'
        } catch {
            Write-GameLauncherLog ('Gesture backend unavailable: ' + $_.Exception.Message)
            Add-Type -AssemblyName System.Windows.Forms
            [void][System.Windows.Forms.MessageBox]::Show('Chưa mở được dịch vụ nhận diện. Bạn vẫn có thể chơi; vẽ phép cần dịch vụ hoạt động.', 'Vệ Binh Cổ Thạch', 'OK', 'Warning')
          }
        }
    } finally {
        Pop-Location
        # The game process never receives the backend cloud keys.
        foreach ($secretName in @('ADAFRUIT_IO_USERNAME', 'ADAFRUIT_IO_KEY')) { [Environment]::SetEnvironmentVariable($secretName, $null, 'Process') }
    }
    Add-Type -AssemblyName System.Windows.Forms
    $workingArea = [System.Windows.Forms.Screen]::PrimaryScreen.WorkingArea
    $gameWidth = [Math]::Min(1440, [Math]::Max(640, $workingArea.Width - 80))
    $gameHeight = [Math]::Floor($gameWidth * 9 / 16)
    if ($gameHeight -gt $workingArea.Height - 80) { $gameHeight = [Math]::Max(360, $workingArea.Height - 80); $gameWidth = [Math]::Floor($gameHeight * 16 / 9) }
    $playerLog = Join-Path $windowsLogs 'player.log'
    $gameArguments = @('-screen-fullscreen', '0', '-screen-width', [string]$gameWidth, '-screen-height', [string]$gameHeight, '-force-d3d11', '-logFile', ('"' + $playerLog + '"'))
    $gameProcess = Start-Process -FilePath $windowsExe -ArgumentList $gameArguments -WorkingDirectory $windowsBuild -WindowStyle Normal -PassThru
    $gameProcess.Id | Set-Content -LiteralPath (Join-Path $windowsLogs 'player.pid')
    Write-GameLauncherLog ('Game started. PID=' + $gameProcess.Id + '; window=' + $gameWidth + 'x' + $gameHeight)
    Write-Output ('Game started: ' + $windowsExe)
} catch {
    Write-GameLauncherLog ('Launch failed: ' + $_.Exception.Message)
    Add-Type -AssemblyName System.Windows.Forms
    [void][System.Windows.Forms.MessageBox]::Show($_.Exception.Message, 'Không mở được Vệ Binh Cổ Thạch', 'OK', 'Error')
    throw
}
