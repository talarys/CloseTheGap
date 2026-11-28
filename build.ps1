<#
.SYNOPSIS
Builds Close the Gap and packages it for Unity Mod Manager.

.DESCRIPTION
WrathPath must point to the game folder that contains Wrath_Data.
Use -Install to also copy the built mod into <WrathPath>\Mods\CloseTheGap.

.EXAMPLE
$env:WrathPath = "C:\Games\Pathfinder Wrath of the Righteous - Enhanced Edition"
.\build.ps1

.EXAMPLE
.\build.ps1 -WrathPath "C:\Games\Pathfinder Wrath of the Righteous - Enhanced Edition" -Install
#>
param(
    [string]$WrathPath = $env:WrathPath,
    [switch]$Install
)

$ErrorActionPreference = 'Stop'

$Root = Split-Path -Parent $MyInvocation.MyCommand.Path

if ([string]::IsNullOrWhiteSpace($WrathPath)) {
    throw "WrathPath is not set. Pass -WrathPath or set the WrathPath environment variable."
}

$WrathPath = (Resolve-Path $WrathPath).Path
if (-not (Test-Path (Join-Path $WrathPath 'Wrath_Data'))) {
    throw "WrathPath does not look like the game folder: $WrathPath (missing Wrath_Data)"
}

$env:WrathPath = $WrathPath

function Find-MSBuild {
    $command = Get-Command msbuild -ErrorAction SilentlyContinue
    if ($command) {
        return $command.Source
    }

    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path $vswhere) {
        $found = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' |
            Select-Object -First 1
        if ($found) {
            return $found
        }
    }

    throw "MSBuild was not found. Install Visual Studio with the .NET desktop build tools or add MSBuild to PATH."
}

$MSBuild = Find-MSBuild
& $MSBuild (Join-Path $Root 'CloseTheGap.sln') /t:Build /p:Configuration=Release /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}

$OutDir = Join-Path $Root 'CloseTheGap\bin\Release'
$InfoPath = Join-Path $OutDir 'Info.json'
$Version = (Get-Content $InfoPath -Raw | ConvertFrom-Json).Version
if ([string]::IsNullOrWhiteSpace($Version)) {
    throw "Could not read the version from $InfoPath"
}

$PublishDir = Join-Path $Root 'PublishOutput'
New-Item -ItemType Directory -Force -Path $PublishDir | Out-Null

$ZipPath = Join-Path $PublishDir "CloseTheGap-$Version.zip"
if (Test-Path $ZipPath) {
    Remove-Item $ZipPath -Force
}

$Files = @(
    (Join-Path $OutDir 'CloseTheGap.dll'),
    (Join-Path $OutDir 'CloseTheGap.pdb'),
    (Join-Path $OutDir 'Info.json')
)
Compress-Archive -Path $Files -DestinationPath $ZipPath -Force
Write-Host "Package: $ZipPath"

if ($Install) {
    $ModsDir = Join-Path $WrathPath 'Mods\CloseTheGap'
    New-Item -ItemType Directory -Force -Path $ModsDir | Out-Null
    Copy-Item $Files -Destination $ModsDir -Force
    Get-ChildItem $ModsDir -Filter '*.cache*' -ErrorAction SilentlyContinue | Remove-Item -Force
    Write-Host "Installed: $ModsDir"
}

Write-Host "Built Close the Gap $Version"
