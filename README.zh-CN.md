<p align="center">
  <img src="resources/gallerykit-banner.png" width="100%" alt="AtomUI.GalleryKit">
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/AtomUI.GalleryKit.Desktop"><img alt="NuGet 上的 GalleryKit" src="https://img.shields.io/nuget/v/AtomUI.GalleryKit.Desktop?style=flat-square&amp;label=GalleryKit&amp;color=1677ff"></a>
  <a href="docs/architecture/package-contracts.md"><img alt=".NET 8、10 和 11" src="https://img.shields.io/badge/.NET-8%20%7C%2010%20%7C%2011-512bd4?style=flat-square"></a>
  <a href="LICENSE"><img alt="LGPL-3.0 许可证" src="https://img.shields.io/badge/license-LGPL--3.0-087f5b?style=flat-square"></a>
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.nuget.md#add-a-showcase-card">接入示例</a> ·
  <a href="docs/architecture/gallery-standard/overview.md">生态 Gallery 设计规范</a> ·
  <a href="docs/overview.md">项目文档</a> ·
  <a href="CHANGELOG.zh-CN.md">更新日志</a> ·
  <a href="docs/releases/6.4.3-api-changes.zh-CN.md">迁移指南</a> ·
  <a href="https://github.com/AtomUI/AtomUI.GalleryKit/issues">问题反馈</a>
</p>

**AtomUI.GalleryKit** 是基于 [AtomUI](https://github.com/AtomUI/AtomUI) 和 Avalonia 的控件展示工具包，支持桌面与浏览器应用共用一套交互式示例。

## 核心功能

- [工作区](docs/modules/desktop/shell-and-platform.md)支持分组导航、页面路由和响应式侧栏。
- [示例卡片](docs/modules/desktop/showcase.md)支持自适应分栏、按需加载和放大预览。
- [源码查看器](docs/modules/desktop/source-code.md)展示每个示例对应的 AXAML 和 C# 代码。
- [语义部件预览](docs/modules/desktop/semantic-parts.md)在运行中的控件上高亮显示选中的部件。

## NuGet 包

| 包名 | 用途 |
| --- | --- |
| [`AtomUI.GalleryKit.Desktop`](docs/modules/desktop/overview.md) | 提供工作区、示例控件和源码查看器 |
| [`AtomUI.GalleryKit.Desktop.Generator`](docs/modules/desktop-generator/overview.md) | 编译时提取示例源码的 Roslyn 生成器 |
| [`AtomUI.GalleryKit.Desktop.Themes.<Language>`](docs/modules/desktop/theming-and-localization.md) | 提供 AntDesign、PrimeNG 或 Shadcn 的控件取值 |

GalleryKit `6.4.3` 要求使用 AtomUI `6.4.2`。引用 Desktop，并为每种启用的设计语言添加同版取值包。保留 `UseGalleryKit()`，重新构建宿主。详见[从 6.4.2 升级](docs/releases/6.4.3-api-changes.zh-CN.md)。

## 许可证

[GNU Lesser General Public License v3.0](LICENSE)
