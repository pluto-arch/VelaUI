<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VChart · 条形图

用水平条形图比较单系列的非负数值。

[本地交互预览](http://127.0.0.1:5168/components?name=VChart) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 按最大值缩放

比较不同来源的访问量。 [查看 ChartBasic.razor](../../samples/Vela.Docs/Blocks/ChartBasic.razor)

```razor
<VChart Title="本周访问量" Items="@data" />
@code {
    VDataPoint[] data = [new("直接访问", 840), new("搜索", 580), new("推荐", 265)];
}
```

## 统一百分比

以 100 为上限，保留小数。 [查看 ChartMax.razor](../../samples/Vela.Docs/Blocks/ChartMax.razor)

```razor
<VChart Title="任务完成率" Items="@data" Max="100" Unit="%" />
@code {
    VDataPoint[] data = [new("文档", 92.5m), new("开发", 76), new("测试", 0)];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 图表标题。 |
| `Items` | `IReadOnlyList<VDataPoint>` | 必填 | 每项为 VDataPoint(Label, Value)。 |
| `Unit` | `string?` | 空 | 数字后缀。 |
| `Max` | `decimal?` | 空 | 固定上限，超出时条形封顶。 |
| `EmptyContent` | `RenderFragment?` | 空 | 空数据占位。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

默认按最大值缩放，Max 可指定统一上限。文字始终显示原始值，条形仅作视觉补充。暂不支持负数、多系列、折线和缩放。
