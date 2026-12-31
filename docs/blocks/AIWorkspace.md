<!-- Generated from Library.Blocks.cs and Blocks. -->
# AI 工作区 · AIWorkspace

管理多个会话，选择模型并生成 Markdown 草稿。在成果区检查源码后确认导出。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=AIWorkspace) · [接入 Vela](../../README.md)

## 操作示例

切换 Swift 和 Atlas，点击“提取待办”并发送。可附加不超过 64 KiB 的演示用 UTF-8 文本（.md、.txt）。批准后出现下载链接，拒绝则保留预览。切换会话会停止生成并清空待发附件，保留文字草稿和历史。请勿提交敏感内容。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [AgentWorkspace.razor](../../samples/Vela.Docs/Blocks/AgentWorkspace.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<AgentWorkspace />
```

## 数据与回调

复制 AgentWorkspace.razor 即可运行内存演示。文档站通过 Microsoft.Extensions.AI 的 IChatClient 连接本地模拟客户端，模板独立运行时使用同一模拟逻辑，只统计附件字符。通过 Respond 传入异步文本流提供器，Models 至少包含一个可用项。实际接入前替换预置会话、模型标识和环境标签，在服务端处理授权、附件内容、模型调用与存储。确认操作只控制本地下载链接。

[接入 Microsoft.Extensions.AI](../agent-integration.md)

## AgentWorkspace.razor

```razor
@implements IDisposable
@using System.Runtime.CompilerServices
@using System.Text

<div class="vb-app vb-agent">
    <VAppShell @ref="shell" Title="@Current.Item.Title">
        <Brand>
            <svg width="26" height="26" viewBox="0 0 36 36" aria-hidden="true">
                <path d="M1 26 22 1 15 25Z" fill="currentColor"/>
                <path d="M18 25 25 5 34 22Z" fill="var(--vela-accent)"/>
                <path d="M1 29Q21 30 35 25Q23 34 9 34Z" fill="currentColor"/>
            </svg>
            <strong class="vb-brand">Vela Agent</strong>
        </Brand>
        <CollapsedBrand><strong class="vb-brand">V</strong></CollapsedBrand>
        <CollapsedNavigation>
            <VNavigationMenu Items="@Conversations" Current="@Current.Item.Id" OnSelect="item => Switch(item.Href)" />
        </CollapsedNavigation>
        <Navigation>
            <VConversation Items="@(sessions.Select(s => s.Item).ToArray())" Value="@Current.Item.Id"
                           ValueChanged="Switch" OnCreate="Create" OnRename="Rename" />
        </Navigation>
        <Footer><div class="vb-inline"><VAvatar Name="Ruby West" Size="VSize.Small" />Ruby West</div></Footer>
        <Actions>
            <VBadge Tone="VTone.Accent">@EnvironmentLabel</VBadge>
        </Actions>
        <ChildContent>
            <div class="vb-agent-grid" @key="Current">
                <VChat Empty="@(Current.Turns.Count == 0)" Label="工作区对话" MaxHeight="410" Status="@Current.Status">
                    <EmptyContent>
                        <div class="vb-agent-welcome"><strong>今天想完成什么？</strong>选择一项建议，或在下方输入任务。</div>
                    </EmptyContent>
                    <ChildContent>
                        @foreach (var turn in Current.Turns)
                        {
                            <VMessage Author="我" Role="VMessageRole.User">@turn.Question</VMessage>
                            <VMessage @key="turn" Author="Vela" Role="VMessageRole.Assistant" Time="@turn.ModelName">
                                @if (turn.State == VRunState.Completed)
                                {
                                    <span>@turn.Summary</span>
                                    <div><VButton Variant="VVariant.Outline" Size="VSize.Small" OnClick="() => ShowResult(turn)">
                                        查看成果
                                        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
                                            <path d="M5 19 19 5M7 5h12v12" />
                                        </svg>
                                    </VButton></div>
                                }
                                else
                                {
                                    <VStreamingText Text="@turn.Answer" Streaming="@(turn.State == VRunState.Running)" />
                                    @if (turn.State == VRunState.Cancelled) { <span>已停止生成</span> }
                                    @if (turn.State == VRunState.Failed) { <span>生成失败，请重新提交。</span> }
                                }
                            </VMessage>
                        }
                    </ChildContent>
                    <Composer>
                        <VSuggestion Items="@suggestions" OnSelect="text => Current.Draft = text" Disabled="@Busy" />
                        <VPromptInput @bind-Value="Current.Draft" Label="任务描述" Placeholder="描述任务，或附加一份文档…"
                                      OnSend="Send" OnStop="Stop" Busy="@Busy" Disabled="@(Current.Reading || Model is null)" MaxLength="4000">
                            <Attachments>
                                <VFileUpload @key="Current.FileKey" Label="附加文本" Accept=".md,.txt" MaxBytes="65536" Disabled="@Busy"
                                             Upload="ReadFile" OnRemove="RemoveFile" BusyChanged="Reading" />
                            </Attachments>
                            <Tools>
                                <VModelSelector Items="@Models" Value="@Model?.Id" ValueChanged="id => Current.Model = id" Disabled="@Busy" />
                            </Tools>
                        </VPromptInput>
                    </Composer>
                </VChat>
                <div class="vb-agent-result" @ref="resultPanel" tabindex="-1" role="region" aria-label="成果区">
                    @if (Current.Selected is { } item)
                    {
                        <VArtifact @key="item" Title="@(item.Title + ".md")" Source="@item.Answer">
                            <Actions>
                                @if (item.Export == VRunState.Completed)
                                {
                                    <a class="vb-download" download="vela-draft.md" href="@("data:text/markdown;charset=utf-8," + Uri.EscapeDataString(item.Answer))">
                                        下载草稿
                                        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true" width="14" height="14">
                                            <path d="M12 4v16m-6-6 6 6 6-6" />
                                        </svg>
                                    </a>
                                }
                            </Actions>
                            <Preview>
                                @if (item == report)
                                {
                                    <div class="vb-agent-chart">
                                        <div><small>本周完成任务</small><strong>24 <span>↑ 20%</span></strong></div>
                                        <svg viewBox="0 0 164 58" role="img" aria-label="周一至周五分别完成 3、5、4、5、7 项任务">
                                            @for (var i = 0; i < days.Length; i++)
                                            {
                                                <rect x="@(4 + 33 * i)" y="@(56 - days[i] * 7)" width="21" height="@(days[i] * 7)" rx="4" fill="currentColor" opacity="@(i == 4 ? "1" : ".38")"/>
                                            }
                                        </svg>
                                    </div>
                                }
                                <VMarkdown Text="@context" WrapCode />
                            </Preview>
                        </VArtifact>
                        <VAgentSteps @key="item.Id" Title="执行步骤" Items="@Steps(item)" OnDecision="choice => Decide(item, choice)" />
                    }
                    else
                    {
                        <div class="vb-agent-welcome"><strong>成果预览</strong>生成后可检查 Markdown 源码并导出。</div>
                    }
                </div>
            </div>
        </ChildContent>
    </VAppShell>
</div>

@code {
    public sealed record Exchange(string Question, string Answer);
    public sealed record Request(string ModelId, IReadOnlyList<Exchange> History, string Prompt);

    [Parameter] public Func<Request, CancellationToken, IAsyncEnumerable<string>>? Respond { get; set; }
    [Parameter] public string EnvironmentLabel { get; set; } = "本地演示";
    [Parameter] public IReadOnlyList<VModelOption> Models { get; set; } = [
        new("swift", "Swift", "精简"), new("atlas", "Atlas", "详细")
    ];

    private sealed class Turn(string question, string modelName, string title)
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Question { get; } = question;
        public string ModelName { get; } = modelName;
        public string Title { get; } = title;
        public string Answer { get; set; } = "";
        public string Summary { get; set; } = "已生成 Markdown 草稿，请在成果区检查内容。";
        public VRunState State { get; set; } = VRunState.Running;
        public VRunState Export { get; set; } = VRunState.Pending;
    }

    private sealed class Session(VConversationItem item)
    {
        public VConversationItem Item { get; set; } = item;
        public List<Turn> Turns { get; } = [];
        public Turn? Selected { get; set; }
        public string Draft { get; set; } = "";
        public string Status { get; set; } = "";
        public string? Model { get; set; }
        public string? Attachment { get; set; }
        public int FileKey { get; set; }
        public bool Reading { get; set; }
    }

    private readonly int[] days = [3, 5, 4, 5, 7];
    private readonly Turn report = new("整理本周进展，生成一份项目周报。", "Atlas", "项目周报")
    {
        State = VRunState.Completed,
        Summary = "本周完成 24 项任务，比上周多 4 项。周报已整理好，可以预览并确认导出。",
        Answer = "# 本周进展\n\n共完成 **24** 项任务，较上周增长 **20%**。\n\n- 交付 6 个新组件\n- 编写 12 份交互示例\n- 完成 6 项回归检查\n\n## 下周计划\n\n收集首轮反馈，完善移动端体验。"
    };
    private readonly VOption[] suggestions = [
        new("提取下周待办事项", "提取待办"), new("整理一份项目周报", "生成周报"), new("起草一封团队邮件", "起草邮件")
    ];
    private VLink[] Conversations => [
        new("会话") { Icon = VNavIcons.Chat, Children = sessions.Select(s => new VLink(s.Item.Title, s.Item.Id)).ToArray() }
    ];

    private readonly List<Session> sessions = [
        new(new("weekly", "项目周报", "今天")), new(new("notes", "团队会议纪要", "今天")),
        new(new("draft", "新版本发布计划", "昨天"))
    ];
    private VAppShell? shell;
    private ElementReference resultPanel;
    private bool focusResult;
    private Session Current = default!;
    private CancellationTokenSource? request;
    private bool Busy => request is not null;
    private VModelOption? Model => Models.FirstOrDefault(x => !x.Disabled && x.Id == Current.Model)
        ?? Models.FirstOrDefault(x => !x.Disabled);

    protected override void OnInitialized()
    {
        Current = sessions[0];
        Current.Model = "atlas";
        Current.Turns.Add(report);
        Current.Selected = report;
        sessions[1].Draft = "整理本次会议的重点";
        sessions[2].Draft = "起草发布邮件";
    }

    private void ShowResult(Turn turn)
    {
        Current.Selected = turn;
        focusResult = true;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!focusResult) return;
        focusResult = false;
        await resultPanel.FocusAsync();
    }

    private void Create()
    {
        var session = new Session(new(Guid.NewGuid().ToString("N"), "新会话", "今天"));
        sessions.Insert(0, session);
        Switch(session.Item.Id);
    }

    private void Switch(string id)
    {
        var next = sessions.Single(s => s.Item.Id == id);
        if (next != Current)
        {
            Stop();
            Current.Reading = false;
            Current.Attachment = null;
            Current = next;
        }
        shell?.CloseNavigation();
    }

    private void Rename(VConversationItem item) => sessions.Single(s => s.Item.Id == item.Id).Item = item;
    private void Reading(bool busy) => Current.Reading = busy;
    private void RemoveFile(string id) => Current.Attachment = null;

    private async Task ReadFile(VUploadRequest file)
    {
        var session = Current;
        if (Path.GetExtension(file.Name).ToLowerInvariant() is not (".md" or ".txt"))
            throw new InvalidDataException();
        using var reader = new StreamReader(file.Content, new UTF8Encoding(false, true), false, leaveOpen: true);
        var content = await reader.ReadToEndAsync(file.CancellationToken);
        file.CancellationToken.ThrowIfCancellationRequested();
        if (session == Current) session.Attachment = content;
    }

    private async Task Send(string text)
    {
        if (Busy || Current.Reading || Model is not { } selected) return;
        var session = Current;
        var history = session.Turns.Where(t => t.State == VRunState.Completed).Select(t => new Exchange(t.Question, t.Answer)).ToArray();
        var prompt = session.Attachment is null ? text : text + "\n\n附件内容\n" + session.Attachment;
        var input = new Request(selected.Id, history, prompt);
        var turn = new Turn(text, selected.Name, $"草稿 {session.Turns.Count + 1}");
        session.Attachment = null;
        session.FileKey++;
        session.Turns.Add(turn);
        session.Status = "正在生成…";
        using var run = new CancellationTokenSource();
        request = run;
        try
        {
            var chunks = Respond is null ? Simulate(input.ModelId, input.Prompt, run.Token) : Respond(input, run.Token);
            var result = new StringBuilder();
            var last = Environment.TickCount64;
            await foreach (var part in chunks.WithCancellation(run.Token))
            {
                run.Token.ThrowIfCancellationRequested();
                result.Append(part);
                if (turn.Answer.Length == 0 || Environment.TickCount64 - last >= 40)
                {
                    turn.Answer = result.ToString();
                    await InvokeAsync(StateHasChanged);
                    last = Environment.TickCount64;
                }
            }
            run.Token.ThrowIfCancellationRequested();
            turn.Answer = result.ToString();
            if (string.IsNullOrWhiteSpace(turn.Answer)) throw new InvalidDataException();
            turn.State = VRunState.Completed;
            session.Selected = turn;
            session.Status = "";
        }
        catch (Exception) when (run.IsCancellationRequested) { turn.State = VRunState.Cancelled; }
        catch (Exception)
        {
            turn.State = VRunState.Failed;
            session.Status = "";
            if (session.Draft.Length == 0) session.Draft = text;
        }
        finally { if (request == run) request = null; }
    }

    private static VAgentStep[] Steps(Turn turn) => [
        new("draft", "生成草稿", VRunState.Completed),
        new("export", "准备下载文件", turn.Export, turn.Export == VRunState.Pending ? "批准后显示下载链接，仅保留在当前页面。" : null, true)
    ];

    private void Decide(Turn turn, VAgentDecision choice)
    {
        if (turn != Current.Selected || choice.StepId != "export" || turn.Export != VRunState.Pending) return;
        turn.Export = choice.Approved ? VRunState.Completed : VRunState.Cancelled;
    }

    public static async IAsyncEnumerable<string> Simulate(string model, string prompt, [EnumeratorCancellation] CancellationToken token)
    {
        var answer = prompt.Contains("邮件", StringComparison.OrdinalIgnoreCase) ? "# 团队邮件\n\n大家好，本周迭代已完成。请在周三前提交体验反馈。"
            : prompt.Contains("待办", StringComparison.OrdinalIgnoreCase) ? "# 下周待办\n\n- 汇总用户反馈\n- 复测移动端布局\n- 整理发布说明"
            : "# 项目周报\n\n本周已完成组件开发和示例验证。";
        if (model == "atlas") answer += "\n\n## 后续安排\n\n周五评审结果，确认下一轮优先级。";
        const string separator = "\n\n附件内容\n";
        var index = prompt.IndexOf(separator, StringComparison.Ordinal);
        if (index >= 0) answer += $"\n\n已读取附件，共 {prompt.Length - index - separator.Length} 个字符。";
        for (int i = 0; i < answer.Length; i += 3)
        {
            await Task.Delay(75, token);
            yield return answer.Substring(i, Math.Min(3, answer.Length - i));
        }
    }

    private void Stop()
    {
        if (request is not { } run) return;
        request = null;
        Current.Status = "";
        Current.Turns[^1].State = VRunState.Cancelled;
        run.Cancel();
    }
    public void Dispose() => Stop();
}
```
