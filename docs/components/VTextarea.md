<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTextarea · 多行输入

输入备注、任务说明和其他多行内容。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTextarea) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 实时字数

输入一段任务说明，观察字数变化。 [查看 TextareaBasic.razor](../../samples/Vela.Docs/Blocks/TextareaBasic.razor)

```razor
<VField Label="任务说明" Hint="@($"{text?.Length ?? 0} / 120")">
    <VTextarea Immediate @bind-Value="text" maxlength="120" placeholder="写下期望的结果…" />
</VField>
@code { string? text; }
```

## 只读摘要

只读状态仍可选择并复制内容。 [查看 TextareaRead.razor](../../samples/Vela.Docs/Blocks/TextareaRead.razor)

```razor
<VTextarea aria-label="更新摘要" @bind-Value="notes" Rows="2" readonly />
@code { string? notes = "新增深色模式。\n修复触屏布局。"; }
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
| `Rows` | `int` | 3 | 可见行数。 |
| `Immediate` | `bool` | false | 每次输入时回写。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

默认在 change 时回写。使用 Immediate 按输入回写，长文本可用 maxlength 限制长度。
