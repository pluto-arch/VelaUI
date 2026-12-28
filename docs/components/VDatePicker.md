<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDatePicker · 日期选择

使用浏览器的日期面板编辑不含时间的日历日期。

[本地交互预览](http://127.0.0.1:5168/components?name=VDatePicker) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 截止日期

选取日期或清空输入。 [查看 DatePickerBasic.razor](../../samples/Vela.Docs/Blocks/DatePickerBasic.razor)

```razor
<VField Label="截止日期" Hint="@(due?.ToString("yyyy-MM-dd") ?? "尚未安排")">
    <VDatePicker @bind-Value="due" />
</VField>
@code { DateOnly? due; }
```

## 限定日期

只允许选择活动所在周。 [查看 DatePickerLimit.razor](../../samples/Vela.Docs/Blocks/DatePickerLimit.razor)

```razor
<VField Label="预约日期" Hint="6 月 1 日至 7 日">
    <VDatePicker @bind-Value="day" Min="@start" Max="@start.AddDays(6)" />
</VField>
@code {
    DateOnly start = new(2027, 6, 1);
    DateOnly? day = new(2027, 6, 3);
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Value` | `DateOnly?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<DateOnly?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<DateOnly?>>` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Min` | `DateOnly?` | 空 | 最早可选日期。 |
| `Max` | `DateOnly?` | 空 | 最晚可选日期。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

显示格式跟随浏览器区域设置。表单提交使用 yyyy-MM-dd，空值映射为 null。Min 与 Max 是原生约束，业务层仍应校验。需要常驻月历可使用 VCalendar。
