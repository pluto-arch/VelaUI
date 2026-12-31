# 在 Blazor 应用中接入 Vela 导航

进入[路由工作区](https://velaui.dotnetgeek.club/workspace/projects)。选择 Atlas，再点面包屑中的“全部项目”。折叠侧栏，悬停文件夹切换到“团队成员”，用浏览器后退验证状态。

## 路由入口

在已有的 `Routes.razor` 中为工作区配置默认布局。需要在布局中读取参数时，将 `RouteData` 向下传递。保留应用原有的授权和未找到页面处理。使用 `AuthorizeRouteView` 的项目可直接在该组件上指定 `DefaultLayout`。

```razor
@using Microsoft.AspNetCore.Components.Routing
@using Vela.Blazor

<VNavigationProgress />
<Router AppAssembly="typeof(App).Assembly">
    <Found Context="route">
        <CascadingValue Value="route">
            <RouteView RouteData="route" DefaultLayout="typeof(MainLayout)" />
            <FocusOnNavigate RouteData="route" Selector="main h1" />
        </CascadingValue>
    </Found>
</Router>
```

将 MainLayout 所在命名空间加入 `_Imports.razor`。仅部分页面使用工作区时，也可在对应页面或子目录的 `_Imports.razor` 指定 `@layout MainLayout`。避免在布局自己所在目录循环应用同一个布局。

Blazor Web App 可以将交互模式放在 `Routes` 上，例如 `<Routes @rendermode="InteractiveServer" />`。布局、菜单和页面正文处于同一交互边界内，`Body` 和图标模板无需序列化。纯静态 SSR 会展开全部路由链接。

## 导航进度条

[VNavigationProgress](components/VNavigationProgress.md) 在页面顶部显示一条跟随主题强调色的细线。把它放在 `Router` 前或常驻布局中，全站只放一次。启用 Vela 样式并保留 Blazor 启动脚本，自动导航无需注册服务。可参考[文档站](../samples/Vela.Docs/Routes.razor)和[管理后台](../samples/Vela.Admin/Components/Routes.razor)。

默认高度 2px。等候超过 120ms 才显示，显示后至少保持 300ms，再填满、淡出。它提示用户仍在等待，无法反映实际下载比例。需要显示真实百分比时使用 [VProgress](components/VProgress.md)。

| 场景 | 行为 |
| --- | --- |
| Interactive Server、WebAssembly、Auto | 浏览器跟踪站内地址变化，路由更新传到页面后结束。仅改变锚点时保持隐藏。 |
| 静态 SSR | 使用 `blazor.web.js` 的增强导航开始和结束事件。流式响应中的中间更新不会提前收起进度条。 |
| 整页跳转、首次启动 | 旧页面销毁时进度会重置。首次加载 WebAssembly 运行时请使用宿主的启动提示。 |

### 等待业务数据

如果页面切换后还需异步查询，在 `Program.cs` 注册作用域服务。预渲染的 WebAssembly 或 Auto 应用在服务端和客户端各注册一次。

```csharp
using Vela.Blazor;

builder.Services.AddScoped<VNavigationProgressService>();
```

在页面、`Router.OnNavigateAsync` 回调或其他交互式组件中为每项异步操作保留一个句柄。将取消令牌传给实际请求。

```razor
@inject VNavigationProgressService Progress

<VButton OnClick="RefreshAsync">刷新</VButton>

@code {
    private async Task RefreshAsync()
    {
        using var loading = Progress.Start();
        await Task.Delay(1200); // 换成实际请求
    }
}
```

`Start()` 返回 `IDisposable`。正常完成、取消或抛出异常时，`using` 都会释放句柄。并发任务共用一条进度条，全部释放且导航结束后才收起。`IsBusy` 只反映当前作用域中仍在执行的手动任务。页面离开时应取消不再需要的请求。见[并发和取消示例](../samples/Vela.Docs/Blocks/NavigationProgressTasks.razor)。

## 布局

以下示例假设应用已有 `/`、`/projects`、`/projects/{Id:int}` 和 `/members` 页面。

```razor
@inherits LayoutComponentBase
@using Microsoft.AspNetCore.Components.Routing
@using Vela.Blazor

<VAppShell Title="工作区" Items="pages" ShowBreadcrumbs
           CurrentLabel="@detail" @bind-Collapsed="collapsed">
    <Brand><strong>Vela Studio</strong></Brand>
    <CollapsedBrand><strong>V</strong></CollapsedBrand>
    <ChildContent><main>@Body</main></ChildContent>
</VAppShell>

@code {
    [CascadingParameter] private RouteData Route { get; set; } = default!;
    private bool? collapsed;
    private string? detail => Route.RouteValues.TryGetValue("Id", out var id)
        ? $"项目 {id}" : null;

    private static readonly VLink[] pages = [
        new("概览", "./") { Icon = VNavIcons.Dashboard },
        new("项目空间") {
            Icon = VNavIcons.Folder,
            Children = [
                new("全部项目", "projects") {
                    Icon = VNavIcons.Document, Match = NavLinkMatch.Prefix
                },
                new("团队成员", "members") { Icon = VNavIcons.Users }
            ]
        }
    ];
}
```

在 `/projects/42`，菜单选中“全部项目”，面包屑显示“项目空间 / 全部项目 / 项目 42”。无地址的分组使用文本，列表项可点击返回。可将 `detail` 换成数据服务提供的项目名称。路由切换时保持同一个布局实例，避免以完整 URL 为 `RouteView` 设置 `@key`，否则每次导航都会重建布局。

## 菜单与面包屑单独使用

```razor
<VNavigationMenu Label="主菜单" Items="pages" Vertical />
<VBreadcrumb Routes="pages" CurrentLabel="@detail" />
```

- 省略 `Current` 即跟随 `NavigationManager`，浏览器前进、后退也会同步。使用相对应用基址的链接，`./` 表示应用首页。以斜杠开头的地址从域名根目录解析。
- 默认匹配完整路径，忽略路径大小写和尾斜杠。链接显式提供的查询字符串或锚点须与当前地址一致。多个节点命中时优先更长的路径和更具体的查询或锚点。前缀匹配以路径段为界，`projects` 不匹配 `projects-old`。
- `VLink.Icon` 接收 `RenderFragment`。内置 `VNavIcons` 提供 Dashboard、Folder、Document、Users、Settings、Chat 和 Inbox。也可以直接传入 Razor 图标，例如 `Icon = @<MyIcon Name="reports" />`。折叠时未提供图标的项使用首字。
- `Expanded = true` 默认展开分组，当前页所在分支自动展开。桌面折叠后悬停或点击图标查看二级菜单，键盘使用 Enter、上下键、Esc。窄屏抽屉显示完整文字，选择后关闭。
- 可在 `Navigation` 插槽中放置 `VNavigationMenu`，它自动读取侧栏状态。任意自定义内容可提供对应的 `CollapsedNavigation`、`CollapsedBrand`、`CollapsedFooter`。独立侧栏直接传 `VSidebar.Items`，或在插槽模式下启用 `IconRail`。
- 页内切换可用 `OnSelect` 配合 `Current` 渲染按钮。需要地址栏、历史记录或新标签页时使用默认链接。固定面包屑继续使用 `VBreadcrumb.Items`。

完整运行示例见 [Routes.razor](../samples/Vela.Docs/Routes.razor)、[WorkspaceLayout.razor](../samples/Vela.Docs/Workspace/WorkspaceLayout.razor) 和 [项目详情页](../samples/Vela.Docs/Workspace/ProjectDetails.razor)。
