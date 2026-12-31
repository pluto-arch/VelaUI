<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VKanban · 任务看板

按工作状态组织卡片，支持跨列拖动、键盘和触屏移动。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VKanban) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 限制进行中任务

先将表单联调移到完成，再把整理反馈移入处理中。 [查看 BoardBasic.razor](../../samples/Vela.Docs/Blocks/BoardBasic.razor)

```razor
<VKanban Label="本周任务" Lanes="lanes" Items="cards" OnMove="Move" />
@code {
    private readonly VKanbanLane[] lanes = [new("todo","待处理"), new("doing","处理中",1), new("done","完成")];
    private VKanbanCard[] cards = [
        new("a","todo","整理反馈","Finn Hale"), new("b","doing","表单联调","Iris Lane"),
        new("c","done","创建项目","已锁定",true)
    ];
    private void Move(VKanbanMove change) => cards = cards.Select(c =>
        c.Id == change.CardId ? c with { LaneId = change.To } : c).ToArray();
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
| `Label` | `string` | 必填 | 看板的可访问名称。 |
| `Lanes` | `IReadOnlyList<VKanbanLane>` | 必填 | 从左到右的列定义。 |
| `Items` | `IReadOnlyList<VKanbanCard>` | 必填 | 卡片集合，标识唯一。 |
| `OnMove` | `EventCallback<VKanbanMove>` | 空 | 接收 CardId、From、To，省略时只读。 |
| `CardTemplate` | `RenderFragment<VKanbanCard>?` | 空 | 自定义卡片正文。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

示例需要交互式渲染。静态 SSR 可展示初始状态。

VKanbanLane(Id, Title, Limit) 定义列和正数容量。VKanbanCard(Id, LaneId, Title, Detail, Locked) 关联已有列。移动只通知宿主，宿主确认后更新 Items。已满的目标列不可选，锁定卡片不能移动。卡片的下拉框可代替拖动。
