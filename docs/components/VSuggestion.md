<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSuggestion · 快捷建议

把推荐问题或快捷指令呈现为一组可换行的按钮。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSuggestion) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 填入草稿

选择建议，再修改和发送。 [查看 SuggestionBasic.razor](../../samples/Vela.Docs/Blocks/SuggestionBasic.razor)

```razor
<div class="stack">
    <VSuggestion Items="@suggestions" OnSelect="text => draft = text" />
    <VPromptInput @bind-Value="draft" OnSend="text => sent = text" />
    @if (sent is not null) { <span role="status">已提交 · @sent</span> }
</div>
@code {
    private string draft = "";
    private string? sent;
    private readonly VOption[] suggestions = [new("总结最近一周的进度", "生成周报"), new("提取会议中的待办事项", "整理待办")];
}
```

## 快捷指令

展示指令键名和禁用状态。 [查看 SuggestionCommands.razor](../../samples/Vela.Docs/Blocks/SuggestionCommands.razor)

```razor
<div class="stack">
    <VSuggestion Items="@commands" Label="快捷指令" OnSelect="value => command = value">
        <ItemTemplate><VKbd>@context.Value</VKbd> @context.Label</ItemTemplate>
    </VSuggestion>
    <span role="status">@command</span>
</div>
@code {
    private string command = "选择一条指令";
    private readonly VOption[] commands = [new("/plan", "计划"), new("/check", "检查"), new("/run", "执行", true)];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VOption>` | 必填 | VOption(Value, Label, Disabled)，Value 唯一非空。 |
| `OnSelect` | `EventCallback<string>` | 空 | 选择后接收 Value。 |
| `Label` | `string?` | 跟随语言（推荐问题） | 按钮组名称。 |
| `Disabled` | `bool` | false | 禁用操作。 |
| `ItemTemplate` | `RenderFragment<VOption>?` | 空 | 替换按钮文字。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Tab 导航，Enter 或空格选择。按钮只返回选项值，宿主可决定填入草稿还是直接处理。异步回调执行期间锁定整组按钮。模板中避免嵌套交互元素。
