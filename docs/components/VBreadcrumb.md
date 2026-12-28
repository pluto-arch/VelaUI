<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VBreadcrumb · 面包屑

显示当前位置以及可返回的上级路径。

[本地交互预览](http://127.0.0.1:5168/components?name=VBreadcrumb) · [组件对照表](../shadcn-coverage.md)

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

## 自定义分隔符

使用较短的两级路径。 [查看 BreadcrumbCustom.razor](../../samples/Vela.Docs/Blocks/BreadcrumbCustom.razor)

```razor
<VBreadcrumb Label="设计文档路径" Items="@path" Separator="›" />
@code { VLink[] path = [new("设计系统", "design"), new("导航", "")]; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VLink>` | 必填 | VLink(Label, Href) 列表，使用受信任的地址。 |
| `Label` | `string` | 面包屑 | 导航名称。 |
| `Separator` | `string` | / | 路径分隔符。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

末项为当前页面，仅显示文本并标记 aria-current。传入从根到当前页的完整路径。
