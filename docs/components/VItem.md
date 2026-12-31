<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VItem · 列表项

在一行中排列标题、描述、图标和操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VItem) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 成员与权限

用两个插槽分别展示头像与角色。 [查看 ItemBasic.razor](../../samples/Vela.Docs/Blocks/ItemBasic.razor)

```razor
<VItem Title="Jude Ellis" Description="航线规划组">
    <Media><VAvatar Name="Jude Ellis" /></Media>
    <ChildContent><VBadge>管理员</VBadge></ChildContent>
</VItem>
```

## 列表内操作

切换右侧的关注按钮。 [查看 ItemAction.razor](../../samples/Vela.Docs/Blocks/ItemAction.razor)

```razor
<VItem Title="发布动态" Description="新版本和迁移说明">
    <VToggle @bind-Pressed="watch">关注</VToggle>
</VItem>
@code { bool watch; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 主标题。 |
| `Description` | `string?` | 空 | 补充说明。 |
| `Media` | `RenderFragment?` | 空 | 视觉标识或图标。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Media 放头像或图标，ChildContent 放操作。标题为普通文本，放入列表时由外层提供 ul 和 li 语义。
