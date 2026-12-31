[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Directory,
    [Parameter(Mandatory)]$Policy,
    [Parameter(Mandatory)][ValidateSet('Debug', 'Release')][string]$BuildType
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
& "$PSScriptRoot/Assert-GalleryKitVisualTokens.ps1"
$version = $Policy.PackageVersion
$frameworks = if ($BuildType -eq 'Release') { 'net8.0;net10.0;net11.0' } else { 'net10.0' }
$upstream = $Policy.AtomUICompatibleVersions.Split(';')
$work = [IO.Directory]::CreateTempSubdirectory('gallerykit-consumer-').FullName
$cache = Join-Path $work 'packages'
$previousPackages = $env:NUGET_PACKAGES
$languages = $Policy.GalleryKitThemeLanguages.Split(';')
$kitIds = @('AtomUI.GalleryKit.Desktop', 'AtomUI.GalleryKit.Desktop.Generator') +
          @($languages | ForEach-Object { "AtomUI.GalleryKit.Desktop.Themes.$_" })

# Check each restored graph before its analyzers, targets or application can run. The
# shared temporary cache alone cannot tell which packages a particular host selected.
function Assert-ConsumerRestore([string]$ProjectDirectory, [string]$Targets, [string]$AtomVersion,
                                [string[]]$EnabledLanguages, [string]$Omit = '', [switch]$WithSnippets) {
    $assets = Get-Content -LiteralPath "$ProjectDirectory/obj/project.assets.json" -Raw | ConvertFrom-Json -AsHashtable
    $expected = @('AtomUI.GalleryKit.Desktop')
    if ($WithSnippets) { $expected += 'AtomUI.GalleryKit.Desktop.Generator' }
    $platform = @('AtomUI.Core', 'AtomUI.Controls', 'AtomUI.Controls.Shared', 'AtomUI.Desktop.Controls',
                  'AtomUI.Native', 'AtomUI.Localization')
    foreach ($language in $EnabledLanguages) {
        $platform += "AtomUI.DesignLanguages.$language", "AtomUI.Desktop.Controls.Themes.$language"
        if ($language -ne $Omit) { $expected += "AtomUI.GalleryKit.Desktop.Themes.$language" }
    }
    $packages = @($expected | ForEach-Object { "$_/$version" })
    foreach ($tfm in $Targets.Split(';')) {
        $graph = $assets.targets[$tfm]
        $actual = @($graph.Keys | Where-Object { $_ -like 'AtomUI.GalleryKit.*' })
        if (Compare-Object $packages $actual -CaseSensitive) {
            throw "Unexpected GalleryKit packages for $ProjectDirectory ($tfm): $($actual -join ', ')"
        }
        foreach ($id in $platform) {
            if (!$graph.ContainsKey("$id/$AtomVersion")) { throw "Expected $id/$AtomVersion in the $tfm graph." }
        }
        if (!$graph.ContainsKey("Avalonia/$($Policy.AvaloniaBuildVersion)")) { throw "Unexpected Avalonia in $tfm." }
    }
    foreach ($id in $expected) {
        $cached = Join-Path $cache ("$id/$version/$id.$version.nupkg".ToLowerInvariant())
        if ((Get-FileHash -LiteralPath "$Directory/$id.$version.nupkg").Hash -ne (Get-FileHash -LiteralPath $cached).Hash) {
            throw "The consumer restored a different $id package."
        }
    }
}

function Assert-RejectedMetadata([string]$Desktop, [string]$Core, [string]$Analyzer, [string]$Code, [string]$Theme = $version) {
    $diagnostic = dotnet msbuild "$work/References.proj" -nologo -t:ResolveReferences "-p:Desktop=$Desktop" "-p:Core=$Core" "-p:SnippetVersion=$Analyzer" "-p:ThemeVersion=$Theme" 2>&1
    if ($LASTEXITCODE -ne 1 -or ($diagnostic -join [Environment]::NewLine) -notmatch $Code) {
        throw "Expected $Code for the synthetic reference graph. $diagnostic"
    }
    # GitHub Actions propagates the last native exit code, including an expected MSBuild rejection.
    $global:LASTEXITCODE = 0
    Write-Host "PASS reference metadata rejected with $Code"
}

# Use only packages in the temporary consumer. The host chooses AtomUI and does not
# explicitly install the common generator or import anything from the producer tree.
$project = @'
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <TargetFrameworks>__TFMS__</TargetFrameworks>
        <OutputType>Exe</OutputType>
        <Nullable>enable</Nullable>
        <WarningsAsErrors>$(WarningsAsErrors);NU1603;NU1605;NU1608</WarningsAsErrors>
    </PropertyGroup>
    <ItemGroup>
        <PackageReference Include="AtomUI.GalleryKit.Desktop" Version="[__KIT__]" />
        <PackageReference Include="AtomUI.GalleryKit.Desktop.Themes.AntDesign" Version="[__KIT__]" />
        <PackageReference Include="AtomUI.GalleryKit.Desktop.Generator" Version="[__KIT__]" PrivateAssets="all" />
        <PackageReference Include="AtomUI.Desktop.Controls" Version="[__ATOM__]" />
        <PackageReference Include="AtomUI.Desktop.Controls.Themes.AntDesign" Version="[__ATOM__]" />
        <PackageReference Include="Avalonia.Headless" Version="[__AVALONIA__]" />
        <AdditionalFiles Include="Sample.axaml" />
    </ItemGroup>
</Project>
'@
$project = $project.Replace('__KIT__', $version).Replace('__TFMS__', $frameworks).Replace('__AVALONIA__', $Policy.AvaloniaBuildVersion)
$view = @'
<UserControl xmlns="https://github.com/avaloniaui" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:g="https://atomui.net/gallery-kit/desktop" x:Class="Consumer.ShowCases.Sample">
    <g:ShowCasePanel Name="Examples" g:GalleryTheme.IsTokenIsolationEnabled="True"
                     Margin="{g:ShowCaseExplorerTokenResource FocusSourceMargin}"
                     Padding="{g:GalleryCodeViewerTokenResource EditorPadding}"
                     CornerRadius="{g:GalleryShowCaseSourceTokenResource FrameCornerRadius}">
        <g:ShowCaseItem Title="Sample" SourceKey="example">
            <TextBlock Text="GalleryKit sample" />
        </g:ShowCaseItem>
    </g:ShowCasePanel>
</UserControl>
'@
$program = @'
using System;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.GalleryKit.Desktop;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Localization;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Threading;
using Consumer.Generated;
using Consumer.ShowCases;
using ReactiveUI;
using ReactiveUI.Avalonia;

AppBuilder.Configure<Host>().UseHeadless(new AvaloniaHeadlessPlatformOptions())
    .UseReactiveUI(_ => { }).UseAtomUI(builder =>
    {
        builder.UseDesktopControls();
        builder.UseAntDesign(static language => language.AddDesktopControls());
        builder.UseGalleryKit(options =>
        {
            options.Navigation.DefaultRoute = "card";
            options.Navigation.AddGroup("root", "Group").AddPage("card", "Sample");
            options.Routes.Map("card", screen => new Model(screen), () => new Page());
        });
        builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN]);
    }).SetupWithoutStarting();

var expected = new Version(args[0].Split('-')[0] + ".0");
if (typeof(IAtomUIBuilder).Assembly.GetName().Version != expected || typeof(Window).Assembly.GetName().Version != expected)
{
    throw new InvalidOperationException("The loaded AtomUI assemblies do not match the selected host.");
}

var config = GalleryKitConfigurationProvider.GetRequired();
var nodes = new GalleryNavigationMenuAdapter().BuildNodes(config.NavigationNodes);
if (nodes.Count != 1 || nodes[0].Children.Count != 1)
{
    throw new InvalidOperationException("Grouped navigation did not load.");
}
if (!ShowCaseCodeSnippetCatalog.TryGetSnippetGroup(typeof(Sample).FullName!, "Examples", 0, "example", out var group) ||
    !group.Snippets[0].Text.Contains("GalleryKit sample") || group.Snippets[0].SourceFilePath != "Sample.axaml")
{
    throw new InvalidOperationException("The snippet generator did not resolve the card.");
}

var sample = new Sample();
var window = new Window { Content = sample, Width = 750, Height = 600 };
try
{
    window.Show();
    Dispatcher.UIThread.RunJobs();
    if (sample.Examples.Children[0].Bounds.Height <= 0)
    {
        throw new InvalidOperationException("The showcase card did not receive a layout.");
    }
    if (sample.Examples.Margin.Top != 14 || sample.Examples.Padding != new Thickness(12, 12, 0, 12) ||
        sample.Examples.CornerRadius != new CornerRadius(12))
    {
        throw new InvalidOperationException("The packaged Gallery token rules were not applied.");
    }
    Application.Current!.GetLanguageManager()!.ChangeLanguage(LanguageTags.ZhCN);
    var label = new GalleryLocalizedText<GalleryShowCaseHeaderLangResourceKind>(
        GalleryShowCaseHeaderLangResourceKind.NamespaceLabel, "fallback");
    if (label.Resolve().ToString() != "命名空间")
    {
        throw new InvalidOperationException("The runtime localization resources are missing.");
    }
}
finally
{
    window.Close();
}
Console.WriteLine($"PASS {AppContext.TargetFrameworkName} AtomUI {expected} navigation, AXAML, snippets, zh-CN");

internal sealed partial class Host : Application;
internal sealed class Model(IScreen screen) : ReactiveObject, IRoutableViewModel
{
    public IScreen HostScreen { get; } = screen;
    public string UrlPathSegment => "card";
}
internal sealed class Page : ReactiveUserControl<Model>;
namespace Consumer.ShowCases
{
    public partial class Sample : Avalonia.Controls.UserControl
    {
        public Sample()
        {
            InitializeComponent();
        }
    }
}
'@

try {
    $fallback = (dotnet nuget locals global-packages --list --force-english-output) -replace '^global-packages:\s*', ''
    if ($LASTEXITCODE -ne 0) { throw 'Cannot locate the NuGet package cache.' }
    $restore = @("-p:RestoreAdditionalProjectSources=$Directory")
    # Do not reuse a previously cached package with the same candidate identity.
    if ((Test-Path $fallback) -and !($kitIds | Where-Object { Test-Path "$fallback/$($_.ToLowerInvariant())/$version" })) {
        $restore += "-p:RestoreFallbackFolders=$fallback"
    }
    $env:NUGET_PACKAGES = $cache
    foreach ($atom in $upstream) {
        $consumer = New-Item -ItemType Directory -Path (Join-Path $work $atom)
        $project.Replace('__ATOM__', $atom) | Set-Content "$consumer/Consumer.csproj" -Encoding utf8
        $view | Set-Content "$consumer/Sample.axaml" -Encoding utf8
        $program | Set-Content "$consumer/Program.cs" -Encoding utf8
        Push-Location $consumer.FullName
        try {
            dotnet restore Consumer.csproj @restore --nologo
            if ($LASTEXITCODE -ne 0) { throw "Restore failed for AtomUI $atom." }
            Assert-ConsumerRestore $consumer.FullName $frameworks $atom 'AntDesign' -WithSnippets
            foreach ($tfm in $frameworks.Split(';')) {
                dotnet run --project Consumer.csproj --no-restore -c $BuildType -f $tfm -- $atom
                if ($LASTEXITCODE -ne 0) { throw "Consumer failed for AtomUI $atom on $tfm." }
                if (Test-Path "bin/$BuildType/$tfm/*Generator.dll") { throw 'A generator leaked into the runtime output.' }
            }
        }
        finally { Pop-Location }

        # A second application has no snippet generator. Missing a non-initial language must
        # fail at startup even though the upstream desktop values for that language exist.
        foreach ($omit in @('Shadcn', 'None')) {
            $probe = New-Item -ItemType Directory -Path "$work/$atom-$omit"
            $references = foreach ($language in $languages) {
                # At the compile floor exercise the transitive dependency. A higher host
                # version must select the same upstream values as its desktop controls.
                if ($language -eq $omit -or $atom -ne $Policy.AtomUIBuildVersion) {
                    "        <PackageReference Include=""AtomUI.Desktop.Controls.Themes.$language"" Version=""[$atom]"" />"
                }
                if ($language -ne $omit) {
                    "        <PackageReference Include=""AtomUI.GalleryKit.Desktop.Themes.$language"" Version=""[$version]"" />"
                }
            }
            $targets = if ($omit -eq 'None') { $frameworks } else { 'net10.0' }
            @"
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <TargetFrameworks>$targets</TargetFrameworks>
        <OutputType>Exe</OutputType>
        <Nullable>enable</Nullable>
        <WarningsAsErrors>NU1603;NU1605;NU1608</WarningsAsErrors>
    </PropertyGroup>
    <ItemGroup>
        <PackageReference Include="AtomUI.GalleryKit.Desktop" Version="[$version]" />
        <PackageReference Include="AtomUI.Desktop.Controls" Version="[$atom]" />
        <PackageReference Include="Avalonia.Headless" Version="[$($Policy.AvaloniaBuildVersion)]" />
$($references -join [Environment]::NewLine)
    </ItemGroup>
</Project>
"@ | Set-Content "$probe/ThemeConsumer.csproj" -Encoding utf8
            Copy-Item "$PSScriptRoot/ThemeConsumer.cs" "$probe/Program.cs"
            dotnet restore "$probe/ThemeConsumer.csproj" @restore --nologo
            if ($LASTEXITCODE -ne 0) { throw "Theme consumer restore failed for AtomUI $atom." }
            Assert-ConsumerRestore $probe.FullName $targets $atom $languages -Omit $omit
            foreach ($tfm in $targets.Split(';')) {
                dotnet run --project "$probe/ThemeConsumer.csproj" --no-restore -c $BuildType -f $tfm -- $omit
                if ($LASTEXITCODE -ne 0) { throw "Language verification failed on $tfm (omitted: $omit)." }
            }
        }
    }

    # Exercise the actual imported target without publishing fake versions of upstream packages.
    $kitFolder = "atomui.gallerykit.desktop/$version".ToLowerInvariant()
    $guard = @'
<Project>
    <PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>
    <Import Project="packages/__FOLDER__/buildTransitive/AtomUI.GalleryKit.Desktop.targets" />
    <ItemGroup>
        <ReferencePath Include="AtomUI.Desktop.Controls.dll" NuGetPackageVersion="$(Desktop)" />
        <ReferencePath Include="AtomUI.Core.dll" NuGetPackageVersion="$(Core)" />
        <ReferencePath Include="AtomUI.GalleryKit.Desktop.dll" NuGetPackageVersion="__KIT__" />
        <ReferencePath Include="AtomUI.GalleryKit.Desktop.Themes.AntDesign.dll" NuGetPackageVersion="$(ThemeVersion)" />
        <Analyzer Include="AtomUI.GalleryKit.Desktop.Generator.dll" NuGetPackageVersion="$(SnippetVersion)" />
    </ItemGroup>
    <Target Name="ResolveReferences" />
</Project>
'@
    $guard.Replace('__FOLDER__', $kitFolder).Replace('__KIT__', $version) | Set-Content "$work/References.proj" -Encoding utf8
    $max = [semver]$Policy.AtomUIMaxVersion
    $above = "$($max.Major).$($max.Minor).$($max.Patch + 1)"
    Assert-RejectedMetadata $above $above $version 'ATOMUIGK001'
    Assert-RejectedMetadata $upstream[0] $above $version 'ATOMUIGK002'
    Assert-RejectedMetadata $upstream[0] $upstream[0] "$version-mismatch" 'ATOMUIGK003'
    Assert-RejectedMetadata $upstream[0] $upstream[0] $version 'ATOMUIGK004' "$version-mismatch"
}
finally {
    $env:NUGET_PACKAGES = $previousPackages
    [IO.Directory]::Delete($work, $true)
}
