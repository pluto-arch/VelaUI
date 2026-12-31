<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VRadioGroup · 单选组

从同一组可见选项中选择一个值。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VRadioGroup) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 权限选择

使用方向键切换，管理员选项已禁用。 [查看 RadioGroupBasic.razor](../../samples/Vela.Docs/Blocks/RadioGroupBasic.razor)

```razor
<VRadioGroup Label="项目权限" Options="@roles" @bind-Value="role" />
<small class="muted">角色代码 · @role</small>
@code {
    string? role = "read";
    VOption[] roles = [new("read", "只读"), new("edit", "编辑"), new("admin", "管理员", true)];
}
```

## 行内选择

用明确的 name 标识提交字段。 [查看 RadioGroupInline.razor](../../samples/Vela.Docs/Blocks/RadioGroupInline.razor)

```razor
<VRadioGroup Label="同步频率" Inline name="frequency" Options="@choices" @bind-Value="frequency" />
@code {
    string? frequency = "week";
    VOption[] choices = [new("day", "每天"), new("week", "每周"), new("off", "关闭")];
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
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Options` | `IReadOnlyList<VOption>` | 必填 | VOption(Value, Label, Disabled) 列表，值须唯一。 |
| `Inline` | `bool` | false | 横向排列，多余内容换行。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

Label 是组名称。方向键切换选项，浏览器跳过禁用项。静态表单可传 name，多个组应使用不同的名称。组外可配合 ValidationMessage。
