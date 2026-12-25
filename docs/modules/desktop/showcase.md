# Desktop 示例展示与放大

[PC 版响应式 ShowCase 页面设计规范](../../architecture/gallery-standard/showcase.md)规定目标体验与 [Button 验收方法](../../architecture/gallery-standard/showcase.md#7-button-复盘与验收)。本页说明运行库提供的能力与默认值。

[Desktop 模块](overview.md)把页面切换、滚动、卡片排布和示例内容创建分开管理。判断一次加载是否合理时，应分别观察卡片是否挂载、内容是否构造、页面是否处于活动状态。

## 页面层次

| 组件 | 负责 | 内容来源 |
| --- | --- | --- |
| `GalleryShowCaseHost` | 示例页和可选的 Semantic Parts 页签 | `Header`、`ExamplesContent`、`SemanticPartsContentTemplate` |
| `GalleryStickyTabsHost` | 协调页首、吸顶区域和正文滚动 | 宿主模板提供对应内容槽 |
| `ShowCaseExplorer` | 浏览与专注阅读、当前用法目录、选中项和可选的源码区域 | 一个具名的 `ShowCasePanel` 和 `FocusFooter` |
| `ShowCasePanel` | 子项顺序、滚动策略、分批创建与视口判断 | 产品声明的卡片集合 |
| `ShowCaseMasonryPanel` | 测量列宽、列位置、跨列行和总高度 | 卡片期望尺寸及布局属性 |
| `ShowCaseItem` | 统一外框、预览与说明的顺序、操作入口和占位 | 产品示例或延迟模板 |

`GalleryShowCaseTab` 默认选择 Examples，展示 `ExamplesContent`。只有设置语义预览模板时才有第二个页签。桌面标准卡片不负责复制产品的 API 和 Token 手册。需要展示部件时采用[独立语义预览](semantic-parts.md)。

`GalleryShowCaseHeader` 根据产品提供的标题、类别、状态和引入版本组织页首。命名空间、包和基类三项都没有内容时隐藏元数据卡片。可选说明文字由产品提供。`GallerySelectableTextBlock` 为可选中文本提供复制命令，打开菜单时根据当前选区更新可用状态。

### 选择页首和工具栏

`GalleryShowCaseHeader.Breadcrumb` 承载产品提供的返回入口，`Actions` 放在同行末端。需要紧凑页首时，将 `IsSubtitleInline` 设为 true。译名与标题去除首尾空格后相同时只显示标题。将 `IsMetadataExpanded` 绑定到产品的资料开关即可展开或收起已有资料，默认展开。

`GalleryShowCaseHost.ExampleCount` 可绑定到 `ShowCaseExplorer.ExampleCount`。空值不显示数字，0 表示当前没有可见用法。`ExampleTools` 可放置目录、列数或阅读模式切换器。即使没有语义部件，设置数量或工具也会显示示例页签。切换到语义部件会隐藏阅读工具。保留原页面布局时，两项均可省略。

`ReadingMaxWidth` 默认不限制宽度。需要 1048 DIP 阅读列时，在 `GalleryShowCaseHost` 或直接使用的 `GalleryStickyTabsHost` 上设置该值。宽度限制只作用于滚动容器内的页首、吸顶栏与正文。滚动条保留在视口边缘。

## 组织一个控件的多种用法

左侧全局导航用于切换控件。浏览模式把整个正文留给示例。专注模式一次阅读一个示例，右侧目录只切换当前控件的用法。产品可以在页签栏绑定 `IsFocusMode`，不需要创建两份示例树。

### 浏览模式

`ShowCaseItem.Presentation` 默认为 `PreviewFirst`。代表性用法可用 `Lead` 通栏展示，普通用法可用 `DescriptionFirst` 先说明再预览。进入专注时均先显示预览。卡片可分别用 `IsZoomEnabled` 和 `IsSourceCodeEnabled` 关闭入口。

用 `LayoutMode="Rows"` 按声明顺序从左到右排，同行卡片对齐到这一行的最大高度。布局按扣除页面边距、滚动条和 `ContentMargin` 后的宽度计算。建议最多两列，列间距 16 DIP，每列最少 320 DIP。这样，正文净宽达到 656 DIP 就可以并排，低于此值自然变成一列。用 `MaxColumns="1"` 可固定为单列。

| 用法 | 声明 | 布局结果 |
| --- | --- | --- |
| 简短、可以并排对照的示例，如按钮形状和尺寸 | 默认 `Span="Auto"` | 有空间时左右并排 |
| 需要较多横向空间的组合示例，如一组有文字的按钮 | `MinColumnWidth="400"` | 单列槽宽不足 400 DIP 时占整行。两列间距 16 DIP 时，净宽达到 816 DIP 才恢复并排 |
| 要看完整横向效果的示例，如表格、响应式布局、弹出位置对照、通栏按钮 | `Span="Full"` | 始终单独占整行。也可以沿用 `IsOccupyEntireRow="True"` |

每张卡片按用法决定宽度。同一控件的基础用法与复杂组合可以混排。整行卡片从上一行下方开始，之后重新配对。整行前或末尾只剩一张时，它自然铺满。隐藏项不占位置。`MinColumnWidth` 包含卡片内边距，只参与分栏判断，不会给实际控件设定最小宽度。示例本身仍应能适应窄窗。

原有页面默认使用 `Masonry`。它初次按最短列分配，延迟加载只改变高度时仍沿用原列。列数、可见顺序或跨列状态改变时重新计算受影响的列。该模式同样识别整行和最小列宽，但不会拉伸落单卡片。

### 专注模式

用 `ShowCaseExplorer` 包裹原有的具名 `ShowCasePanel`，通过 `IsFocusMode` 切换阅读方式。浏览时点击或输入会选中对应卡片。切换模式时当前卡片保持挂载。目录自动定位只滚动目录本身。专注内容过短导致滚动偏移收敛到末端时，返回浏览会在布局恢复后还原原位置。偏移仍有效或已在专注中另行滚动时，保留当前阅读位置。专注时改选其他项，专注预览和返回浏览后的卡片都会在布局完成后按实际吸顶栏高度定位。剩余内容不足一屏时，滚动至页面末端。

`SelectedIndex` 延续声明序号，从 0 开始计算所有直接声明的 `ShowCaseItem`，包含隐藏项。目录只显示可见项并从 1 连续编号，`ExampleCount` 也是可见项数。例如依次声明 A、B、C 并隐藏 A 时，B 在目录中显示为 01，`SelectedIndex` 与源码键的 `ItemIndex` 仍为 1。

隐藏当前项时优先选后继，末项隐藏时退至前一项。重新显示已隐藏的卡片不会抢走选择。卡片在应用模板前声明完毕，运行中通过 `IsVisible` 筛选。面板保留所有卡片的逻辑归属，专注时未挂载到视觉树的卡片也能随页面的 `DataContext` 更新筛选结果。空目录下 `SelectedItem` 为 null。只有一个示例时省略切换器。多项时右侧可容纳目录就显示列表，窄窗改用预览上方的下拉选择器。

`IsFocusSourceEnabled` 默认关闭。开启后使用[源码显示配置](source-code.md)和原始声明序号查询当前示例，未命中时省略内联区域。重复切换同一项时复用查看器，换项、关闭该选项或卸载时释放。`FocusFooter` 仍可承载产品补充内容。

### 滚动

`GalleryStickyTabsPanel` 按自然顺序排列页首、标签和内容。标签的自然位置越过 `StickyOffsetY` 后，指定的 `StickyIndex` 项停留在吸顶位置，其余内容仍沿原来位置滚动。

面板是否提供滚动由 `IsScrollEnabled` 明确控制。内部滚动与外层页面滚动共用布局面板的有效视口，延迟加载与释放都按卡片在该面板中的位置判断。内层示例可以保留自己的视口与滚动条。吸顶或放大出现输入异常时，检查实际滚动宿主、视口、裁剪链及命中目标，不能通过取消高度约束或移除标题改变场景。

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
| `IsDeferredContentReleaseEnabled` | false | 远离视口的卡片释放已创建的内容，靠近时重新创建 |
| `DeferredReleaseViewportBuffer` | 1600 DIP | 超出可见区域多远才释放，小于 `DeferredLoadViewportBuffer` 时按后者处理 |

在 Browser 的渐进挂载路径中，面板先挂载一部分卡片外壳，后续调度再追加。卡片已经挂到布局树上仍可能只显示占位。`IsDeferredContentEnabled` 与 `DeferredContentTemplate` 决定卡片能否真正延迟创建。

`MaterializeDeferredContent()` 对已创建的内容重复调用不会再次构造。模板数据优先采用 `DeferredContent`，缺省时使用卡片的 `DataContext`。以继承上下文为输入的内容要跟随上下文变化。放大一个尚未构造的示例时先完成构造。

### 释放离开视口的内容

开启面板的 `IsDeferredContentReleaseEnabled` 后，长页面只保留阅读位置附近的示例。卡片整体离开扩展后的释放区域时会丢弃内容。首次加载使用 `DeferredPlaceholderHeight`，释放后按原预览高度占位。矮于默认骨架的示例也保留原卡片高度，避免滚动范围变化。卡片回到加载区域时，用 `DeferredContentTemplate` 构造新实例。面板离开视觉树时停止跟踪视口，重新挂载后按新视口继续处理。

以下情况保留内容：

- 用户在示例内按下、输入、获得焦点或放大过示例，示例内的选择、输入和展开状态保留到离开页面。滚轮不算操作。
- 卡片的 `IsDeferredContentReleaseEnabled` 为 false。
- 产品已替换 `Content`，或示例正在放大。替换后，卡片不再持有原预览的强引用，也不会向替代内容写入模板的数据上下文。
- `ShowCaseExplorer` 正在专注阅读一个示例。
- 进入页面后视口还没有移动过。

只有在每个示例都能由模板和数据重建时才开启此开关。代码隐藏应在示例挂载时按实例配置控件，例如处理 `AttachedToVisualTree`，不要在页面加载时只配置一次，也不要长期持有示例中的控件。不满足的示例单独设置 `IsDeferredContentReleaseEnabled="False"`。即时加载路径不会释放内容。

在 macOS Desktop Debug 的 AtomUI Gallery 中，DataGrid 页滚到底时，开启前保留全部 26 个示例和约 18,000 个视觉节点。开启后保留 4 个示例和约 5,400 个节点。依次往返 6 个长页两轮，进程峰值从 762 MiB 降到 540 MiB。

诊断开关 `ATOMUI_GALLERY_DISABLE_SHOWCASE_DEFERRED` 或 `GalleryShowCaseRuntimeOptions` 可强制走即时加载路径。比较首屏表现时记录开关状态。两条路径最终应产生相同的内容和交互。

需要多场景切换的页面可使用 `GalleryShowCaseScenarioController`。附加时接收当前数据上下文，非默认场景按首次选中创建并缓存，解除附加时清空该批缓存。外部提供的默认示例由原页面持有。

### 接入示例

外层页面负责滚动时关闭面板内层滚动。在以下结构中，产品提供两个预览，并可将页签工具绑定到 `Reader.IsFocusMode` 和 `Examples.MaxColumns`。

```xml
<gallery:GalleryShowCaseHost ReadingMaxWidth="1048" ExampleCount="{Binding #Reader.ExampleCount}">
    <gallery:GalleryShowCaseHost.ExamplesContent>
        <gallery:ShowCaseExplorer Name="Reader" IsFocusSourceEnabled="True">
            <gallery:ShowCasePanel Name="Examples" LayoutMode="Rows" MaxColumns="2"
                                   IsScrollEnabled="False" IsDeferredLoadingEnabled="True">
                <gallery:ShowCaseItem Title="Basic" Presentation="Lead" ZoomContentLayout="Stretch">
                    <Button Content="Save" />
                </gallery:ShowCaseItem>
                <gallery:ShowCaseItem Title="Disabled" Presentation="DescriptionFirst">
                    <Button Content="Save" IsEnabled="False" />
                </gallery:ShowCaseItem>
            </gallery:ShowCasePanel>
        </gallery:ShowCaseExplorer>
    </gallery:GalleryShowCaseHost.ExamplesContent>
</gallery:GalleryShowCaseHost>
```

## 放大时保留原实例

1. 应用级 `ShowCaseZoom.IsEnabled` 与卡片级 `IsZoomEnabled` 均允许时，卡片发出 `ZoomRequested`。`ShowCaseZoomRequestedEventArgs` 携带卡片、标题和说明。宿主已有放大内容时不重复接管。
2. `ShowCaseZoomOverlayHost` 只接管控件实例。借出时保留卡片和预览区的原高度，避免页尾收缩改变滚动位置。归还或替换内容后按实际内容重新测量。成功借出后，在控件进入舞台前将只读的 `ShowCaseItem.IsZoomed` 置为 true。产品可通过显式绑定在同一预览内切换布局。请求被拒绝时该状态保持不变。控件的逻辑父级仍指向原卡片，让页面样式、资源和数据上下文继续生效。
3. `ShowCaseZoomStagePanel` 根据 `ShowCaseZoomContentLayout` 布局。`Natural` 使用舞台宽度测量并按期望尺寸居中。`Stretch` 使用有限舞台区域重新布局，控件自身的尺寸和边距依然有效。放大期间抑制吸顶层提升，防止标题浮在舞台之上。
4. 放大层的源码入口沿用来源卡片的片段键。按 Esc 先关闭源码抽屉并回到源码入口，再按一次退出放大。舞台内已处理的 Esc 不会继续关闭放大层。
5. `ShowCaseZoomOverlay` 通过 `CloseRequested` 通知宿主关闭。正常关闭或源卡片脱离视觉树时，宿主清除舞台内容和订阅，恢复内容和吸顶行为。归还前先复位 `IsZoomed`。若产品已提供替代内容，保留新内容。正常关闭时若原焦点仍挂载则恢复焦点。重套模板时预览移入新舞台，模板缺失舞台时归还原项。

验证时可在示例中输入一段文字，放大、改变窗口大小、再关闭。输入状态、页面样式和内容实例应保留。移动端全屏页采用独立实例，其规则见[移动示例](../mobile/showcase-and-detail.md)。
