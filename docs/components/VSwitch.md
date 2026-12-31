<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSwitch · 开关

切换立即生效的双态设置，例如自动保存或邮件通知。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSwitch) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 自动保存

切换后立即更新说明。 [查看 SwitchBasic.razor](../../samples/Vela.Docs/Blocks/SwitchBasic.razor)

```razor
<label class="between">
    自动保存
    <VSwitch @bind-Value="enabled" />
</label>
<p role="status">@(enabled ? "每 5 分钟保存一次。" : "请手动保存更改。")</p>

@code {
    private bool enabled = true;
}
```

## 通知设置

每个开关单独绑定一个布尔值，点击文字也能切换。 [查看 Preferences.razor](../../samples/Vela.Docs/Blocks/Preferences.razor)

```razor
<div class="stack">
    <label class="between">邮件通知 <VSwitch @bind-Value="email" /></label>
    <label class="between">桌面推送 <VSwitch @bind-Value="desktop" /></label>
    <label class="between">每周摘要 <VSwitch @bind-Value="weekly" /></label>
</div>

@code {
    private bool email = true, desktop, weekly = true;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Value` | `bool` | false | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<bool>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<bool>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

点击关联的标签或按空格切换。使用稳定的设置名称，另用文字说明开关结果。需要等待表单确认的选择更适合 VCheckbox。
