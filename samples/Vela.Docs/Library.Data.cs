using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Data()
    {
        const string group = "高级数据";
        var error = new Property("OnError", "EventCallback<Exception>", "空", "异步读取失败时通知宿主。界面只显示重试按钮，取消请求不会报错。");
        var explorer = new Demo("组合示例 · 发布记录", typeof(ReleaseExplorer),
            "选一个项目或更改日期，勾选多个批次后滚动查看部署日志。切换筛选条件会清空选择并回到第一页。");
        return [
            new("VDataGrid", "数据表格", group, "搜索、多列排序、列管理、跨页选择与 CSV 导出，支持远程分页和虚拟滚动。",
                "静态 SSR 下本地数据与远程分页可显示首屏，远程虚拟窗口等交互启动后加载。搜索、排序、勾选和翻页需要交互模式。表头使用原生按钮和 aria-sort。",
                "Items、ItemsProvider、WindowProvider 三选一。VGridColumn 依次接收 Key、Title、Value、Sortable 和 Searchable，后两项默认开启。排序列应返回同一种可比较类型，保留数值类型以免按文字排序。本地先筛选，再排序，最后分页。远程分页模式把 Page（从 1 开始）、PageSize、Search、SortKey 和 Descending 传给宿主，搜索等待 200 毫秒并取消旧请求。宿主应按已知列映射排序、保持顺序稳定，并返回当前页和筛选后总数。通过 @ref 调用 RefreshAsync() 重新读取，记录减少时自动回退到有效页。列的 Width 初始值可用对象初始化器指定。开启列宽调整后拖动表头右边缘，或聚焦滑块用方向键、Home 和 End 调整。本地虚拟窗口取代分页，全选作用于全部筛选结果。远程窗口接收从零开始的 StartIndex、Count、Search 与 Sorts，先筛选和稳定排序，再截取窗口并返回总数。远程窗口仅允许逐行勾选。多列排序按点击次序排列，同列第三次点击移除排序。隐藏列会清除该列排序，仍参与本地搜索。导出仅包含可见列原始值，远程窗口的全量导出由应用处理。编辑需同时传入 EditTemplate、CreateDraft 和 SaveAsync，草稿中的嵌套对象也应复制，行键保持不变。宿主保存成功后更新本地集合或远程数据源并返回 null，组件重新读取。取消或保存失败不会自动写回原行。",
                [
                    new("Caption", "string", "必填", "表格的可访问名称。"),
                    new("Columns", "IReadOnlyList<VGridColumn<TItem>>", "必填", "非空的列定义列表，列键唯一。"),
                    new("RowKey", "Func<TItem, string>", "必填", "记录的稳定唯一标识，也用于跨页选择。"),
                    new("Items", "IReadOnlyList<TItem>?", "空", "完整的本地集合，组件不修改原顺序。"),
                    new("ItemsProvider", "Func<VGridQuery, CancellationToken, Task<VGridResult<TItem>>>?", "空", "返回 VGridResult(Items, TotalCount)，不再二次切片。"),
                    new("WindowProvider", "Func<VGridWindow, CancellationToken, Task<VGridResult<TItem>>>?", "空", "设置 VirtualHeight 后按窗口加载，静态 SSR 不请求。"),
                    new("MultiSort","bool","false","开启组合排序。远程请求按 Sorts 依次排序，SortKey 和 Descending 保留第一列。"),
                    new("ColumnPicker","bool","false","显示列选择面板，至少保留一列。"),
                    new("Exportable","bool","false","本地导出全部匹配记录，远程分页只导出当前页。不能与 WindowProvider 同用。"),
                    new("ExportName","string","data.csv","下载文件名。"),
                    new("PageSize", "int", "10", "每页数量，至少 1。"),
                    new("FreezeFirstColumn", "bool", "false", "横向滚动时固定首个数据列，按容器书写方向定位。"),
                    new("Resizable", "bool", "false", "允许拖动和键盘调宽。VGridColumn.Width 为 96–640 像素，未指定时为 160。宽度按列键保留在当前实例。"),
                    new("VirtualHeight", "int?", "空", "表格滚动区域的高度，单位为像素。不能与 ItemsProvider 同用。"),
                    new("RowHeight", "int", "48", "虚拟列表行高，单位为像素，模板内容应等高。"),
                    new("EditTemplate", "RenderFragment<TItem>?", "空", "编辑弹窗内的字段模板，接收独立草稿，内置数据注解校验。"),
                    new("CreateDraft", "Func<TItem, TItem>?", "空", "返回可编辑的副本。"),
                    new("SaveAsync", "Func<TItem, CancellationToken, Task<string?>>?", "空", "返回 null 表示成功，返回错误信息则保留草稿。组件卸载时取消。"),
                    new("Searchable", "bool", "true", "显示搜索框。更改搜索条件后回到第一页。"),
                    new("SearchLabel", "string?", "跟随语言（搜索记录）", "搜索提示与可访问名称的一部分。"),
                    new("Dense", "bool", "false", "缩小单元格留白。"),
                    new("SelectedKeys", "string[]?", "空", "使用 @bind-SelectedKeys 并初始化为空数组启用多选。表头仅切换本页。"),
                    new("SelectedKeysChanged", "EventCallback<string[]>", "空", "返回包含其他页和筛选外记录的已选键。删除记录后由宿主清理对应键。"),
                    new("CellTemplate", "RenderFragment<VGridCell<TItem>>?", "空", "可读取 Item、Column、Value，模板只渲染单元格内部。"),
                    new("EmptyContent", "RenderFragment?", "空", "无匹配行时的提示。"),
                    error with { Description = "加载、保存或导出异常时通知宿主，取消请求不会报错。保存错误保留草稿。" }, Class
                ],
                new("本地排序与筛选", typeof(GridBasic), "先翻页，再点任务数按数值排序。输入“Sadie Wells”筛选负责人，删除搜索词恢复全部项目。"),
                new("跨页多选与单元格模板", typeof(GridSelection), "勾选本页后翻页追加选择。状态列使用 VBadge，筛选时保留已选批次。"),
                new("远程分页与失败重试", typeof(GridRemote), "在内存中模拟 120 条任务的请求延迟。点击模拟加载失败，再用表格内的重新加载恢复。"), explorer,
                new("固定列与虚拟滚动", typeof(GridWindow), "拖动列分隔线，横向滚动观察首列，再滚动到第 10,000 行。"),
                new("编辑与校验", typeof(GridEdit), "把 Atlas 改成 Orion 触发重名错误，取消或换一个名称保存。"),
                new("组合排序与导出", typeof(GridOperations), "依次点团队、任务量，隐藏项目名再导出 CSV。"),
                new("远程虚拟滚动", typeof(GridStream), "模拟 10 万行数据源。滚动到底、查找流水号、模拟失败后重新加载。")),
            new("VTreeView", "树形视图", group, "用可展开的层级节点浏览文件、组织和分类，分别维护焦点、单选值与展开状态。",
                "静态 SSR 展示初始可见分支。切换节点、回调和键盘导航需要交互模式。",
                "VTreeNode(Key, Label, Children, Disabled) 使用整棵树内唯一的非空字符串键，Children 和 Disabled 可省略。点击箭头展开，点击名称选择。上下键移动，右键展开或进入子项，左键收起或返回上级，Home 和 End 跳到首尾，Enter 或空格选择。禁用节点及其分支不可操作。收起分支不清除已有选择。",
                [
                    new("Label", "string", "必填", "树的可访问名称。"),
                    new("Items", "IReadOnlyList<VTreeNode>", "必填", "根节点集合，只渲染展开的路径。"),
                    new("Value", "string?", "空", "选中节点键。省略时可在组件内选择。"),
                    new("ValueChanged", "EventCallback<string?>", "空", "配合 @bind-Value 同步选择。"),
                    new("ExpandedKeys", "string[]?", "空", "展开的分支键。省略时由组件管理，传入时用双向绑定保持同步。"),
                    new("ExpandedKeysChanged", "EventCallback<string[]>", "空", "展开或折叠后返回键数组。"),
                    new("NodeTemplate", "RenderFragment<VTreeNode>?", "空", "自定义节点正文，避免嵌套按钮或其它焦点控件。"),
                    new("EmptyContent", "RenderFragment?", "空", "无根节点时的替代内容。"), Class
                ],
                new("项目文件树", typeof(TreeBasic), "用 Tab 进入文件树，展开 Pages 并选中文件。灰色的 bin 不可选。"),
                new("外部展开与自定义内容", typeof(TreeBound), "使用外部按钮控制展开状态，在分组名称右侧显示人数。"), explorer),
            new("VVirtualList", "虚拟滚动", group, "使用固定高度的可视窗口浏览大列表，只渲染屏幕附近的行。",
                "基于 Blazor Virtualize。静态 SSR 仅呈现本地首屏或远程加载提示。交互渲染接管后，根据滚动位置按需请求和渲染。",
                "Items 与 ItemsProvider 二选一。ItemSize 是每行完整高度，内容应保持等高，避免行外边距和多行溢出。容器可用 Tab 聚焦后按 PageDown、Home 或 End。远程请求从零开始，使用 StartIndex 和 Count 截取数据，传递 CancellationToken，返回 ItemsProviderResult(当前窗口, 总记录数)。外部数据变化时通过 @ref 调用 RefreshAsync() 刷新当前窗口。示例的远程模式使用模拟延迟。",
                [
                    new("Label", "string", "必填", "滚动区域的可访问名称。"),
                    new("ChildContent", "RenderFragment<TItem>", "必填", "单行模板。"),
                    new("Items", "ICollection<TItem>?", "空", "本地集合，优先传入数组或列表。"),
                    new("ItemsProvider", "ItemsProviderDelegate<TItem>?", "空", "来自 Microsoft.AspNetCore.Components.Web.Virtualization 的异步数据提供器。"),
                    new("ItemKey", "Func<TItem, object>?", "空", "为包含状态的行提供稳定的唯一键。"),
                    new("Height", "int", "280", "窗口高度，单位为像素，须为正数。"),
                    new("ItemSize", "int", "44", "每行高度，单位为像素，须为正数。"),
                    new("OverscanCount", "int", "3", "可视范围前后各额外渲染的行数，至少 0。"),
                    new("Placeholder", "RenderFragment<int>?", "骨架屏", "等待数据时显示，参数是从零开始的索引。"),
                    new("EmptyContent", "RenderFragment?", "空", "没有数据时的说明。"), error, Class
                ],
                new("一万条本地日志", typeof(VirtualLocal), "在列表中拖动滚动条跳到末尾。在浏览器中检查 DOM，可见仅保留窗口附近的事件行。"),
                new("十万条远程记录", typeof(VirtualRemote), "滚动到中间，点击刷新当前窗口。行号保持不变，版本号更新。"), explorer),
            new("VDateRangePicker", "日期范围", group, "在字段下方的月历中选取一段日期，支持跨月、反向选择和同一天。",
                "继承 InputBase<VDateRange?>，支持交互式 EditForm。与 VDatePicker 共用主题下拉面板，下方空间不足时可向上展开。静态 SSR 只显示当前值，原生提交场景可使用两个 VDatePicker。",
                "点击字段或按向下键打开面板。先选一端，点击年份后选月，或直接点击月份跳转。切换年月时保留已选的第一端。点击日期或按 Enter、空格确定另一端。点击“应用”才会回写。“取消”、点击面板外部或在月历按 Esc 都会保留原值。在年份或月份面板按 Esc 会先返回月历。“清空”立即写入 null。VDateRange(start, end) 自动按时间排序，Start、End 都包含在内，Days 计算自然日数，Contains(date) 判断日期是否在范围内。Min 和 Max 限制面板选择，宿主仍需校验外部传入的日期。",
                [
                    .. Input("VDateRange?", "null").Where(p => p.Name != "AdditionalAttributes"),
                    new("AdditionalAttributes", "属性字典", "空", "class、aria-* 等传给触发按钮。包在 VField 内时由字段提供 id。"),
                    new("Title", "string?", "跟随语言（日期范围）", "月历与下拉面板的可访问名称。面板优先使用 VField 的标签。"),
                    new("Placeholder", "string?", "跟随语言（选择日期范围）", "未选择时的按钮文字。"),
                    new("Min", "DateOnly?", "空", "最早可选日期。"),
                    new("Max", "DateOnly?", "空", "最晚可选日期，不能早于 Min。"),
                    new("Disabled", "bool", "false", "禁止打开和修改。"),
                    new("Clearable", "bool", "true", "允许清空当前范围。")
                ],
                new("闰年与跨月选择", typeof(RangeBasic), "点击统计周期，先选 2 月 29 日，再点顶部月份切换到 3 月并选 2 日。点击“应用”查看总天数，或点击面板外部放弃选择。"),
                new("表单校验与可选区间", typeof(RangeForm), "直接提交查看必填提示。只有 6 月 1 日到 14 日可选，同一天点两次可预订一天。"),
                new("报表快捷范围", typeof(RangePreset), "父组件设置最近 7、30 或 90 天。今天使用宿主的本地日期，生产应用可传入业务时区中的日期。"), explorer)
        ];
    }
}
