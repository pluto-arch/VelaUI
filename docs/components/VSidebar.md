<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSidebar · 侧边栏

为工作区提供可折叠的导航和辅助信息区。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSidebar) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 工作区导航

点击标题折叠或展开导航。 [查看 SidebarBasic.razor](../../samples/Vela.Docs/Blocks/SidebarBasic.razor)

```razor
<VSidebar Title="工作区" Items="pages" Current="components">
    <Footer><VBadge>个人计划</VBadge></Footer>
</VSidebar>
@code {
    VLink[] pages = [
        new("概览", "./") { Icon = VNavIcons.Dashboard },
        new("文档") {
            Icon = VNavIcons.Folder,
            Children = [new("组件", "components"), new("主题", "design")]
        }
    ];
}
```

## 父组件控制

外部按钮和侧栏标题共享状态。 [查看 SidebarBound.razor](../../samples/Vela.Docs/Blocks/SidebarBound.razor)

```razor
<div class="stack">
    <VButton Variant="VVariant.Outline" OnClick="() => open = !open">切换目录</VButton>
    <VSidebar Title="资料" @bind-Open="open">
        <VAttachment Name="手册.pdf" Info="PDF" />
    </VSidebar>
</div>
@code { bool? open = false; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 侧栏标题。 |
| `Items` | `IReadOnlyList<VLink>?` | 空 | 生成纵向菜单并自动启用图标栏。 |
| `Current` | `string?` | 当前地址 | 手动指定 Items 的当前项。 |
| `IconRail` | `bool` | false | 插槽模式下将折叠状态传给菜单，保持内容可见。 |
| `Open` | `bool?` | 空 | 省略时默认展开，由组件管理。 |
| `OpenChanged` | `EventCallback<bool?>` | 空 | 绑定 bool? 接收展开状态。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Footer` | `RenderFragment?` | 空 | 导航下方的辅助内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。静态 SSR 可呈现初始内容。

通过 Items 生成路由导航，折叠保留图标。插槽内使用 VNavigationMenu 时开启 IconRail。普通内容默认折叠隐藏并保留状态。可通过 @bind-Open 与外部按钮同步。
