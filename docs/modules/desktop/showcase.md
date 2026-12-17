# Desktop 示例展示与放大

[Desktop 模块](overview.md)把页面切换、滚动、卡片排布和示例内容创建分开管理。判断一次加载是否合理时，应分别观察卡片是否挂载、内容是否构造、页面是否处于活动状态。

## 页面层次

| 组件 | 负责 | 内容来源 |
| --- | --- | --- |
| `GalleryShowCaseHost` | 示例页和可选的 Semantic Parts 页签 | `Header`、`ExamplesContent`、`SemanticPartsContentTemplate` |
| `GalleryStickyTabsHost` | 协调页首、吸顶区域和正文滚动 | 宿主模板提供对应内容槽 |
| `ShowCasePanel` | 子项顺序、滚动策略、分批创建与视口判断 | 产品声明的卡片集合 |
| `ShowCaseMasonryPanel` | 测量列宽、列位置、跨列行和总高度 | 卡片期望尺寸及布局属性 |
| `ShowCaseItem` | 统一外框、底部标题、说明、操作入口和占位 | 产品示例或延迟模板 |

`GalleryShowCaseTab` 默认选择 Examples，展示 `ExamplesContent`。只有设置语义预览模板时才有第二个页签。桌面标准卡片不负责复制产品的 API 和 Token 手册。需要展示部件时采用[独立语义预览](semantic-parts.md)。

`GalleryShowCaseHeader` 根据产品提供的标题、类别、状态和引入版本组织页首。命名空间、包和基类三项都没有内容时隐藏元数据卡片。可选说明文字由产品提供。`GallerySelectableTextBlock` 为可选中文本提供复制命令，打开菜单时根据当前选区更新可用状态。

### 布局与滚动

常规卡片初次按当前最短列分配。完成布局后，只要列数未变且原列仍有效，就沿用已分配的列，避免某个示例加载后相邻卡片在左右两列来回跳动。列数改变后重新计算。整行示例设置 `IsOccupyEntireRow="True"`，布局也识别 `ShowCaseItemSpan.Full`。整行顶部位于各列已有内容下方，排完后所有列从该行底部继续。

`GalleryStickyTabsPanel` 按自然顺序排列页首、标签和内容。标签的自然位置越过 `StickyOffsetY` 后，指定的 `StickyIndex` 项停留在吸顶位置，其余内容仍沿原来位置滚动。

面板是否提供滚动由 `IsScrollEnabled` 明确控制。内层示例可以保留自己的视口与滚动条。吸顶或放大出现输入异常时，检查实际滚动宿主、视口、裁剪链及命中目标，不能通过取消高度约束或移除标题改变场景。

## 挂载和内容创建

现有属性注册默认值如下。主题或产品可覆盖它们。

| 属性 | 默认值 | 作用 |
| --- | --- | --- |
| `MinItemWidth`、`MaxColumns` | 320、2 | 限制可用列数 |
| `ColumnGap`、`RowGap` | 16、16 | 控制列间和行间间距 |
| `IsDeferredLoadingEnabled` | false | 开启面板按视口安排内容创建 |
| `InitialDeferredLoadItemCount` | 4 | 首批主动创建的延迟内容数 |
| `DeferredLoadBatchSize` | 2 | 一次视口处理最多创建的内容数，最小按 1 处理 |
| `DeferredLoadViewportBuffer` | 600 DIP | 在可见区域外提前准备的距离，负值按 0 处理 |

在 Browser 的渐进挂载路径中，面板先挂载一部分卡片外壳，后续调度再追加。卡片已经挂到布局树上仍可能只显示占位。`IsDeferredContentEnabled` 与 `DeferredContentTemplate` 决定卡片能否真正延迟创建。

`MaterializeDeferredContent()` 对已创建的内容重复调用不会再次构造。模板数据优先采用 `DeferredContent`，缺省时使用卡片的 `DataContext`。以继承上下文为输入的内容要跟随上下文变化。放大一个尚未构造的示例时先完成构造。

诊断开关 `ATOMUI_GALLERY_DISABLE_SHOWCASE_DEFERRED` 或 `GalleryShowCaseRuntimeOptions` 可强制走即时加载路径。比较首屏表现时记录开关状态。两条路径最终应产生相同的内容和交互。

需要多场景切换的页面可使用 `GalleryShowCaseScenarioController`。附加时接收当前数据上下文，非默认场景按首次选中创建并缓存，解除附加时清空该批缓存。外部提供的默认示例由原页面持有。

## 放大时保留原实例

1. 应用级 `ShowCaseZoom.IsEnabled` 与卡片级 `IsZoomEnabled` 均允许时，卡片发出 `ZoomRequested`。`ShowCaseZoomRequestedEventArgs` 携带卡片、标题和说明。宿主已有放大内容时不重复接管。
2. `ShowCaseZoomOverlayHost` 保存原焦点、卡片和内容，将同一内容放入舞台。控件的逻辑父级仍指向原卡片，让页面样式、资源和数据上下文继续生效。
3. `ShowCaseZoomStagePanel` 根据 `ShowCaseZoomContentLayout` 布局。`Natural` 使用舞台宽度测量并按期望尺寸居中。`Stretch` 使用有限舞台区域重新布局，控件自身的尺寸和边距依然有效。放大期间抑制吸顶层提升，防止标题浮在舞台之上。
4. `ShowCaseZoomOverlay` 通过 `CloseRequested` 通知宿主关闭。正常关闭或源卡片脱离视觉树时，宿主清除舞台内容和订阅，恢复内容和吸顶行为。正常关闭时若原焦点仍挂载则恢复焦点。

验证时可在示例中输入一段文字，放大、改变窗口大小、再关闭。输入状态、页面样式和内容实例应保留。移动端全屏页采用独立实例，其规则见[移动示例](../mobile/showcase-and-detail.md)。
