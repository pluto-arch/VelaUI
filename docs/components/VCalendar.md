<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCalendar · 日历

在页面中直接显示月历，用于预约或选择单个日期。

[本地交互预览](http://127.0.0.1:5168/components?name=VCalendar) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 选择日期

用方向键移动，回车确认。切换月份不会改变已选日期。 [查看 CalendarBasic.razor](../../samples/Vela.Docs/Blocks/CalendarBasic.razor)

```razor
<VCalendar @bind-Value="date" />
<small class="muted">已选 · @date?.ToString("yyyy-MM-dd")</small>
@code { DateOnly? date = new(2027, 6, 12); }
```

## 跨月预约

仅可在 2 月 26 日至 3 月 3 日之间预约，包含闰日。 [查看 CalendarLimit.razor](../../samples/Vela.Docs/Blocks/CalendarLimit.razor)

```razor
<VCalendar Label="预约日期" Min="@start" Max="@start.AddDays(6)" @bind-Value="booking" />
@code {
    DateOnly start = new(2028, 2, 26);
    DateOnly? booking = new(2028, 2, 29);
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 日历 | 日历的可访问名称。 |
| `Value` | `DateOnly?` | 空 | 已选日期，初始显示所在月或本月。 |
| `ValueChanged` | `EventCallback<DateOnly?>` | 空 | 配合 @bind-Value 使用。 |
| `Min` | `DateOnly?` | 空 | 起始日期，含当天。 |
| `Max` | `DateOnly?` | 空 | 最后日期，含当天。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。

以周一为第一天，绑定 DateOnly?。方向键按日或周移动焦点，回车或空格选取。Min 和 Max 限制日期与翻月范围。需要原生表单提交时使用 VDatePicker。
