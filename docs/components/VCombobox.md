<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCombobox · 组合框

从本地列表中过滤并选择一项。搜索显示文字，表单保存选项值。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCombobox) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 搜索并选择

输入“广”并按回车，查看绑定的区域代码。北京是禁用项。 [查看 ComboBasic.razor](../../samples/Vela.Docs/Blocks/ComboBasic.razor)

```razor
<div class="stack">
    <VField Label="部署区域" Hint="@($"当前区域代码 · {region ?? "未选择"}")">
        <VCombobox Items="regions" @bind-Value="region" Placeholder="搜索部署区域" />
    </VField>
    <VButton Variant="VVariant.Outline" OnClick="() => region = null">清除选择</VButton>
</div>

@code {
    private string? region = "sh";
    private readonly VOption[] regions = [
        new("sh", "上海"), new("bj", "北京", Disabled: true),
        new("gz", "广州"), new("hk", "香港"), new("sg", "新加坡")
    ];
}
```

## 表单验证

先提交空表单，再输入 Wells，选择 Sadie Wells 并分配任务。 [查看 ComboForm.razor](../../samples/Vela.Docs/Blocks/ComboForm.razor)

```razor
@using System.ComponentModel.DataAnnotations

<EditForm Model="request" OnValidSubmit="Assign" class="stack">
    <DataAnnotationsValidator />
    <VField Label="负责人">
        <VCombobox Items="people" @bind-Value="request.Owner" name="owner" Placeholder="按姓名搜索"
                   EmptyText="没有找到这位成员" />
    </VField>
    <VButton Type="VButtonType.Submit">分配任务</VButton>
    @if (assigned is not null)
    {
        <VAlert Tone="VTone.Success">已分配给 @assigned</VAlert>
    }
</EditForm>

@code {
    private sealed class Assignment
    {
        [Required(ErrorMessage = "请从列表选择一位成员")]
        public string? Owner { get; set; }
    }
    private readonly Assignment request = new();
    private readonly VOption[] people = [new("m1", "Ava Quinn"), new("m2", "Sadie Wells"), new("m3", "Theo Frost")];
    private string? assigned;
    private void Assign() => assigned = people.Single(p => p.Value == request.Owner).Label;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VOption>` | 必填 | 传入 VOption(Value, Label, Disabled)。Value 为唯一字符串，按 Label 匹配，Disabled 默认 false。 |
| `Value` | `string?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<string?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<string?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Placeholder` | `string?` | 跟随语言（搜索或选择） | 无选中项时的输入提示。 |
| `EmptyText` | `string?` | 跟随语言（没有匹配项） | 没有结果时的说明。 |
| `Disabled` | `bool` | false | 禁用触发控件。 |

## 渲染与交互

需要交互模式和 Popover API。过滤和键盘高亮在浏览器内处理。静态 SSR 纯表单建议使用 VSelect。

用 VField 提供标签。输入关键字后按上下键移动，Enter 选中，Esc 或失焦恢复当前选择。输入文本本身不会提交为新值。设置绑定值为 null 可清空。控件使用隐藏字段提交选项值，文本框不重复提交。适合规模有限的本地列表。
