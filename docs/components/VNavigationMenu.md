<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VNavigationMenu · 导航菜单

呈现一组可跳转的站点或章节链接。

[本地交互预览](http://127.0.0.1:5168/components?name=VNavigationMenu) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 站点导航

当前页面会使用选中样式。 [查看 NavigationMenuBasic.razor](../../samples/Vela.Docs/Blocks/NavigationMenuBasic.razor)

```razor
<VNavigationMenu Label="文档导航" Items="@pages" Current="components" />
@code {
    VLink[] pages = [new("首页", "./"), new("组件", "components"), new("主题", "design")];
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
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Items` | `IReadOnlyList<VLink>` | 必填 | VLink(Label, Href) 列表，使用受信任的地址。 |
| `Current` | `string?` | 空 | 当前页面地址。 |
| `Vertical` | `bool` | false | 改为纵向排列。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

由宿主传入与 Href 完全一致的 Current。使用 Tab 和 Enter 浏览链接。适合单层导航，多级操作可使用 VDropdownMenu。
