<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VEmpty · 空状态

解释列表为空的原因，并提供下一步操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VEmpty) · [组件对照表](../shadcn-coverage.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 搜索无结果

点击清除恢复列表。 [查看 EmptyBasic.razor](../../samples/Vela.Docs/Blocks/EmptyBasic.razor)

```razor
@if (filtered)
{
    <VEmpty Title="没有匹配的项目" Description="试试其他关键词，或查看所有项目。">
        <VButton Variant="VVariant.Outline" OnClick="() => filtered = false">清除筛选</VButton>
    </VEmpty>
}
else
{
    <VItem Title="Northwind" Description="团队项目" />
}
@code { bool filtered = true; }
```

## 首次使用

用插槽添加工作区标识。 [查看 EmptyMedia.razor](../../samples/Vela.Docs/Blocks/EmptyMedia.razor)

```razor
<VEmpty Title="暂无成员" Description="邀请同伴加入这个工作区。">
    <Media><VAvatar Name="Vela" /></Media>
</VEmpty>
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
