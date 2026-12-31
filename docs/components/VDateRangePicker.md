<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDateRangePicker · 日期范围

在字段下方的月历中选取一段日期，支持跨月、反向选择和同一天。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDateRangePicker) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 闰年与跨月选择

点击统计周期，先选 2 月 29 日，再点顶部月份切换到 3 月并选 2 日。点击“应用”查看总天数，或点击面板外部放弃选择。 [查看 RangeBasic.razor](../../samples/Vela.Docs/Blocks/RangeBasic.razor)

```razor
<VField Label="统计周期" Hint="@(period is null ? "未选择" : $"共 {period.Days} 天，含首尾两天")">
    <VDateRangePicker @bind-Value="period" />
</VField>
@code {
    VDateRange? period = new(new(2028, 2, 26), new(2028, 3, 2));
}
```

## 表单校验与可选区间

直接提交查看必填提示。只有 6 月 1 日到 14 日可选，同一天点两次可预订一天。 [查看 RangeForm.razor](../../samples/Vela.Docs/Blocks/RangeForm.razor)

```razor
@using System.ComponentModel.DataAnnotations

<EditForm Model="@order" OnValidSubmit="Save" class="stack" novalidate>
    <DataAnnotationsValidator />
    <VField Id="reservation" Label="会议室预订" Hint="可选 2027 年 6 月 1 日至 14 日">
        <VDateRangePicker @bind-Value="order.Dates" Min="@start" Max="@start.AddDays(13)" />
    </VField>
    <VButton Type="VButtonType.Submit">确认预订</VButton>
    @if (saved is not null) { <span role="status">已预订 @saved</span> }
</EditForm>
@code {
    readonly DateOnly start = new(2027, 6, 1);
    readonly Reservation order = new();
    VDateRange? saved;
    void Save() => saved = order.Dates;

    sealed class Reservation
    {
        [Required(ErrorMessage = "请先选择预订日期")]
        public VDateRange? Dates { get; set; }
    }
}
```

## 报表快捷范围

父组件设置最近 7、30 或 90 天。今天使用宿主的本地日期，生产应用可传入业务时区中的日期。 [查看 RangePreset.razor](../../samples/Vela.Docs/Blocks/RangePreset.razor)

```razor
<div class="stack">
    <div class="wrap">
        @foreach (var days in new[] { 7, 30, 90 })
        {
            <VButton Variant="VVariant.Outline" Size="VSize.Small"
                     OnClick="() => period = new(today.AddDays(1 - days), today)">近 @days 天</VButton>
        }
    </div>
    <VDateRangePicker aria-label="报表周期" Title="报表周期" @bind-Value="period"
                      Max="@today" Clearable="false" />
</div>
@code {
    readonly DateOnly today = DateOnly.FromDateTime(DateTime.Today);
    VDateRange? period;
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
| `Value` | `VDateRange?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<VDateRange?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<VDateRange?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、aria-* 等传给触发按钮。包在 VField 内时由字段提供 id。 |
| `Title` | `string?` | 跟随语言（日期范围） | 月历与下拉面板的可访问名称。面板优先使用 VField 的标签。 |
| `Placeholder` | `string?` | 跟随语言（选择日期范围） | 未选择时的按钮文字。 |
| `Min` | `DateOnly?` | 空 | 最早可选日期。 |
| `Max` | `DateOnly?` | 空 | 最晚可选日期，不能早于 Min。 |
| `Disabled` | `bool` | false | 禁止打开和修改。 |
| `Clearable` | `bool` | true | 允许清空当前范围。 |

## 渲染与交互

继承 InputBase<VDateRange?>，支持交互式 EditForm。与 VDatePicker 共用主题下拉面板，下方空间不足时可向上展开。静态 SSR 只显示当前值，原生提交场景可使用两个 VDatePicker。

点击字段或按向下键打开面板。先选一端，点击年份后选月，或直接点击月份跳转。切换年月时保留已选的第一端。点击日期或按 Enter、空格确定另一端。点击“应用”才会回写。“取消”、点击面板外部或在月历按 Esc 都会保留原值。在年份或月份面板按 Esc 会先返回月历。“清空”立即写入 null。VDateRange(start, end) 自动按时间排序，Start、End 都包含在内，Days 计算自然日数，Contains(date) 判断日期是否在范围内。Min 和 Max 限制面板选择，宿主仍需校验外部传入的日期。
