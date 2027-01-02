using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Workspace() => [
        new("VSidebar", "侧边栏", "导航", "为工作区提供可折叠的导航和辅助信息区。", "需要交互模式。静态 SSR 可呈现初始内容。",
                "通过 Items 生成路由导航，折叠保留图标。插槽内使用 VNavigationMenu 时开启 IconRail。普通内容默认折叠隐藏并保留状态。可通过 @bind-Open 与外部按钮同步。",
                [
                    new("Title", "string", "必填", "侧栏标题。"),
                    new("Items", "IReadOnlyList<VLink>?", "空", "生成纵向菜单并自动启用图标栏。"),
                    new("Current", "string?", "当前地址", "手动指定 Items 的当前项。"),
                    new("IconRail", "bool", "false", "插槽模式下将折叠状态传给菜单，保持内容可见。"),
                    new("Open", "bool?", "空", "省略时默认展开，由组件管理。"),
                    new("OpenChanged", "EventCallback<bool?>", "空", "绑定 bool? 接收展开状态。"),
                    Content,
                    new("Footer", "RenderFragment?", "空", "导航下方的辅助内容。"),
                    Class
                ],
                new("工作区导航", typeof(SidebarBasic), "点击标题折叠或展开导航。"),
                new("父组件控制", typeof(SidebarBound), "外部按钮和侧栏标题共享状态。")),
        new("VMenubar", "菜单栏", "导航", "将多组下拉命令组合为一行工具栏。", "需要交互模式。静态 SSR 可呈现初始内容。",
                "采用工具栏与菜单按钮语义。左右方向键切换菜单按钮，上下键打开菜单，Esc 返回按钮。所有组使用唯一命令值。",
                [
                    new("Label", "string", "必填", "提供可访问名称。"),
                    new("Menus", "IReadOnlyList<VMenu>", "必填", "每组为 VMenu(Label, Items)，Items 使用 VMenuItem。"),
                    new("OnSelect", "EventCallback<string>", "空", "接收所选命令值。"),
                    Class
                ],
                new("编辑器菜单", typeof(MenubarBasic), "聚焦文件后按右键，再按下键。"),
                new("危险命令", typeof(MenubarDanger), "危险操作单独标色，示例仅显示选择结果。")),
        new("VContextMenu", "右键菜单", "浮层与反馈", "为指定对象提供就地操作。", "需要交互模式。静态 SSR 可呈现初始内容。",
                "仅拦截触发按钮的右键。也支持 Shift+F10、普通点击或触屏轻触。使用方向键选择，Esc 关闭。ChildContent 放非交互内容。",
                [
                    new("Label", "string", "必填", "提供可访问名称。"),
                    new("Items", "IReadOnlyList<VMenuItem>", "必填", "菜单项，值须唯一。"),
                    new("OnSelect", "EventCallback<string>", "空", "选择可用项后触发。"),
                    Content,
                    Class
                ],
                new("文件操作", typeof(ContextMenuBasic), "在文件名上点右键，或者用键盘打开菜单。"),
                new("权限与状态", typeof(ContextMenuDisabled), "重命名不可用，键盘会直接跳到查看。")),
        new("VResizable", "可调整面板", "布局与内容", "拖动分隔条，改变两个面板的相对大小。", "需要交互模式。静态 SSR 可呈现初始内容。",
                "聚焦分隔条后可用方向键按 1% 调整，Home 和 End 到达 10% 与 90%。纵向布局应为容器指定高度。以百分比绑定，父级决定是否持久化。",
                [
                    new("Label", "string", "必填", "提供可访问名称。"),
                    new("First", "RenderFragment?", "必填", "起始面板。"),
                    new("Second", "RenderFragment?", "必填", "结束面板。"),
                    new("Vertical", "bool", "false", "上下排列。"),
                    new("Value", "int?", "空", "起始面板百分比，默认 50。"),
                    new("ValueChanged", "EventCallback<int?>", "空", "拖动结束或键盘调整后通知。"),
                    Class
                ],
                new("左右分栏", typeof(ResizableBasic), "拖动中央分隔条，观察宽度比例。"),
                new("上下分栏", typeof(ResizableVertical), "使用上、下方向键改变高度。")),
        new("VTypography", "排版", "布局与内容", "为富文本片段统一标题、段落、引用和列表间距。", Native,
                "在内部使用语义化 HTML，自行选择符合当前文档层级的标题。只在容器内应用样式，Compact 可用于帮助信息或侧栏。",
                [
                    new("Compact", "bool", "false", "缩小字体和段落间距。"),
                    Content,
                    Class
                ],
                new("正文与引用", typeof(TypographyBasic), "组合原生标题、段落和引用。"),
                new("紧凑列表", typeof(TypographyCompact), "在侧栏里标注配置项。")),
        new("VChart", "图表", "数据与选择", "用条形图、折线图、面积图、环形图和柱线组合图展示趋势与构成。", "静态 SSR 输出 SVG 和可读数值。选中数据点和触发 OnSelect 回调需要交互模式。",
                "数据按传入顺序绘制，数值必须非负。折线与面积图可增加一组同单位对比数据，组合图用柱表示主系列，线表示对比系列。两个系列的标签与顺序必须一致。Max 只限制绘图高度，原始值可以通过查看数据读取。环形图以总和为分母，所有值均为零时显示空环。折线图、面积图和组合图在鼠标悬停或键盘聚焦时显示提示。点击选中数据点后，移开鼠标即收起提示，选中状态保留。点击或按 Enter 可切换选中状态，按 Esc 取消选择。用 --vela-chart-1 至 --vela-chart-6 调整配色，--vela-chart-height 调整趋势图高度。密集数据请先按周期聚合。",
                [
                    new("Title", "string", "必填", "图表标题。"),
                    new("Kind", "VChartKind", "Bar", "Bar、Line、Area、Donut 或 Combo。"),
                    new("Comparison", "IReadOnlyList<VDataPoint>?", "空", "Combo 必填，Line 和 Area 可选。"),
                    new("SeriesName", "string?", "标题", "主系列图例。"),
                    new("ComparisonName", "string?", "跟随语言", "对比系列图例。"),
                    new("OnSelect", "EventCallback<VDataPoint>", "空", "选中数据点或扇区时传回主系列数据点。Bar 只读。"),
                    new("Items", "IReadOnlyList<VDataPoint>", "必填", "每项为 VDataPoint(Label, Value)。"),
                    new("Unit", "string?", "空", "数字后缀。"),
                    new("Max", "decimal?", "空", "固定正数上限，环形图不可用。"),
                    new("EmptyContent", "RenderFragment?", "空", "空数据占位。"),
                    Class
                ],
                new("按最大值缩放", typeof(ChartBasic), "比较不同来源的访问量。"),
                new("统一百分比", typeof(ChartMax), "以 100 为上限，保留小数。"),
                new("双系列折线图", typeof(ChartLine), "比较本周和上周，按 Tab 逐点查看。"),
                new("面积图与点选", typeof(ChartArea), "点击一个时刻，记录最近查看的负载。"),
                new("环形图", typeof(ChartDonut), "悬停扇区或聚焦图例，查看来源占比。"),
                new("柱线组合图", typeof(ChartCombo), "比较实际订单量与目标。展开查看数据核对每个月的数值。")),
        new("VMarker", "对话标记", "对话", "在会话中插入时间分隔、状态或系统通知。", Native,
                "普通标记不触发读屏播报。需要实时提示时将更新放入持续挂载的 role=status 区域。",
                [
                    new("Line", "bool", "true", "显示两侧分隔线。"),
                    Content,
                    Class
                ],
                new("日期分隔", typeof(MarkerBasic), "通过文字区分不同日期的消息。"),
                new("系统事件", typeof(MarkerStatus), "关闭分隔线，用图标和文字说明状态。")),
        new("VTrace", "执行记录", "对话", "用可折叠时间线展示工具调用、文件变更和公开的执行结果。", Native,
                "Steps 按发生顺序提供。每一步可以单独展开。只展示应用授权公开的事件摘要，避免放入凭据或请求原文。",
                [
                    new("Title", "string", "必填", "任务标题。"),
                    new("Steps", "IReadOnlyList<VSection>", "必填", "每步为 VSection(Title, Text)。"),
                    new("Running", "bool", "false", "显示进行中状态。"),
                    Content,
                    Class
                ],
                new("构建过程", typeof(TraceBasic), "展开步骤查看输出摘要。"),
                new("长任务", typeof(TraceRunning), "组件仅展示传入的任务状态。")),
        new("VMessageScroller", "消息滚动", "对话", "在会话底部跟随新增消息，向上阅读时保留浏览位置。", "静态 SSR 支持原生滚动。自动跟随与返回末尾需要交互模式。",
                "内容增长时只在原先靠近底部的情况下跟随。向上滚动后可点击按钮返回末尾。适合追加记录或逐字更新，长历史的分页与虚拟化由宿主负责。",
                [
                    new("Label", "string", "必填", "提供可访问名称。"),
                    new("MaxHeight", "int", "300", "最大高度，单位为像素。"),
                    new("JumpText", "string?", "跟随语言（回到最新）", "跳转按钮文字。"),
                    Content,
                    Class
                ],
                new("追加消息", typeof(MessageScrollerBasic), "向上滚动再追加消息，点击回到最新恢复跟随。"),
                new("阅读历史", typeof(MessageScrollerHistory), "滚动容器可通过键盘聚焦。")),
        new("VQuestionnaire", "分步问卷", "对话", "把多个问题组织为可回退的步骤，复用现有表单控件。", "需要交互模式。静态 SSR 可呈现初始内容。",
                "使用 Steps 传问题，模板中的 context 是从零开始的索引。答案由父级保存，CanAdvance 用于必填判断，选填步骤可保留空答案。OnFinish 负责提交，外层用 @key 重置问卷。",
                [
                    new("Steps", "IReadOnlyList<string>", "必填", "按顺序列出每步问题。"),
                    new("ChildContent", "RenderFragment<int>", "必填", "按索引提供问题内容。"),
                    new("CanAdvance", "bool", "true", "允许进入下一步或提交。"),
                    new("OnFinish", "EventCallback", "空", "最后一步提交回调，等待期间禁用导航。"),
                    new("ProgressLabel", "string?", "跟随语言（问卷进度）", "进度条名称。"),
                    new("BackText", "string?", "跟随语言（上一步）", "返回文字。"),
                    new("NextText", "string?", "跟随语言（下一步）", "前进文字。"),
                    new("FinishText", "string?", "跟随语言（完成）", "提交文字。"),
                    Class
                ],
                new("选择与补充说明", typeof(QuestionnaireBasic), "先选一项再继续。回退时保留输入，第二题可以留空。"),
                new("多选需求", typeof(QuestionnaireMulti), "至少选择一项才允许提交。"))
    ];
}
