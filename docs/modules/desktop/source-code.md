# Desktop 源码查询与展示

`ShowCaseItem` 发出查看请求，`GalleryShowCaseCodeDrawerHost` 读取片段并显示抽屉。产品通过 `IShowCaseCodeSnippetProvider` 接入编译期生成的目录或自己的只读数据源。运行库只依赖该接口。

## 查询键

`ShowCaseCodeSnippetKey` 有四个字段。下表定义它们在编译和运行两侧的对应关系。

| 字段 | 编译期来源 | 运行时来源 |
| --- | --- | --- |
| `ViewTypeName` | AXAML 文件根的 `x:Class` | 从卡片向上查找视觉祖先，取首个命名空间包含 `.ShowCases.` 的 `UserControl` 类型全名 |
| `PanelKey` | `ShowCasePanel` 的 `Name` 或 `x:Name` | 最近的 `ShowCasePanel.Name`，必须非空 |
| `ItemIndex` | 同一面板直接子级中 `ShowCaseItem` 的零基序号 | 在面板 `Children` 中只对 `ShowCaseItem` 计数，按实例找到位置 |
| `SourceKey` | 项上显式声明的可选字面量 | 当前项的 `SourceKey`。未设置时使用空值 |

`SourceKey` 是附加匹配条件，不能替代序号。两个面板的键应在同一视图内可区分。标题可以本地化，不参与匹配。卡片顺序由面板声明决定，与瀑布流最终显示在哪一列无关。

### 一次请求的例子

假设页面类为 `Demo.ShowCases.Editor.EditorShowCase`，名为 `ExamplesContent` 的面板依次声明两张卡片。第二张的 `SourceKey` 为 `readonly`。用户点击第二张卡片时，提供者应收到以下值。

```text
ViewTypeName = Demo.ShowCases.Editor.EditorShowCase
PanelKey     = ExamplesContent
ItemIndex    = 1
SourceKey    = readonly
```

如果在第一张卡片前加一个普通说明控件，第二张卡片仍然是 1。若插入一张没有可提取内容的 `ShowCaseItem`，第二张卡片就变为 2。生产者与消费者必须同时采用这个顺序。编译端的计数规则见[Desktop 切分规则](../desktop-generator/extraction.md)。

## 入口、事件和查询

1. 开启 `SourceCodeDisplay.IsEnabled` 并提供 `SnippetProvider` 后，`CanShowSourceCode` 才为真。可用 `ShowCaseItem.IsSourceCodeEnabled` 单独关闭该卡片的入口。常规浏览不会为每张卡片预查片段。
2. 点击时尝试构造键。无法找到具名面板、当前卡片不在直接子项内或找不到符合约定的页面祖先时，不发送请求。
3. `SourceCodeRequested` 通过 `ShowCaseSourceCodeRequestedEventArgs` 携带键与标题向上路由。抽屉宿主调用 `TryGetSnippetGroup`。命中后优先使用卡片标题，缺少标题时使用片段组标题，再缺少时使用默认标题。
4. `ShowCaseCodeSnippetGroup` 保存标题与有序片段。`ShowCaseCodeSnippet` 保存标签、语言、文本、可选源路径以及起止行。未找到组或组内为空时，抽屉显示包含页面、面板和序号的缺失提示。

### 专注与放大

`ShowCaseExplorer.IsFocusSourceEnabled` 开启后，选中项首次进入专注才查询源码。过滤目录仅改变目录序号。专注与放大始终以原视图、具名面板、包含隐藏卡片的原声明序号及 `SourceKey` 取片段。放大时由来源卡片发出请求，抽屉拥有独立查看器。关闭抽屉不会释放当前内联查看器。

### 查看器生命周期

抽屉先为各片段创建标签，只实例化当前选中的 `GalleryCodeViewer`。切换到尚未查看的标签时才创建对应编辑器。查看器使用只读编辑器和 TextMate 语法着色，按主题变体选择亮、暗语法主题。

替换内容或关闭抽屉时，解除标签选择事件、释放已创建的查看器并清空未创建的片段引用。宿主脱离视觉树也应清理抽屉。正常关闭时只在原焦点元素仍挂载的情况下恢复焦点。

## 从表现定位问题

| 表现 | 优先检查 |
| --- | --- |
| 无按钮 | 应用配置是否已提交，开关与提供者是否同时具备 |
| 有按钮但点击没有抽屉 | 对照四字段来源，检查是否发出路由事件，以及上层是否存在抽屉宿主 |
| 抽屉显示缺失提示 | 用请求中的键核对生成目录。检查视图全名、卡片顺序、条件插入和 `SourceKey` |
| 只有 AXAML 页签 | 先确认场景是否确实引用 C# 成员，再检查后台文件及 ViewModel 是否作为输入传入 |
| 路径出现本机目录 | 检查原始路径元数据和消费工程的 `ProjectDir`，避免将机器路径带入分发文件 |
