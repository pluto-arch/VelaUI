<!-- Generated from Library.Blocks.cs and Blocks. -->
# 数据管理 · DataManagement

在一张项目表中完成筛选、分页、增删改和批量处理。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=DataManagement) · [接入 Vela](../../README.md)

## 操作示例

输入名称、编号或负责人查询。可以跨页勾选并归档、恢复或批量删除。搜索会保留选择，切换状态筛选会清空选择。新增或编辑时检查重名，删除前列出具体项目。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [ProjectsBlock.razor](../../samples/Vela.Docs/Blocks/ProjectsBlock.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<ProjectsBlock />
```

## 数据与回调

示例使用内存集合，刷新后恢复。将 Save、Archive 和 Delete 替换为业务请求。远程表格请使用 VDataGrid 的 ItemsProvider，提交成功后调用 RefreshAsync，保留项目的稳定唯一键。

## ProjectsBlock.razor

```razor
@using System.ComponentModel.DataAnnotations

<div class="vb-page vb-projects">
    <div class="vb-row">
        <div><h2>项目管理</h2><p>工作区共有 @projects.Count 个项目，其中 @projects.Count(p => !p.Archived) 个正在运行。</p></div>
        <VButton OnClick="() => Edit(null)">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
                <path d="M5 12h14M12 5v14" />
            </svg>
            新建项目
        </VButton>
    </div>
    <VCard Class="vb-stack">
        <div class="vb-row">
            <VToggleGroup Label="按状态筛选" Options="@filters" @bind-Value="filter" @bind-Value:after="Reset"
                          Size="VSize.Small" />
            <span role="status" class="vb-notice">@notice</span>
        </div>
        @if (selected.Length > 0)
        {
            <div class="vb-row vb-selection">
                <span>已选 @selected.Length 项（含其他页）</span>
                <div class="vb-inline">
                    <VButton Size="VSize.Small" Variant="VVariant.Ghost" OnClick="Reset">清空</VButton>
                    <VButton Size="VSize.Small" Variant="VVariant.Outline" OnClick="() => Archive(true)">归档</VButton>
                    <VButton Size="VSize.Small" Variant="VVariant.Outline" OnClick="() => Archive(false)">恢复</VButton>
                    <VButton Size="VSize.Small" Variant="VVariant.Danger" OnClick="() => AskDelete(selected)">批量删除</VButton>
                </div>
            </div>
        }
        <VDataGrid @key="gridVersion" Caption="项目清单" Columns="@columns" RowKey="p => p.Id" Items="@Rows"
                   @bind-SelectedKeys="selected" PageSize="5" SearchLabel="搜索项目、编号或负责人">
            <CellTemplate Context="cell">
                @switch (cell.Column.Key)
                {
                    case "name":
                        <div><strong>@cell.Item.Name</strong><p>@cell.Item.Id</p></div>
                        break;
                    case "status":
                        <VBadge Tone="@(cell.Item.Archived ? VTone.Neutral : VTone.Success)">@cell.Value</VBadge>
                        break;
                    case "actions":
                        <div class="vb-inline">
                            <VButton Variant="VVariant.Outline" Size="VSize.Small" aria-label="@($"编辑 {cell.Item.Name}")"
                                     OnClick="() => Edit(cell.Item)">编辑</VButton>
                            <VButton Variant="VVariant.Ghost" Size="VSize.Small" aria-label="@($"删除 {cell.Item.Name}")"
                                     OnClick="() => AskDelete([cell.Item.Id])">删除</VButton>
                        </div>
                        break;
                    default:
                        @cell.Value
                        break;
                }
            </CellTemplate>
            <EmptyContent>没有匹配的项目。试试其他关键词或新建项目。</EmptyContent>
        </VDataGrid>
    </VCard>
    <VDialog Title="@(editing is null ? "新建项目" : "编辑项目")" @bind-Open="editor" Class="vb-project-editor">
        <EditForm Model="@draft" OnValidSubmit="Save" class="vb-stack" novalidate>
            <DataAnnotationsValidator />
            <VField Label="项目名称" Error="@duplicate">
                <VTextInput autofocus @bind-Value="draft.Name" @bind-Value:after="() => duplicate = null" maxlength="48" />
            </VField>
            <VField Label="负责人">
                <VSelect @bind-Value="draft.Owner">
                    @foreach (var person in owners) { <option>@person</option> }
                </VSelect>
            </VField>
            <div class="vb-inline">
                <VButton Variant="VVariant.Outline" OnClick="() => editor = false">取消</VButton>
                <VButton Type="VButtonType.Submit">保存项目</VButton>
            </div>
        </EditForm>
    </VDialog>
    <VAlertDialog @bind-Open="confirm" Title="@($"删除 {deleting.Length} 个项目？")"
                  Description="@($"将从演示列表移除 {DeleteNames}。")" Danger ConfirmText="确认删除" OnConfirm="Delete" />
</div>

@code {
    record Project(string Id, string Name, string Owner, bool Archived = false);
    sealed class Draft
    {
        [Required(ErrorMessage = "请输入项目名称")]
        public string Name { get; set; } = "";
        public string Owner { get; set; } = "Sadie Wells";
    }

    readonly string[] owners = ["Sadie Wells", "Owen Blake", "Nora Finch", "Miles Reed"];
    readonly List<Project> projects = [
        new("P-108", "Atlas", "Sadie Wells"), new("P-107", "Beacon", "Owen Blake"),
        new("P-106", "Coast", "Nora Finch", true), new("P-105", "Drift", "Sadie Wells"),
        new("P-104", "Echo", "Miles Reed"), new("P-103", "Fjord", "Owen Blake"),
        new("P-102", "Grove", "Nora Finch"), new("P-101", "Harbor", "Miles Reed", true)
    ];
    readonly VOption[] filters = [new("all", "全部"), new("active", "运行中"), new("archive", "已归档")];
    readonly VGridColumn<Project>[] columns = [
        new("name", "项目", p => $"{p.Name} {p.Id}"), new("owner", "负责人", p => p.Owner),
        new("status", "状态", p => p.Archived ? "已归档" : "运行中"),
        new("actions", "操作", _ => null, Sortable: false, Searchable: false)
    ];

    int nextId = 109, gridVersion;
    string? filter = "all", notice, duplicate;
    string[] selected = [], deleting = [];
    Project? editing;
    Draft draft = new();
    bool editor, confirm;
    Project[] Rows => projects.Where(p => filter == "all" || p.Archived == (filter == "archive")).ToArray();
    string DeleteNames => string.Join("、", projects.Where(p => deleting.Contains(p.Id)).Select(p => p.Name));

    void Reset()
    {
        selected = [];
        notice = null;
        gridVersion++;
    }

    void Edit(Project? project)
    {
        editing = project;
        duplicate = null;
        draft = project is null ? new() : new() { Name = project.Name, Owner = project.Owner };
        editor = true;
    }

    void Save()
    {
        var name = draft.Name.Trim();
        if (projects.Any(p => p.Id != editing?.Id && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            duplicate = "项目名称已存在";
            return;
        }

        if (editing is null)
        {
            projects.Insert(0, new($"P-{nextId++}", name, draft.Owner));
            filter = "all";
        }
        else projects[projects.IndexOf(editing)] = editing with { Name = name, Owner = draft.Owner };
        editor = false;
        Reset();
        notice = $"已保存 {name}";
    }

    void Archive(bool archive)
    {
        int changed = 0;
        for (int i = 0; i < projects.Count; i++)
        {
            if (!selected.Contains(projects[i].Id) || projects[i].Archived == archive) continue;
            projects[i] = projects[i] with { Archived = archive };
            changed++;
        }
        Reset();
        notice = $"{(archive ? "已归档" : "已恢复")} {changed} 个项目";
    }

    void AskDelete(string[] ids) { deleting = [.. ids]; confirm = true; }

    void Delete()
    {
        int count = projects.RemoveAll(p => deleting.Contains(p.Id));
        selected = selected.Except(deleting).ToArray();
        notice = $"已删除 {count} 个项目";
    }
}
```
