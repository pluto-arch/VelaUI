<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VToolCall · 工具调用

呈现一次工具调用的状态、输入、输出和失败恢复操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VToolCall) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 检索结果

可在输出下补充自定义内容。 [查看 ToolBasic.razor](../../samples/Vela.Docs/Blocks/ToolBasic.razor)

```razor
<VToolCall Name="search_docs" Input="VDataGrid 分页" State="VRunState.Completed" Output="找到 3 份示例" Open>
    <VBadge Tone="VTone.Accent">本地索引</VBadge>
</VToolCall>
```

## 失败重试

点击重试，观察失败、运行中与完成三种状态。 [查看 ToolRetry.razor](../../samples/Vela.Docs/Blocks/ToolRetry.razor)

```razor
<VToolCall Name="read_file" Input="README.md" State="@state" Open Error="读取超时" OnRetry="Retry"
           Output="@(state == VRunState.Completed ? "已读取项目说明" : null)" />
@code {
    private VRunState state = VRunState.Failed;
    private async Task Retry()
    {
        state = VRunState.Running;
        await Task.Delay(650);
        state = VRunState.Completed;
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Name` | `string` | 必填 | 工具名。 |
| `State` | `VRunState` | Pending | 可选 Pending、Running、Completed、Failed、Cancelled。 |
| `Input` | `string?` | 空 | 可展示的入参摘要。 |
| `Output` | `string?` | 空 | 可展示的结果摘要。 |
| `Error` | `string?` | 空 | Failed 时显示的错误提示。 |
| `OnRetry` | `EventCallback` | 空 | 由宿主发起重试并更新 State。 |
| `Open` | `bool` | false | 原生 details 的初始状态，可用 @bind-Open 交给父级控制。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

聚焦标题后按 Enter 或空格展开。输入和输出以纯文本显示，请先由后端授权和脱敏。组件不执行工具。失败后仅在绑定 OnRetry 时出现重试按钮，等待回调期间阻止重复点击。
