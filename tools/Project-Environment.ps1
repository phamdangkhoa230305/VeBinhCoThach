# Process-scoped paths for this workspace. Never write User/Machine settings.
$projectEnvironmentRoot = Split-Path $PSScriptRoot -Parent
$projectCachePaths = @{
    PIP_CACHE_DIR = '.cache/pip'
    GRADLE_USER_HOME = '.cache/gradle'
    UPM_CACHE_ROOT = '.cache/upm'
    TEMP = '.cache/tmp'
    TMP = '.cache/tmp'
    PYTHONPYCACHEPREFIX = '.cache/python-pycache'
    KERAS_HOME = '.cache/keras'
    TFHUB_CACHE_DIR = '.cache/tfhub'
    MPLCONFIGDIR = '.cache/matplotlib'
    DOTNET_CLI_HOME = '.cache/dotnet'
    ANDROID_USER_HOME = '.cache/android'
}
foreach ($entry in $projectCachePaths.GetEnumerator()) {
    $localCachePath = Join-Path $projectEnvironmentRoot $entry.Value
    New-Item -ItemType Directory -Path $localCachePath -Force | Out-Null
    [Environment]::SetEnvironmentVariable($entry.Key, $localCachePath, 'Process')
}
$env:PIP_DISABLE_PIP_VERSION_CHECK = '1'
$env:PYTHONNOUSERSITE = '1'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
