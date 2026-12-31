<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VChat · 对话容器

组合多轮消息、工具记录、流式回答和输入框。阅读历史时暂停自动滚动。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VChat) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 组件助手

发送“如何提交消息？”，试着中途停止。点击新对话后可选快捷问题。 [查看 ChatAssistant.razor](../../samples/Vela.Docs/Blocks/ChatAssistant.razor)

```razor
@implements IDisposable

<VChat Label="组件助手" Status="@status" MaxHeight="440" Empty="@(turns.Count == 0)">
    <Header>
        <div class="between">
            <strong>Vela 助手</strong>
            <VButton Variant="VVariant.Ghost" Size="VSize.Small" OnClick="Reset">新对话</VButton>
        </div>
    </Header>
    <EmptyContent>
        <div class="stack">
            <strong>想了解哪个组件？</strong>
            <div class="wrap">
                <VButton Variant="VVariant.Outline" OnClick="@(() => Send("如何展示代码？"))">展示代码</VButton>
                <VButton Variant="VVariant.Outline" OnClick="@(() => Send("如何提交消息？"))">提交消息</VButton>
            </div>
        </div>
    </EmptyContent>
    <ChildContent>
        @foreach (var turn in turns)
        {
            <VMessage @key="turn.QuestionKey" Author="我" Role="VMessageRole.User">@turn.Question</VMessage>
            <VMessage @key="turn" Author="Vela" Role="VMessageRole.Assistant">
                <VThinking State="@turn.State" Title="检索组件文档">
                    <VToolCall Name="search_docs" State="@turn.State" Input="@turn.Component"
                               Output="@(turn.State == VRunState.Completed ? "找到 1 个示例" : null)" />
                </VThinking>
                @if (turn.Answer.Length > 0)
                {
                    <VStreamingText Text="@turn.Answer" Markdown WrapCode Streaming="@(turn == active)" />
                }
                @if (turn.State == VRunState.Cancelled)
                {
                    <span class="muted">已停止生成</span>
                }
                else if (turn != active)
                {
                    <VSources Items="@(new[] { new VSource("Blazor 组件", "https://learn.microsoft.com/aspnet/core/blazor/components/", "组件参数与事件") })" />
                }
            </VMessage>
        }
    </ChildContent>
    <Composer>
        <VPromptInput @bind-Value="draft" Busy="@(active is not null)" OnSend="Send" OnStop="Stop"
                      Label="向助手提问" Placeholder="试试「如何展示代码？」">
            <Tools>本地演示 · @turns.Count 轮</Tools>
        </VPromptInput>
    </Composer>
</VChat>

@code {
    private sealed class Turn(string question, string component)
    {
        public object QuestionKey { get; } = new();
        public string Question { get; } = question;
        public string Component { get; } = component;
        public string Answer { get; set; } = "";
        public VRunState State { get; set; } = VRunState.Running;
    }

    private const string Code = "用 **VCodeBlock** 展示代码，保留缩进并提供复制按钮。\n\n```razor\n<VCodeBlock Language=\"sh\" Text=\"dotnet build\" />\n```";
    private const string Prompt = "用 **VPromptInput** 接收提问。通过 `OnSend` 读取原文，生成时设置 `Busy`，再用 `OnStop` 取消请求。";
    private readonly List<Turn> turns = [new("如何展示代码？", "VCodeBlock") { Answer = Code, State = VRunState.Completed }];
    private Turn? active;
    private CancellationTokenSource? request;
    private string draft = "", status = "";

    private async Task Send(string question)
    {
        if (active is not null) return;
        var code = question.Contains("代码") || question.Contains("code", StringComparison.OrdinalIgnoreCase);
        var turn = new Turn(question, code ? "VCodeBlock" : "VPromptInput");
        turns.Add(turn);
        active = turn;
        status = "正在查找示例…";
        using var run = new CancellationTokenSource();
        request = run;
        try
        {
            await Task.Delay(550, run.Token);
            turn.State = VRunState.Completed;
            status = "正在生成回答…";
            var answer = code ? Code : Prompt;
            for (var i = 0; i < answer.Length; i += 3)
            {
                await Task.Delay(65, run.Token);
                run.Token.ThrowIfCancellationRequested();
                turn.Answer = answer[..Math.Min(i + 3, answer.Length)];
                await InvokeAsync(StateHasChanged);
            }
            status = "回答已完成";
        }
        catch (OperationCanceledException) when (run.IsCancellationRequested)
        {
            turn.State = VRunState.Cancelled;
            if (request == run) status = "";
        }
        finally
        {
            if (request == run) { active = null; request = null; }
        }
    }

    private void Stop() => request?.Cancel();
    private void Reset()
    {
        Stop();
        request = null;
        active = null;
        turns.Clear();
        draft = status = "";
    }
    public void Dispose() => Stop();
}
```

## 只读历史

向上滚动查看早期记录，再回到最新消息。 [查看 ChatHistory.razor](../../samples/Vela.Docs/Blocks/ChatHistory.razor)

```razor
<VChat Label="评审记录" MaxHeight="165">
    <ChildContent>
        <VMessage Role="VMessageRole.System" Author="系统">本轮评审已归档</VMessage>
        <VMessage Role="VMessageRole.User" Author="Eden Blair">能用键盘发送消息吗？</VMessage>
        <VMessage Role="VMessageRole.Assistant" Author="Vela">按 Enter 发送，Shift + Enter 换行。</VMessage>
    </ChildContent>
</VChat>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string?` | 跟随语言（对话记录） | 对话及滚动区的可访问名称。 |
| `MaxHeight` | `int` | 420 | 历史区最大高度，单位为像素，最小 80。 |
| `JumpText` | `string?` | 跟随语言（回到最新） | 滚动至最新消息的按钮文字。 |
| `Header` | `RenderFragment?` | 空 | 不随历史滚动的标题和操作。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Empty` | `bool` | false | 显式进入空状态。未提供正文时也显示空状态。 |
| `EmptyContent` | `RenderFragment?` | 空 | 欢迎语和推荐提问。 |
| `Status` | `string?` | 空 | 常驻的 role=status 区域，避免逐字播报。 |
| `Composer` | `RenderFragment?` | 空 | 底部输入区，省略时适合只读历史。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可显示历史。跟随滚动、快捷键与状态更新需要交互模式。

按时间顺序渲染消息，使用稳定的 @key。VMessageScroller 只在接近末尾时跟随，离开末尾后可点击回到最新。宿主管理历史、模型请求与取消，Status 仅播报阶段变化。示例使用两份固定回答，不发送网络请求。接入后端时为每轮请求保留独立的取消令牌。
