<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VEmpty · 空状态

解释列表为空的原因，并提供下一步操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VEmpty) · [Vela 组件索引](../component-index.md)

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
    <VEmpty Title="没有匹配的项目" Description="清除筛选后，可以重新查看工作区里的航线项目。">
        <VButton Variant="VVariant.Outline" OnClick="() => filtered = false">清除筛选</VButton>
    </VEmpty>
}
else
{
    <VItem Title="Atlas" Description="沿岸航线规划" />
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

Title 说明为什么没有结果，Description 提示如何恢复。将清除筛选等操作放入 ChildContent，也可用 Media 添加图标。
