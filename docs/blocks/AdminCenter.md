<!-- Generated from Library.Blocks.cs and Blocks. -->
# 后台管理 · AdminCenter

在成员表中管理部门、角色与账号状态。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=AdminCenter) · [接入 Vela](../../README.md)

## 操作示例

新增成员，选择部门与多项角色。勾选成员批量停用，再启用。可用 sadie@example.com 检查重复邮箱。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [AdminCenter.razor](../../samples/Vela.Docs/Blocks/AdminCenter.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<AdminCenter />
```

## 数据与回调

示例仅修改内存数据，不授予真实权限。接入时替换 Check、Add 和 Set，使用稳定的用户标识并在服务端验证角色和部门。

## AdminCenter.razor

```razor
@using System.ComponentModel.DataAnnotations

<div class="vb-page vb-console">
    <div class="vb-row">
        <div><h2>成员管理</h2><p>工作区 / 组织与权限</p></div>
        <VButton OnClick="Begin">新增成员</VButton>
    </div>
    <div class="vb-metrics">
        <VCard><small>成员总数</small><strong>@people.Count</strong></VCard>
        <VCard><small>启用中</small><strong>@people.Count(p => p.Enabled)</strong></VCard>
        <VCard><small>已选择</small><strong>@selected.Length</strong></VCard>
    </div>
    <div class="vb-inline">
        <VButton Size="VSize.Small" Variant="VVariant.Outline" Disabled="@(selected.Length == 0)" OnClick="() => Set(true)">批量启用</VButton>
        <VButton Size="VSize.Small" Variant="VVariant.Outline" Disabled="@(selected.Length == 0)" OnClick="() => Set(false)">批量停用</VButton>
        @if (notice is not null) { <span role="status">@notice</span> }
    </div>
    <VDataGrid TItem="Member" Items="people" RowKey="p => p.Email!" Caption="工作区成员" Columns="columns"
               @bind-SelectedKeys="selected" SearchLabel="搜索成员或部门" MultiSort ColumnPicker Dense>
        <CellTemplate Context="cell">
            @if (cell.Column.Key == "status")
            {
                <VBadge Tone="@(cell.Item.Enabled ? VTone.Success : VTone.Neutral)">@cell.Value</VBadge>
            }
            else { @cell.Value }
        </CellTemplate>
    </VDataGrid>
    <VDialog @bind-Open="open" Title="新增成员">
        <VForm Model="draft" TModel="Member" ValidateAsync="Check" OnValidSubmit="Add">
            <VField Label="成员邮箱"><VTextInput type="email" @bind-Value="draft.Email" autofocus /></VField>
            <VField Label="所属部门"><VCascader Items="teams" @bind-Value="draft.Team" /></VField>
            <VField Label="分配角色"><VMultiSelect Options="roles" @bind-Value="draft.Roles" /></VField>
            <div class="vb-inline"><VButton Type="VButtonType.Submit">添加至工作区</VButton></div>
        </VForm>
    </VDialog>
</div>

@code {
    private sealed class Member
    {
        [Required(ErrorMessage="请填写邮箱"), EmailAddress(ErrorMessage="邮箱格式错误")]
        public string? Email { get; set; }
        [Required(ErrorMessage="请选择部门")] public string? Team { get; set; }
        [MinLength(1, ErrorMessage="请选择角色")] public string[] Roles { get; set; } = ["查看"];
        public bool Enabled { get; set; } = true;
    }

    private readonly VTreeNode[] teams = [new("产品","产品中心",[new("设计","设计"),new("研发","研发")]),new("运营","运营")];
    private readonly VOption[] roles = [new("查看","查看"),new("编辑","编辑"),new("审核","审核")];
    private readonly List<Member> people = [
        new() { Email="sadie@example.com", Team="设计", Roles=["编辑","审核"] },
        new() { Email="owen@example.com", Team="研发", Roles=["编辑"] },
        new() { Email="nora@example.com", Team="运营", Enabled=false }
    ];
    private readonly VGridColumn<Member>[] columns = [
        new("email","邮箱",p => p.Email), new("team","部门",p => p.Team),
        new("roles","角色",p => string.Join(" · ",p.Roles)), new("status","状态",p => p.Enabled ? "启用" : "停用")
    ];
    private Member draft = new();
    private string[] selected = [];
    private bool open;
    private string? notice;
    private void Begin() { draft = new(); open = true; }
    private Task<IReadOnlyList<VFormError>> Check(Member member, CancellationToken token)
    {
        IReadOnlyList<VFormError> errors = people.Any(p => string.Equals(p.Email, member.Email?.Trim(), StringComparison.OrdinalIgnoreCase))
            ? [new("该成员已存在", new FieldIdentifier(member, nameof(Member.Email)))] : [];
        return Task.FromResult(errors);
    }
    private void Add(Member member)
    {
        member.Email = member.Email!.Trim();
        people.Insert(0,member);
        notice = $"已添加 {member.Email}";
        open = false;
    }
    private void Set(bool enabled)
    {
        foreach (var p in people.Where(p => selected.Contains(p.Email!))) p.Enabled = enabled;
        notice = $"已{(enabled ? "启用" : "停用")} {selected.Length} 名成员";
        selected = [];
    }
}
```
