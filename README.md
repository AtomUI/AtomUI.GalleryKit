# AtomUI.GalleryKit

[简体中文](README.zh-CN.md) · [Architecture](docs/architecture/overview.md) · [Modules](docs/modules/overview.md)

Reusable building blocks for product galleries built with AtomUI. Each product owns its application, examples, branding and platform hosts.

| Project | Purpose |
| --- | --- |
| [AtomUI.GalleryKit.Desktop](src/AtomUI.GalleryKit.Desktop/AtomUI.GalleryKit.Desktop.csproj) | Navigation, shell, showcase cards, semantic part previews and source display for desktop and browser hosts |
| [AtomUI.GalleryKit.Desktop.Generator](src/AtomUI.GalleryKit.Desktop.Generator/AtomUI.GalleryKit.Desktop.Generator.csproj) | Roslyn analyzer that generates a static snippet catalog in the consuming project |

## Build

Use the .NET 11 SDK and .NET 10 runtime for the complete build and tests. The solution only contains libraries and their tests. The [mobile toolkit](docs/modules/mobile/overview.md) is a design proposal.

```sh
dotnet build AtomUI.GalleryKit.slnx
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyCompatibility
```

The script checks the runtime and generator packages under `.artifacts/Nuget/Release/<version>/` without publishing them. The optional compatibility check runs the same pair against each supported host on .NET 8, 10 and 11. Install those runtimes for that check. Use `-VersionOverride 1.0.0-dev.1` for a candidate without changing the AtomUI baseline.

GalleryKit has its own version. The host selects its AtomUI release. See [build and supported versions](build/Versions.props) and the [package contract](docs/architecture/package-contracts.md). Release restores use the checked-in lock files.

## Integration

Reference the runtime in your product, import `AtomUI.GalleryKit.Desktop` and call `UseGalleryBase` on the AtomUI builder. Use `xmlns:gallery="https://atomui.net/gallery-kit/desktop"` in AXAML. For code display, reference the generator as a private analyzer in the project containing the examples and declare the [source files](docs/modules/desktop-generator/overview.md).

## Release

The [NuGet workflow](.github/workflows/release-nuget-packages.yml) runs manually and defaults to verification only. Publishing from `main` uses the `production` environment and NuGet Trusted Publishing via GitHub OIDC. See the [configuration and retry guide](docs/engineering/nuget-trusted-publishing.md).

See [development and testing](AGENTS.md) and [license](LICENSE).
