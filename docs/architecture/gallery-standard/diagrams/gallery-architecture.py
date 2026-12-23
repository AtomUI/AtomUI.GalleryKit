"""Regenerate the adjacent SVG with atomui-architecture-diagram/scripts on PYTHONPATH."""

from pathlib import Path

from archdiagram import Diagram, measure


TITLE = "AtomUI 生态 Gallery 架构"
QUESTION = "桌面与浏览器产品如何通过 GalleryKit 从选择组件走到查看示例源码？"

INPUTS = (
    ("folder", "产品内容工程", "声明产品与页面", ["品牌与翻译", "路由与工厂"]),
    ("window", "平台宿主", "创建应用与界面根", ["桌面主窗体", "浏览器单视图"]),
)
RUNTIME = (
    ("flow", "组织导航", "校验目录与页面映射", ["分组", "路由", "选中项"]),
    ("grid", "编排示例", "按可用宽度分配空间", ["并排", "整行", "专注目录"]),
    ("play", "运行示例", "按需创建实际控件", ["延迟加载", "原实例放大"]),
    ("code", "展示源码", "按原卡片身份查询", ["只读片段", "复制与搜索"]),
)
PROVIDERS = (
    ("layers", "AtomUI 控件", "提供布局与运行环境", ["自适应分栏", "主题与语言"]),
    ("database", "产品源码提供器", "读取产品内的静态目录", ["编译期提取", "显式提供"]),
)
STEPS = (
    ("search", "选择组件", "按页面键定位目标"),
    ("window", "打开页面", "由产品工厂创建视图"),
    ("play", "操作示例", "保留选中用法与输入"),
    ("doc", "阅读源码", "显示匹配的代码片段"),
)


def render():
    margin, padding, gap, channel = 68, 32, 24, 168
    rows = INPUTS + RUNTIME + PROVIDERS
    cell = max(344, int(max(122 + max(measure(t, 28, True), measure(s, 19))
                            for _, t, s, _ in rows)) + 8)
    middle = 2 * (cell + padding) + gap
    inner = 2 * (cell + channel) + middle
    right = margin + inner - cell
    top, height = 276, 158
    row = height + gap
    bottom = top + row + height
    step_y, step_h = bottom + 188, 198
    d = Diagram(TITLE, QUESTION, width=inner + 2 * margin, height=step_y + step_h + 80)
    d.header(TITLE, [("桌面与浏览器", "blue"), ("产品配置", "purple"), ("按需创建", "red")])
    d.label(margin, top - 34, "产品侧")
    d.label(right, top - 34, "依赖与数据源")
    zone = d.container(margin + cell + channel, top - 92, middle, 2 * height + gap + 176,
                       label="GalleryKit Desktop  ·  共用展示能力")

    def node(x, y, item, color, parent=None):
        glyph, title, text, pills = item
        return d.node(x, y, cell, height, glyph, color, title, [(p, color) for p in pills],
                      sub=text, pill_size=17, title_size=28, owner=parent)

    for i, item in enumerate(RUNTIME):
        node(zone.x + padding + (i % 2) * (cell + gap), top + (i // 2) * row, item, "red", zone)
    d.note(zone.x + padding, bottom + 52, "产品保留品牌、业务数据和示例实现，宿主负责启动与发布。", owner=zone)
    for i in range(2):
        y = top + i * row
        left_box = node(margin, y, INPUTS[i], "purple")
        right_box = node(right, y, PROVIDERS[i], "blue")
        d.connect(left_box, zone, "purple", "dashed", label=("登记内容", "装配工作区")[i])
        d.connect(zone, right_box, "blue", "solid", label=("复用控件", "查询片段")[i])

    d.label(margin, step_y - 34, "一次示例源码查询")
    spacing = 152
    width = (inner - spacing * 3) / 4
    previous = None
    for i, (glyph, title, text) in enumerate(STEPS):
        box = d.step(margin + i * (width + spacing), step_y, width, step_h, i + 1,
                     glyph, "green" if i == 3 else "blue", title, line=text)
        if previous:
            d.connect(previous, box, "blue", "solid", label=("导航", "选择用法", "查看源码")[i - 1])
        previous = box

    d.save(Path(__file__).with_suffix(".svg"))


if __name__ == "__main__":
    render()
