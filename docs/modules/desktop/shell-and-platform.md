# Desktop 工作区与平台

[Desktop 模块](overview.md)把窗口或单视图的生命周期交给宿主，把导航、外观命令和内容区域交给工作区。

## 容器关系

`GalleryWorkspaceViewModel` 实现 `IScreen`，持有 `RoutingState` 和导航 ViewModel。侧栏与工具栏使用同一工作区，内容区域中的 `RoutedViewHost` 读取它的 Router。产品提供具体的导航视图和工具栏，Shell 负责可用空间与通用交互。

```text
GalleryShellView
├── 侧栏品牌区、导航视图和页脚
└── 内容区域
    └── ShowCaseZoomOverlayHost
        └── GalleryShowCaseCodeDrawerHost
            └── 可选的 GalleryContentMediaBreakHost
                └── RoutedViewHost
```

这是内容承载关系，省略布局和模板节点。卡片通过路由事件请求放大或查看源码。页面作者无需查找顶层窗口来创建抽屉。

## 尺寸与断点

窗口宽度与示例可用宽度可能相差整个侧栏的宽度。外层断点决定侧栏是否折叠，内容侧断点反映页面实际得到的空间。若把页面断点重新用于决定侧栏宽度，侧栏展开就可能反过来触发折叠。

- 导航视图通过 `IGallerySidebarNavHost` 暴露可响应的侧栏。Shell 控制外层宽度，展开使用配置值，折叠使用 `InlineCollapsedWidth`，不重写导航控件宽度。未提供侧栏对象时保留配置宽度。
- 现有行为以 `Medium` 及以下为紧凑区间。用户手动展开后，即使在同一紧凑区间改变窗口宽度，仍尊重该选择。跨越紧凑与宽屏边界时清除手动覆盖，恢复断点规则。
- `GalleryMediaBreakPointResolver` 读取主题的屏幕阈值，从大到小选择命中的断点。阈值变化和尺寸变化都可能改变结果。解除媒体所有者时同步解除属性绑定和事件。

例如，在窄屏手动打开导航后滚动页面，不应因为内容重新测量而把侧栏折回。此时要同时观察外层断点、内容宽度和手动覆盖状态。

## Desktop 与 Browser 的所有权

| 责任 | Desktop | Browser |
| --- | --- | --- |
| 根对象 | 产品提供带 AtomUI 主题与浮层能力的窗口 | 产品将 `GalleryBrowserShellView` 接入单视图生命周期 |
| 工作区 | 创建工作区的一方负责最终释放 | Browser Shell 通过工厂创建并拥有工作区，向外转发 Router |
| 断点 | 使用可用媒体所有者和内容宽度 | 启用浏览器断点时按根视图自身宽度计算。关闭时保持 `ExtraLarge` |
| 平台能力 | 窗口标题、初始尺寸、系统外观和诊断由宿主接入 | 宿主提供浏览器启动与资源，Shell 按配置组织视图和浮层 |

桌面窗口可用 `GalleryWindowTitleBar.Menu` 在标题栏承载菜单。Browser 使用可选的工具栏工厂，并按 `ConfigureBrowserOverlayLayers` 配置 `VisualLayerManager`。两处的命令都作用于当前工作区。

## 页面激活与订阅

`GalleryReactiveUserControl<TViewModel>` 接入 `IViewFor<TViewModel>`。在 `DataContext` 和 `ViewModel` 仍同步时，一个属性的变化可以传递给另一个。若使用方已经分别指定两者，不能用一次切页覆盖显式上下文。

视图加载时执行 `WhenActivated` 登记的逻辑。已激活视图更换 ViewModel 时，先释放旧的激活关系。卸载时释放本次激活持有的订阅，仍然有效的登记在下次加载时重新执行。`GalleryBindingUtils` 提供单向属性转发和可撤销的命令赋值，其释放句柄应放在对应的激活作用域内。

## 退出与再次打开

`GalleryShellView` 脱离视觉树时清理侧栏和主题绑定、媒体所有者和内容断点宿主。Browser Shell 还会释放断点解析器、内部 Shell 与工作区。已释放的 Browser Shell 不作为可重新附加的页面缓存使用。

工作区的 `Dispose()` 释放系统外观、主题切换、主题目录、语言及布局方向订阅，并释放导航 ViewModel。导航诊断计时器随诊断停止或释放而终止，诊断期间修改的延迟加载状态应恢复。关闭后再触发一次主题或语言切换，旧工作区不应继续响应。

相关契约见[配置与路由](configuration-and-routing.md)及[主题与本地化](theming-and-localization.md)。
