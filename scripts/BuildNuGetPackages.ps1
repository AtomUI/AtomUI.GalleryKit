[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$BuildType = 'Release',
    [ValidatePattern('^[0-9]+\.[0-9]+\.[0-9]+(?:-[A-Za-z0-9-]+(?:\.[A-Za-z0-9-]+)*)?$')]
    [string]$VersionOverride,
    [switch]$VerifyApiBreaks,
    [switch]$VerifyCompatibility
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if ($VerifyApiBreaks -and ($BuildType -ne 'Release' -or $VersionOverride)) {
    throw 'API breaks must be verified against the release version and Release assets.'
}
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $properties = @("-p:Configuration=$BuildType", '-p:GalleryKitPackaging=true')
    if ($VersionOverride) {
        $properties += "-p:GalleryKitVersion=$VersionOverride"
    }

    $names = 'PackageVersion,GalleryKitThemeLanguages,AtomUIBuildVersion,AtomUIMaxVersion,AtomUICompatibilityRange,AtomUICompatibleVersions,AvaloniaBuildVersion,RestoreLockedMode'
    $settings = dotnet msbuild src/AtomUI.GalleryKit.Desktop -nologo "-getProperty:$names" @properties
    if ($LASTEXITCODE -ne 0) {
        throw 'Cannot evaluate GalleryKit build settings.'
    }
    $policy = ($settings | ConvertFrom-Json).Properties
    $version = $policy.PackageVersion
    $supported = $policy.AtomUICompatibleVersions.Split(';')
    $expectedRange = if ($supported.Count -eq 1) { "[$($supported[0])]" } else { "[$($supported[0]),$($supported[-1])]" }
    if ($supported[0] -ne $policy.AtomUIBuildVersion -or $supported[-1] -ne $policy.AtomUIMaxVersion -or
        $policy.AtomUICompatibilityRange -ne $expectedRange) {
        throw 'The compile floor, supported versions and package range disagree.'
    }
    for ($i = 1; $i -lt $supported.Length; $i++) {
        if ([semver]$supported[$i] -le [semver]$supported[$i - 1]) {
            throw 'AtomUICompatibleVersions must contain distinct versions in ascending order.'
        }
    }
    if ($BuildType -eq 'Release' -and $policy.RestoreLockedMode -ne 'true') {
        throw 'Release packaging requires a locked restore.'
    }

    # Isolate this package set from older candidates in the same local feed.
    $output = Join-Path $PWD ".artifacts/Nuget/$BuildType/$version"
    dotnet pack AtomUI.GalleryKit.slnx @properties --output $output --nologo
    if ($LASTEXITCODE -ne 0) {
        throw 'GalleryKit pack failed.'
    }

    & "$PSScriptRoot/verification/Assert-GalleryKitPackages.ps1" -Directory $output -Policy $policy -BuildType $BuildType
    if ($VerifyApiBreaks) {
        $python = if ($IsWindows) { 'python' } else { 'python3' }
        & $python "$PSScriptRoot/verification/api-breaks/release.py" --packages $output --stage
        if ($LASTEXITCODE -ne 0) {
            throw "API breaks verification failed for $version."
        }
    }
    if ($VerifyCompatibility) {
        & "$PSScriptRoot/verification/Test-GalleryKitCompatibility.ps1" -Directory $output -Policy $policy -BuildType $BuildType
    }
}
finally {
    Pop-Location
}
