<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDatePicker · 日期选择

使用跟随主题的日历选择日期，也可以直接输入。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDatePicker) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 截止日期

切换强调色或深色主题再打开日历，试试今天和清空。 [查看 DatePickerBasic.razor](../../samples/Vela.Docs/Blocks/DatePickerBasic.razor)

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
| `ValueExpression` | `Expression<Func<DateOnly?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Min` | `DateOnly?` | 空 | 最早可选日期。 |
| `Max` | `DateOnly?` | 空 | 最晚可选日期。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

交互模式下点击输入框、日历图标或按向下键打开 VCalendar。点击年份后依次选月、选日，也可点击月份直接跳转。选定日期前输入框保持原值。方向键移动，Enter 选取日期。Esc 从年份或月份面板返回月历，再按一次关闭。手动输入 yyyy-MM-dd，失焦时回写。清空得到 null。Min 和 Max 同时约束输入、日期按钮和今天操作。今天使用当前渲染环境的本地日期。静态 SSR 保留原生 date 输入框，样式由浏览器决定。
