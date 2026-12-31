<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VNumberInput · 数字输入

用原生数字框录入金额、配额等十进制数据。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VNumberInput) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 年度预算

修改月预算，离开输入框后观察年度预算。 [查看 NumberBudget.razor](../../samples/Vela.Docs/Blocks/NumberBudget.razor)

```razor
<VField Label="每月预算" Hint="0 到 5000，每次增加 0.5">
    <VNumberInput Min="0" Max="5000" Step="0.5m" @bind-Value="amount" />
</VField>
<p>全年预算 · @(amount is null ? "未设置" : (amount.Value * 12).ToString("F2"))</p>
@code { private decimal? amount = 125.5m; }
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
| `Value` | `decimal?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<decimal?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<decimal?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Min` | `decimal?` | 空 | 下限，包含边界。 |
| `Max` | `decimal?` | 空 | 上限，包含边界。 |
| `Step` | `decimal?` | 任意 | 正数，每次增加的单位。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

绑定 decimal?。清空得到 null。非空输入在 change 时检查范围与步长，步长基准为 Min 或零。使用 VField 在 EditForm 中显示错误。原生表单提交仍需在服务器验证精度和范围。
