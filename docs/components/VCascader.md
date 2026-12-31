<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCascader · 级联选择

按层级逐步选择，向表单回写最终叶子键。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCascader) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 配送地区

把浙江切换为江苏，再依次选择南京和玄武区。 [查看 CascadeRegion.razor](../../samples/Vela.Docs/Blocks/CascadeRegion.razor)

```razor
<VField Label="配送地区">
    <VCascader Items="regions" @bind-Value="code" />
</VField>
<p>区县编号 · @(code ?? "尚未选完")</p>
@code {
    private string? code = "330106";
    private readonly VTreeNode[] regions = [
        new("33", "浙江", [new("3301", "杭州", [new("330106", "西湖区"), new("330108", "滨江区")])]),
        new("32", "江苏", [new("3201", "南京", [new("320102", "玄武区")])])
    ];
}
```

## 组合示例 · 权限配置

尝试空表单提交，再选择范围、分组和权限。 [查看 AccessRule.razor](../../samples/Vela.Docs/Blocks/AccessRule.razor)

```razor
@using System.ComponentModel.DataAnnotations

<VForm TModel="Access" Model="access" OnValidSubmit="Save">
    <VField Label="可见范围"><VTreeSelect Items="teams" @bind-Value="access.Scope" /></VField>
    <VField Label="默认分组"><VCascader Items="teams" @bind-Value="access.Team" /></VField>
    <VField Label="操作权限"><VMultiSelect Options="permissions" @bind-Value="access.Permissions" Searchable="false" /></VField>
    <div><VButton Type="VButtonType.Submit">应用权限</VButton></div>
</VForm>
@if (message is not null) { <p role="status">@message</p> }
@code {
    private sealed class Access
    {
        [Required(ErrorMessage = "请选择范围")] public string? Scope { get; set; }
        [Required(ErrorMessage = "请选择分组")] public string? Team { get; set; }
        [MinLength(1, ErrorMessage = "至少选择一项权限")] public string[] Permissions { get; set; } = [];
    }
    private readonly Access access = new();
    private readonly VTreeNode[] teams = [new("all","全部团队",[new("a","平台组"),new("b","数据组")])];
    private readonly VOption[] permissions = [new("read","查看"),new("write","编辑")];
    private string? message;
    private void Save(Access data) => message = $"已应用 {data.Permissions.Length} 项权限";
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
| `Items` | `IReadOnlyList<VTreeNode>` | 必填 | 整棵树的 Key 必须唯一且非空。Disabled 禁用整条分支。 |
| `Label` | `string?` | 跟随语言 | 未提供 VField 标签时的可访问名称。 |
| `Disabled` | `bool` | false | 禁止用户修改。 |

## 渲染与交互

示例需要交互式渲染。静态 SSR 可展示初始状态。

改变上级会清除下级选择。只选中分支时值为 null。绑定已有叶子键会展开对应路径。若需将未完成的选择也重置，可更换组件的 @key。
