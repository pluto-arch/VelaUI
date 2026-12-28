<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDataGrid · 数据表格

对结构化数据进行搜索、列排序、分页和跨页多选。也可以按页请求远程数据。

[本地交互预览](http://127.0.0.1:5168/components?name=VDataGrid) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 本地排序与筛选

先翻页，再点任务数按数值排序。输入“林夏”筛选负责人，删除搜索词恢复全部项目。 [查看 GridBasic.razor](../../samples/Vela.Docs/Blocks/GridBasic.razor)

```razor
<VDataGrid Caption="项目概览" Items="@projects" Columns="@columns" RowKey="p => p.Name"
           PageSize="4" SearchLabel="搜索项目或负责人" Dense />
@code {
    record Project(string Name, string Owner, int Tasks);
    readonly Project[] projects = [
        new("Atlas", "林夏", 28), new("Beacon", "沈川", 7),
        new("Coast", "许言", 42), new("Drift", "林夏", 12),
        new("Echo", "陆遥", 3), new("Fjord", "沈川", 16)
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

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Caption` | `string` | 必填 | 表格的可访问名称。 |
| `Columns` | `IReadOnlyList<VGridColumn<TItem>>` | 必填 | 非空的列定义列表，列键唯一。 |
| `RowKey` | `Func<TItem, string>` | 必填 | 记录的稳定唯一标识，也用于跨页选择。 |
| `Items` | `IReadOnlyList<TItem>?` | 空 | 完整的本地集合，组件不修改原顺序。 |
| `ItemsProvider` | `Func<VGridQuery, CancellationToken, Task<VGridResult<TItem>>>?` | 空 | 返回 VGridResult(Items, TotalCount)，不再二次切片。 |
| `PageSize` | `int` | 10 | 每页数量，至少 1。 |
| `Searchable` | `bool` | true | 显示搜索框。更改搜索条件后回到第一页。 |
| `SearchLabel` | `string` | 搜索记录 | 搜索提示与可访问名称的一部分。 |
| `Dense` | `bool` | false | 缩小单元格留白。 |
| `SelectedKeys` | `string[]?` | 空 | 使用 @bind-SelectedKeys 并初始化为空数组启用多选。表头仅切换本页。 |
| `SelectedKeysChanged` | `EventCallback<string[]>` | 空 | 返回包含其他页和筛选外记录的已选键。删除记录后由宿主清理对应键。 |
| `CellTemplate` | `RenderFragment<VGridCell<TItem>>?` | 空 | 可读取 Item、Column、Value，模板只渲染单元格内部。 |
| `EmptyContent` | `RenderFragment?` | 空 | 无匹配行时的提示。 |
| `OnError` | `EventCallback<Exception>` | 空 | 异步读取失败时通知宿主。界面只显示重试按钮，取消请求不会报错。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可显示首屏。搜索、排序、勾选和翻页需要交互模式。表头使用原生按钮和 aria-sort。

Items 与 ItemsProvider 必须且只能传一个。VGridColumn 依次接收 Key、Title、Value、Sortable 和 Searchable，后两项默认开启。排序列应返回同一种可比较类型，保留数值类型以免按文字排序。本地先筛选，再排序，最后分页。远程模式把 Page（从 1 开始）、PageSize、Search、SortKey 和 Descending 传给宿主，搜索等待 200 毫秒并取消旧请求。宿主应按已知列映射排序、保持顺序稳定，并返回当前页和筛选后总数。通过 @ref 调用 RefreshAsync() 重新读取，记录减少时自动回退到有效页。
