<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTimeline · 时间轴

按提供的顺序展示历史、任务进度与事件详情。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTimeline) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 部署记录

展开测试结果，切换最新在前。 [查看 TimelineBasic.razor](../../samples/Vela.Docs/Blocks/TimelineBasic.razor)

```razor
<div class="stack">
    <label class="between">最新在前<VSwitch @bind-Value="reverse" /></label>
    <VTimeline Items="events" Label="部署历史" Reverse="@reverse">
        <Detail Context="item">
            @if (item.Id == "check") { <VDisclosure Summary="查看测试结果">全部 36 项通过</VDisclosure> }
        </Detail>
    </VTimeline>
</div>

@code {
    private bool reverse;
    private readonly VTimelineEvent[] events = [
        new("build","开始构建","09:10","版本 2.4.0"),
        new("check","集成测试","09:13",Tone:VTone.Success),
        new("deploy","等待上线","09:18","等待负责人确认",VTone.Warning)
    ];
}
```

## 组合示例 · 工单流转

移动工单，检查顶部新增的变更记录。 [查看 BoardHistory.razor](../../samples/Vela.Docs/Blocks/BoardHistory.razor)

```razor
<div class="stack">
    <VKanban Label="工单流转" Lanes="lanes" Items="tickets" OnMove="Move">
        <CardTemplate Context="ticket">
            <VBadge Tone="VTone.Accent">@ticket.Id</VBadge>
            <strong>@ticket.Title</strong>
        </CardTemplate>
    </VKanban>
    <VTimeline Label="变更记录" Items="events" Reverse />
</div>

@code {
    private readonly VKanbanLane[] lanes = [new("open","待复核"),new("done","已处理")];
    private readonly VKanbanCard[] tickets = [new("T-18","open","导入成员"),new("T-21","open","排查异常")];
    private readonly List<VTimelineEvent> events = [new("0","收到两张工单","初始状态")];

    private void Move(VKanbanMove move)
    {
        var i = Array.FindIndex(tickets, c => c.Id == move.CardId);
        tickets[i] = tickets[i] with { LaneId = move.To };
        var target = lanes.Single(l => l.Id == move.To);
        events.Add(new(events.Count.ToString(), $"{move.CardId} → {target.Title}", $"变更 {events.Count}", Tone:VTone.Accent));
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 列表的可访问名称。 |
| `Items` | `IReadOnlyList<VTimelineEvent>` | 必填 | 事件列表。 |
| `Reverse` | `bool` | false | 反向展示。 |
| `Detail` | `RenderFragment<VTimelineEvent>?` | 空 | 在说明下追加内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

VTimelineEvent(Id, Title, Time, Description, Tone) 使用唯一 Id。Time 是宿主格式化后的文字，Reverse 翻转输入顺序，不解析日期。用文字描述状态，颜色只作为辅助。
