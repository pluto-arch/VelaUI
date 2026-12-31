# 在 AI 工作区接入 Microsoft.Extensions.AI

[运行工作区](https://velaui.dotnetgeek.club/blocks?name=AIWorkspace) · [页面模板](blocks/AIWorkspace.md) · [可编译的适配器](../samples/Vela.Docs/WorkspaceChat.cs)

## 先运行本地演示

在仓库根目录执行 `dotnet run --project samples/Vela.Docs`。文档站通过依赖注入把 `DemoChatClient` 注册为 `IChatClient`，再把 `WorkspaceChat.Reply` 传给工作区。演示不会访问外部模型。

选择 Atlas，点击“提取待办”，附加一份不超过 64 KiB 的 UTF-8 测试文件后发送。完成后预览会显示附件字符数和“后续安排”。换成 Swift 再次生成，可查看较短的回答。点击“批准”才会出现下载链接。切换会话会取消正在生成的请求，并清除待发送的附件。

## 接入自己的应用

1. 先按[模板说明](blocks/AIWorkspace.md)引入 `AgentWorkspace.razor` 和样式。单独使用模板时可以直接运行 `<AgentWorkspace />`，它使用本地演示函数。
2. 使用 Microsoft.Extensions.AI 的宿主可参考 [Vela.Docs.csproj](../samples/Vela.Docs/Vela.Docs.csproj)。示例引用 `Microsoft.Extensions.AI.Abstractions` 10.11.1。实际项目应与已有提供程序的版本保持兼容。Vela.Blazor 本身不需要该依赖。
3. 复制 [WorkspaceChat.cs](../samples/Vela.Docs/WorkspaceChat.cs) 中的 WorkspaceChat 类及所需命名空间，调整 AgentWorkspace 所在命名空间。宿主注册自己的 IChatClient 实现，再注册 `builder.Services.AddScoped<WorkspaceChat>();`。示例文件内的 DemoChatClient 仅供本地测试。
4. 在交互式宿主页注入适配器。将下面的示例标识替换为提供程序支持且当前用户有权选择的模型。请同时移除模板内预填的演示消息和统计图，避免将示例历史传入真实模型。

```razor
@inject WorkspaceChat Chat

<AgentWorkspace Models="@models" Respond="Chat.Reply" EnvironmentLabel="团队空间" />

@code {
    private readonly VModelOption[] models = [
        new("team-text", "文档助手", "文本"),
        new("team-analysis", "分析助手", "长文档")
    ];
}
```

## 数据边界

- Respond 接收 `AgentWorkspace.Request` 和取消令牌，返回 `IAsyncEnumerable<string>`。每次返回新增的文本片段。适配器将完整历史按用户和助手角色交替排列，追加当前提示，传递模型 Id 与取消令牌。只返回文字内容，工具调用和附件处理规则由服务端另行实现。
- 当前会话仅把成功的问答对放进下一轮历史。每次发送只在当前提示中附带本次附件的完整文本。停止后保留已显示的片段，错误时尝试回填原问题，附件需要重新选择。
- 示例不会持久化历史或上传文件。在 Blazor Server 中选择文件会向文档站发送字节。切换到真实提供程序后，附件内容会随提示提交，请在发送前告知用户并按应用策略限制类型、大小和可访问范围。
- 在服务端管理凭据、模型访问权限、会话归属和上下文预算。工作区的确认仅用于生成浏览器下载链接。调用外部工具或写入项目时，需要服务端复核目标、权限和审批状态。
