# AtomUI.GalleryKit 工程约定

本仓库只交付 Gallery 开发基础库及其专用生成器。产品应用、示例、品牌素材、平台启动和应用发布留在各自产品仓。

## 工程入口

- [文档总览](docs/overview.md)与[模块归属](docs/modules/overview.md)。
- 跨产品 Gallery 的交互、布局、公共展示能力和验收遵循[AtomUI 生态 Gallery 设计与架构规范](docs/architecture/gallery-standard/overview.md)。
- [依赖边界](docs/architecture/dependency-graph.md)、[命名与包契约](docs/architecture/package-contracts.md)、[验证范围](docs/architecture/verification.md)。
- [NuGet 可信发布](docs/engineering/nuget-trusted-publishing.md)使用 GitHub OIDC。手动运行默认只构建，正式发布仅从 `release/6.0` 经 `production` 环境推送已验证的五个包（Desktop、三个取值包和示例生成器），成功后创建标签和 GitHub Release。
- [Changelog 与 API 变动](docs/engineering/changelog.md)沿用 AtomUI 的方式。影响消费方的改动同步更新中英文 Changelog，破坏性变更还需迁移指南、审核文件和机器清单。
- `AtomUI.GalleryKit.slnx` 包含 Desktop 运行库、AntDesign、PrimeNG、Shadcn 取值包、源码生成器及对应测试。Mobile 尚在设计阶段。
- 通过 NuGet 消费 AtomUI。版本维护在 `build/Versions.props`，依赖集中在 `Directory.Packages.props`。禁止跨仓工程引用、链接相邻仓库源码或提交本机配置。

## 开发与验证

所有开发和发版均以 `release/6.0` 为基线。修改或打包前核对当前分支。经同意新建的开发分支从 `release/6.0` 切出，合并请求以它为目标。本地预览包直接从 `release/6.0` 构建。正式发版也从 `release/6.0` 执行可信发布，构建、验证和推送在同一次运行中完成。

沿用 `.editorconfig`。C# 控制流始终使用大括号，新定义的 Boolean 属性使用 `Is` 前缀。公开 API 用英文 XML 文档说明。模板绑定优先放在 AXAML ControlTheme 中，语义部件使用生成的专用 Style。明确订阅的释放位置，生成文件由生成器重建。

按改动范围验证对应工程。缺陷先复现，临时用例和产物验收后清理，再对目标模块复验。仅在明确要求或发版时执行全量回归。以下为独立入口，按需选择。

```sh
dotnet build AtomUI.GalleryKit.slnx
dotnet test tests/AtomUI.GalleryKit.Desktop.Tests --filter 'FullyQualifiedName~AtomUI.GalleryKit.Desktop.Tests.'
dotnet test tests/AtomUI.GalleryKit.Desktop.Generator.Tests --filter 'FullyQualifiedName~AtomUI.GalleryKit.Desktop.Generator.Tests.'
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyCompatibility
git diff --check
```

按责任维护正式文档，目录入口使用 `overview.md`。研发记录仅放在 `docs/developments/` 下的 Markdown 文件中。不要把一次性驱动、截图和日志提交到仓库。

默认在当前工作区工作。未经用户对具体创建方案明确回复“我同意”，不得新建分支或 worktree。提交、推送及发布需分别取得授权。提交前审查暂存内容、注释、测试归属及清理结果。
