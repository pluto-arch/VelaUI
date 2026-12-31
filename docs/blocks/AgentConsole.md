<!-- Generated from Library.Blocks.cs and Blocks. -->
# Agent 管理平台 · AgentConsole

查看 Agent 队列、审批受限任务并追踪每次流转。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=AgentConsole) · [接入 Vela](../../README.md)

## 操作示例

添加分析任务并移到执行中。批准发布报告可解除锁定，拒绝则进入已结束。操作记录按时间倒序排列。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [AgentConsole.razor](../../samples/Vela.Docs/Blocks/AgentConsole.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<AgentConsole />
```

## 数据与回调

仅模拟本地状态。将 Enqueue、Move、Decide 对接调度服务，在服务端执行权限、并发容量与重复审批检查。操作记录由应用持久化。

## AgentConsole.razor

```razor
<div class="vb-page vb-console">
    <div class="vb-row">
        <div><h2>Agent 调度台</h2><p>运行队列 / 人工审批 / 操作记录</p></div>
        <VButton OnClick="Enqueue">添加分析任务</VButton>
    </div>
    <VKanban Label="任务队列" Lanes="lanes" Items="jobs" OnMove="Move">
        <CardTemplate Context="card">
            <strong>@card.Title</strong><small>@card.Detail</small>
            @if (card.Locked && card.LaneId == "wait") { <VBadge Tone="VTone.Warning">等待审批</VBadge> }
        </CardTemplate>
    </VKanban>
    <div class="vb-panels">
        <VCard>
            <h3>待审操作</h3>
            @if (steps.Length > 0) { <VAgentSteps Items="steps" OnDecision="Decide" Title="发布审批" /> }
            else { <p>没有待审操作</p> }
        </VCard>
        <VCard>
            <h3>操作记录</h3>
            <VTimeline Label="操作记录" Items="events" Reverse />
        </VCard>
    </div>
</div>

@code {
    private readonly VKanbanLane[] lanes = [new("wait","待执行"),new("active","执行中",2),new("done","已结束")];
    private readonly List<VKanbanCard> jobs = [
        new("audit","wait","发布报告","需人工确认",true),
        new("data","active","核对用量","Atlas"),new("summary","done","摘要生成","Swift")
    ];
    private VAgentStep[] steps = [new("audit","允许发布报告",VRunState.Pending,"仅更新本地任务状态",true)];
    private readonly List<VTimelineEvent> events = [new("0","创建调度队列","初始状态")];

    private void Record(string title) => events.Add(new(events.Count.ToString(),title,$"操作 {events.Count}",Tone:VTone.Accent));
    private void Enqueue()
    {
        var title = $"分析任务 {jobs.Count - 2}";
        jobs.Add(new(Guid.NewGuid().ToString(),"wait",title,"Swift"));
        Record($"已添加 {title}");
    }
    private void Move(VKanbanMove move)
    {
        var index = jobs.FindIndex(j => j.Id == move.CardId);
        var job = jobs[index];
        if (job.Locked || job.LaneId != move.From) return;
        jobs[index] = job with { LaneId = move.To };
        Record($"{job.Title} → {lanes.Single(l => l.Id == move.To).Title}");
    }
    private void Decide(VAgentDecision decision)
    {
        var index = jobs.FindIndex(j => j.Id == decision.StepId);
        if (steps.Length == 0 || index < 0) return;
        var status = decision.Approved ? "已批准" : "已拒绝";
        jobs[index] = jobs[index] with { Detail = status, Locked = !decision.Approved, LaneId = decision.Approved ? "wait" : "done" };
        steps = [];
        Record($"发布报告 · {status}");
    }
}
```
