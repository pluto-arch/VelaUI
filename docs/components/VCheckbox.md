<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCheckbox · 复选框

在提交前独立勾选一个或多个选项，每个选项对应一个布尔值。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCheckbox) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 导出内容

独立勾选要导出的内容。标题始终选中，无法取消。 [查看 CheckboxBasic.razor](../../samples/Vela.Docs/Blocks/CheckboxBasic.razor)

```razor
<div class="stack">
    <label class="choice">
        <VCheckbox @bind-Value="includeComments" />
        包含评论
    </label>
    <label class="choice">
        <VCheckbox @bind-Value="includeFiles" />
        包含附件
    </label>
    <label class="choice">
        <VCheckbox @bind-Value="includeTitle" disabled />
        项目标题（必选）
    </label>
</div>

@code {
    private bool includeComments = true, includeFiles, includeTitle = true;
}
```

## 必选确认

直接确认以触发错误，再勾选后提交。 [查看 CheckboxForm.razor](../../samples/Vela.Docs/Blocks/CheckboxForm.razor)

```razor
@using System.ComponentModel.DataAnnotations

<EditForm Model="form" OnValidSubmit="Confirm" class="stack">
    <DataAnnotationsValidator />
    <VField Label="我已阅读并同意使用条款" Id="terms">
        <VCheckbox @bind-Value="form.Accepted" />
    </VField>
    <VButton Type="VButtonType.Submit">确认</VButton>
    @if (confirmed && form.Accepted)
    {
        <VAlert Tone="VTone.Success">已确认条款。</VAlert>
    }
</EditForm>

@code {
    private sealed class Consent
    {
        [Range(typeof(bool), "true", "true", ErrorMessage = "请先同意使用条款")]
        public bool Accepted { get; set; }
    }

    private readonly Consent form = new();
    private bool confirmed;
    private void Confirm() => confirmed = true;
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

用 label 包裹复选框，或通过 VField 提供标签。按空格切换。原生表单不会提交未选中的复选框。要求必须勾选时验证 true，仅使用 Required 无法排除 false。
