<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VButtonGroup · 按钮组

合并一组紧密相关的操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VButtonGroup) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 缩放控制

用左右按钮按 10% 调整，中间恢复默认值。 [查看 ButtonGroupBasic.razor](../../samples/Vela.Docs/Blocks/ButtonGroupBasic.razor)

```razor
<VButtonGroup Label="缩放控制">
    <VButton Variant="VVariant.Outline" aria-label="缩小" Disabled="@(zoom <= 50)" OnClick="() => zoom -= 10">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
            <path d="M5 12h14" />
        </svg>
    </VButton>
    <VButton Variant="VVariant.Outline" OnClick="() => zoom = 100">@zoom%</VButton>
    <VButton Variant="VVariant.Outline" aria-label="放大" Disabled="@(zoom >= 200)" OnClick="() => zoom += 10">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
            <path d="M5 12h14M12 5v14" />
        </svg>
    </VButton>
</VButtonGroup>
@code { int zoom = 100; }
```

## 纵向操作

可单独禁用组内的按钮。 [查看 ButtonGroupVertical.razor](../../samples/Vela.Docs/Blocks/ButtonGroupVertical.razor)

```razor
<VButtonGroup Vertical Label="顺序">
    <VButton Variant="VVariant.Outline" Disabled>上移</VButton>
    <VButton Variant="VVariant.Outline" OnClick="() => moved = true" Disabled="@moved">下移</VButton>
</VButtonGroup>
@code { bool moved; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Vertical` | `bool` | false | 改为纵向排列。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

建议使用相同尺寸的 Outline 按钮。每个按钮独立接收 Tab 焦点，需要互斥选择时使用 VToggleGroup。
