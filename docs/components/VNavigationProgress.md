<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VNavigationProgress · 导航进度条

在页面顶部显示一条细线，提示用户正在切换页面或等待任务完成。

[本地交互预览](http://127.0.0.1:5168/components?name=VNavigationProgress) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

在 `Routes.razor` 的 `Router` 前放置一个实例。仅跟踪路由无需注册服务。见[导航接入指南](../navigation.md#导航进度条)。

```razor
<VNavigationProgress Height="3" Delay="120" MinimumDuration="300" ShowSpinner />
```

手动任务还需在 `Program.cs` 注册服务。

```csharp
builder.Services.AddScoped<VNavigationProgressService>();
```

## 跟随路由

本站已在 Router 前放置进度条。进入工作区后用浏览器后退，快速切换时进度条会保持隐藏。 [查看 NavigationProgressLinks.razor](../../samples/Vela.Docs/Blocks/NavigationProgressLinks.razor)

```razor
@* Routes.razor
   <VNavigationProgress />
*@
<VNavigationMenu Label="工作区" Items="pages" />

@code {
    private readonly VLink[] pages = [
        new("项目空间", "workspace/projects") { Icon = VNavIcons.Folder },
        new("团队成员", "workspace/members") { Icon = VNavIcons.Users }
    ];
}
```

## 并发任务与取消

点击刷新报表，观察页面顶部。第一份返回后进度条仍在，第二份完成或点击取消后收起。 [查看 NavigationProgressTasks.razor](../../samples/Vela.Docs/Blocks/NavigationProgressTasks.razor)

```razor
@* Program.cs
   builder.Services.AddScoped<VNavigationProgressService>();
*@
@inject VNavigationProgressService Progress
@implements IDisposable

<div class="wrap">
    <VButton Disabled="@(request is not null)" OnClick="RefreshAsync">刷新报表</VButton>
    <VButton Variant="VVariant.Outline" Disabled="@(request is null)" OnClick="Cancel">取消</VButton>
    <span role="status">@status</span>
</div>

@code {
    private CancellationTokenSource? request;
    private int completed;
    private string status = "";

    private async Task RefreshAsync()
    {
        if (request is not null) return;
        using var source = new CancellationTokenSource();
        request = source;
        completed = 0;
        status = "正在加载两份报表";
        try
        {
            await Task.WhenAll(LoadAsync(900, source.Token), LoadAsync(2400, source.Token));
            status = "报表已更新";
        }
        catch (OperationCanceledException) { status = "已取消刷新"; }
        finally { request = null; }
    }

    private async Task LoadAsync(int milliseconds, CancellationToken token)
    {
        using var loading = Progress.Start();
        await Task.Delay(milliseconds, token);
        if (++completed == 1)
        {
            status = "第一份报表已完成";
            StateHasChanged();
        }
    }

    private void Cancel() => request?.Cancel();
    public void Dispose() => Cancel();
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Height` | `int` | 2 | 顶部细线的高度，单位为像素，最小为 1。 |
| `Delay` | `int` | 120 | 显示前的等待毫秒数。提前完成时不显示。 |
| `MinimumDuration` | `int` | 300 | 从首次显示到开始收尾的最短毫秒数。 |
| `ShowSpinner` | `bool` | false | 在页面顶部显示小型旋转指示器，默认靠右，从右到左布局时靠左。 |
| `Label` | `string?` | 跟随语言 | 为辅助技术提供可访问名称。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持 Interactive Server、WebAssembly、Auto 和静态 SSR 增强导航。保留 Blazor 启动脚本。整页刷新会重建进度条。

快速跳转和页内锚点不会显示进度条。路由更新后细线填满并淡出。若还需等待业务数据，注入 VNavigationProgressService，在异步方法中用 using 管理 Start() 返回的句柄。最后一个句柄释放后进度条才会收起。IsBusy 仅表示手动任务。预渲染的 WebAssembly 或 Auto 应用需在服务端和客户端都注册服务。
