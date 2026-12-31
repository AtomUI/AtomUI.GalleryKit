# GalleryKit API Breaks

比较候选包与 nuget.org 上的旧版本，核对人工审核结果，并生成 `docs/releases/<版本>-api-breaks.json`。工具移植自 AtomUI 仓库，清单格式相同。消费项目的检查器仍由 AtomUI 仓库维护。

需要 .NET SDK 11、Python 3.10 以上、PowerShell 7 和完整的 Git 历史。以下命令在仓库根目录执行，Linux 和 macOS 使用 `python3`。

## 生成清单

1. 在 `reviews/<目标版本>.json` 中为每个升级起点添加 `commit`、`rules`、`comparison`、`reviewed` 和 `sources`。`commit` 取自旧包 nuspec 中的 `repository`，后三项初始为 `{}`。
2. `rules` 只写用户需要采取的动作。每个规则 ID 在中英文迁移指南中各有一个 `<a id="规则"></a>`。行为变化用 `review` 指向相关的旧声明，整包变化用 `package`，其余事实通过 `routes` 归到已有规则。
3. 打包后运行生成命令。基线包从 nuget.org 下载，也可以用 `--baseline-dir` 指定存放官方旧包的目录。

```sh
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1
python scripts/verification/api-breaks/release.py --packages .artifacts/Nuget/Release/<版本> --generate
```

4. 核对 `.artifacts/api-breaks/` 中的证据，再将摘要写入审核文件并重新运行。

| 证据 | 核对内容 | 审核文件字段 |
| --- | --- | --- |
| `coverage.jsonl`、`comparison.json` | 每条 `CP` 诊断对应一个旧声明和一条规则 | `comparison` |
| `facts.jsonl`、`receipt.json` | 声明、依赖、包资产和源码变化的归类 | `reviewed` |
| `--sources-only` 的输出 | 审核后又改动的源码文件 | `sources` |

摘要变化表示需要重新审核，不能只替换数值。没有破坏性变更的基线保留空的 `rules`，不要省略比较。

## 发布核验

Release 工作流在编译前运行 `--sources-only`，打包时通过 `-VerifyApiBreaks` 重新比较，并将清单与五个包一起记录到发布清单。以 6.4.1 或更早的版本为基线时，仅下载历史运行库和生成器。新增取值包的依赖、资产和声明作为新增项参与审核。候选包必须由当前提交构建，否则核验会报告提交不一致。
