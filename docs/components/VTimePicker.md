<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTimePicker · 时间选择

使用本地时钟录入时间，支持秒和跨午夜时段。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTimePicker) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 夜间任务

切换深色主题，选到 06 时观察分钟与秒的限制，点击应用确认。 [查看 TimeShift.razor](../../samples/Vela.Docs/Blocks/TimeShift.razor)

```razor
<VField Label="夜间任务" Hint="允许范围从 22 点到次日 6 点">
    <VTimePicker Seconds Min="@(new TimeOnly(22, 0))" Max="@(new TimeOnly(6, 0))" @bind-Value="time" />
</VField>
<p>启动时间 · @(time?.ToString("HH:mm:ss") ?? "未设置")</p>
@code { private TimeOnly? time = new(23, 15, 30); }
```

## 组合示例 · 执行计划

填入 101 或 19:00 后离开输入框，检查错误提示。改为范围内的值再保存。 [查看 ScheduleRule.razor](../../samples/Vela.Docs/Blocks/ScheduleRule.razor)

```razor
@using System.ComponentModel.DataAnnotations

<VForm TModel="Rule" Model="rule" OnValidSubmit="Save">
    <VField Label="每日额度" Class="validation-slot" Hint="1 到 100 的整数">
        <VNumberInput @bind-Value="rule.Limit" Min="1" Max="100" Step="1" />
    </VField>
    <VField Label="执行时间" Class="validation-slot" Hint="09:00 到 18:00">
        <VTimePicker @bind-Value="rule.Start" Min="@(new TimeOnly(9,0))" Max="@(new TimeOnly(18,0))" />
    </VField>
    <div><VButton Type="VButtonType.Submit">保存计划</VButton></div>
</VForm>
@if (saved is not null) { <p role="status">@saved</p> }
@code {
    private sealed class Rule
    {
        [Required(ErrorMessage = "请填写额度"), Range(1, 100)]
        public decimal? Limit { get; set; } = 20;
        [Required(ErrorMessage = "请选择时间")]
        public TimeOnly? Start { get; set; } = new(9, 30);
    }
    private readonly Rule rule = new();
    private string? saved;
    private void Save(Rule model) => saved = $"上次保存 · {model.Start:HH:mm} · {model.Limit} 次";
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Value` | `TimeOnly?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<TimeOnly?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<TimeOnly?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Min` | `TimeOnly?` | 空 | 允许时段的起点。 |
| `Max` | `TimeOnly?` | 空 | 允许时段的终点。 |
| `Seconds` | `bool` | false | 启用秒级输入。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

绑定 TimeOnly?，不做时区换算。Min 大于 Max 时表示跨午夜，起止时刻都可选。默认精确到分钟，使用秒级边界时请启用 Seconds。交互模式下点击输入框、时钟图标或按向下键展开。上下键选择，左右键切换列，Home 和 End 移到首末可选值。点击应用回写，Esc 或点击外部放弃面板草稿。也可输入 HH:mm 或启用秒后输入 HH:mm:ss，失焦时回写。静态 SSR 保留浏览器原生 time 输入框。
