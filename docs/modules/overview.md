# GalleryKit 模块

按平台和运行阶段划分模块。运行库提供应用可调用的类型，生成器在产品编译时把示例源码转成可查的目录。项目名称与交付形态分开管理，生成器有独立工程不代表一定有独立的公开 NuGet 包。

| 模块 | 主要职责 | 设计依据与状态 |
| --- | --- | --- |
| [AtomUI.GalleryKit.Desktop](desktop/overview.md) | 桌面与 Browser 共用的配置、导航、Shell、卡片、源码抽屉、部件预览 | [运行库工程](../../src/AtomUI.GalleryKit.Desktop/AtomUI.GalleryKit.Desktop.csproj) |
| [AtomUI.GalleryKit.Desktop.Themes](desktop/theming-and-localization.md) | 按设计语言编译控件 Token 取值规则 | AntDesign、PrimeNG、Shadcn 三个包 |
| [AtomUI.GalleryKit.Desktop.Generator](desktop-generator/overview.md) | 从 AXAML 卡片和相关 C# 成员生成片段 | [生成器工程](../../src/AtomUI.GalleryKit.Desktop.Generator/AtomUI.GalleryKit.Desktop.Generator.csproj) |
| [AtomUI.GalleryKit.Mobile](mobile/overview.md) | 移动目录、触控导航、全屏示例、详情与可选工具 | 预实现设计 |
| [AtomUI.GalleryKit.Mobile.Generator](mobile-generator/overview.md) | 从场景工厂定位入口，生成场景和完整文件两种视图 | 预实现设计 |

## 按问题定位

| 问题 | 维护位置 |
| --- | --- |
| 一个页面出现在导航里，却无法打开 | [配置与路由](desktop/configuration-and-routing.md) |
| 卡片进入视口后什么时候构造内容 | [桌面示例展示](desktop/showcase.md) |
| 生成的代码片段和实际选中卡片不一致 | [桌面源码查询](desktop/source-code.md)与[桌面切分规则](desktop-generator/extraction.md) |
| 点击手机返回后关闭了错误的页面 | [移动导航与界面根](mobile/navigation.md) |
| 同一个方法对应多张移动示例卡片 | [移动场景切分与诊断](mobile-generator/extraction.md) |
| 两种工具包能否在同一进程内使用 | [跨模块依赖](../architecture/dependency-graph.md) |

模块内部专题由对应首页索引。跨模块约束及验证范围见[架构设计](../architecture/overview.md)。
