[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    [switch]$Replace
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$source = Join-Path $projectRoot "src\Flow.Launcher.Plugin.ChineseConverter\bin\$Configuration"
$pluginsRoot = Join-Path $env:APPDATA 'FlowLauncher\Plugins'
$destination = Join-Path $pluginsRoot 'Flow.Launcher.Plugin.ChineseConverter-0.1.0'
$requiredFiles = @(
    'Flow.Launcher.Plugin.ChineseConverter.dll',
    'OpenCCNET.dll',
    'Dictionary\STCharacters.txt',
    'Dictionaries\HKPhrases.txt',
    'plugin.json',
    'Images\app.svg'
)

foreach ($relativePath in $requiredFiles) {
    $candidate = Join-Path $source $relativePath
    if (-not (Test-Path -LiteralPath $candidate)) {
        throw "Missing build artifact: $candidate. Run dotnet build -c $Configuration first."
    }
}

if (-not (Test-Path -LiteralPath $pluginsRoot)) {
    throw "Flow Launcher plugin directory was not found: $pluginsRoot"
}

if (Test-Path -LiteralPath $destination) {
    if (-not $Replace) {
        throw "Destination already exists: $destination. Re-run with -Replace to update this installation."
    }

    $pluginsRootFull = [IO.Path]::GetFullPath($pluginsRoot).TrimEnd([IO.Path]::DirectorySeparatorChar)
    $destinationFull = [IO.Path]::GetFullPath($destination)
    if (-not $destinationFull.StartsWith($pluginsRootFull + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Refusing to update a path outside the Flow Launcher plugin directory: $destinationFull"
    }

    $legacyArtifacts = @(
        'dicts',
        'CBOR.dll',
        'Numbers.dll',
        'OpenccNetLib.dll',
        'URIUtility.dll',
        'ZstdSharp.dll'
    )
    foreach ($relativePath in $legacyArtifacts) {
        $legacyPath = Join-Path $destinationFull $relativePath
        if (Test-Path -LiteralPath $legacyPath) {
            Remove-Item -LiteralPath $legacyPath -Recurse -Force
        }
    }

    Copy-Item -Path (Join-Path $source '*') -Destination $destination -Recurse -Force
    Write-Host "Updated $destination"
    Write-Host 'Restart Flow Launcher to load the plugin.'
    return
}

Copy-Item -LiteralPath $source -Destination $destination -Recurse
Write-Host "Installed to $destination"
Write-Host 'Restart Flow Launcher to load the plugin.'
