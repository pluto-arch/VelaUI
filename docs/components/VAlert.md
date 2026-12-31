<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAlert · 消息提示

在操作附近展示结果、风险或可恢复的错误。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAlert) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 消息提示

用标题概括结果，正文说明用户接下来可以做什么。 [查看 Alerts.razor](../../samples/Vela.Docs/Blocks/Alerts.razor)

```razor
<div class="stack">
    <VAlert Tone="VTone.Success" Title="保存成功">所有更改已同步。</VAlert>
    <VAlert Tone="VTone.Warning" Title="存储空间不足">请清理文件后重试。</VAlert>
</div>
```

## 失败后重试

重试后切换到成功提示，可再次模拟失败。 [查看 AlertRetry.razor](../../samples/Vela.Docs/Blocks/AlertRetry.razor)

```razor
<div class="stack">
    @if (failed)
    {
        <VAlert Tone="VTone.Danger" Title="同步失败">网络中断，本地更改已保留。</VAlert>
    }
    else
    {
        <VAlert Tone="VTone.Success">已重新同步。</VAlert>
    }
    <VButton Variant="VVariant.Outline" OnClick="() => failed = !failed">
        @(failed ? "重试" : "模拟失败")
    </VButton>
</div>

@code {
    private bool failed = true;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Tone` | `VTone` | Neutral | 可选 Neutral、Accent、Success、Warning、Danger。 |
| `Title` | `string?` | 空 | 可选的简短标题。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Danger 默认使用 role=alert，其余使用 status。避免反复播报相同的提示。需要恢复操作时在消息旁提供明确的按钮。
