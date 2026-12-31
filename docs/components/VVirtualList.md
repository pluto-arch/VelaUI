<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VVirtualList · 虚拟滚动

使用固定高度的可视窗口浏览大列表，只渲染屏幕附近的行。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VVirtualList) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 一万条本地日志

在列表中拖动滚动条跳到末尾。在浏览器中检查 DOM，可见仅保留窗口附近的事件行。 [查看 VirtualLocal.razor](../../samples/Vela.Docs/Blocks/VirtualLocal.razor)

```razor
<VVirtualList Label="本地日志" Items="@entries" Height="220" ItemSize="44" ItemKey="i => i">
    <div class="between">
        <span>事件 @context.ToString("D5")</span>
        <VBadge Tone="@(context % 5 == 0 ? VTone.Warning : VTone.Success)">@(context % 5 == 0 ? "重试" : "完成")</VBadge>
    </div>
</VVirtualList>
@code { readonly int[] entries = Enumerable.Range(1, 10_000).ToArray(); }
```

## 十万条远程记录

滚动到中间，点击刷新当前窗口。行号保持不变，版本号更新。 [查看 VirtualRemote.razor](../../samples/Vela.Docs/Blocks/VirtualRemote.razor)

```razor
@using Microsoft.AspNetCore.Components.Web.Virtualization

<div class="stack">
    <VVirtualList TItem="string" Label="远程记录" @ref="list" Height="210" ItemSize="42"
                  OverscanCount="4" ItemsProvider="Load">
        <ChildContent Context="entry">@entry</ChildContent>
        <Placeholder Context="index"><span class="muted">读取第 @(index + 1) 条…</span></Placeholder>
    </VVirtualList>
    <div><VButton Size="VSize.Small" Variant="VVariant.Outline" OnClick="Reload">刷新当前窗口</VButton></div>
</div>

@code {
    VVirtualList<string>? list;
    int revision = 1;

    async Task Reload()
    {
        revision++;
        await list!.RefreshAsync();
    }

    async ValueTask<ItemsProviderResult<string>> Load(ItemsProviderRequest request)
    {
        const int total = 100_000;
        await Task.Delay(150, request.CancellationToken);
        int count = Math.Clamp(total - request.StartIndex, 0, request.Count);
        var records = Enumerable.Range(request.StartIndex + 1, count)
            .Select(i => $"记录 {i:D6} · 版本 {revision}").ToArray();
        return new(records, total);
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
| `Label` | `string` | 必填 | 滚动区域的可访问名称。 |
| `ChildContent` | `RenderFragment<TItem>` | 必填 | 单行模板。 |
| `Items` | `ICollection<TItem>?` | 空 | 本地集合，优先传入数组或列表。 |
| `ItemsProvider` | `ItemsProviderDelegate<TItem>?` | 空 | 来自 Microsoft.AspNetCore.Components.Web.Virtualization 的异步数据提供器。 |
| `ItemKey` | `Func<TItem, object>?` | 空 | 为包含状态的行提供稳定的唯一键。 |
| `Height` | `int` | 280 | 窗口高度，单位为像素，须为正数。 |
| `ItemSize` | `int` | 44 | 每行高度，单位为像素，须为正数。 |
| `OverscanCount` | `int` | 3 | 可视范围前后各额外渲染的行数，至少 0。 |
| `Placeholder` | `RenderFragment<int>?` | 骨架屏 | 等待数据时显示，参数是从零开始的索引。 |
| `EmptyContent` | `RenderFragment?` | 空 | 没有数据时的说明。 |
| `OnError` | `EventCallback<Exception>` | 空 | 异步读取失败时通知宿主。界面只显示重试按钮，取消请求不会报错。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

基于 Blazor Virtualize。静态 SSR 仅呈现本地首屏或远程加载提示。交互渲染接管后，根据滚动位置按需请求和渲染。

Items 与 ItemsProvider 二选一。ItemSize 是每行完整高度，内容应保持等高，避免行外边距和多行溢出。容器可用 Tab 聚焦后按 PageDown、Home 或 End。远程请求从零开始，使用 StartIndex 和 Count 截取数据，传递 CancellationToken，返回 ItemsProviderResult(当前窗口, 总记录数)。外部数据变化时通过 @ref 调用 RefreshAsync() 刷新当前窗口。示例的远程模式使用模拟延迟。
