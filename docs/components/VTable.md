<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTable · 表格

用强类型行模板呈现列表，保留原生表头和单元格语义。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTable) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 项目状态

在行模板内组合 VBadge，显示不同项目状态。 [查看 TableBasic.razor](../../samples/Vela.Docs/Blocks/TableBasic.razor)

```razor
<VTable Items="projects" Caption="项目状态" ColumnCount="3" RowKey="p => p.Name">
    <Header>
        <th scope="col">项目</th>
        <th scope="col">负责人</th>
        <th scope="col">状态</th>
    </Header>
    <RowTemplate Context="project">
        <th scope="row">@project.Name</th>
        <td>@project.Owner</td>
        <td>
            <VBadge Tone="@(project.Live ? VTone.Success : VTone.Neutral)">
                @(project.Live ? "已上线" : "草稿")
            </VBadge>
        </td>
    </RowTemplate>
</VTable>

@code {
    private sealed record Project(string Name, string Owner, bool Live);
    private readonly Project[] projects = [
        new("官网", "Ava Quinn", true), new("移动端", "Sadie Wells", false), new("文档站", "Theo Frost", true)
    ];
}
```

## 空状态与密度

关闭仅看未完成任务，查看紧凑的条纹表格。 [查看 TableEmpty.razor](../../samples/Vela.Docs/Blocks/TableEmpty.razor)

```razor
<div class="stack">
    <label class="between">仅看未完成任务 <VSwitch @bind-Value="pending" /></label>
    <VTable Items="@(pending ? Array.Empty<string>() : completed)" Caption="任务进度" ColumnCount="2" Dense Striped>
        <Header><th scope="col">任务</th><th scope="col">进度</th></Header>
        <RowTemplate Context="name"><td>@name</td><td>100%</td></RowTemplate>
        <EmptyContent>所有任务都已完成</EmptyContent>
    </VTable>
</div>

@code {
    private bool pending = true;
    private readonly string[] completed = ["设计评审", "界面测试", "撰写文档"];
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

## 固定行高窗口

滚动查看 2,000 条请求。表头固定，浏览器只挂载可见行及邻近行。 [查看 TableWindow.razor](../../samples/Vela.Docs/Blocks/TableWindow.razor)

```razor
<VTable TItem="int" Caption="接口延迟" Items="requests" ColumnCount="2"
        VirtualHeight="240" RowHeight="40" RowKey="id => id">
    <Header><th scope="col">请求</th><th scope="col">耗时</th></Header>
    <RowTemplate>
        <td>API-@context</td><td>@(context % 120 + 9) ms</td>
    </RowTemplate>
</VTable>

@code {
    private readonly int[] requests = Enumerable.Range(1, 2000).ToArray();
}
```

## 远程窗口

按需读取 5,000 行。通过请求附带的取消令牌终止旧操作。 [查看 TableRemote.razor](../../samples/Vela.Docs/Blocks/TableRemote.razor)

```razor
@using Microsoft.AspNetCore.Components.Web.Virtualization

<VTable TItem="int" Caption="分段加载" Items="Array.Empty<int>()" ColumnCount="2"
        WindowProvider="Fetch" VirtualHeight="200" RowHeight="40">
    <Header><th scope="col">序号</th><th scope="col">队列</th></Header>
    <RowTemplate><td>@context</td><td>worker-@(context % 8)</td></RowTemplate>
    <EmptyContent>等待数据</EmptyContent>
</VTable>

@code {
    private static async ValueTask<ItemsProviderResult<int>> Fetch(ItemsProviderRequest request)
    {
        await Task.Delay(80, request.CancellationToken);
        var count = Math.Clamp(5000 - request.StartIndex, 0, request.Count);
        return new(Enumerable.Range(request.StartIndex + 1, count), 5000);
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `TItem` | `泛型参数` | 自动推断 | 对应一行的数据类型。 |
| `Items` | `IEnumerable<TItem>` | 必填 | 当前要渲染的行集合。 |
| `Caption` | `string` | 必填 | 供辅助技术读取的表格标题。 |
| `WindowProvider` | `ItemsProviderDelegate<TItem>?` | 空 | 远程虚拟窗口，配合空 Items 和 VirtualHeight。按 StartIndex、Count 取数，静态 SSR 显示空内容。 |
| `VirtualHeight` | `int?` | 空 | 虚拟窗口高度，单位为像素，至少容纳一行。 |
| `RowHeight` | `int` | 48 | 虚拟行的像素高度，应能容纳最高手动模板。 |
| `ColumnCount` | `int` | 必填 | 正整数，空状态横跨的列数。 |
| `Header` | `RenderFragment` | 必填 | 单行表头模板，建议为列标题设置 scope=col。 |
| `RowTemplate` | `RenderFragment<TItem>` | 必填 | 通过 Context 访问当前行。 |
| `RowKey` | `Func<TItem, object>?` | 空 | 用于跟踪行身份的唯一键。 |
| `EmptyContent` | `RenderFragment?` | 暂无数据 | 列表为空时替换提示。 |
| `Striped` | `bool` | false | 交替行底色。 |
| `Dense` | `bool` | false | 缩小单元格内边距。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Header 中写 th，RowTemplate 中写 th 或 td，组件负责生成 tr。表格容器支持横向滚动。行键须唯一、稳定。排序和分页由调用方控制，空数据使用空集合。设置 VirtualHeight 后使用固定高度窗口，交互时按需渲染，静态 SSR 仅输出首批行。建议传数组或列表。
