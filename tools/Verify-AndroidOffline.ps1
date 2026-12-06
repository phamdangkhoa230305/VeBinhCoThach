$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'Project-Environment.ps1')
$androidRoot='C:/Program Files/Unity/Hub/Editor/6000.6.5f1/Editor/Data/PlaybackEngines/AndroidPlayer'
$env:JAVA_HOME="$androidRoot/OpenJDK"
$gradleProject=Join-Path $projectRoot 'Unity/VeBinhCoThach/Library/Bee/Android/Prj/IL2CPP/Gradle'
if(-not(Test-Path -LiteralPath "$gradleProject/settings.gradle")){throw 'Run Unity BuildAndroid once before this verification.'}
Push-Location $gradleProject
try {
    & "$androidRoot/OpenJDK/bin/java.exe" -classpath "$androidRoot/Tools/gradle/lib/gradle-launcher-9.3.1.jar" org.gradle.launcher.GradleMain -g $env:GRADLE_USER_HOME --offline --no-daemon ':launcher:assembleDebug'
    if($LASTEXITCODE -ne 0){throw 'Offline Android dependency verification failed.'}
} finally { Pop-Location }
