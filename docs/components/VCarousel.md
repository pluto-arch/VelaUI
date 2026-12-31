<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCarousel · 轮播

按顺序浏览带自定义模板的一组内容。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCarousel) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 系列封面

点击箭头查看下一张封面。 [查看 CarouselBasic.razor](../../samples/Vela.Docs/Blocks/CarouselBasic.razor)

```razor
<VCarousel Items="@titles" Label="封面">
    <VAspectRatio Ratio="2">
        <div class="@($"landscape {context}")" role="img" aria-label="@context"></div>
    </VAspectRatio>
</VCarousel>
@code { string[] titles = ["sunrise", "dusk", "night"]; }
```

## 循环切换

第一项可以向前切换到最后一项。 [查看 CarouselLoop.razor](../../samples/Vela.Docs/Blocks/CarouselLoop.razor)

```razor
<VCarousel Items="@steps" Label="操作步骤" Loop @bind-Index="index">
    <VItem Title="@context" Description="@($"第 {index + 1} 步")" />
</VCarousel>
@code {
    int? index = 0;
    string[] steps = ["创建", "邀请", "协作"];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Items` | `IReadOnlyList<TItem>` | 必填 | 轮播数据。 |
| `ChildContent` | `RenderFragment<TItem>` | 必填 | 单项渲染模板。 |
| `EmptyContent` | `RenderFragment?` | 空 | 无数据时的内容。 |
| `Index` | `int?` | 空 | 从零开始的索引。 |
| `IndexChanged` | `EventCallback<int?>` | 空 | 配合 @bind-Index 使用。 |
| `Loop` | `bool` | false | 首尾循环。 |
| `PreviousLabel` | `string?` | 跟随语言（上一项） | 后退按钮名称。 |
| `NextLabel` | `string?` | 跟随语言（下一项） | 前进按钮名称。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。

使用强类型 Items 和 ChildContent，按上一项或下一项切换。默认不自动播放。省略 Index 时组件自行记录位置，绑定时由父级同步。
