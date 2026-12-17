# AtomUI.GalleryKit.Desktop.Generator

[生成器工程](../../../src/AtomUI.GalleryKit.Desktop.Generator/AtomUI.GalleryKit.Desktop.Generator.csproj) · [生成器实现](../../../src/AtomUI.GalleryKit.Desktop.Generator/ShowCaseSource/ShowCaseCodeSnippetCatalogGenerator.cs) · [切分测试](../../../tests/AtomUI.GalleryKit.Desktop.Generator.Tests/ShowCaseSource/ShowCaseCodeSnippetCatalogGeneratorTests.cs)

生成器以 Roslyn 增量生成器的形式在产品内容工程中运行。它识别 AXAML 中的示例卡片，按卡片提取相关代码，把只读查询目录编译进产品程序集。真正展示代码的类型属于 [Desktop 运行库](../desktop/overview.md)。

## 输入

| 输入 | 用途 |
| --- | --- |
| `AdditionalFiles` 中的 `.axaml` | 读取页面类名、面板、卡片及内容 |
| `.axaml.cs` | 按视图文件路径或类型名定位事件处理方法 |
| `ViewModels` 目录下的 `.cs` | 建立 ViewModel 类型和可提取成员的索引 |
| `GallerySourceOriginalPath` | 使用中间镜像文件时恢复真实路径，以决定文件类别、关联关系和展示路径 |
| `RootNamespace`、`ProjectDir` | 确定消费工程的生成命名空间以及源路径相对基准 |

消费项目负责选择示例输入。生成器 NuGet 包的[构建入口](../../../build/AtomUI.GalleryKit.Desktop.Generator.targets)把 `GallerySourceOriginalPath` 暴露给编译器。对于直接传入的 AXAML 和 C# 文件，默认采用 MSBuild 的完整路径，让位于符号链接中的工程也能按 `ProjectDir` 生成相对路径。显式提供的原路径优先。

下面的片段适用于已集中声明包版本的产品项目。若宿主已经将示例复制成 `.gallerysource` 镜像，保留原有收集目标和原路径元数据，同一份文件只传一次。镜像后缀本身无法确定文件类别。

```xml
<ItemGroup>
    <PackageReference Include="AtomUI.GalleryKit.Desktop.Generator" PrivateAssets="all" />
    <AdditionalFiles Include="ShowCases/**/*.axaml;ShowCases/**/*.axaml.cs;ShowCases/**/ViewModels/**/*.cs" />
</ItemGroup>
```

## 输出

生成文件名为 `ShowCaseCodeSnippetCatalog.g.cs`。默认生成在消费工程的 `{RootNamespace}.Generated`，缺少根命名空间时使用 `Gallery.Generated`。目录类型为内部静态分部类 `ShowCaseCodeSnippetCatalog`。因此产品可以在同一内容程序集内编写查询适配器，无需从其他程序集反射访问它。

以[桌面运行库的示例键](../desktop/source-code.md)为例，适配器将收到的四个字段原样传给生成目录。以下片段只表示调用关系，省略消费工程生成命名空间的导入。

```csharp
public bool TryGetSnippetGroup(ShowCaseCodeSnippetKey key, out ShowCaseCodeSnippetGroup group)
{
    return ShowCaseCodeSnippetCatalog.TryGetSnippetGroup(
        key.ViewTypeName, key.PanelKey, key.ItemIndex, key.SourceKey, out group);
}
```

目录输出有序的片段组和命中标志。生成文件隶属产品工程，片段模型指向 `AtomUI.GalleryKit.Desktop.SourceCode`。升级时同时检查代码发射器中的完全限定类型名和测试桩。

## 增量处理边界

生成器先识别每份附加文件的类别并读取文本，再汇总有效文件和编译选项，建立 C# 索引并生成一份总目录。输入阶段使用增量 API，总目录阶段会处理汇总结果。不能据此承诺修改一张卡片只会重算这一张卡片。

[切分规则与诊断](extraction.md)维护成员选择、诊断和降级行为。[运行时查询](../desktop/source-code.md)维护查询键和抽屉行为。两侧的共同验收点包括生成代码可编译，以及每个预期可见的片段能通过对应卡片取回。
