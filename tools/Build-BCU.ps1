<#
  Builds the BCU core (external/BCU submodule, unmodified) into build\bcu\win-x64.

  - UninstallTools.csproj has a COM reference (Scripting), which only the Visual Studio MSBuild can resolve,
    so this uses MSBuild.exe from Visual Studio (found with vswhere), not "dotnet build".
  - Every BCU helper exe (SteamHelper, StoreAppHelper, ScriptHelper, UniversalUninstaller, UninstallerAutomatizer, ...)
    is published self-contained for win-x64 into the same folder, like upstream publish.bat does, but for our .NET version.
    BCU's own WinForms UI, console, tests and demo apps are skipped.
  - Our projects reference UninstallTools.dll / KlocTools.dll from that folder and copy the whole folder next to our exe.

  Run once after cloning (git submodule update --init) and after every submodule update.
  Usage:  powershell -ExecutionPolicy Bypass -File tools\Build-BCU.ps1 [-Configuration Release]
#>
param(
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$source = Join-Path $root 'external\BCU\source'
$target = Join-Path $root 'build\bcu\win-x64'
$targetFramework = 'net10.0-windows10.0.18362.0' # keep in sync with tools\BCU.Override.props
$overrideProps = Join-Path $PSScriptRoot 'BCU.Override.props'
$skip = @('BulkCrapUninstaller', 'BCU-console', 'BulkCrapUninstallerTests', 'SimpleTreeMapTestApp')

if (-not (Test-Path -LiteralPath (Join-Path $source 'UninstallTools\UninstallTools.csproj'))) {
    throw 'external\BCU is empty. Run: git submodule update --init'
}

$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"

if (-not (Test-Path -LiteralPath $vswhere)) {
    throw 'vswhere.exe not found: Visual Studio (with MSBuild) is required to build the BCU core.'
}

$msbuild = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1

if (-not $msbuild) {
    throw 'MSBuild.exe not found through vswhere.'
}

if (Test-Path -LiteralPath $target) {
    Remove-Item -LiteralPath $target -Recurse -Force
}

$projects = Get-ChildItem -LiteralPath $source -Recurse -Filter '*.csproj' |
    Where-Object { $skip -notcontains $_.BaseName } |
    Where-Object { (Get-Content -LiteralPath $_.FullName -Raw) -match 'exe</OutputType>' }

foreach ($project in $projects) {
    Write-Host "== $($project.BaseName)"
    & $msbuild $project.FullName /restore /m /t:Publish /verbosity:minimal /nologo `
        "/p:Configuration=$Configuration" /p:Platform=x64 /p:RuntimeIdentifier=win-x64 /p:SelfContained=true `
        "/p:CustomAfterMicrosoftCommonProps=$overrideProps" "/p:PublishDir=$target/" /p:PublishSingleFile=false `
        /p:PublishReadyToRun=false /p:PublishTrimmed=false

    if ($LASTEXITCODE -ne 0) {
        throw "MSBuild failed for $($project.BaseName) ($LASTEXITCODE)"
    }
}

# The core library itself (referenced by our projects). Helpers already pull it in, but publish it explicitly to be sure.
Write-Host '== UninstallTools'
& $msbuild (Join-Path $source 'UninstallTools\UninstallTools.csproj') /restore /m /t:Publish /verbosity:minimal /nologo `
    "/p:Configuration=$Configuration" /p:Platform=x64 /p:RuntimeIdentifier=win-x64 /p:SelfContained=true `
    "/p:CustomAfterMicrosoftCommonProps=$overrideProps" "/p:PublishDir=$target/"

if ($LASTEXITCODE -ne 0) {
    throw "MSBuild failed for UninstallTools ($LASTEXITCODE)"
}

Copy-Item -LiteralPath (Join-Path $root 'external\BCU\Licence.txt') -Destination (Join-Path $target 'BCU-Licence.txt')
Copy-Item -LiteralPath (Join-Path $root 'external\BCU\NOTICE') -Destination (Join-Path $target 'BCU-NOTICE.txt')

$commit = (& git -C $root rev-parse --short HEAD)
Set-Content -LiteralPath (Join-Path $target 'BCU-version.txt') -Value "BCU upstream 30da6093 (v6.3) + our core changes, repo commit $commit, built for $targetFramework" -Encoding utf8
Write-Host "BCU core built into $target (commit $commit)."
