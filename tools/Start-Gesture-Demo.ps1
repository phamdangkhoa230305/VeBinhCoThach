param([switch]$Android,[string]$Serial)
$ErrorActionPreference='Stop'
$gestureRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
$gestureEvidence=Join-Path $gestureRoot 'evidence/DeepLearning-2026-11-30'
New-Item -ItemType Directory -Path $gestureEvidence -Force | Out-Null
$gestureHealth=$null
try{$gestureHealth=Invoke-RestMethod 'http://127.0.0.1:18801/health' -TimeoutSec 2}catch{}
if($null -eq $gestureHealth){
    $env:TF_CPP_MIN_LOG_LEVEL='2'
    $gestureProcess=Start-Process -FilePath (Join-Path $gestureRoot '.venv-ml/Scripts/python.exe') -ArgumentList @('-m','uvicorn','app.main:app','--app-dir','backend','--host','127.0.0.1','--port','18801') -WorkingDirectory $gestureRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $gestureEvidence 'service-stdout.log') -RedirectStandardError (Join-Path $gestureEvidence 'service-stderr.log')
    $gestureProcess.Id | Set-Content -LiteralPath (Join-Path $gestureRoot '.cache/gesture-service.pid')
    for($gestureAttempt=0;$gestureAttempt -lt 40;$gestureAttempt++){
        Start-Sleep -Milliseconds 500
        try{$gestureHealth=Invoke-RestMethod 'http://127.0.0.1:18801/health' -TimeoutSec 1;break}catch{}
        if($gestureProcess.HasExited){throw 'Dịch vụ không khởi động được. Xem evidence/DeepLearning-2026-11-30/service-stderr.log.'}
    }
}
if($null -eq $gestureHealth -or -not $gestureHealth.modelReady -or $gestureHealth.modelVersion -ne 'gesture-quickdraw-zigzag-3class-v1' -or ($gestureHealth.labels -join ',') -ne 'meteor,wind,barrier'){
    throw 'API chưa nạp đúng model ba lớp. Không có kết quả nhận diện giả; xem log dịch vụ.'
}
if($Android){
    $gestureAdb='C:/Program Files/Unity/Hub/Editor/6000.6.5f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe'
    if(-not $Serial){
        $gestureDevices=@(& $gestureAdb devices | Select-String '^\S+\s+device$' | ForEach-Object {($_.Line -split '\s+')[0]})
        if($gestureDevices.Count -ne 1){throw 'Cần đúng một điện thoại ADB hoặc truyền -Serial.'}
        $Serial=$gestureDevices[0]
    }
    & $gestureAdb -s $Serial reverse tcp:18801 tcp:18801
    if($LASTEXITCODE -ne 0){throw 'Không tạo được kết nối USB tới API cục bộ.'}
}
# Remember only the explicitly registered device, within this workspace.
$gestureConnectionConfig = Join-Path $gestureRoot '.cache/android/gesture-device.json'
if ($Android) {
    [IO.File]::WriteAllText($gestureConnectionConfig, (@{serial=$Serial} | ConvertTo-Json -Compress), [Text.UTF8Encoding]::new($false))
}
$gestureWatchSerial = $Serial
if (-not $gestureWatchSerial -and (Test-Path -LiteralPath $gestureConnectionConfig)) {
    try { $gestureWatchSerial = (Get-Content -LiteralPath $gestureConnectionConfig -Raw | ConvertFrom-Json).serial } catch {}
}
if ($gestureWatchSerial -match '^[A-Za-z0-9_-]{1,64}$') {
    # Only the backend receives cloud credentials. The USB helper gets none.
    $gestureSavedCloudEnvironment = @{}
    try {
        foreach ($gestureName in @('ADAFRUIT_IO_USERNAME','ADAFRUIT_IO_KEY','ADAFRUIT_DASHBOARD_PROFILE')) {
            $gestureSavedCloudEnvironment[$gestureName] = [Environment]::GetEnvironmentVariable($gestureName,'Process')
            [Environment]::SetEnvironmentVariable($gestureName,$null,'Process')
        }
        $gestureWatcher = Start-Process -FilePath (Join-Path $gestureRoot '.venv/Scripts/python.exe') -ArgumentList @((Join-Path $PSScriptRoot 'android_connection.py'),'--watch','--serial',$gestureWatchSerial) -WorkingDirectory $gestureRoot -WindowStyle Hidden -PassThru
    } finally {
        foreach ($gestureName in $gestureSavedCloudEnvironment.Keys) {
            [Environment]::SetEnvironmentVariable($gestureName,$gestureSavedCloudEnvironment[$gestureName],'Process')
        }
    }
}

Write-Output 'Model ba lớp sẵn sàng tại http://127.0.0.1:18801. Mở Play trong Unity, vào trận, bấm Kích hoạt, vẽ rồi nhấc tay để tự dùng phép.'
