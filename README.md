<p align="center">
  <img src="resources/gallerykit-banner.png" width="100%" alt="AtomUI.GalleryKit">
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/AtomUI.GalleryKit.Desktop"><img alt="GalleryKit on NuGet" src="https://img.shields.io/nuget/v/AtomUI.GalleryKit.Desktop?style=flat-square&amp;label=GalleryKit&amp;color=1677ff"></a>
  <a href="docs/architecture/package-contracts.md"><img alt=".NET 8, 10 and 11" src="https://img.shields.io/badge/.NET-8%20%7C%2010%20%7C%2011-512bd4?style=flat-square"></a>
  <a href="LICENSE"><img alt="License LGPL-3.0" src="https://img.shields.io/badge/license-LGPL--3.0-087f5b?style=flat-square"></a>
</p>

<p align="center">
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="README.nuget.md#add-a-showcase-card">Quick start</a> ·
  <a href="docs/architecture/gallery-standard/overview.md">Gallery design standard (中文)</a> ·
  <a href="docs/overview.md">Documentation</a> ·
  <a href="CHANGELOG.md">Changelog</a> ·
  <a href="docs/releases/6.4.3-api-changes.md">Migration guide</a> ·
  <a href="https://github.com/AtomUI/AtomUI.GalleryKit/issues">Issues</a>
</p>

**AtomUI.GalleryKit** is a toolkit for building interactive component galleries with [AtomUI](https://github.com/AtomUI/AtomUI) and Avalonia. Share the same examples across desktop and browser apps.

## Features

- [Gallery shell](docs/modules/desktop/shell-and-platform.md) with grouped navigation, routing, and a responsive sidebar
- [Interactive examples](docs/modules/desktop/showcase.md) with adaptive layouts, lazy loading, and zoom
- [Source viewer](docs/modules/desktop/source-code.md) with AXAML and C# snippets for each example
- [Semantic part previews](docs/modules/desktop/semantic-parts.md) that highlight individual parts of a running control

## NuGet packages

| Package | Description |
| --- | --- |
| [`AtomUI.GalleryKit.Desktop`](docs/modules/desktop/overview.md) | Gallery shell, showcase controls, and source viewer |
| [`AtomUI.GalleryKit.Desktop.Generator`](docs/modules/desktop-generator/overview.md) | Roslyn source generator for example snippets |
| [`AtomUI.GalleryKit.Desktop.Themes.<Language>`](docs/modules/desktop/theming-and-localization.md) | Token values for AntDesign, PrimeNG or Shadcn |

GalleryKit `6.4.3` requires AtomUI `6.4.2`. Reference Desktop and a matching value package for every enabled design language. Keep `UseGalleryKit()` and rebuild the host. [Upgrade from 6.4.2](docs/releases/6.4.3-api-changes.md)

## License

[GNU Lesser General Public License v3.0](LICENSE)
