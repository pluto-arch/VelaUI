<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTreeSelect · 树形选择

在下拉树中搜索、单选或跨分支多选。搜索时自动展开匹配节点的父级。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTreeSelect) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 部门选择

打开当前路径，切换开发组或清空选择。 [查看 TreeDepartment.razor](../../samples/Vela.Docs/Blocks/TreeDepartment.razor)

```razor
<VField Label="归属部门">
    <VTreeSelect Items="departments" @bind-Value="department" LeafOnly />
</VField>
<p>部门编号 · @(department ?? "未选择")</p>
@code {
    private string? department = "ux";
    private readonly VTreeNode[] departments = [
        new("product","产品中心",[new("ux","设计组"),new("dev","开发组")]),
        new("help","客户支持"), new("ops","运维组", Disabled:true)
    ];
}
```

## 搜索目录

输入 api，查看自动展开的工作区和开发文档。清除搜索词后可继续浏览。 [查看 TreeSearch.razor](../../samples/Vela.Docs/Blocks/TreeSearch.razor)

```razor
<VField Label="目标目录">
    <VTreeSelect Items="folders" Searchable @bind-Value="folder" Placeholder="选择目录" />
</VField>
<p>目录键 · @(folder ?? "未选择")</p>

@code {
    private string? folder;
    private readonly VTreeNode[] folders = [
        new("studio", "工作区", [
            new("design", "设计资源", [new("icons", "图标库"), new("colors", "主题色")]),
            new("docs", "开发文档", [new("api", "API 参考"), new("guide", "接入指南")])
        ]),
        new("archive", "归档", Disabled: true)
    ];
}
```

## 跨部门多选与校验

搜索后端组并勾选，再搜索测试组。点击完成后保存，或清空后提交以查看必填校验。 [查看 TreeMultiple.razor](../../samples/Vela.Docs/Blocks/TreeMultiple.razor)

```razor
@using System.ComponentModel.DataAnnotations

<VForm TModel="Subscription" Model="model" OnValidSubmit="Save">
    <VField Label="通知对象" Hint="可跨部门选择多个小组">
        <VTreeSelect Items="teams" Multiple Searchable LeafOnly @bind-Values="model.Keys"
                     Placeholder="选择接收通知的小组" />
    </VField>
    <p>已选 @model.Keys.Length 个小组</p>
    <div><VButton Type="VButtonType.Submit">保存通知对象</VButton></div>
</VForm>
@if (saved is not null) { <p role="status">已保存 · @saved</p> }

@code {
    private sealed class Subscription
    {
        [MinLength(1, ErrorMessage = "请至少选择一个小组")]
        public string[] Keys { get; set; } = ["ux"];
    }

    private readonly Subscription model = new();
    private string? saved;
    private readonly VTreeNode[] teams = [
        new("product", "产品中心", [new("ux", "设计组"), new("research", "用户研究组")]),
        new("tech", "研发中心", [
            new("platform", "平台部", [new("backend", "后端组"), new("frontend", "前端组")]),
            new("qa", "测试组")
        ]),
        new("ops", "运维组", Disabled: true)
    ];

    private void Save(Subscription value) => saved = string.Join("、", value.Keys);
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
| `Placeholder` | `string?` | 跟随语言 | 尚未选择时的提示。 |
| `Disabled` | `bool` | false | 禁止用户修改。 |
| `Searchable` | `bool` | false | 显示搜索框，自动展开匹配节点的所有上级。 |
| `Multiple` | `bool` | false | 启用多选。绑定 Values 时自动启用，不能同时绑定 Value。 |
| `Values` | `string[]` | [] | 已选节点键，建议用 @bind-Values 绑定初始化为空数组的字段。 |
| `ValuesChanged` | `EventCallback<string[]>` | 空 | 多选切换或清空后返回新的键数组。 |
| `ValuesExpression` | `Expression<Func<string[]>>?` | 绑定生成 | 关联多选表单字段及校验信息，手动绑定时必须提供。 |
| `LeafOnly` | `bool` | false | 只允许选择末级节点。 |

## 渲染与交互

示例需要交互式渲染。静态 SSR 可展示初始状态。

单选用 @bind-Value 绑定 string?，选中即收起，清空返回 null。多选用 Multiple 和 @bind-Values 绑定 string[]，每次勾选立即回写，选择框显示节点名称与总数。完成、Esc 或点击外部只收起面板，清空保留禁用项。默认父子节点独立选择，LeafOnly 让分支仅负责展开。Searchable 按标签进行不区分大小写的包含匹配，保留父级路径。清除关键词恢复完整树，已选项不受筛选影响。搜索框中按 Enter 选择首个可用匹配项。按 ↓ 打开或从搜索框进入树，左右键展开或折叠，上下键移动，Enter 或空格选择。
