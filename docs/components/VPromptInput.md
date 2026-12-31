<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VPromptInput · 消息输入

带有发送、停止、附件与工具插槽的多行消息输入框。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VPromptInput) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 键盘发送

输入两行消息后按 Enter，检查换行和缩进。 [查看 PromptBasic.razor](../../samples/Vela.Docs/Blocks/PromptBasic.razor)

```razor
<div class="stack">
    <VPromptInput Label="撰写消息" OnSend="text => sent = text" MaxLength="300">
        <Tools>Shift + Enter 换行</Tools>
    </VPromptInput>
    @if (sent is not null) { <VMessage Author="我" Role="VMessageRole.User">@sent</VMessage> }
</div>
@code { private string? sent; }
```

## 附件与停止

移除文档或重新引用，发送后按 Esc 停止模拟任务。 [查看 PromptBound.razor](../../samples/Vela.Docs/Blocks/PromptBound.razor)

```razor
<div class="stack">
    <VPromptInput @bind-Value="draft" Label="文档提问" MaxLength="120" Busy="@busy"
                  OnSend="Send" OnStop="() => busy = false">
        <Attachments>
            @if (attached) { <VAttachment Name="README.md" OnRemove="() => attached = false" /> }
        </Attachments>
        <Tools>
            <VToggle Size="VSize.Small" @bind-Pressed="attached">引用文档</VToggle>
            <span>@draft.Length / 120</span>
        </Tools>
    </VPromptInput>
    <span role="status">@(busy ? "模拟生成中，按 Esc 停止" : "可以发送消息")</span>
</div>
@code {
    private string draft = "总结这份文档";
    private bool attached = true, busy;
    private void Send(string text) => busy = true;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Value` | `string?` | 空 | 用 @bind-Value 同步草稿。未绑定时仅作初值。 |
| `ValueChanged` | `EventCallback<string>` | 空 | 编辑或清空后回写新值。 |
| `OnSend` | `EventCallback<string>` | 空 | 提交消息。未配置时禁用发送。 |
| `OnStop` | `EventCallback` | 空 | 请求取消，宿主负责停止生成并复位 Busy。 |
| `Busy` | `bool` | false | 将发送按钮切换成停止按钮。 |
| `Disabled` | `bool` | false | 禁用输入和内置操作，自定义工具自行控制。 |
| `MaxLength` | `int?` | 空 | 原生 maxlength 上限，按 UTF-16 单元计算。 |
| `Label` | `string?` | 跟随语言（消息） | 文本域的可访问名称。 |
| `Placeholder` | `string?` | 跟随语言（输入消息…） | 空草稿提示。 |
| `SendLabel` | `string?` | 跟随语言（发送） | 发送按钮名称。 |
| `StopLabel` | `string?` | 跟随语言（停止生成） | 停止按钮名称。 |
| `Attachments` | `RenderFragment?` | 空 | 文本域上方的附件预览，文件处理由宿主负责。 |
| `Tools` | `RenderFragment?` | 空 | 发送按钮旁的自定义操作。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式，快捷键按需加载 interactions.js。

Enter 发送，Shift + Enter 换行，输入法选词不发送。生成时仍可编辑下一条草稿，在输入框按 Esc 请求停止。空白、超长及重复发送被拦截。发送前清空草稿，回调收到保留缩进的原文，失败时可由宿主回填。适合对话输入，不参与 EditForm 验证。
