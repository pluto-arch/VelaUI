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
            new("VDataGrid", "数据表格", group, "对结构化数据进行搜索、列排序、分页和跨页多选。也可以按页请求远程数据。",
                "静态 SSR 可显示首屏。搜索、排序、勾选和翻页需要交互模式。表头使用原生按钮和 aria-sort。",
                "Items 与 ItemsProvider 必须且只能传一个。VGridColumn 依次接收 Key、Title、Value、Sortable 和 Searchable，后两项默认开启。排序列应返回同一种可比较类型，保留数值类型以免按文字排序。本地先筛选，再排序，最后分页。远程模式把 Page（从 1 开始）、PageSize、Search、SortKey 和 Descending 传给宿主，搜索等待 200 毫秒并取消旧请求。宿主应按已知列映射排序、保持顺序稳定，并返回当前页和筛选后总数。通过 @ref 调用 RefreshAsync() 重新读取，记录减少时自动回退到有效页。",
                [
                    new("Caption", "string", "必填", "表格的可访问名称。"),
                    new("Columns", "IReadOnlyList<VGridColumn<TItem>>", "必填", "非空的列定义列表，列键唯一。"),
                    new("RowKey", "Func<TItem, string>", "必填", "记录的稳定唯一标识，也用于跨页选择。"),
                    new("Items", "IReadOnlyList<TItem>?", "空", "完整的本地集合，组件不修改原顺序。"),
                    new("ItemsProvider", "Func<VGridQuery, CancellationToken, Task<VGridResult<TItem>>>?", "空", "返回 VGridResult(Items, TotalCount)，不再二次切片。"),
                    new("PageSize", "int", "10", "每页数量，至少 1。"),
                    new("Searchable", "bool", "true", "显示搜索框。更改搜索条件后回到第一页。"),
                    new("SearchLabel", "string", "搜索记录", "搜索提示与可访问名称的一部分。"),
                    new("Dense", "bool", "false", "缩小单元格留白。"),
                    new("SelectedKeys", "string[]?", "空", "使用 @bind-SelectedKeys 并初始化为空数组启用多选。表头仅切换本页。"),
                    new("SelectedKeysChanged", "EventCallback<string[]>", "空", "返回包含其他页和筛选外记录的已选键。删除记录后由宿主清理对应键。"),
                    new("CellTemplate", "RenderFragment<VGridCell<TItem>>?", "空", "可读取 Item、Column、Value，模板只渲染单元格内部。"),
                    new("EmptyContent", "RenderFragment?", "空", "无匹配行时的提示。"), error, Class
                ],
                new("本地排序与筛选", typeof(GridBasic), "先翻页，再点任务数按数值排序。输入“林夏”筛选负责人，删除搜索词恢复全部项目。"),
                new("跨页多选与单元格模板", typeof(GridSelection), "勾选本页后翻页追加选择。状态列使用 VBadge，筛选时保留已选批次。"),
                new("远程分页与失败重试", typeof(GridRemote), "在内存中模拟 120 条任务的请求延迟。点击模拟加载失败，再用表格内的重新加载恢复。"), explorer),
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
            new("VDateRangePicker", "日期范围", group, "在同一张月历上选取一段日期，支持跨月、反向选择和同一天。",
                "继承 InputBase<VDateRange?>，支持交互式 EditForm。使用 VDialog 管理焦点。静态 SSR 只显示当前值，原生提交场景可使用两个 VDatePicker。",
                "先选一端，再翻月或用方向键移动，按 Enter 或空格确定另一端。点击应用才会回写，取消和 Esc 保留原值，清空会立即写入 null。VDateRange(start, end) 自动按时间排序，Start、End 都包含在内，Days 计算自然日数，Contains(date) 判断日期是否在范围内。Min 和 Max 限制面板选择，宿主仍需校验外部传入的日期。",
                [
                    .. Input("VDateRange?", "null").Where(p => p.Name != "AdditionalAttributes"),
                    new("AdditionalAttributes", "属性字典", "空", "class、aria-* 等传给触发按钮。包在 VField 内时由字段提供 id。"),
                    new("Title", "string", "日期范围", "月历名称和默认对话框标题，VField 的标签优先作为标题。"),
                    new("Placeholder", "string", "选择日期范围", "未选择时的按钮文字。"),
                    new("Min", "DateOnly?", "空", "最早可选日期。"),
                    new("Max", "DateOnly?", "空", "最晚可选日期，不能早于 Min。"),
                    new("Disabled", "bool", "false", "禁止打开和修改。"),
                    new("Clearable", "bool", "true", "允许清空当前范围。")
                ],
                new("闰年与跨月选择", typeof(RangeBasic), "打开统计周期，选取 2 月 29 日和 3 月 2 日，应用后查看包含首尾的天数。"),
                new("表单校验与可选区间", typeof(RangeForm), "直接提交查看必填提示。只有 6 月 1 日到 14 日可选，同一天点两次可预订一天。"),
                new("报表快捷范围", typeof(RangePreset), "父组件设置最近 7、30 或 90 天。今天使用宿主的本地日期，生产应用可传入业务时区中的日期。"), explorer)
        ];
    }
}
