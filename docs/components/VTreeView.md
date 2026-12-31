<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTreeView · 树形视图

用可展开的层级节点浏览文件、组织和分类，分别维护焦点、单选值与展开状态。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTreeView) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 项目文件树

用 Tab 进入文件树，展开 Pages 并选中文件。灰色的 bin 不可选。 [查看 TreeBasic.razor](../../samples/Vela.Docs/Blocks/TreeBasic.razor)

```razor
<div class="stack">
    <VTreeView Label="项目文件" Items="@files" @bind-Value="file" @bind-ExpandedKeys="folders" />
    <small class="muted" role="status">当前路径 · @file</small>
</div>
@code {
    string? file = "src/App.razor";
    string[] folders = ["src"];
    readonly VTreeNode[] files = [
        new("src", "src", [
            new("src/Pages", "Pages", [
                new("src/Pages/Home.razor", "Home.razor"),
                new("src/Pages/Settings.razor", "Settings.razor")
            ]),
            new("src/App.razor", "App.razor")
        ]),
        new("bin", "bin", Disabled: true),
        new("README.md", "README.md")
    ];
}
```

## 外部展开与自定义内容

使用外部按钮控制展开状态，在分组名称右侧显示人数。 [查看 TreeBound.razor](../../samples/Vela.Docs/Blocks/TreeBound.razor)

```razor
<div class="stack">
    <div class="wrap">
        <VButton Variant="VVariant.Outline" Size="VSize.Small" OnClick="Expand">展开全部</VButton>
        <VButton Variant="VVariant.Ghost" Size="VSize.Small" OnClick="() => expanded = []">收起全部</VButton>
    </div>
    <VTreeView Label="团队目录" Items="@teams" @bind-ExpandedKeys="expanded">
        <NodeTemplate Context="node">
            <span>@node.Label</span>
            @if (node.Children is { } children) { <VBadge>@children.Count 人</VBadge> }
        </NodeTemplate>
    </VTreeView>
</div>
@code {
    void Expand() => expanded = ["east", "west"];
    string[] expanded = [];
    readonly VTreeNode[] teams = [
        new("east", "杭州", [new("sadie", "Sadie Wells"), new("nora", "Nora Finch")]),
        new("west", "成都", [new("owen", "Owen Blake")])
    ];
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
| `Label` | `string` | 必填 | 树的可访问名称。 |
| `Items` | `IReadOnlyList<VTreeNode>` | 必填 | 根节点集合，只渲染展开的路径。 |
| `Value` | `string?` | 空 | 选中节点键。省略时可在组件内选择。 |
| `ValueChanged` | `EventCallback<string?>` | 空 | 配合 @bind-Value 同步选择。 |
| `ExpandedKeys` | `string[]?` | 空 | 展开的分支键。省略时由组件管理，传入时用双向绑定保持同步。 |
| `ExpandedKeysChanged` | `EventCallback<string[]>` | 空 | 展开或折叠后返回键数组。 |
| `NodeTemplate` | `RenderFragment<VTreeNode>?` | 空 | 自定义节点正文，避免嵌套按钮或其它焦点控件。 |
| `EmptyContent` | `RenderFragment?` | 空 | 无根节点时的替代内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 展示初始可见分支。切换节点、回调和键盘导航需要交互模式。

VTreeNode(Key, Label, Children, Disabled) 使用整棵树内唯一的非空字符串键，Children 和 Disabled 可省略。点击箭头展开，点击名称选择。上下键移动，右键展开或进入子项，左键收起或返回上级，Home 和 End 跳到首尾，Enter 或空格选择。禁用节点及其分支不可操作。收起分支不清除已有选择。
