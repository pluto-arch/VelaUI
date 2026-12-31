<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAspectRatio · 宽高比

为图片、视频或自定义内容预留固定比例的区域。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAspectRatio) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 横版封面

分母带小数点，避免 C# 整数除法。 [查看 AspectRatioWide.razor](../../samples/Vela.Docs/Blocks/AspectRatioWide.razor)

```razor
<VAspectRatio Ratio="@(16 / 9.0)">
    <div class="landscape" role="img" aria-label="海上日出"></div>
</VAspectRatio>
```

## 方形缩略图

外层限制最大宽度，缩略图保持正方形。 [查看 AspectRatioSquare.razor](../../samples/Vela.Docs/Blocks/AspectRatioSquare.razor)

```razor
<div style="max-width:110px">
    <VAspectRatio><div class="landscape dusk" role="img" aria-label="暮色山谷"></div></VAspectRatio>
</div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Ratio` | `double` | 1 | 宽高比，须为有限正数。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

按宽度除以高度传正数。图片和视频默认裁切填充，其他内容放在内部容器中。
