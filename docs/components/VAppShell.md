<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAppShell · 应用外壳

将品牌、导航、页面内容和常用操作组织为响应式工作区。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAppShell) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 品牌与导航

折叠后悬停文件夹查看二级菜单。窄屏自动切换为抽屉。 [查看 ShellBasic.razor](../../samples/Vela.Docs/Blocks/ShellBasic.razor)

```razor
<VAppShell Title="项目中心" Items="pages" ShowBreadcrumbs Current="workspace/projects">
    <Brand><strong>Vela Studio</strong></Brand>
    <CollapsedBrand><strong>V</strong></CollapsedBrand>
    <Actions><VAvatar Name="Lily Rowe" Size="VSize.Small" /></Actions>
    <ChildContent><VCard>点击项目链接进入使用 Router 和 Layout 的工作区。</VCard></ChildContent>
</VAppShell>
@code {
    VLink[] pages = [
        new("工作概览", "workspace") { Icon = VNavIcons.Dashboard },
        new("项目空间") {
            Icon = VNavIcons.Folder,
            Children = [new("全部项目", "workspace/projects"), new("团队成员", "workspace/members")]
        },
        new("个人设置", "workspace/settings") { Icon = VNavIcons.Settings }
    ];
}
```

## 受控布局

切换收件箱与已归档。移动端选择后自动关闭抽屉。 [查看 ShellBound.razor](../../samples/Vela.Docs/Blocks/ShellBound.razor)

```razor
<VAppShell Title="@selected.Label" @bind-Collapsed="collapsed" NavigationLabel="切换分区">
    <Brand><strong>Studio</strong></Brand>
    <Navigation>
        <VNavigationMenu Items="mail" Current="@selected.Href" OnSelect="item => selected = item" />
    </Navigation>
    <Footer><VBadge>个人空间</VBadge></Footer>
    <ChildContent>
        <VCard>当前分区 · @selected.Label</VCard>
    </ChildContent>
</VAppShell>
@code {
    bool? collapsed = false;
    static readonly VLink[] mail = [
        new("收件箱", "inbox") { Icon = VNavIcons.Inbox },
        new("已归档", "archive") { Icon = VNavIcons.Folder }
    ];
    VLink selected = mail[0];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 顶部栏显示的当前页面名。 |
| `Items` | `IReadOnlyList<VLink>?` | 空 | 供侧栏和面包屑共用的导航树。 |
| `Current` | `string?` | 当前地址 | 覆盖自动路由匹配。 |
| `ShowBreadcrumbs` | `bool` | false | 按 Items 生成顶栏路径，未匹配时显示 Title。 |
| `CurrentLabel` | `string?` | 空 | 面包屑追加的详情页名。 |
| `Navigation` | `RenderFragment?` | 空 | 自定义导航优先于默认菜单。内嵌 VNavigationMenu 自动跟随折叠状态。 |
| `CollapsedNavigation` | `RenderFragment?` | 空 | 自定义内容折叠后的替代导航。 |
| `CollapsedBrand` | `RenderFragment?` | 空 | 折叠后的品牌图标。 |
| `CollapsedFooter` | `RenderFragment?` | 空 | 折叠后的底栏，例如头像。 |
| `Brand` | `RenderFragment?` | 空 | 侧栏顶部的品牌区。 |
| `Actions` | `RenderFragment?` | 空 | 顶部栏右侧的操作。 |
| `Footer` | `RenderFragment?` | 空 | 侧栏底部内容。 |
| `Collapsed` | `bool?` | 空 | 桌面侧栏折叠状态。默认内部管理，初始展开。 |
| `CollapsedChanged` | `EventCallback<bool?>` | 空 | 使用 @bind-Collapsed 同步桌面侧栏状态。 |
| `NavigationLabel` | `string?` | 跟随语言（工作区导航） | 移动端按钮、抽屉和侧栏的可访问名称。 |
| `ToggleLabel` | `string?` | 跟随语言（切换侧栏） | 桌面开关的可访问名称。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

折叠侧栏和抽屉需要交互模式。布局使用 CSS 容器查询，默认以 600 像素为切换点。

在 LayoutComponentBase 中把 @Body 放入 ChildContent，传 Items 并开启 ShowBreadcrumbs。示例中的 Current 仅用于预览，接入 Router 后省略。折叠时保留图标，悬停或按 Enter 展开。移动抽屉在路由切换后关闭，自定义按钮可调用 CloseNavigation()。用 --vela-sidebar-width、--vela-rail-width、--vela-shell-height 和 --vela-shell-padding 调整布局。
