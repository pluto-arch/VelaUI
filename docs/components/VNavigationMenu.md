<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VNavigationMenu · 导航菜单

支持路由高亮、图标、分组与折叠的站点导航。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VNavigationMenu) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 站点导航

悬停文档或用键盘打开子菜单。 [查看 NavigationMenuBasic.razor](../../samples/Vela.Docs/Blocks/NavigationMenuBasic.razor)

```razor
<VNavigationMenu Label="文档导航" Items="pages" />
@code {
    VLink[] pages = [
        new("首页", "./") { Icon = VNavIcons.Dashboard },
        new("文档") {
            Icon = VNavIcons.Document,
            Children = [new("组件", "components"), new("主题", "design")]
        },
        new("工作区", "workspace") { Icon = VNavIcons.Folder }
    ];
}
```

## 页内目录

纵向排列的链接指向当前示例页的章节。 [查看 NavigationMenuSections.razor](../../samples/Vela.Docs/Blocks/NavigationMenuSections.razor)

```razor
<VNavigationMenu Label="本文目录" Items="@sections" Vertical />
@code {
    VLink[] sections = [new("参数", "components?name=VNavigationMenu#api"), new("交互", "components?name=VNavigationMenu#usage"), new("引用", "components?name=VNavigationMenu#imports")];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string?` | 跟随语言 | 为辅助技术提供可访问名称。 |
| `Items` | `IReadOnlyList<VLink>` | 必填 | VLink(Label, Href) 列表，使用受信任的地址。 |
| `Current` | `string?` | 当前地址 | 手动指定地址或 OnSelect 对应的标识。 |
| `Vertical` | `bool` | false | 纵向内联展开。侧栏中自动开启。 |
| `Collapsed` | `bool?` | 跟随侧栏 | 图标栏模式。未提供图标时显示标签首字。 |
| `OnSelect` | `EventCallback<VLink>` | 空 | 仅用于页内切换。提供时渲染按钮，回调接收选中的节点。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 展开所有链接，交互模式支持悬浮与折叠。

VLink 的 Icon 接收 RenderFragment，可用 VNavIcons 或自定义图标。Children 形成分组，Expanded 控制初始展开。默认按路径匹配，NavLinkMatch.Prefix 可覆盖详情子路径。链接写明查询或锚点时一并匹配。折叠后悬停或按 Enter 打开子菜单，上下键移动，Esc 关闭。
