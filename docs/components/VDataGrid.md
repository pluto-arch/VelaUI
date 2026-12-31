<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDataGrid · 数据表格

搜索、多列排序、列管理、跨页选择与 CSV 导出，支持远程分页和虚拟滚动。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDataGrid) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 本地排序与筛选

先翻页，再点任务数按数值排序。输入“Sadie Wells”筛选负责人，删除搜索词恢复全部项目。 [查看 GridBasic.razor](../../samples/Vela.Docs/Blocks/GridBasic.razor)

```razor
<VDataGrid Caption="项目概览" Items="@projects" Columns="@columns" RowKey="p => p.Name"
           PageSize="4" SearchLabel="搜索项目或负责人" Dense />
@code {
    record Project(string Name, string Owner, int Tasks);
    readonly Project[] projects = [
        new("Atlas", "Sadie Wells", 28), new("Beacon", "Owen Blake", 7),
        new("Coast", "Nora Finch", 42), new("Drift", "Sadie Wells", 12),
        new("Echo", "Miles Reed", 3), new("Fjord", "Owen Blake", 16)
    ];
    readonly VGridColumn<Project>[] columns = [
        new("project", "项目", p => p.Name), new("owner", "负责人", p => p.Owner),
        new("tasks", "任务数", p => p.Tasks, Searchable: false)
    ];
}
```

## 跨页多选与单元格模板

勾选本页后翻页追加选择。状态列使用 VBadge，筛选时保留已选批次。 [查看 GridSelection.razor](../../samples/Vela.Docs/Blocks/GridSelection.razor)

```razor
<div class="stack">
    <VDataGrid Caption="发布批次" Items="@builds" RowKey="x => x.Id" Columns="@columns"
               @bind-SelectedKeys="selected" PageSize="2" Dense>
        <CellTemplate Context="cell">
            @if (cell.Column.Key == "status")
            {
                <VBadge Tone="@(cell.Item.Ready ? VTone.Success : VTone.Warning)">@cell.Value</VBadge>
            }
            else { @cell.Value }
        </CellTemplate>
        <EmptyContent>没有符合条件的批次。</EmptyContent>
    </VDataGrid>
    <div class="between">
        <span role="status">已选 @selected.Length 项</span>
        <VButton Size="VSize.Small" Variant="VVariant.Outline" Disabled="@(selected.Length == 0)"
                 OnClick="() => selected = []">清空选择</VButton>
    </div>
</div>
@code {
    record Build(string Id, bool Ready);
    string[] selected = [];
    readonly Build[] builds = [new("V-105", true), new("V-104", false), new("V-103", true)];
    readonly VGridColumn<Build>[] columns = [
        new("id", "批次", b => b.Id), new("status", "状态", b => b.Ready ? "已就绪" : "检查中")
    ];
}
```

## 远程分页与失败重试

在内存中模拟 120 条任务的请求延迟。点击模拟加载失败，再用表格内的重新加载恢复。 [查看 GridRemote.razor](../../samples/Vela.Docs/Blocks/GridRemote.razor)

```razor
<div class="stack">
    <VDataGrid TItem="int" Caption="任务队列" Columns="@columns" RowKey="n => n.ToString()"
               ItemsProvider="Load" PageSize="3" @ref="grid" SearchLabel="搜索任务编号" Dense />
    <div><VButton Variant="VVariant.Outline" Size="VSize.Small" OnClick="FailOnce">模拟加载失败</VButton></div>
</div>
@code {
    VDataGrid<int>? grid;
    bool fail;
    readonly VGridColumn<int>[] columns = [
        new("number", "任务编号", n => n),
        new("queue", "队列", n => n % 2 == 0 ? "构建" : "测试", Sortable: false, Searchable: false)
    ];

    async Task FailOnce()
    {
        fail = true;
        await grid!.RefreshAsync();
    }

    async Task<VGridResult<int>> Load(VGridQuery q, CancellationToken cancellation)
    {
        await Task.Delay(250, cancellation);
        if (fail)
        {
            fail = false;
            throw new InvalidOperationException("模拟断线");
        }
        var matches = Enumerable.Range(1001, 120).Where(n => n.ToString().Contains(q.Search)).ToArray();
        var ordered = q.SortKey == "number" && q.Descending ? matches.Reverse() : matches.AsEnumerable();
        var rows = ordered.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToArray();
        return new(rows, matches.Length);
    }
}
```

## 组合示例 · 发布记录

选一个项目或更改日期，勾选多个批次后滚动查看部署日志。切换筛选条件会清空选择并回到第一页。 [查看 ReleaseExplorer.razor](../../samples/Vela.Docs/Blocks/ReleaseExplorer.razor)

```razor
<div class="stack">
    <div class="between release-filter">
        <strong>发布记录</strong>
        <VDateRangePicker aria-label="发布时间" Title="发布时间" Min="@start" Max="@start.AddDays(19)"
                          @bind-Value="dates" @bind-Value:after="Reset" Placeholder="所有日期" />
    </div>
    <div class="release-layout">
        <VTreeView Label="按项目筛选" Items="@projects" @bind-ExpandedKeys="expanded"
                   @bind-Value="project" @bind-Value:after="Reset" />
        <VDataGrid @key="(project, dates)" Caption="部署批次" Items="@Rows" Columns="@columns" Searchable="false"
                   RowKey="r => r.Id" PageSize="4" @bind-SelectedKeys="selected" Dense />
    </div>
    <div class="between"><strong>部署日志</strong><small class="muted">已选 @selected.Length 个批次</small></div>
    <VVirtualList @key="selected" Label="部署日志" Items="@Logs" Height="144" ItemSize="36">
        <ChildContent Context="log"><code>@log</code></ChildContent>
        <EmptyContent>勾选批次查看日志</EmptyContent>
    </VVirtualList>
</div>

@code {
    record Release(string Id, string Project, DateOnly Date);
    static readonly DateOnly start = new(2027, 6, 1);
    readonly Release[] releases = Enumerable.Range(0, 20)
        .Select(i => new Release($"R-{120 - i}", i % 2 == 0 ? "Web" : "API", start.AddDays(19 - i))).ToArray();
    readonly VTreeNode[] projects = [new("all", "全部项目", [new("web", "Web"), new("api", "API")])];
    readonly VGridColumn<Release>[] columns = [
        new("id", "批次", r => r.Id), new("project", "项目", r => r.Project),
        new("date", "日期", r => r.Date.ToString("MM-dd"))
    ];
    string[] expanded = ["all"], selected = ["R-120"];
    string? project = "all";
    VDateRange? dates = new(start.AddDays(13), start.AddDays(19));

    Release[] Rows => releases.Where(r =>
        (project == "all" || r.Project.Equals(project, StringComparison.OrdinalIgnoreCase)) &&
        (dates?.Contains(r.Date) ?? true)).ToArray();

    string[] Logs => selected.SelectMany(id => Enumerable.Range(1, 80)
        .Select(n => $"{id} · 节点 {n:D2} · 部署完成")).ToArray();

    void Reset() => selected = [];
}
```

## 固定列与虚拟滚动

拖动列分隔线，横向滚动观察首列，再滚动到第 10,000 行。 [查看 GridWindow.razor](../../samples/Vela.Docs/Blocks/GridWindow.razor)

```razor
<VDataGrid TItem="int" Caption="构建明细" Items="builds" Columns="columns" RowKey="id => id.ToString()"
           SearchLabel="查找构建编号" VirtualHeight="288" RowHeight="44" FreezeFirstColumn Resizable />
@code {
    private readonly int[] builds = Enumerable.Range(1, 10000).ToArray();
    private readonly VGridColumn<int>[] columns = [
        new("id", "构建编号", id => id) { Width = 144 },
        new("branch", "分支", id => $"release/{id % 20}", Searchable: false) { Width = 220 },
        new("target", "目标环境", id => id % 2 == 0 ? "预发布" : "开发", Searchable: false),
        new("tests", "已通过测试", id => 100 + id % 80, Searchable: false),
        new("duration", "用时（秒）", id => 60 + id % 30, Searchable: false),
        new("owner", "负责人", id => id % 2 == 0 ? "Caleb Moss" : "Eden Blair", Searchable: false)
    ];
}
```

## 编辑与校验

把 Atlas 改成 Orion 触发重名错误，取消或换一个名称保存。 [查看 GridEdit.razor](../../samples/Vela.Docs/Blocks/GridEdit.razor)

```razor
@using System.ComponentModel.DataAnnotations

<VDataGrid TItem="Project" Caption="维护项目" Columns="columns" Items="projects" RowKey="p => p.Id"
           CreateDraft="p => new Project(p.Id, p.Name)" SaveAsync="Save" Searchable="false">
    <EditTemplate Context="draft">
        <VField Label="项目名称" Hint="名称不能与其他项目重复">
            <VTextInput @bind-Value="draft.Name" autofocus maxlength="40" />
        </VField>
    </EditTemplate>
</VDataGrid>

@code {
    private sealed class Project(string id, string? name)
    {
        public string Id { get; } = id;
        [Required(ErrorMessage = "请输入名称")]
        public string? Name { get; set; } = name;
    }

    private readonly Project[] projects = [new("P01", "Atlas"), new("P02", "Orion")];
    private readonly VGridColumn<Project>[] columns = [
        new("id", "编号", p => p.Id), new("name", "名称", p => p.Name)
    ];

    private async Task<string?> Save(Project draft, CancellationToken token)
    {
        var name = draft.Name!.Trim();
        await Task.Delay(250, token);
        if (projects.Any(p => p.Id != draft.Id && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
            return "项目名称重复";
        projects.Single(p => p.Id == draft.Id).Name = name;
        return null;
    }
}
```

## 组合排序与导出

依次点团队、任务量，隐藏项目名再导出 CSV。 [查看 GridOperations.razor](../../samples/Vela.Docs/Blocks/GridOperations.razor)

```razor
<VDataGrid TItem="Release" Caption="发布清单" Items="items" Columns="columns" RowKey="r => r.Name"
           PageSize="3" MultiSort ColumnPicker Exportable ExportName="releases.csv" Dense />
@code {
    private sealed record Release(string Name, string Team, int Count);
    private readonly Release[] items = [
        new("Vela","平台",8), new("Delta","数据",5), new("Atlas","平台",3), new("Edge","数据",9)
    ];
    private readonly VGridColumn<Release>[] columns = [
        new("team","团队",r => r.Team), new("count","任务量",r => r.Count), new("name","项目名",r => r.Name)
    ];
}
```

## 远程虚拟滚动

模拟 10 万行数据源。滚动到底、查找流水号、模拟失败后重新加载。 [查看 GridStream.razor](../../samples/Vela.Docs/Blocks/GridStream.razor)

```razor
<div class="stack">
    <VDataGrid TItem="int" @ref="grid" Caption="远程流水" Columns="columns" RowKey="i => i.ToString()"
               WindowProvider="Fetch" VirtualHeight="264" RowHeight="44" SearchLabel="按流水号精确查询" />
    <div><VButton Size="VSize.Small" Variant="VVariant.Outline" OnClick="Fail">模拟窗口失败</VButton></div>
</div>
@code {
    private VDataGrid<int>? grid;
    private bool fail;
    private readonly VGridColumn<int>[] columns = [
        new("id","流水号",n => n), new("region","机房",n => $"Zone {n % 4 + 1}", Sortable:false)
    ];

    private async Task Fail() { fail = true; await grid!.RefreshAsync(); }

    private async Task<VGridResult<int>> Fetch(VGridWindow q, CancellationToken token)
    {
        await Task.Delay(120, token);
        if (fail) { fail = false; throw new InvalidOperationException(); }
        const int total = 100000;
        if (q.Search.Length > 0)
        {
            if (!int.TryParse(q.Search, out var id) || id is < 1 or > total) return new([], 0);
            return new(q.StartIndex == 0 && q.Count > 0 ? [id] : [], 1);
        }
        var desc = q.Sorts.FirstOrDefault()?.Descending == true;
        var count = Math.Clamp(total - q.StartIndex, 0, q.Count);
        var rows = Enumerable.Range(q.StartIndex, count).Select(i => desc ? total - i : i + 1);
        return new(rows.ToArray(), total);
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Caption` | `string` | 必填 | 表格的可访问名称。 |
| `Columns` | `IReadOnlyList<VGridColumn<TItem>>` | 必填 | 非空的列定义列表，列键唯一。 |
| `RowKey` | `Func<TItem, string>` | 必填 | 记录的稳定唯一标识，也用于跨页选择。 |
| `Items` | `IReadOnlyList<TItem>?` | 空 | 完整的本地集合，组件不修改原顺序。 |
| `ItemsProvider` | `Func<VGridQuery, CancellationToken, Task<VGridResult<TItem>>>?` | 空 | 返回 VGridResult(Items, TotalCount)，不再二次切片。 |
| `WindowProvider` | `Func<VGridWindow, CancellationToken, Task<VGridResult<TItem>>>?` | 空 | 设置 VirtualHeight 后按窗口加载，静态 SSR 不请求。 |
| `MultiSort` | `bool` | false | 开启组合排序。远程请求按 Sorts 依次排序，SortKey 和 Descending 保留第一列。 |
| `ColumnPicker` | `bool` | false | 显示列选择面板，至少保留一列。 |
| `Exportable` | `bool` | false | 本地导出全部匹配记录，远程分页只导出当前页。不能与 WindowProvider 同用。 |
| `ExportName` | `string` | data.csv | 下载文件名。 |
| `PageSize` | `int` | 10 | 每页数量，至少 1。 |
| `FreezeFirstColumn` | `bool` | false | 横向滚动时固定首个数据列，按容器书写方向定位。 |
| `Resizable` | `bool` | false | 允许拖动和键盘调宽。VGridColumn.Width 为 96–640 像素，未指定时为 160。宽度按列键保留在当前实例。 |
| `VirtualHeight` | `int?` | 空 | 表格滚动区域的高度，单位为像素。不能与 ItemsProvider 同用。 |
| `RowHeight` | `int` | 48 | 虚拟列表行高，单位为像素，模板内容应等高。 |
| `EditTemplate` | `RenderFragment<TItem>?` | 空 | 编辑弹窗内的字段模板，接收独立草稿，内置数据注解校验。 |
| `CreateDraft` | `Func<TItem, TItem>?` | 空 | 返回可编辑的副本。 |
| `SaveAsync` | `Func<TItem, CancellationToken, Task<string?>>?` | 空 | 返回 null 表示成功，返回错误信息则保留草稿。组件卸载时取消。 |
| `Searchable` | `bool` | true | 显示搜索框。更改搜索条件后回到第一页。 |
| `SearchLabel` | `string?` | 跟随语言（搜索记录） | 搜索提示与可访问名称的一部分。 |
| `Dense` | `bool` | false | 缩小单元格留白。 |
| `SelectedKeys` | `string[]?` | 空 | 使用 @bind-SelectedKeys 并初始化为空数组启用多选。表头仅切换本页。 |
| `SelectedKeysChanged` | `EventCallback<string[]>` | 空 | 返回包含其他页和筛选外记录的已选键。删除记录后由宿主清理对应键。 |
| `CellTemplate` | `RenderFragment<VGridCell<TItem>>?` | 空 | 可读取 Item、Column、Value，模板只渲染单元格内部。 |
| `EmptyContent` | `RenderFragment?` | 空 | 无匹配行时的提示。 |
| `OnError` | `EventCallback<Exception>` | 空 | 加载、保存或导出异常时通知宿主，取消请求不会报错。保存错误保留草稿。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 下本地数据与远程分页可显示首屏，远程虚拟窗口等交互启动后加载。搜索、排序、勾选和翻页需要交互模式。表头使用原生按钮和 aria-sort。

Items、ItemsProvider、WindowProvider 三选一。VGridColumn 依次接收 Key、Title、Value、Sortable 和 Searchable，后两项默认开启。排序列应返回同一种可比较类型，保留数值类型以免按文字排序。本地先筛选，再排序，最后分页。远程分页模式把 Page（从 1 开始）、PageSize、Search、SortKey 和 Descending 传给宿主，搜索等待 200 毫秒并取消旧请求。宿主应按已知列映射排序、保持顺序稳定，并返回当前页和筛选后总数。通过 @ref 调用 RefreshAsync() 重新读取，记录减少时自动回退到有效页。列的 Width 初始值可用对象初始化器指定。开启列宽调整后拖动表头右边缘，或聚焦滑块用方向键、Home 和 End 调整。本地虚拟窗口取代分页，全选作用于全部筛选结果。远程窗口接收从零开始的 StartIndex、Count、Search 与 Sorts，先筛选和稳定排序，再截取窗口并返回总数。远程窗口仅允许逐行勾选。多列排序按点击次序排列，同列第三次点击移除排序。隐藏列会清除该列排序，仍参与本地搜索。导出仅包含可见列原始值，远程窗口的全量导出由应用处理。编辑需同时传入 EditTemplate、CreateDraft 和 SaveAsync，草稿中的嵌套对象也应复制，行键保持不变。宿主保存成功后更新本地集合或远程数据源并返回 null，组件重新读取。取消或保存失败不会自动写回原行。
