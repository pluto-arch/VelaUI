<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VPagination · 分页

根据记录总数显示页码，应用决定如何切片或请求下一页数据。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VPagination) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 长列表导航

只呈现首尾和相邻页码，点击页码或箭头更改当前页。 [查看 PaginationBasic.razor](../../samples/Vela.Docs/Blocks/PaginationBasic.razor)

```razor
<div class="stack">
    <VPagination TotalItems="126" PageSize="10" @bind-Page="page" Label="搜索结果分页" />
    <span role="status">第 @(page) 页，共 13 页</span>
</div>

@code {
    private int page = 6;
}
```

## 排序与分页

翻到下一页，再点击姓名排序。列表先排序、后切片，切换排序时回到第一页。 [查看 PagedMembers.razor](../../samples/Vela.Docs/Blocks/PagedMembers.razor)

```razor
<div class="stack">
    <VTable Items="Rows" Caption="团队成员" ColumnCount="3" RowKey="m => m.Name" Striped>
        <Header>
            <th scope="col" aria-sort="@(ascending ? "ascending" : "descending")">
                <VButton Size="VSize.Small" Variant="VVariant.Ghost" OnClick="Sort">
                    姓名
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
                        <path d="@(ascending ? "M12 20V4m-6 6 6-6 6 6" : "M12 4v16m-6-6 6 6 6-6")" />
                    </svg>
                </VButton>
            </th>
            <th scope="col">角色</th>
            <th scope="col">提交数</th>
        </Header>
        <RowTemplate Context="member">
            <th scope="row">@member.Name</th>
            <td>@member.Role</td>
            <td>@member.Commits</td>
        </RowTemplate>
    </VTable>
    <VPagination TotalItems="@members.Length" PageSize="@size" @bind-Page="page" Label="成员分页" />
</div>

@code {
    private sealed record Member(string Name, string Role, int Commits);
    private readonly Member[] members = [
        new("Ava Quinn", "管理", 36), new("Finn Hale", "开发", 21), new("Iris Lane", "设计", 15),
        new("Sadie Wells", "开发", 24), new("Theo Frost", "测试", 12), new("Wren Porter", "设计", 16),
        new("Miles Reed", "开发", 9)
    ];
    private const int size = 3;
    private bool ascending = true;
    private int page = 1;
    private IEnumerable<Member> Rows =>
        (ascending ? members.OrderBy(m => m.Name) : members.OrderByDescending(m => m.Name))
        .Skip((page - 1) * size).Take(size);

    private void Sort()
    {
        ascending = !ascending;
        page = 1;
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `TotalItems` | `int` | 必填 | 完整记录数，不能为负数。 |
| `PageSize` | `int` | 10 | 每页记录数，必须大于零。 |
| `Page` | `int` | 1 | 当前页，越界时限制显示范围，不自动改写外部变量。 |
| `PageChanged` | `EventCallback<int>` | 空 | 请求切换时返回新页码，由调用方更新 Page。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `Disabled` | `bool` | false | 禁用所有分页按钮。 |
| `Label` | `string?` | 跟随语言（分页） | 导航区域名称，同页使用多组时应区分。 |
| `PreviousLabel` | `string?` | 跟随语言（上一页） | 向前翻页按钮名称。 |
| `NextLabel` | `string?` | 跟随语言（下一页） | 向后翻页按钮名称。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

翻页回调需要交互模式。静态站点跳转请使用真实分页链接。

使用 @bind-Page 保存页码。客户端先排序后切片，服务端可处理 PageChanged 重新查询。页码从 1 开始，筛选或改变每页数量后由调用方重置。记录数为零时禁用翻页。窄容器只展示上页、当前进度与下页。
