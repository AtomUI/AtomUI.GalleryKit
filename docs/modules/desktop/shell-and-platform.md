# Desktop 工作区与平台

[Desktop 模块](overview.md)把窗口或单视图的生命周期交给宿主，把导航、外观命令和内容区域交给工作区。

## 容器关系

`GalleryWorkspaceViewModel` 实现 `IScreen`，持有 `RoutingState` 和导航 ViewModel。侧栏与工具栏使用同一工作区，内容区域中的 `RoutedViewHost` 读取它的 Router。产品提供具体的导航视图和工具栏，Shell 负责可用空间与通用交互。

```text
GalleryShellView
└── GalleryShowCaseCodeDrawerHost
    └── ShowCaseZoomOverlayHost
        └── GalleryAdaptiveWorkspace
            ├── GalleryNavigationView
            └── ContentHost → 可选 GalleryContentMediaBreakHost → RoutedViewHost
```

`GalleryNavigationView(configuration, workspace.Navigation)` 与内容路由共用模型。Desktop 将 `GalleryShellView.NavigationToggle` 交给 `GalleryWindowTitleBar.NavigationToggle`，同时保留系统菜单及平台按钮。Browser 复用导航和工具栏，不创建桌面标题栏。外层源码抽屉在放大层之上，按 Escape 依次返回触发入口。

## 尺寸与断点

标准导航使用 `GalleryAdaptiveWorkspace` 和 AtomUI 的自适应分栏。默认模式下 608 至 672 DIP 逐步让出 64 DIP 图标栏，811 至 943 DIP 再连续扩展到 196 DIP。811 和 812 DIP 时正文同为 747 DIP。临时展开覆盖正文，保持原窗口内的预览宽度。页面分栏与右侧目录分别读取自身净宽，不能用子级断点反推外层宽度。详见[桌面导航基线](../../architecture/gallery-standard/workspace.md#桌面导航基线)。

产品用 `Branding.Logo` 与 `CompactLogo` 提供完整标识与独立图标。目录来自已注册的导航树，`Catalog.Describe` 补充技术名和搜索别名。分组只展开导航，页面入口才发起路由。旧的 `IGallerySidebarNavHost` 分支继续服务既有消费方。

## Desktop 与 Browser 的所有权

| 责任 | Desktop | Browser |
| --- | --- | --- |
| 根对象 | 产品提供带 AtomUI 主题与浮层能力的窗口 | 产品将 `GalleryBrowserShellView` 接入单视图生命周期 |
| 工作区 | 创建工作区的一方负责最终释放 | Browser Shell 通过工厂创建并拥有工作区，向外转发 Router |
| 断点 | 使用可用媒体所有者和内容宽度 | 启用浏览器断点时按根视图自身宽度计算。关闭时保持 `ExtraLarge` |
| 平台能力 | 窗口标题、初始尺寸、系统外观和诊断由宿主接入 | 宿主提供浏览器启动与资源，Shell 按配置组织视图和浮层 |

自适应侧栏直接读取 `Branding.Links` 和 `VersionText`。展开时链接横排并显示版本，紧凑时链接纵排并隐藏版本。显式提供 `GalleryNavigationView.Footer` 会替代默认链接。标识和链接需要在不同位置重复创建时，提供工厂或标识资源路径，避免两个位置同时挂载同一控件。

`GalleryWindowTitleBar.UseWorkspaceTools(configuration, workspace)` 可按工作区配置安装设计语言、界面语言与外观菜单。界面语言来自语言管理器，单一语言不显示选择器。宽度低于 890 DIP 时合并为设置菜单。产品也可直接提供 `Tools` 和 `CompactTools`。已有的显式 `RightAddOn` 优先。菜单沿用工作区命令，侧栏折叠和展开无需重建页面。

桌面窗口可用 `GalleryWindowTitleBar.Menu` 在标题栏承载菜单。Browser 使用可选的工具栏工厂，并按 `ConfigureBrowserOverlayLayers` 配置 `VisualLayerManager`。两处的命令都作用于当前工作区。

## 页面激活与订阅

`GalleryReactiveUserControl<TViewModel>` 接入 `IViewFor<TViewModel>`。在 `DataContext` 和 `ViewModel` 仍同步时，一个属性的变化可以传递给另一个。若使用方已经分别指定两者，不能用一次切页覆盖显式上下文。

视图加载时执行 `WhenActivated` 登记的逻辑。已激活视图更换 ViewModel 时，先释放旧的激活关系。卸载时释放本次激活持有的订阅，仍然有效的登记在下次加载时重新执行。`GalleryBindingUtils` 提供单向属性转发和可撤销的命令赋值，其释放句柄应放在对应的激活作用域内。

## 退出与再次打开

`GalleryShellView` 脱离视觉树时清理侧栏和主题绑定、媒体所有者和内容断点宿主。Browser Shell 还会释放断点解析器、内部 Shell 与工作区。已释放的 Browser Shell 不作为可重新附加的页面缓存使用。

工作区的 `Dispose()` 释放系统外观、主题切换、主题目录、语言及布局方向订阅，并释放导航 ViewModel。导航诊断计时器随诊断停止或释放而终止，诊断期间修改的延迟加载状态应恢复。关闭后再触发一次主题或语言切换，旧工作区不应继续响应。

相关契约见[配置与路由](configuration-and-routing.md)及[主题与本地化](theming-and-localization.md)。
