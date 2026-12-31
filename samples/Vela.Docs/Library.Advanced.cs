using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Advanced()
    {
        var label = new Property("Label", "string", "必填", "触发按钮文字，同时为浮层提供可访问名称。");
        var placement = new Property("Placement", "VPlacement", "Bottom", "优先在下方显示。可改为 Top，空间不足时自动翻转。");
        var disabled = new Property("Disabled", "bool", "false", "禁用触发控件。");
        var variant = new Property("Variant", "VVariant", "Outline", "触发按钮外观，取值与 VButton 相同。");
        var members = new Demo("排序与分页", typeof(PagedMembers), "翻到下一页，再点击姓名排序。列表先排序、后切片，切换排序时回到第一页。");
        const string overlay = "使用浏览器原生 Popover API。交互模式下按需加载 floating.js，负责定位、边缘避让与焦点处理。";
        return [
            new("VPopover", "弹出面板", "浮层与反馈", "在触发按钮旁显示项目详情或少量设置，保留页面上下文。", overlay,
                "使用 Enter 或空格打开，Esc 或点击外部关闭。焦点可通过 Tab 离开。面板始终挂载，收起后保留输入。通过 @ref 调用 CloseAsync() 可主动收起并将焦点还给按钮。需要限制背景交互时用 VDialog。",
                [label, placement, variant, disabled, Content, Class],
                new("查看项目详情", typeof(PopoverBasic), "点击项目详情，试试 Esc 关闭和滚动重新定位。"),
                new("面板内修改设置", typeof(PopoverSettings), "切换布局后点击完成。示例用组件引用调用 CloseAsync()。")),
            new("VTooltip", "工具提示", "浮层与反馈", "用简短的补充文字解释按钮或链接的作用。",
                "需要交互模式和支持 Popover API 的浏览器。提示与触发器通过 aria-describedby 关联。",
                "只放一个原生可聚焦元素或渲染单个按钮的组件。悬停或键盘聚焦时显示，移开、失焦或按 Esc 时隐藏。触屏上不能依赖悬停，重要说明应直接可见。提示内需要操作时用 VPopover。",
                [
                    new("Text", "string", "必填", "纯文本说明，不能包含交互内容。"),
                    placement with { Default = "Top", Description = "默认显示在上方，可设 Bottom，空间不足时翻转。" },
                    new("Delay", "int", "300", "悬停延迟毫秒数，零表示立即显示。键盘聚焦不等待。"),
                    Content with { Default = "必填", Description = "单个可聚焦的触发元素。" }, Class
                ],
                new("按钮说明", typeof(TooltipBasic), "悬停保存草稿，或用 Tab 聚焦按钮。"),
                new("图标按钮", typeof(TooltipIcon), "图标单独提供 aria-label，提示出现在下方。")),
            new("VDropdownMenu", "下拉菜单", "浮层与反馈", "把与当前对象有关的命令放入菜单。选择后触发回调并关闭。", overlay,
                "使用 Enter、空格或下方向键打开，向上键从末项开始。上下键循环并跳过禁用项，Home 和 End 跳到首尾。按 Esc 取消。危险外观只表达风险，删除等操作应由应用二次确认。",
                [
                    label, new("Items", "IReadOnlyList<VMenuItem>", "必填", "传入 VMenuItem(Value, Label, Disabled, Danger)。Value 唯一，两个布尔参数默认 false。没有可用项时禁用触发按钮。"),
                    new("OnSelect", "EventCallback<string>", "空", "选中命令后回传 Value。"), placement, variant, disabled, Class
                ],
                new("项目操作", typeof(MenuBasic), "用方向键移动，注意菜单会跳过暂不可用的移动命令。"),
                new("切换排序", typeof(MenuSort), "选择名称升序或降序，回调只接收命令值。")),
            new("VToast", "轻提示", "浮层与反馈", "在视口边缘短暂显示操作结果，不抢走输入焦点。",
                "在交互区域内放置 VToast 并用 @ref 获取引用。无需注册全局服务。建议同一位置只放一个实例。",
                "调用 await toast.ShowAsync(message, tone, duration) 追加通知。tone 默认 Neutral，duration 可覆盖实例时长。鼠标悬停或关闭按钮获得焦点时暂停，离开后重新计时。用 ClearAsync() 清空队列。Danger 使用 alert，其他使用 status。",
                [
                    new("Duration", "int", "4000", "显示时长，单位为毫秒。小于等于零时仅手动关闭。"),
                    new("MaxVisible", "int", "3", "新增时超过上限会移除最早的通知，最小值为 1。"),
                    new("Placement", "VPlacement", "Bottom", "在行末靠下显示，Top 改为靠上。"),
                    new("Label", "string?", "跟随语言（通知）", "通知区域的可访问名称。"), new("CloseLabel", "string?", "跟随语言（关闭通知）", "关闭按钮的可访问名称。"), Class
                ],
                new("操作反馈", typeof(ToastBasic), "点击按钮查看成功或失败反馈。提示在 3 秒后自动关闭。"),
                new("手动清除", typeof(ToastPersistent), "连续添加 3 次，右上方只保留最近 2 条。")),
            new("VCombobox", "组合框", "数据与选择", "从本地列表中过滤并选择一项。搜索显示文字，表单保存选项值。",
                "需要交互模式和 Popover API。过滤和键盘高亮在浏览器内处理。静态 SSR 纯表单建议使用 VSelect。",
                "用 VField 提供标签。输入关键字后按上下键移动，Enter 选中，Esc 或失焦恢复当前选择。输入文本本身不会提交为新值。设置绑定值为 null 可清空。控件使用隐藏字段提交选项值，文本框不重复提交。适合规模有限的本地列表。",
                [
                    new("Items", "IReadOnlyList<VOption>", "必填", "传入 VOption(Value, Label, Disabled)。Value 为唯一字符串，按 Label 匹配，Disabled 默认 false。"),
                    .. Input("string?", "null"), new("Placeholder", "string?", "跟随语言（搜索或选择）", "无选中项时的输入提示。"),
                    new("EmptyText", "string?", "跟随语言（没有匹配项）", "没有结果时的说明。"), disabled
                ],
                new("搜索并选择", typeof(ComboBasic), "输入“广”并按回车，查看绑定的区域代码。北京是禁用项。"),
                new("表单验证", typeof(ComboForm), "先提交空表单，再输入 Wells，选择 Sadie Wells 并分配任务。")),
            new("VTable", "表格", "数据与选择", "用强类型行模板呈现列表，保留原生表头和单元格语义。", Native,
                "Header 中写 th，RowTemplate 中写 th 或 td，组件负责生成 tr。表格容器支持横向滚动。行键须唯一、稳定。排序和分页由调用方控制，空数据使用空集合。设置 VirtualHeight 后使用固定高度窗口，交互时按需渲染，静态 SSR 仅输出首批行。建议传数组或列表。",
                [
                    new("TItem", "泛型参数", "自动推断", "对应一行的数据类型。"), new("Items", "IEnumerable<TItem>", "必填", "当前要渲染的行集合。"),
                    new("Caption", "string", "必填", "供辅助技术读取的表格标题。"),
                    new("WindowProvider","ItemsProviderDelegate<TItem>?","空","远程虚拟窗口，配合空 Items 和 VirtualHeight。按 StartIndex、Count 取数，静态 SSR 显示空内容。"),
                    new("VirtualHeight", "int?", "空", "虚拟窗口高度，单位为像素，至少容纳一行。"),
                    new("RowHeight", "int", "48", "虚拟行的像素高度，应能容纳最高手动模板。"),
                    new("ColumnCount", "int", "必填", "正整数，空状态横跨的列数。"),
                    new("Header", "RenderFragment", "必填", "单行表头模板，建议为列标题设置 scope=col。"),
                    new("RowTemplate", "RenderFragment<TItem>", "必填", "通过 Context 访问当前行。"),
                    new("RowKey", "Func<TItem, object>?", "空", "用于跟踪行身份的唯一键。"),
                    new("EmptyContent", "RenderFragment?", "暂无数据", "列表为空时替换提示。"),
                    new("Striped", "bool", "false", "交替行底色。"), new("Dense", "bool", "false", "缩小单元格内边距。"), Class
                ],
                new("项目状态", typeof(TableBasic), "在行模板内组合 VBadge，显示不同项目状态。"),
                new("空状态与密度", typeof(TableEmpty), "关闭仅看未完成任务，查看紧凑的条纹表格。"), members,
                new("固定行高窗口", typeof(TableWindow), "滚动查看 2,000 条请求。表头固定，浏览器只挂载可见行及邻近行。"),
                new("远程窗口", typeof(TableRemote), "按需读取 5,000 行。通过请求附带的取消令牌终止旧操作。")),
            new("VPagination", "分页", "数据与选择", "根据记录总数显示页码，应用决定如何切片或请求下一页数据。",
                "翻页回调需要交互模式。静态站点跳转请使用真实分页链接。",
                "使用 @bind-Page 保存页码。客户端先排序后切片，服务端可处理 PageChanged 重新查询。页码从 1 开始，筛选或改变每页数量后由调用方重置。记录数为零时禁用翻页。窄容器只展示上页、当前进度与下页。",
                [
                    new("TotalItems", "int", "必填", "完整记录数，不能为负数。"), new("PageSize", "int", "10", "每页记录数，必须大于零。"),
                    new("Page", "int", "1", "当前页，越界时限制显示范围，不自动改写外部变量。"),
                    new("PageChanged", "EventCallback<int>", "空", "请求切换时返回新页码，由调用方更新 Page。"),
                    Size, disabled with { Description = "禁用所有分页按钮。" },
                    new("Label", "string?", "跟随语言（分页）", "导航区域名称，同页使用多组时应区分。"),
                    new("PreviousLabel", "string?", "跟随语言（上一页）", "向前翻页按钮名称。"),
                    new("NextLabel", "string?", "跟随语言（下一页）", "向后翻页按钮名称。"), Class
                ],
                new("长列表导航", typeof(PaginationBasic), "只呈现首尾和相邻页码，点击页码或箭头更改当前页。"), members)
        ];
    }
}
