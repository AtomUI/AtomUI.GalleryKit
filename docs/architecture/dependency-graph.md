# 依赖关系与同进程隔离

[架构设计](overview.md)定义职责。本页规定使用方可加载的程序集，以及源码生成器在哪一个工程执行。

## 目标依赖图

实线从使用方指向运行时依赖，虚线指向仅在编译时使用的工具。图中省略字体和测试。每种启用的设计语言 L 分别匹配取值包。

```mermaid
flowchart TD
    D["Desktop / Browser 产品内容"] --> DK["GalleryKit.Desktop"]
    D -.-> DG["GalleryKit.Desktop.Generator"]
    D --> T["GalleryKit.Desktop.Themes.L"]
    T --> DK
    T --> DL["AtomUI.DesignLanguages.L"]
    T --> DT["AtomUI.Desktop.Controls.Themes.L"]
    DK --> DC["AtomUI.Desktop.Controls"]
    DK --> DE["ReactiveUI.Avalonia、AvaloniaEdit 与 TextMate"]
    W["Mobile 桌面工作台外壳"] --> DK
    W --> S["移动产品 Showcase"]
    H["iOS / Android 宿主"] --> S
    S --> MK["GalleryKit.Mobile"]
    S -.-> MG["GalleryKit.Mobile.Generator"]
    MK --> MC["AtomUI.Mobile.Controls"]
    DC --> C["AtomUI.Controls"]
    MC --> C
    DK -.-> AG["AtomUI.Generator"]
    MK -.-> AG
```

图中移动端路径是目标结构。已有移动产品中的 Showcase 仍引用桌面基础库。即使宿主在启动时跳过桌面注册，依赖仍可能随包还原和发布。只有核对依赖图与最终产物后，才能判定移动端已完成隔离。移动运行库只使用 Mobile 的公开界面根能力。产品经 `InternalsVisibleTo` 访问的内部类型不能成为工具包的依赖。

## 依赖准入

| 发起方 | 允许 | 禁止 |
| --- | --- | --- |
| Desktop 运行库 | 桌面控件、ReactiveUI、只读代码查看器及所需语法库 | 产品 Gallery、具体示例、Mobile 运行库、设计语言和取值包 |
| Desktop 取值包 | 同版 Desktop、对应的设计语言和桌面控件取值包、编译时的 AtomUI.Generator | 其他语言的取值包、产品代码及相邻仓库源码 |
| Mobile 运行库 | 直接依赖兼容列表内的 Mobile Controls，由它传递 Mobile Core、共享控件与 Avalonia。只使用公开 API | Desktop 控件、`AtomUI.GalleryKit.Desktop`、ReactiveUI、AvaloniaEdit、TextMate、指定设计语言及其取值包 |
| 两个专用生成器 | Roslyn、编译器可见的选项与产品声明的输入 | 在编译器进程加载 UI 运行库、执行示例工厂、依赖对端生成器 |
| 产品宿主 | 对应运行库、设计语言、产品取值包、图标和字体 | 向工具包反向注入产品程序集引用或固定源码路径 |

产品仓通过包消费 GalleryKit。GalleryKit 内部的库级测试可以引用被测工程。Desktop 源码目录由产品内容工程生成，只有平台启动代码的宿主无需再次对同一份示例运行生成器。

## 桌面工作台如何显示手机示例

桌面窗口的侧栏、标题栏和编辑器属于 Desktop。模拟器中的目录、导航和卡片归 Mobile，使用移动形态的界面根。工作台构造这两个环境，向移动界面根提供模拟的安全区、视口和返回输入。

| 跨端动作 | 数据方向 | 状态所有者 |
| --- | --- | --- |
| 工作台检查当前页面 | 移动目录向工作台提供当前条目与变更通知 | 移动导航栈 |
| 在检查面板点选部件 | 工作台向移动高亮器提交部件标识 | 移动页面管理当前对象和描边 |
| 在桌面阅读移动源码 | 工作台适配器读取移动片段，转换为桌面查看器输入 | 移动目录持有只读文本，桌面查看器拥有编辑器状态 |
| 关闭模拟器 | 工作台解除事件与适配器，移动界面根释放页面状态 | 两侧分别释放自己创建的对象 |

对端可观察的是条目、部件标识和代码片段。桌面控件实例、ReactiveUI 类型、编辑器对象不能进入 Mobile 的公开签名。适配器随工作台交付，不出现在手机发布资产中。

设备模拟器负责机型外壳、模拟触控与键盘、显式界面根声明和模拟能力源，属于产品工作台，不进入任一 GalleryKit 包。它通过 Mobile 公开的界面根声明为设备视图提供能力。

## 同进程的隔离条件

- 两端使用独立的 Builder 入口、配置访问器、控件类型和注册 ID。分别读取自己的配置，关闭一个界面根不会清除另一个根的状态。
- XAML 前缀、Token 键、语言资源种类和嵌入资源标识分别归属各自模块。Desktop 的主题切换可以通过应用既定主题服务传播，模板解析仍遵循当前界面根的形态。
- 两个生成器使用独立的输出命名空间、生成文件名与构建输入。共用一个产品程序集时，同一类声明不能被两边同时发射。
- 移动运行库测试不引用桌面包。同进程共存由工作台一侧验证，避免测试依赖掩盖移动端误引入的程序集。

具体名称见[包与命名契约](package-contracts.md)，检查方法见[架构验证](verification.md)。
