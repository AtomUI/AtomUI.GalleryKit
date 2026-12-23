# ShowCase 编排规范

[返回 Gallery 规范](overview.md) · [基础库实现状态](foundation.md) · [桌面示例控件](../../modules/desktop/showcase.md)

一个 ShowCase 表示一个可导航的组件或领域能力。一个示例表示可以独立操作、说明和定位源码的一种用法。**按每种用法需要的空间选择排版，不按组件名或窗口宽度统一决定。**

## 1. 页面组成

[![浏览模式对照成对用法和通栏用法，专注模式展示右侧目录与预览下方的源码](prototype/showcase.svg)](prototype/overview.md#3-示例与源码)

图版并列展示两种模式的局部。实际页面提供切换入口，同一时刻只呈现一种模式。参见[按钮浏览](prototype/index.html#rows)与[间距专注阅读](prototype/index.html#focus)。

| 顺序 | 内容 | 交互要求 |
| --- | --- | --- |
| 位置与资料 | 图鉴、分类、包或组件资料 | 可返回所属目录，次要元数据集中在资料入口 |
| 标题行 | 技术名、本地化副标题、真实状态标签 | 遵循[垂直居中规则](workspace.md)。英文同名不重复。用途说明另起一行 |
| 阅读工具 | 示例数量、可选语义部件、浏览与专注切换、必要时的用法选择器 | 示例为默认内容。无语义模板时不创建空页签。只提供一种模式时隐藏切换器 |
| 示例区 | 浏览时按行排列。专注时显示当前示例、说明、源码和可用目录 | 可运行内容优先。同一份示例集合只构造一次 |
| 关联内容 | 同类组件或相关能力 | 紧凑链接，去除当前项和不可用项。没有内容时整个区域折叠 |

标准示例页使用 `GalleryStickyTabsHost` 承担页面级滚动，页首使用 `GalleryShowCaseHeader`。需要语义部件时使用 `GalleryShowCaseHost`，复用其内部吸顶宿主。两者不重复嵌套。工具栏吸顶时只允许一个可交互实例，不让镜像遮挡内容。示例自身需要的表格、树或编辑器视口仍保留独立滚动。

采用新版编排的页面将一个具名 `ShowCasePanel` 交给 `ShowCaseExplorer.Examples`。切换模式时原面板、卡片声明顺序、数据上下文和已输入状态保持一致。未具备该能力的版本采用[迁移规则](adoption.md)。

## 2. 浏览模式

有多种独立用法且适合对照时，应先展示浏览模式。每张卡片形成“看标题与用途、试操作、查源码”的完整路径。标题、用途和操作位于统一的说明区，同排保持一致。控件本体使用当前产品的真实主题。简单内容居中，表格、编辑器和布局示例在实际约束内拉伸。

### 声明顺序和代表性用法

详情页的浏览卡片与专注目录沿用同一声明顺序。可将第一条用法作为首个通栏演示，并在其后编排更多用法。图鉴或概览可以指定任意代表性用法，点击明确指向该用法的入口时直接定位。禁止为了突出某个示例而改变声明次序、复制示例实例或改写源码键。例如[组合框交互场景](prototype/index.html#combo)直接定位第 04 项，切回浏览仍显示 01、02、03、04 的原顺序。

### 宽度决策

三项决策必须独立。页面用 `MinPreviewWidth` 确定专注阅读时的目录增长起点，面板用 `MaxColumns` 限制浏览列数，卡片用 `Span` 与 `MinColumnWidth` 表达自身需求。宽预览预算不强制全部卡片通栏。公共布局禁止按产品名、组件名或示例序号选择策略。

用[按钮](prototype/index.html#rows)观察按内容分栏，用[自适应分栏](prototype/index.html#adaptive)观察用法独占一行。示例内的宽度滑块只改变内部布局，页面仍给该用法一整行。

常规方案显式声明 `LayoutMode="Rows"`、`MaxColumns="2"`、`MinItemWidth="320"`、`ColumnGap="16"`、`RowGap="16"`。使用[工作区定义的净宽 D](workspace.md)。两列候选槽宽为 `S = (D − ColumnGap) / 2`。

1. 页面只允许一列，或 `S < MinItemWidth` 时，所有可见示例逐行铺满。
2. `Span="Full"` 的示例始终独占一行。已有 `IsOccupyEntireRow="True"` 等效，新增声明不并用两种写法。
3. `Span="Auto"` 时，若 `S < MinColumnWidth`，该项独占一行。等于下限时允许配对。下限包含卡片内边距，不给演示控件设置物理最小宽度。
4. 跳过不可见卡片，按声明顺序将相邻且都能放下的用法配对。遇到整行项或结尾时，上一张未配对的卡片铺满。不得越过中间用法向前补空位。
5. 同行采用最高卡片的行高，下一行从该行下方开始。内容延迟构造或高度变化不能改变用法次序。窄窗下正文仍须自适应，确需横向滚动的控件在自身视口处理。

| 用法 | 声明选择 | 判断依据 |
| --- | --- | --- |
| 两个按钮状态、基础输入与清空、简单开关 | `Auto` | 320 DIP 内能完整触发并观察结果 |
| 组合框多选、多个带文字的操作、日期范围 | `Auto` 加经验证的 `MinColumnWidth` | 以最长支持译文、默认密度和必要操作决定阈值，避免把控件本身允许的换行误判成布局错误 |
| 响应式栅格、分隔面板、跨列操作、弹出位置对照、通栏按钮 | `Full` | 所演示的行为直接依赖承载宽度，窄槽会改变结论 |
| 数据网格、大图表、代码编辑器 | 优先 `Full`，整页均需足够宽时使用 `MaxColumns="1"` | 列、轴、图例或工具栏需要同时可见。小型独立用法仍可单独判断 |

**可复核示例。** 依次声明 A 基础、B 操作组（下限 400）、C 通栏、D 与 E 两个普通状态。其他卡片下限随面板，间距 16。表中斜线表示换行，加号表示同行。

| D | 候选槽宽 S | 预期排列 |
| ---: | ---: | --- |
| 655 | 319.5 | A / B / C / D / E |
| 656 | 320 | A / B / C / D + E |
| 815 | 399.5 | A / B / C / D + E |
| 816 | 400 | A + B / C / D + E |

`Masonry` 可保留在需要瀑布流的展示页。其最短列分配与落单卡片规则不同，不能用瀑布流表现验收顺序排版。

## 3. 专注模式

在[间距](prototype/index.html#focus)和[数据表格](prototype/index.html#wide)中调节外部宽度，按 E 比较普通页面和宽页面的目录收起时机。

### 用法身份和当前项

| 身份 | 用途 | 变化规则 |
| --- | --- | --- |
| 页面键和页内稳定用法键 | 选中项、输入、重置、返回位置 | 禁止使用译文或可见序号作为键。固定声明的页面可以复用原卡片身份 |
| 可见序号 | 目录、选择器和可见数量 | 只投影当前可用项，按声明顺序从 01 连续编号。两个入口同步同一个选择 |
| 声明序号 `ItemIndex` | [定位源码](#5-操作源码和生命周期) | 从 0 开始，隐藏、放大和换列均不得重排 |

1. 显式深链或目录选择优先。浏览时对某张卡片输入、操作、查看源码或放大，即将其记为当前项。单纯滚动、悬停或 Tab 经过不改变选择。进入专注时沿用有效选择，否则取第一条可见用法。退出后在浏览区定位同一卡片。
2. 可见性变化后同步刷新目录、计数、选中项和源码。当前项仍可见时保持身份。当前项消失时按声明顺序先选后继，再选前驱。重新显示之前的项不得抢回选择。隐藏项不参与配对、首批实例化或焦点导航。
3. 可见项只有一个时取消目录与选择器。没有可见项时清除选择、旧源码与临时预览，说明原因并提供返回路径。此时不得创建空舞台。
4. 例如 A、B、C 中隐藏 B 后，C 的显示序号变为 02，查询源码仍用 `ItemIndex=2`。如果原先选中 B，切换到 C。恢复 B 后仍选中 C，序号恢复为 03。

### 预览和目录的空间分配

多项专注模式在正文内部嵌套 `AdaptiveLayout`。令 E 为分给 `ShowCaseExplorer` 的宽度、P 为页面的 `MinPreviewWidth`，包含预览面板边距。主区为预览和源码，辅助区为右侧目录。目录的 `GrowthRange` 取区间 `[P, P + 200)`，按[槽位公式](workspace.md#先分配空间再决定显示内容)得到 R。预览槽宽 V = E − R。间隔含在 R 内。E 小于 P 时预览随容器缩小。只有浏览、单项和空态不需要这一辅助区。

| R（DIP） | 右侧内容 | 吸顶工具栏 |
| --- | --- | --- |
| 0 至不足 44 | 不开放内容，余量融入末端留白 | 通过示例目录选择，窄窗仍能到达全部用法 |
| 44 至不足 168 | 紧凑索引。先显示可操作序号，默认从 112 DIP 起显示单行短标题。提供完整可访问名称 | 保留可展开的完整标题列表，打开时定位当前项 |
| 168 至 200 | 完整目录，显示序号、标题和选中标识，超过视口时独立滚动 | 隐藏重复的下拉入口 |

目录设置 `CompactRevealWidth="44"`、`RevealWidth="168"`。用 `CompactContent` 呈现紧凑索引。不能因目录标题尚未放下就移除辅助槽。由 GalleryKit 将选择器放入页面吸顶工具栏，滚至长源码末尾仍能换项。右侧与工具栏共用可见用法集合，只有一份完整目录开放。焦点所在入口被替换时先关闭旧菜单，再定位到等价入口。焦点在示例内时禁止抢焦点。

| 场景 | P | 紧凑索引开始 | 完整目录开始 | 目录停止增长 |
| --- | ---: | ---: | ---: | ---: |
| 常规示例 | 520 | E = 564 | E = 688 | E = 720 |
| 宽视口示例 | 760 | E = 804 | E = 928 | E = 960 |

例如 E 从 687 增到 688，R 从 167 增到 168，V 仍为 520。切换用法时页面的 P 保持不变。改变窗口宽度时保持输入、源码和当前项。组件内的滚动条不得反向驱动 Shell。

## 4. 声明示例

以下是具备新版编排能力时的 AXAML 结构片段。外层宿主提供页面边距和滚动，产品提供 `IsReading`、`ExampleIndex` 及切换命令。片段用短文字标示用途，产品交付时须换为资源绑定，并为延迟模板指定实际数据类型。

```xml
<gallery:ShowCaseExplorer xmlns="https://github.com/avaloniaui"
                          xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                          xmlns:atom="https://atomui.net"
                          xmlns:gallery="https://atomui.net/gallery-kit/desktop"
                          IsFocusMode="{Binding IsReading}"
                          SelectedIndex="{Binding ExampleIndex, Mode=TwoWay}"
                          MinPreviewWidth="520">
    <gallery:ShowCasePanel Name="ExamplesContent" LayoutMode="Rows"
                           IsScrollEnabled="False" ContentMargin="0"
                           MaxColumns="2" MinItemWidth="320" ColumnGap="16" RowGap="16"
                           IsDeferredLoadingEnabled="True"
                           InitialDeferredLoadItemCount="4" DeferredLoadBatchSize="2">
        <gallery:ShowCaseItem Title="基础按钮" SourceKey="basic"
                              IsDeferredContentEnabled="True">
            <gallery:ShowCaseItem.DeferredContentTemplate>
                <DataTemplate x:DataType="x:Object">
                    <atom:Button Content="保存" />
                </DataTemplate>
            </gallery:ShowCaseItem.DeferredContentTemplate>
        </gallery:ShowCaseItem>
        <gallery:ShowCaseItem Title="操作组" SourceKey="actions" MinColumnWidth="400"
                              IsDeferredContentEnabled="True">
            <gallery:ShowCaseItem.DeferredContentTemplate>
                <DataTemplate x:DataType="x:Object">
                    <WrapPanel>
                        <atom:Button Content="保存草稿" />
                        <atom:Button Content="发布" ButtonType="Primary" />
                    </WrapPanel>
                </DataTemplate>
            </gallery:ShowCaseItem.DeferredContentTemplate>
        </gallery:ShowCaseItem>
        <gallery:ShowCaseItem Title="通栏按钮" SourceKey="full" Span="Full"
                              IsDeferredContentEnabled="True">
            <gallery:ShowCaseItem.DeferredContentTemplate>
                <DataTemplate x:DataType="x:Object">
                    <atom:Button HorizontalAlignment="Stretch" Content="继续" />
                </DataTemplate>
            </gallery:ShowCaseItem.DeferredContentTemplate>
        </gallery:ShowCaseItem>
    </gallery:ShowCasePanel>
</gallery:ShowCaseExplorer>
```

## 5. 操作、源码和生命周期

在[组合框交互](prototype/index.html#combo)中更换城市并放大，打开源码，逐层退出后核对绑定值和焦点。进入[语义部件](prototype/index.html#parts)切换高亮目标。这里验证视觉反馈，实例归还、资源释放与部件定位由宿主验证。

- **按需加载。** 页面工厂在首次导航时执行。标准面板关闭内部页面滚动并显式启用分批加载，首批 4、每批 2 为常规基线。每张实际演示卡片使用有类型的延迟模板。首屏不实例化全部控件或查看器。滚出视口不重置已创建内容。
- **局部重置。** 仅在产品提供可靠动作时可用。只清理当前用法拥有的输入、计时器和派生结果。其他用法、页签、阅读模式和页面位置保持不变。
- **定位源码。** 桌面键为 `(ViewTypeName, PanelKey, ItemIndex, SourceKey)`。页面类型来自 `.ShowCases.` 命名空间下的视图，面板具名，序号按直接声明的 `ShowCaseItem` 从零计算。上例的操作组始终是 `(视图全名, ExamplesContent, 1, actions)`，即使专注阅读只挂载它一张。隐藏、换列、翻译和重新布局都不改变序号。插入或重排声明时必须重新生成并核验片段。详见[查询键](../../modules/desktop/source-code.md)。
- **阅读源码。** 浏览模式用统一抽屉。专注模式可通过 `FocusFooter` 承载当前项的只读源码，避免同时打开两份查看器。按实际片段提供 AXAML、后台和 ViewModel 标签，支持复制并反馈结果。只有摘录时明确标注。未配置源码能力时隐藏操作。已启用却查询失败时给出缺失提示，禁止显示上一个用法的源码。
- **放大。** Desktop 与 Browser 使用 `ShowCaseZoomOverlayHost` 临时承载原实例。`Natural` 保留自然尺寸，`Stretch` 适用于画布和需要有限视口的内容。放大重新布局，禁止截屏缩放。放大策略与行占宽独立。退出归还原内容、样式作用域和焦点。
- **嵌套返回。** 每一层保存自己的触发入口与备用入口。焦点留在最上层，Escape 一次只关闭一层。卡片放大后打开源码，首次 Escape 返回放大层的源码按钮，第二次回到原卡片的放大按钮。入口已移除时依次尝试同一用法的可用入口、目录选择器、页首。关闭后释放该层引用。
- **语义部件。** 仅有有效模板时启用，首次进入才构造。使用公开描述与所属控件限定高亮范围，弹层跨根定位按真实生命周期处理。示例定制只用生成的专用 Style。离开时清除描边和订阅。Desktop 与 Browser 标准页禁止恢复 API、Design Token 表格或自行复制页签控制器。参见[语义预览](../../modules/desktop/semantic-parts.md)。
- **移动适配。** 单列卡片，通过场景工厂创建独立全屏实例，返回时原卡片保留状态。源码面板、弹层和页面栈由最上层逐次消费返回。移动资料分段按[移动端呈现规范](mobile.md#5-控件详情)执行，不使用桌面四字段键。
