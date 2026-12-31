# 更新日志

AtomUI.GalleryKit 的重要变更记录在此文件中。

`AtomUI.GalleryKit` 遵循 Semantic Versioning 2.0.0。

英文版本见 [CHANGELOG.md](CHANGELOG.md)。

## 6.4.3

`2026-12-30`

- Breaking Changes
  - 将 GalleryKit Desktop、取值包和已使用的示例源码生成器一起升级至 `6.4.3`，将 AtomUI 升级至 `6.4.2`。[包版本](docs/releases/6.4.3-api-changes.zh-CN.md#packages)
  - 重新编译应用、扩展及其 AXAML，以引用新的生成注册类型。[生成注册类型](docs/releases/6.4.3-api-changes.zh-CN.md#registration)

## 6.4.2

`2026-12-30`

- Breaking Changes
  - 为每种已启用的设计语言添加同版 GalleryKit 取值包。AtomUI 保持 `6.4.1`。[取值包](docs/releases/6.4.2-api-changes.zh-CN.md#theme-packages)
  - 重新构建并部署应用宿主，使启动镜像包含新增的 Token 声明。[启动镜像](docs/releases/6.4.2-api-changes.zh-CN.md#startup-image)
  - 移除对生成取值注册类的直接引用，重新编译使用旧注册标记的工程。[生成注册类型](docs/releases/6.4.2-api-changes.zh-CN.md#registration)
- ShowCase
  - 专注模式和源码抽屉中的页签、选区与滚动条都保持在圆角边框内。两处均可复制当前文件的源码。
  - 源码上下和行号左侧保留间距。显示或隐藏行号时，横向滚动条始终与代码起点对齐。
  - 首次放大即遵循动效开关。普通卡片与带徽标卡片均支持覆写内边距、边框和圆角。语义预览的排列和外距随可用宽度同步切换。
- 主题
  - 源码区、工作区、导航、目录和语义预览跟随局部主题。常规密度下，源码框默认圆角为 12 DIP，内联源码上方间距为 14 DIP。
  - 可在局部设置 `GalleryTheme.IsTokenIsolationEnabled`，分别配置图鉴卡片、快捷入口、安装命令、复制按钮、资源预览、示例索引和放大标题。默认沿用现有配置的作用范围。[Token 对照表](docs/modules/desktop/theming-and-localization.md#独立配置与兼容性)

## 6.4.1

`2026-12-27`

- Breaking Changes
  - 将 AtomUI、`AtomUI.GalleryKit.Desktop` 和已使用的示例源码生成器一起升级至 `6.4.1`。[包版本](docs/releases/6.4.1-api-changes.zh-CN.md#packages)
  - 重新编译引用旧版生成注册类型的应用及其 AXAML。[生成注册类型](docs/releases/6.4.1-api-changes.zh-CN.md#registration)
- 工作区
  - 使用 `GalleryWindowTitleBar.UseWorkspaceTools` 在标题栏显示可用的设计语言、界面语言与外观选项。宽度低于 890 DIP 时合并为一个菜单。自定义工具可用 `Tools` 与 `CompactTools`。[工作区](docs/modules/desktop/shell-and-platform.md)
  - 自适应侧栏显示已登记的品牌链接。展开时显示版本，收起时纵向排列链接图标。
- GalleryNavigationView
  - 切回已经展开的分类时，单击即可打开对应的组件目录。
  - 组件名称可使用分类计数和箭头占用的空间。长名称最多显示两行，选中时相邻条目保持原位。悬停或用键盘聚焦组件可查看完整名称和技术名。
- 图鉴
  - 使用 `GalleryCatalogPanel` 和 `GalleryCatalogCard` 自适应排布卡片，预览在展示区内居中，详情和放大入口独立响应。通过只读的 `GalleryCatalog.CategoryPageKey` 读取已校验的分类路由。[图鉴](docs/modules/desktop/configuration-and-routing.md#图鉴卡片与分类路由)
- ShowCase
  - 页首支持面包屑、操作区、同行译名和可收起的资料。页签栏可绑定示例数和阅读工具。限制阅读列宽时，滚动条保留在视口边缘。[页面布局](docs/modules/desktop/showcase.md#选择页首和工具栏)
  - 通过 `ShowCaseItem.Presentation` 设置通栏首例或将说明放到预览上方。切换模式保留当前预览和有效的阅读位置。专注换项时将新预览定位到吸顶栏下方。目录按可见项编号，`SelectedIndex` 仍使用原声明序号。使用 `ShowCaseExplorer.IsFocusSourceEnabled` 开启内联源码。
  - 绑定只读的 `ShowCaseItem.IsZoomed`，使原预览适应放大舞台。可在放大时打开源码，按 Esc 逐层返回。[放大预览](docs/modules/desktop/showcase.md#放大时保留原实例)
  - 修复普通 Avalonia 窗口首次吸顶时的重复挂载、面板内部滚动时的延迟加载，以及放大页尾示例时的滚动位置偏移。
  - 开启 `ShowCasePanel.IsDeferredContentReleaseEnabled` 后，长页面会释放远离视口的示例，以降低内存，回到附近时重新创建。释放后的预览区维持原高。用户操作过的示例保留原状态，单个示例可用 `ShowCaseItem.IsDeferredContentReleaseEnabled` 退出，释放距离由 `DeferredReleaseViewportBuffer` 控制。[释放离开视口的内容](docs/modules/desktop/showcase.md#释放离开视口的内容)

## 6.4.0

`2026-12-24`

本版包含 6.4.0-preview.1 列出的变更。以下条目说明该预览版之后的变化。

- Breaking Changes
  - 将 AtomUI 和两个 GalleryKit 包一起升级到 `6.4.0`，并重新编译 AXAML。[包版本](docs/releases/6.4.0-api-changes.zh-CN.md#packages)
  - 重新编译使用 `ShowCasePanelTokenKey` 的代码。`MaxColumns`、`MinItemWidth` 和 `RowGap` 的数值已改变，以数字保存的键需要迁移。[令牌键](docs/releases/6.4.0-api-changes.zh-CN.md#token-keys)
  - 移除重复的品牌链接键，并为窗口尺寸提供有限的正数。`UseGalleryKit` 现在会拒绝其他值。[配置校验](docs/releases/6.4.0-api-changes.zh-CN.md#configuration)
  - 自定义的 `SemanticPartPreview` 模板需要用 `VisualLayerManager` 承载示例。[语义预览](docs/releases/6.4.0-api-changes.zh-CN.md#semantic-preview)
- 导航
  - 新增可搜索的侧栏 `GalleryNavigationView`，空间不足时收窄为图标栏，在小窗口中覆盖页面展开。现有的 `IGallerySidebarNavHost` 侧栏仍可使用。
  - 可按本地化标题、技术名或别名搜索页面。通过 `GalleryKitOptions.Catalog` 登记别名和预览。
  - 通过 `OpenFromCatalog` 和 `ReturnToCatalog` 从控件页返回目录中的原位置。
- ShowCase
  - 通过 `ShowCaseExplorer` 一次阅读一个示例，其他示例列在旁边或上方。
  - 通过 `ShowCasePanel.LayoutMode` 让卡片按行对齐。设置 `ShowCaseItem.MinColumnWidth` 后，列宽不足时较宽的示例会占满整行。
  - 源码抽屉可在放大的示例上方打开。
- 页面控件
  - 使用 `GalleryPageFrame`、`GalleryTilePanel`、`GalleryOverviewPanel`、`GalleryShortcut` 和 `GalleryResourcePreview` 搭建概览页与资源页。
  - 使用 `GalleryCopyButton` 和 `GalleryInstallCommand` 复制源码或安装命令，使用 `GalleryOverlay` 在工作区上方显示对话框。
- GalleryWindowTitleBar
  - 通过 `CompactTitle` 在窄窗口中显示较短的标题，通过 `NavigationToggle` 放置导航按钮。通过 `Branding.CompactLogo` 提供小尺寸产品标识。
- 语义预览
  - 滚动时高亮保持在预览区内，并位于吸顶标题下方。

## 6.4.0-preview.1

`2026-12-20`

GalleryKit 首次以独立包发布，取代 `AtomUI.Toolkits.GalleryBase` 6.3.5。

- Breaking Changes
  - 替换 `AtomUI.Toolkits.GalleryBase` 包、命名空间和 AXAML 命名空间，用 `UseGalleryKit` 取代 `UseGalleryBase`。[包与命名](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#gallery-base)
  - 将 `*TokenKind` 枚举替换为 `*TokenKey`，并移除对 `MetadataItemSpacing` 的覆盖。[令牌键](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#token-keys)
  - 将 `GalleryCodeViewer.ShowLineNumbers` 改名为 `IsLineNumberColumnVisible`。[代码查看器](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#code-viewer)
- 生成器
  - 发布 `AtomUI.GalleryKit.Desktop.Generator`，为每张示例卡片提取 AXAML 和 C# 片段。
- 源码查看器
  - 修复首次打开源码抽屉的请求被丢弃的问题。
  - 搜索控件在各主题下保持可见，匹配计数与编辑器选区保持同步。
- 语义预览
  - 切换界面语言时刷新部件说明。
