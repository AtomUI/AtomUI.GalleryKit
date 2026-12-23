# Desktop 语义部件预览

`SemanticPartPreview` 将运行中的示例与主题管理器登记的部件描述对应起来。部件定义由控件提供，预览只负责定位、说明和临时高亮。

## 首次打开与退出

`GalleryShowCaseHost` 首次选中 Semantic Parts 时才执行 `SemanticPartsContentTemplate`。模板必须构造一个包含至少一个 `SemanticPartPreview` 的控件。模板缺失时没有该页签，模板存在但不能产生有效内容时需要报告配置错误。

普通页签切换使预览进入活动或非活动状态。更换模板和宿主退出需要清理已构造内容。示例未被激活时，不应留下高亮会话或继续操作原页面。预览区域变窄时使用紧凑布局，已有实现以 820 DIP 为切换线。

## 归属与查找

| 输入 | 处理方式 |
| --- | --- |
| 单一所有者 | 优先使用 `SemanticOwner`，缺省使用 `PreviewContent`。需要按公开类型取描述时指定 `SemanticOwnerType` |
| 多个所有者 | `SemanticOwners` 非空时按声明顺序合并各自的部件。每个 `SemanticPartPreviewOwner` 需要实际的 `Owner`，可显式指定 `OwnerType` |
| `PartDescriptions` | 每个 `SemanticPartDescription` 按路径补充说明和代码，引向已登记的部件。跨所有者重名的部件需要明确归属 |
| `AdditionalRoots` | 只为允许跨视觉根的部件补充弹层等候选根，避免在全应用搜索同名节点 |

解析器从实际所有者和部件描述出发，检查语义标记、路由锚点和嵌套所有者边界。遇到另一个语义所有者时，默认隔离内部部件，仅在描述允许跨越时继续匹配。相同的末级标记可能对应两个不同组件，须连同上层锚点判断。

运行时创建的节点和弹层可能改变逻辑或视觉父级。仅凭 `TemplatedParent` 或控件类型筛选会漏掉这些节点。解析结果按视觉实例去重，并分别报告总命中与实际绘制数量。原实现默认最多为 32 个目标建立描边，超出时保留截断信息。

## 高亮与样式定制

- 悬停提供临时选中，固定项优先于悬停项。切换部件时清理上一会话，再按当前可见树建立描边。
- `SemanticPartHighlightSession` 管理 Adorner、弹层和跨根提供者的订阅。弹层打开、关闭或重新物化后重新定位。会话结束时移除描边、解除订阅并清除目标引用。
- [预览模板](../../../src/AtomUI.GalleryKit.Desktop/Controls/Themes/SemanticPartPreviewTheme.axaml) 用 `VisualLayerManager` 包裹整个预览区。区内目标的描边跟随内容滚动，由视口裁剪、吸顶栏遮挡。弹层和独立窗口使用目标所在的装饰层。自定义模板也应让预览内容和描边共用这个容器。
- 描边不能改变目标尺寸、裁剪、命中或滚动。真实 Popup 的打开与关闭由控件、示例和宿主负责。
- 产品定制使用生成的专用 Semantic Part Style 在 AXAML 声明。预览命中与样式生效是两项独立检查。样式未命中时核查 `SelectorRoute` 与真实模板树、逻辑子树或跨根关系，不能直接写目标属性遮盖契约问题。

例如，外层列表和嵌套列表具有同名部件时，先核对高亮是否只落在所选列表，再通过专用 Style 验证对应 Setter。在有弹层的场景中，还要在关闭、重新打开和离开页面后检查残留描边。

参见[示例页宿主](showcase.md)和[主题资源](theming-and-localization.md)。
