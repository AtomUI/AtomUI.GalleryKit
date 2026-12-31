[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Directory,
    [Parameter(Mandatory)]$Policy,
    [Parameter(Mandatory)][ValidateSet('Debug', 'Release')][string]$BuildType
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$runtime = 'AtomUI.GalleryKit.Desktop'
$generator = "$runtime.Generator"
$version = $Policy.PackageVersion
$themes = @($Policy.GalleryKitThemeLanguages.Split(';') | ForEach-Object { "$runtime.Themes.$_" })
$ids = @($runtime, $generator) + $themes
$names = @($ids | ForEach-Object { "$_.$version.nupkg" })
if (Compare-Object $names @(Get-ChildItem $Directory -File -Filter '*.nupkg' -Name) -CaseSensitive) {
    throw "Expected only the matching GalleryKit packages: $($names -join ', ')"
}
$frameworks = @('net10.0')
if ($BuildType -eq 'Release') {
    $frameworks += 'net8.0', 'net11.0'
}

function Read-PackageText($archive, $name) {
    $reader = [IO.StreamReader]::new($archive.GetEntry($name).Open())
    try { $reader.ReadToEnd() } finally { $reader.Dispose() }
}

function Assert-ReferenceVersions($entry, [string]$Language) {
    # Read the actual assembly references without loading consumer DLLs into the PowerShell process.
    $stream = $entry.Open()
    $buffer = [IO.MemoryStream]::new()
    try {
        $stream.CopyTo($buffer)
        $buffer.Position = 0
        $pe = [System.Reflection.PortableExecutable.PEReader]::new($buffer)
        try {
            $metadata = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
            $references = @{}
            foreach ($handle in $metadata.AssemblyReferences) {
                $reference = $metadata.GetAssemblyReference($handle)
                $name = $metadata.GetString($reference.Name)
                $references[$name] = $reference.Version.ToString()
                if ($name -eq $runtime -and $Language) {
                    if ($references[$name] -ne "$($version.Split('-')[0]).0") {
                        throw "Mismatched Desktop reference in $($entry.FullName)."
                    }
                    continue
                }
                if ($name -like 'AtomUI.GalleryKit.*' -or
                    ($name -like 'AtomUI.DesignLanguages.*' -and $name -ne "AtomUI.DesignLanguages.$Language") -or
                    ($name -like 'AtomUI.*.Themes.*' -and !$name.EndsWith(".$Language"))) {
                    throw "Unexpected dependency $name in $($entry.FullName)."
                }
                if ($name -like 'AtomUI.*' -and $references[$name] -ne "$($Policy.AtomUIBuildVersion.Split('-')[0]).0") {
                    throw "$($entry.FullName) references $name $($references[$name]) above or below the compile floor."
                }
            }
            if (!$references['AtomUI.Core'] -or (!$Language -and !$references['AtomUI.Desktop.Controls']) -or
                ($Language -and (!$references[$runtime] -or !$references["AtomUI.DesignLanguages.$Language"])) -or
                $references['Avalonia.Base'] -ne "$($Policy.AvaloniaBuildVersion).0") {
                throw "Unexpected AtomUI or Avalonia references in $($entry.FullName)."
            }
        }
        finally { $pe.Dispose() }
    }
    finally {
        $stream.Dispose()
        $buffer.Dispose()
    }
}

foreach ($id in $ids) {
    $file = Join-Path $Directory "$id.$version.nupkg"
    $archive = [IO.Compression.ZipFile]::OpenRead($file)
    try {
        $required = @("$id.nuspec", 'logo.png', 'LICENSE', 'README.nuget.md')
        if ($id -ne $generator) {
            $required += @($frameworks | ForEach-Object { "lib/$_/$id.dll" })
        }
        if ($id -eq $runtime) {
            $required += @(
                "buildTransitive/$id.props", "buildTransitive/$id.targets", "buildTransitive/$id.versions",
                'contentFiles/any/any/Localization/GalleryReadingLang/en-US.xlf',
                'contentFiles/any/any/Localization/GalleryShowCaseHeaderLang/en-US.xlf',
                'contentFiles/any/any/Localization/SemanticPartPreviewLang/en-US.xlf'
            )
        }
        elseif ($id -eq $generator) {
            $required += "analyzers/dotnet/cs/$id.dll", "build/$id.targets"
        }
        # An allowlist also rejects a copied tools directory or a new generic buildTransitive import.
        $actual = @($archive.Entries.FullName -cnotmatch '^(_rels/\.rels|\[Content_Types\]\.xml|package/services/metadata/core-properties/[^/]+\.psmdcp)$')
        $diff = Compare-Object $required $actual -CaseSensitive
        if ($diff) {
            throw "Incorrect $id package layout: $($diff.InputObject -join ', ')"
        }
        [xml]$spec = Read-PackageText $archive "$id.nuspec"
        $metadata = $spec.package.metadata
        if ($metadata.id -cne $id -or $metadata.version -cne $version) {
            throw "Unexpected package identity in $file."
        }
        $groups = @($metadata.SelectNodes("*[local-name()='dependencies']/*[local-name()='group']"))
        if ($id -eq $runtime) {
            if ($groups.Count -ne $frameworks.Count -or (Compare-Object $frameworks $groups.targetFramework)) {
                throw "Incorrect dependency groups in $file."
            }
            foreach ($group in $groups) {
                $upstream = @($group.dependency | Where-Object { $_.id -like 'AtomUI.*' })
                $avalonia = @($group.dependency | Where-Object id -eq 'Avalonia')
                if ($upstream.Count -ne 1 -or $upstream[0].id -cne 'AtomUI.Desktop.Controls' -or
                    $upstream[0].version.Replace(' ', '') -ne $Policy.AtomUICompatibilityRange -or
                    $avalonia.Count -ne 1 -or $avalonia[0].version -ne $Policy.AvaloniaBuildVersion) {
                    throw "Incorrect upstream dependencies for $($group.targetFramework)."
                }
                Assert-ReferenceVersions $archive.GetEntry("lib/$($group.targetFramework)/$id.dll")
            }
            $versions = (Read-PackageText $archive "buildTransitive/$id.versions").Trim() -split '\r?\n'
            if (($versions -join ';') -ne $Policy.AtomUICompatibleVersions) {
                throw 'The package must validate the same AtomUI versions that the build tests.'
            }
            if ((Read-PackageText $archive "buildTransitive/$id.targets") -match 'AtomUIRegistrationToolCandidate|AtomUI\.Generator\.(props|targets)') {
                throw 'The runtime package must not inject a second AtomUI toolchain.'
            }
        }
        elseif ($id -in $themes) {
            $language = $id.Split('.')[-1]
            $dependencies = @{
                $runtime = "[$version]"
                "AtomUI.DesignLanguages.$language" = $Policy.AtomUICompatibilityRange
                "AtomUI.Desktop.Controls.Themes.$language" = $Policy.AtomUICompatibilityRange
            }
            if ($groups.Count -ne $frameworks.Count -or (Compare-Object $frameworks $groups.targetFramework)) {
                throw "Incorrect dependency groups in $file."
            }
            foreach ($group in $groups) {
                if (Compare-Object @($dependencies.Keys) @($group.dependency.id) -CaseSensitive) {
                    throw "Incorrect $language dependencies for $($group.targetFramework)."
                }
                foreach ($dep in $group.dependency) {
                    if ($dep.version.Replace(' ', '') -ne $dependencies[$dep.id]) {
                        throw "Expected $($dep.id) $($dependencies[$dep.id]) in $file, got $($dep.version)."
                    }
                }
                Assert-ReferenceVersions $archive.GetEntry("lib/$($group.targetFramework)/$id.dll") $language
            }
        }
        elseif ($metadata.SelectSingleNode(".//*[local-name()='dependency']")) {
            throw 'The snippet generator must not bring runtime dependencies.'
        }
        Write-Host "Verified $file SHA256=$((Get-FileHash $file -Algorithm SHA256).Hash)"
    }
    finally { $archive.Dispose() }
}
