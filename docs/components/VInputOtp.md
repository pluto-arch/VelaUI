<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VInputOtp · 验证码

使用一个可粘贴、可自动填充的输入框收集数字验证码。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VInputOtp) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 短信验证码

粘贴包含前导零的六位数字。 [查看 InputOtpBasic.razor](../../samples/Vela.Docs/Blocks/InputOtpBasic.razor)

```razor
<VField Label="短信验证码" Hint="@($"{pin?.Length ?? 0} / 6 位")">
    <VInputOtp @bind-Value="pin" required />
</VField>
@code { string? pin; }
```

## 四位配对码

填满四位后启用下一步。 [查看 InputOtpShort.razor](../../samples/Vela.Docs/Blocks/InputOtpShort.razor)

```razor
<div class="stack">
    <VInputOtp aria-label="设备配对码" Length="4" @bind-Value="pin" />
    <VButton Disabled="@(pin?.Length != 4)" OnClick="() => ready = true">下一步</VButton>
    @if (ready) { <span>已准备配对</span> }
</div>
@code {
    string? pin;
    bool ready;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Value` | `string?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<string?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<string?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Length` | `int` | 6 | 验证码长度，支持 1 到 12 位。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

保留前导零，交互时过滤非 ASCII 数字。使用字符串绑定。pattern 约束完整长度，是否必填由 required 指定。示例只采集输入，实际验证由应用完成。
