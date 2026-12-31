<!-- Generated from Library.Blocks.cs and Blocks. -->
# 应用外壳 · AppShell

在同一个工作区内体验仪表盘、项目管理、设置与登录。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=AppShell) · [接入 Vela](../../README.md)

## 操作示例

点击左上角按钮切换侧栏。窄屏使用抽屉导航。修改个人资料和外观后返回仪表盘，侧栏和工作区会同步更新。退出演示会重置页面数据，完成登录演示可重新进入。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [WorkspaceApp.razor](../../samples/Vela.Docs/Blocks/WorkspaceApp.razor)
   - [DashboardBlock.razor](../../samples/Vela.Docs/Blocks/DashboardBlock.razor)
   - [AuthBlock.razor](../../samples/Vela.Docs/Blocks/AuthBlock.razor)
   - [SettingsBlock.razor](../../samples/Vela.Docs/Blocks/SettingsBlock.razor)
   - [ProjectsBlock.razor](../../samples/Vela.Docs/Blocks/ProjectsBlock.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<WorkspaceApp />
```

## 数据与回调

复制全部五个 Razor 文件到同一目录。入口为 WorkspaceApp。示例使用内存状态和隐藏面板保留输入，切换时组件仍在运行。生产应用可改用路由布局和宿主提供的登录状态，退出前处理未保存的数据。

## WorkspaceApp.razor

```razor
<div class="vb-app" data-vela-theme="@scheme">
    @if (signedOut)
    {
        <AuthBlock OnComplete="() => signedOut = false" />
    }
    else
    {
        <VAppShell Title="@pages[current].Label">
            <Brand>
                <svg width="26" height="26" viewBox="0 0 36 36" aria-hidden="true">
                    <path d="M1 26 22 1 15 25Z" fill="currentColor"/>
                    <path d="M18 25 25 5 34 22Z" fill="var(--vela-accent)"/>
                    <path d="M1 29Q21 30 35 25Q23 34 9 34Z" fill="currentColor"/>
                </svg>
                <strong class="vb-brand">Vela Studio</strong>
            </Brand>
            <CollapsedBrand><strong class="vb-brand">V</strong></CollapsedBrand>
            <Navigation>
                <VNavigationMenu Label="应用分区" Items="pages" Current="@pages[current].Href"
                                 OnSelect="entry => current = Array.IndexOf(pages, entry)" />
            </Navigation>
            <CollapsedFooter><VAvatar Name="@name" Size="VSize.Small" /></CollapsedFooter>
            <Footer>
                <div class="vb-inline">
                    <VAvatar Name="@name" Size="VSize.Small" />
                    <strong>@name</strong>
                </div>
            </Footer>
            <Actions>
                <VButton Size="VSize.Small" Variant="VVariant.Outline" OnClick="Exit">退出演示</VButton>
            </Actions>
            <ChildContent>
                <div hidden="@(current != 0)"><DashboardBlock /></div>
                <div hidden="@(current != 1)"><ProjectsBlock /></div>
                <div hidden="@(current != 2)">
                    <SettingsBlock NameChanged="value => name = value" SchemeChanged="value => scheme = value" />
                </div>
            </ChildContent>
        </VAppShell>
    }
</div>

@code {
    int current;
    string name = "Sadie Wells";
    string? scheme;
    bool signedOut;
    readonly VLink[] pages = [
        new("仪表盘", "dashboard") { Icon = VNavIcons.Dashboard },
        new("项目管理", "projects") { Icon = VNavIcons.Folder },
        new("个人设置", "settings") { Icon = VNavIcons.Settings }
    ];

    void Exit()
    {
        current = 0;
        name = "Sadie Wells";
        scheme = null;
        signedOut = true;
    }
}
```
