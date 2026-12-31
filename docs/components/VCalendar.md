<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCalendar · 日历

在页面中直接显示月历，用于预约或选择单个日期。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCalendar) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 选择日期

点击顶部年份，依次选择年、月、日。只想换月份时，直接点击顶部月份。选定日期前，下方的已选日期保持不变。 [查看 CalendarBasic.razor](../../samples/Vela.Docs/Blocks/CalendarBasic.razor)

```razor
<VCalendar @bind-Value="date" />
<small class="muted">已选 · @date?.ToString("yyyy-MM-dd")</small>
@code { DateOnly? date = new(2027, 6, 12); }
```

## 跨月预约

点击月份，只有 2 月和 3 月可选。可预约日期为 2 月 26 日至 3 月 3 日，包含闰日。 [查看 CalendarLimit.razor](../../samples/Vela.Docs/Blocks/CalendarLimit.razor)

```razor
<VCalendar Label="预约日期" Min="@start" Max="@start.AddDays(6)" @bind-Value="booking" />
@code {
    DateOnly start = new(2028, 2, 26);
    DateOnly? booking = new(2028, 2, 29);
}
```

## 局部语言切换

从 2028 年 2 月 29 日切到 2029 年 2 月，观察焦点日期。切换中英文查看月份、周起始日和按钮名称。 [查看 CalendarLocale.razor](../../samples/Vela.Docs/Blocks/CalendarLocale.razor)

```razor
<div class="stack">
    <div class="wrap">
        <VButton Variant="VVariant.Outline" aria-pressed="@(english ? "false" : "true")" OnClick="() => english = false">中文</VButton>
        <VButton Variant="VVariant.Outline" aria-pressed="@(english ? "true" : "false")" OnClick="() => english = true">English</VButton>
    </div>
    <CascadingValue Value="@(english ? English : VelaLocale.Chinese)">
        <section lang="@(english ? "en-US" : "zh-CN")">
            <VCalendar @bind-Value="date" />
        </section>
    </CascadingValue>
</div>

@code {
    private static readonly VelaLocale English = VelaLocale.English with { Calendar = "Booking calendar" };
    private bool english = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";
    private DateOnly? date = new(2028, 2, 29);
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string?` | 跟随语言（日历） | 日历的可访问名称。 |
| `Value` | `DateOnly?` | 空 | 已选日期，初始显示所在月或本月。 |
| `ValueChanged` | `EventCallback<DateOnly?>` | 空 | 配合 @bind-Value 使用。 |
| `Min` | `DateOnly?` | 空 | 起始日期，含当天。 |
| `Max` | `DateOnly?` | 空 | 最后日期，含当天。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。

中文默认周一开始，英文默认周日开始，可用 VelaLocale.FirstDayOfWeek 调整，绑定 DateOnly?。点击年份，依次选择年、月、日。点击月份可直接选择当年的任意可用月份。年份面板每页 12 年，月份面板的左右按钮切换年份。Esc 取消本次浏览并返回月历。方向键移动焦点，回车或空格确认。月历中用 PageUp / PageDown 翻月，加按 Shift 切换上一年或下一年。选月后尽量保留原来的日号，例如从闰日切到平年 2 月时焦点落在 28 日。Min 和 Max 限制可选年份、月份和日期，超出范围时焦点停在最近的可选日期。仅允许同一年时隐藏选年入口。需要原生表单提交时使用 VDatePicker。
