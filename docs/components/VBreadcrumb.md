<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VBreadcrumb · 面包屑

显示当前位置以及可返回的上级路径。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VBreadcrumb) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 文档路径

末项保留文本，前两项允许跳转。 [查看 BreadcrumbBasic.razor](../../samples/Vela.Docs/Blocks/BreadcrumbBasic.razor)

```razor
<VBreadcrumb Items="@path" />
@code {
    VLink[] path = [new("首页", "./"), new("组件", "components"), new("面包屑", "")];
}
```

## 详情页与分隔符

模拟打开项目 1，点击全部项目可返回列表。 [查看 BreadcrumbCustom.razor](../../samples/Vela.Docs/Blocks/BreadcrumbCustom.razor)

```razor
@using Microsoft.AspNetCore.Components.Routing

<VBreadcrumb Routes="pages" Current="workspace/projects/1" CurrentLabel="Atlas" Separator="›" />
@code {
    VLink[] pages = [
        new("项目空间") {
            Children = [new("全部项目", "workspace/projects") { Match = NavLinkMatch.Prefix }]
        }
    ];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VLink>` | [] | 按顺序显示完整路径，最后一项标为当前页。 |
| `Routes` | `IReadOnlyList<VLink>?` | 空 | 用导航树自动生成路径，优先于 Items。 |
| `Current` | `string?` | 当前地址 | 覆盖 Routes 的匹配地址。 |
| `CurrentLabel` | `string?` | 空 | 追加详情名，前面的可导航项保留链接。 |
| `Label` | `string?` | 跟随语言（面包屑） | 导航名称。 |
| `Separator` | `string` | / | 路径分隔符。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

静态路径指定 Items。路由模式传入与菜单相同的 Routes，省略 Current 自动跟随地址。无地址的父组显示为文本。详情页使用 NavLinkMatch.Prefix 匹配列表，再通过 CurrentLabel 追加路由参数对应的业务名称。
