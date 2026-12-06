param(
    [ValidateSet('Open','Generate','Verify','Tests','PlayTests','Capture','BuildAndroid')]
    [string]$Task = 'Open'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
$projectPath = Join-Path $projectRoot 'Unity/VeBinhCoThach'
$versionLine = Get-Content (Join-Path $projectPath 'ProjectSettings/ProjectVersion.txt') | Select-Object -First 1
$editorVersion = $versionLine.Split(':')[1].Trim()
$unityExe = "C:/Program Files/Unity/Hub/Editor/$editorVersion/Editor/Unity.exe"
if (-not (Test-Path -LiteralPath $unityExe)) { throw "Install Unity $editorVersion in Unity Hub, or update this script's editor path." }
# Unity holds this file open for the lifetime of its Editor process.
$lockPath = Join-Path $projectPath 'Temp/UnityLockfile'
$editorOpen = $false
if (Test-Path -LiteralPath $lockPath) {
    try {
        $probe = [IO.File]::Open($lockPath, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::None)
        $probe.Dispose()
    } catch [IO.IOException] { $editorOpen = $true }
}
if ($editorOpen) {
    if ($Task -eq 'Open') { Write-Host 'Project is already open. Continue in Unity or through Unity MCP.'; exit 0 }
    throw 'This Unity project is open. Use Unity MCP, or save and close the Editor before running batch tasks.'
}
if ($Task -eq 'Open') {
    # Explicit user action: open the interactive editor.
    # The editor opens the entry scene without replacing any unsaved scene edits.
    $requestDirectory = Join-Path $projectPath 'Library'
    New-Item -ItemType Directory -Path $requestDirectory -Force | Out-Null
    Set-Content -LiteralPath (Join-Path $requestDirectory 'VeBinhCoThach.OpenMainMenu.request') -Value 'MainMenu' -Encoding UTF8
    Start-Process -FilePath $unityExe -ArgumentList @('-projectPath', $projectPath) -WindowStyle Normal
    exit 0
}
$logDirectory = Join-Path $projectRoot 'evidence/Setup'
New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null
$unityArgs = @('-batchmode','-projectPath',$projectPath,'-logFile',(Join-Path $logDirectory "unity-$($Task.ToLower()).log"))
if ($Task -ne 'Capture') { $unityArgs += '-nographics' }
if ($Task -in @('Tests','PlayTests')) {
    $testMode=if($Task -eq 'Tests'){'EditMode'}else{'PlayMode'}
    $unityArgs += @('-runTests','-testPlatform',$testMode,'-testResults',(Join-Path $logDirectory "unity-$($testMode.ToLower()).xml"))
} else {
    $methods = @{
        Generate='VeBinhCoThach.Editor.ProjectSetup.Generate'
        Verify='VeBinhCoThach.Editor.SelectedRuntimeUpdate.VerifyCurrentProject'
        Capture='VeBinhCoThach.Editor.SetupVerification.CaptureMenu'
        BuildAndroid='VeBinhCoThach.Editor.SelectedRuntimeUpdate.BuildCurrentAndroid'
    }
    $unityArgs += @('-quit','-executeMethod',$methods[$Task])
    if ($Task -eq 'BuildAndroid') { $unityArgs += @('-buildTarget','Android') }
}
$process = Start-Process -FilePath $unityExe -ArgumentList $unityArgs -WindowStyle Hidden -PassThru
# Wait for the editor itself, not its long-lived Gradle/compiler daemon tree.
$process.WaitForExit()
$process.Refresh()
if ($process.ExitCode -ne 0) { throw "Unity $Task failed ($($process.ExitCode)). See $logDirectory." }

if ($Task -eq 'BuildAndroid') {
    & (Join-Path $projectRoot '.venv/Scripts/python.exe') (Join-Path $PSScriptRoot 'record_build_evidence.py') --batch
    if ($LASTEXITCODE -ne 0) { throw 'Android artifact verification failed.' }
}
