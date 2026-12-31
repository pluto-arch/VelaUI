<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VResizable · 可调整面板

拖动分隔条，改变两个面板的相对大小。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VResizable) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 左右分栏

拖动中央分隔条，观察宽度比例。 [查看 ResizableBasic.razor](../../samples/Vela.Docs/Blocks/ResizableBasic.razor)

```razor
<VResizable Label="目录宽度" @bind-Value="split">
    <First>目录</First>
    <Second>编辑区</Second>
</VResizable>
<small>目录宽度 · @split%</small>
@code { int? split = 35; }
```

## 上下分栏

使用上、下方向键改变高度。 [查看 ResizableVertical.razor](../../samples/Vela.Docs/Blocks/ResizableVertical.razor)

```razor
<div style="height:190px">
    <VResizable Label="预览高度" Vertical>
        <First>预览</First>
        <Second>输出</Second>
    </VResizable>
</div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 提供可访问名称。 |
| `First` | `RenderFragment?` | 必填 | 起始面板。 |
| `Second` | `RenderFragment?` | 必填 | 结束面板。 |
| `Vertical` | `bool` | false | 上下排列。 |
| `Value` | `int?` | 空 | 起始面板百分比，默认 50。 |
| `ValueChanged` | `EventCallback<int?>` | 空 | 拖动结束或键盘调整后通知。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。静态 SSR 可呈现初始内容。

聚焦分隔条后可用方向键按 1% 调整，Home 和 End 到达 10% 与 90%。纵向布局应为容器指定高度。以百分比绑定，父级决定是否持久化。
