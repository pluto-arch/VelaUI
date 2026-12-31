<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VBubble · 对话气泡

为短消息提供自然换行和气泡背景。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VBubble) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 双向消息

用逻辑方向排列收发消息。 [查看 BubbleBasic.razor](../../samples/Vela.Docs/Blocks/BubbleBasic.razor)

```razor
<div class="stack">
    <VBubble Outgoing>预览准备好了吗？</VBubble>
    <VBubble>已准备好，可以开始检查。</VBubble>
</div>
```

## 气泡中插入文件

复用附件组件呈现文件元数据。 [查看 BubbleFile.razor](../../samples/Vela.Docs/Blocks/BubbleFile.razor)

```razor
<VBubble><VAttachment Name="report.md" Info="Markdown · 2 KB" /></VBubble>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Outgoing` | `bool` | false | 标记为发送方。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Outgoing 将消息放在行尾，并使用强调色。消息作者、时间以及头像可由 VMessage 组织。
