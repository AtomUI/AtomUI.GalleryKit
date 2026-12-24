# Changelog 与 API 变动

本仓沿用 AtomUI 的做法。每个版本由以下文件共同说明，内容以已发布的包和当前源码为准。

| 文件 | 内容 |
| --- | --- |
| [CHANGELOG.md](../../CHANGELOG.md)、[CHANGELOG.zh-CN.md](../../CHANGELOG.zh-CN.md) | 用户能感知的变化，也是 GitHub Release 的说明 |
| `docs/releases/<版本>-api-changes.md`、`.zh-CN.md` | 破坏性变更的影响、迁移步骤和示例 |
| `docs/releases/<版本>-api-breaks.json` | 供升级工具读取的机器清单，由[核验工具](../../scripts/verification/api-breaks/README.md)生成 |
| [版本发布记录](../releases/overview.md) | 各版本的指南与清单入口 |

## Changelog

1. 版本使用 `## <版本>`，下一行写 `` `YYYY-MM-DD` ``，新版本在前。两份文件的版本、日期、条目和含义保持一致。
2. 有破坏性变更时，`Breaking Changes` 作为第一组，中文版也保留这个英文组名。每条说明需要的迁移操作，并链接到指南中的对应章节。
3. 其余条目按控件或模块分组，使用两级列表，不使用 Added、Changed、Fixed 等固定分类。
4. 只写用户能感知的结果，不写重构、测试、内部类型和实现过程。英文使用祈使句现在时。
5. 属性、API、包名和代码使用反引号，作为分组名的控件和模块名不加。

## 破坏性变更审计

任何让消费方在升级后需要修改代码、配置、资源或部署方式的变化都是破坏性变更，包括 C# API、MSBuild 属性与诊断、包依赖和布局、SDK 要求，以及令牌、资源键、默认值和模板约定。签名未变不能证明没有破坏。

1. 列出上一个已发布版本之后所有带 `!` 或 `BREAKING CHANGE` 的提交，逐条给出结论。
2. 以 nuget.org 上的旧包为基线比较公开声明、依赖和包资产，再审核源码中的行为、默认值和资源。
3. 判定为非破坏性时同样需要证据。
4. 在发布提交之前，向维护者报告结论表，列为 `候选项 | 是否破坏性 | 证据`。

只要存在破坏性变更，就需要中英文迁移指南、Changelog 链接和版本索引。每个 `Breaking Changes` 条目对应指南中的一节，每条清单规则在两份指南中各有一个同名锚点，例如 `<a id="token-keys"></a>`。

## API 变动清单

[审核文件](../../scripts/verification/api-breaks/reviews)记录基线提交、规则和已审核证据的摘要。源码、依赖或公开声明在审核后又有改动时，发布会停止。只在看过对应改动后更新摘要，不在 CI 中自动接受。操作步骤见[工具说明](../../scripts/verification/api-breaks/README.md)。

```sh
python scripts/verification/api-breaks/release.py --sources-only
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyApiBreaks
```
