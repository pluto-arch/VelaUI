<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VMarker · 对话标记

在会话中插入时间分隔、状态或系统通知。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VMarker) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 日期分隔

通过文字区分不同日期的消息。 [查看 MarkerBasic.razor](../../samples/Vela.Docs/Blocks/MarkerBasic.razor)

```razor
<div class="stack">
    <VMarker>今天 · 09:32</VMarker>
    <VBubble>开始整理任务。</VBubble>
</div>
```

## 系统事件

关闭分隔线，用图标和文字说明状态。 [查看 MarkerStatus.razor](../../samples/Vela.Docs/Blocks/MarkerStatus.razor)

```razor
<VMarker Line="false"><VBadge Tone="VTone.Success">已连接</VBadge> 工作区已切换</VMarker>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Line` | `bool` | true | 显示两侧分隔线。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

普通标记不触发读屏播报。需要实时提示时将更新放入持续挂载的 role=status 区域。
