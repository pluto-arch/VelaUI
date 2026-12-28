<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAppShell · 应用外壳

将品牌、导航、页面内容和常用操作组织为响应式工作区。

[本地交互预览](http://127.0.0.1:5168/components?name=VAppShell) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 品牌与导航

使用真实链接导航。改变窗口宽度，观察侧栏切换为抽屉。 [查看 ShellBasic.razor](../../samples/Vela.Docs/Blocks/ShellBasic.razor)

```razor
<VAppShell Title="项目中心">
    <Brand><strong>Northwind</strong></Brand>
    <Navigation>
        <VNavigationMenu Vertical Label="文档入口" Items="@pages" Current="components" />
    </Navigation>
    <Actions><VAvatar Name="林夏" Size="VSize.Small" /></Actions>
    <ChildContent><VCard>欢迎进入项目中心。</VCard></ChildContent>
</VAppShell>
@code {
    VLink[] pages = [new("概览", "./"), new("组件", "components"), new("页面模板", "blocks")];
}
```

## 受控布局

切换收件箱与已归档。移动端选择后自动关闭抽屉。 [查看 ShellBound.razor](../../samples/Vela.Docs/Blocks/ShellBound.razor)

```razor
<VAppShell Title="@section" @ref="shell" @bind-Collapsed="collapsed" NavigationLabel="切换分区">
    <Brand><strong>Studio</strong></Brand>
    <Navigation>
        @foreach (var name in new[] { "收件箱", "已归档" })
        {
            <VButton Variant="@(section == name ? VVariant.Secondary : VVariant.Ghost)"
                     OnClick="() => Switch(name)">@name</VButton>
        }
    </Navigation>
    <Footer><VBadge>个人空间</VBadge></Footer>
    <ChildContent>
        <VCard>当前分区 · @section</VCard>
    </ChildContent>
</VAppShell>
@code {
    VAppShell? shell;
    bool? collapsed = false;
    string section = "收件箱";

    void Switch(string name)
    {
        section = name;
        shell?.CloseNavigation();
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 顶部栏显示的当前页面名。 |
| `Navigation` | `RenderFragment` | 必填 | 侧栏导航，可使用 VNavigationMenu 或自定义链接。 |
| `Brand` | `RenderFragment?` | 空 | 侧栏顶部的品牌区。 |
| `Actions` | `RenderFragment?` | 空 | 顶部栏右侧的操作。 |
| `Footer` | `RenderFragment?` | 空 | 侧栏底部内容。 |
| `Collapsed` | `bool?` | 空 | 桌面侧栏折叠状态。默认内部管理，初始展开。 |
| `CollapsedChanged` | `EventCallback<bool?>` | 空 | 使用 @bind-Collapsed 同步桌面侧栏状态。 |
| `NavigationLabel` | `string` | 工作区导航 | 移动端按钮、抽屉和侧栏的可访问名称。 |
| `ToggleLabel` | `string` | 切换侧栏 | 桌面开关的可访问名称。 |
| `ChildContent` | `RenderFragment` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

折叠侧栏和抽屉需要交互模式。布局使用 CSS 容器查询，默认以 600 像素为切换点。

在窄容器里点击导航按钮打开 VSheet，Esc 可关闭。自定义分区切换后，通过 @ref 调用 CloseNavigation() 收起抽屉。可在外壳上覆盖 --vela-sidebar-width、--vela-shell-height 和 --vela-shell-padding。移动端切换时导航模板会重新挂载，状态应放在外层。
