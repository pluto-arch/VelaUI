<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VMultiSelect · 多选下拉

在可搜索的选项面板中选择多项并限制数量。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VMultiSelect) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 服务区域

选择第二个区域，观察剩余选项。输入关键词筛选，点击清空恢复。 [查看 MultiRegions.razor](../../samples/Vela.Docs/Blocks/MultiRegions.razor)

```razor
<VField Label="服务区域" Hint="最多选择两个区域">
    <VMultiSelect Options="regions" MaxSelected="2" @bind-Value="selected" />
</VField>
<p>已选区域 · @selected.Length</p>
@code {
    private string[] selected = ["cn"];
    private readonly VOption[] regions = [
        new("cn","华东"), new("hk","香港"), new("sg","新加坡"), new("jp","东京", true)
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
| `Value` | `string?[]?` | 空 | 绑定 string[] 并以空数组初始化。 |
| `ValueChanged` | `EventCallback<string[]>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<string[]>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Options` | `IReadOnlyList<VOption>` | 必填 | 值、标签和禁用状态。 |
| `Searchable` | `bool` | true | 在面板顶部搜索标签。 |
| `MaxSelected` | `int?` | 无限制 | 正整数，达到上限后仍可取消选择。 |
| `Disabled` | `bool` | false | 禁止用户修改。 |
| `Placeholder` | `string?` | 跟随语言 | 尚未选择时的提示。 |

## 渲染与交互

示例需要交互式渲染。静态 SSR 可展示初始状态。

将 string[] 初始化为空数组。VOption 的值唯一，Label 用于显示和搜索。选中后面板保持打开，Esc 关闭。过滤不会删除已选项，清空保留已禁用的固定项。服务端应重新校验实际允许的选项。
