<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VChart · 图表

用条形图、折线图、面积图、环形图和柱线组合图展示趋势与构成。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VChart) · [Vela 组件索引](../component-index.md)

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

## 双系列折线图

比较本周和上周，按 Tab 逐点查看。 [查看 ChartLine.razor](../../samples/Vela.Docs/Blocks/ChartLine.razor)

```razor
<VChart Kind="VChartKind.Line" Title="每日构建次数" Items="runs" Comparison="previous"
        SeriesName="本周" ComparisonName="上周" Max="80" Unit=" 次" />
@code {
    private static readonly VDataPoint[] runs = [new("周一",32),new("周二",52),new("周三",39),new("周四",66),new("周五",72)];
    private static readonly VDataPoint[] previous = [new("周一",24),new("周二",33),new("周三",48),new("周四",42),new("周五",56)];
}
```

## 面积图与点选

点击一个时刻，记录最近查看的负载。 [查看 ChartArea.razor](../../samples/Vela.Docs/Blocks/ChartArea.razor)

```razor
<VChart Kind="VChartKind.Area" Title="服务负载" Items="samples" Unit="%" Max="100" OnSelect="Inspect" />
@if (last is not null) { <p role="status">上次查看 · @last.Label · @last.Value%</p> }
@code {
    private VDataPoint? last;
    private void Inspect(VDataPoint point) => last = point;
    private static readonly VDataPoint[] samples = [
        new("08:00",18),new("10:00",53),new("12:00",38),new("14:00",71),new("16:00",62),new("18:00",88),new("20:00",48)
    ];
}
```

## 环形图

悬停扇区或聚焦图例，查看来源占比。 [查看 ChartDonut.razor](../../samples/Vela.Docs/Blocks/ChartDonut.razor)

```razor
<VChart Kind="VChartKind.Donut" Title="请求来源" Items="sources" />
@code {
    private static readonly VDataPoint[] sources = [
        new("控制台", 540), new("API", 285), new("自动化", 125), new("其他", 50)
    ];
}
```

## 柱线组合图

比较实际订单量与目标。展开查看数据核对每个月的数值。 [查看 ChartCombo.razor](../../samples/Vela.Docs/Blocks/ChartCombo.razor)

```razor
<VChart Kind="VChartKind.Combo" Title="订单与目标" Items="orders" SeriesName="订单"
        Comparison="targets" ComparisonName="目标" Unit=" 单" Max="200" />
@code {
    private static readonly VDataPoint[] orders = [new("1 月",84),new("2 月",128),new("3 月",105),new("4 月",162),new("5 月",180)];
    private static readonly VDataPoint[] targets = [new("1 月",90),new("2 月",110),new("3 月",130),new("4 月",145),new("5 月",170)];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 图表标题。 |
| `Kind` | `VChartKind` | Bar | Bar、Line、Area、Donut 或 Combo。 |
| `Comparison` | `IReadOnlyList<VDataPoint>?` | 空 | Combo 必填，Line 和 Area 可选。 |
| `SeriesName` | `string?` | 标题 | 主系列图例。 |
| `ComparisonName` | `string?` | 跟随语言 | 对比系列图例。 |
| `OnSelect` | `EventCallback<VDataPoint>` | 空 | 选中数据点或扇区时传回主系列数据点。Bar 只读。 |
| `Items` | `IReadOnlyList<VDataPoint>` | 必填 | 每项为 VDataPoint(Label, Value)。 |
| `Unit` | `string?` | 空 | 数字后缀。 |
| `Max` | `decimal?` | 空 | 固定正数上限，环形图不可用。 |
| `EmptyContent` | `RenderFragment?` | 空 | 空数据占位。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 输出 SVG 和可读数值。选中数据点和触发 OnSelect 回调需要交互模式。

数据按传入顺序绘制，数值必须非负。折线与面积图可增加一组同单位对比数据，组合图用柱表示主系列，线表示对比系列。两个系列的标签与顺序必须一致。Max 只限制绘图高度，原始值可以通过查看数据读取。环形图以总和为分母，所有值均为零时显示空环。折线图、面积图和组合图在鼠标悬停或键盘聚焦时显示提示。点击选中数据点后，移开鼠标即收起提示，选中状态保留。点击或按 Enter 可切换选中状态，按 Esc 取消选择。用 --vela-chart-1 至 --vela-chart-6 调整配色，--vela-chart-height 调整趋势图高度。密集数据请先按周期聚合。
