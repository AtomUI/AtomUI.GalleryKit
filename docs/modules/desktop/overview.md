# AtomUI.GalleryKit.Desktop

[运行库工程](../../../src/AtomUI.GalleryKit.Desktop/AtomUI.GalleryKit.Desktop.csproj) · [注册入口](../../../src/AtomUI.GalleryKit.Desktop/ThemeManagerBuilderExtensions.cs) · [库级测试](../../../tests/AtomUI.GalleryKit.Desktop.Tests/AtomUI.GalleryKit.Desktop.Tests.csproj)

Desktop 运行库为桌面窗口和 Browser 单视图提供一套可配置的工作区。产品提供视图工厂和示例内容。基础库统一处理页面选择、侧栏、示例卡片、源码抽屉和部件预览。

设计产品界面时遵循[生态 Gallery 设计与架构规范](../../architecture/gallery-standard/overview.md)。选择消费包前先核对[基础库能力与实现状态](../../architecture/gallery-standard/foundation.md)。

## 从注册到显示

```mermaid
flowchart LR
    B["UseGalleryKit"] --> O["GalleryKitOptions"]
    O --> C["GalleryKitConfiguration"]
    C --> W["GalleryWorkspaceViewModel"]
    W --> N["GalleryNavigationViewModel"]
    N --> R["GalleryRouteRegistry"]
    R --> V["产品页面"]
    V --> H["GalleryShowCaseHost"]
    H --> E["ExamplesContent"]
    H --> P["SemanticPartsContentTemplate"]
```

图中展示带产品配置的完整工作区路径。只使用展示控件时可省略产品配置，仍需为每种启用的设计语言安装[对应取值包](theming-and-localization.md)。主题取值登记和应用配置的可用时机见[配置与路由](configuration-and-routing.md)。

## 主要职责和入口

| 命名空间或能力 | 入口 | 维护文档 |
| --- | --- | --- |
| Configuration、Navigation、Routing | `GalleryKitOptions`、`GalleryNavigationBuilder`、`GalleryRouteRegistry` | [配置与路由](configuration-and-routing.md) |
| Shell | `GalleryShellView`、`GalleryBrowserShellView`、`GalleryWorkspaceViewModel` | [工作区和平台](shell-and-platform.md) |
| Controls | `GalleryShowCaseHost`、`GalleryStickyTabsHost`、`ShowCasePanel`、`ShowCaseItem` | [示例展示与放大](showcase.md) |
| Controls 中的图鉴预览 | `GalleryPreviewImage`、`GalleryTilePanel` | [原尺寸预览与排版](../../architecture/gallery-standard/pages.md#原尺寸预览与排版) |
| Controls 中的语义预览 | `SemanticPartPreview`、`SemanticPartPreviewOwner` | [语义部件预览](semantic-parts.md) |
| SourceCode 和查看器 | `IShowCaseCodeSnippetProvider`、`GalleryShowCaseCodeDrawerHost`、`GalleryCodeViewer` | [源码查询与展示](source-code.md) |
| Themes、Localization、Models | 各设计语言取值包、`GalleryLocalizedText`、图标和色板模型 | [主题、本地化与展示模型](theming-and-localization.md) |

## 接入边界

产品持有窗口或单视图入口、导航树的实际内容、品牌和示例文件。运行库与[Desktop 生成器](../desktop-generator/overview.md)通过片段模型协作。运行库不扫描产品程序集，也不执行生成器。只使用手工提供的片段时，可以直接实现查询接口。

Desktop 运行库传递桌面控件和编辑器依赖。手机端的工具包选择及工作台适配方式见[依赖关系](../../architecture/dependency-graph.md)。
