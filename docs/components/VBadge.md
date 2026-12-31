<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VBadge · 标签

在名称旁用简短文字标明对象的状态。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VBadge) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 行内状态

用一个简短标签标明构建结果。 [查看 BadgeBasic.razor](../../samples/Vela.Docs/Blocks/BadgeBasic.razor)

```razor
<div class="between">
    <span>文档站预览</span>
    <VBadge Tone="VTone.Success">构建成功</VBadge>
</div>
```

## 状态标签

颜色表示语义，文字说明具体状态。 [查看 Badges.razor](../../samples/Vela.Docs/Blocks/Badges.razor)

```razor
<div class="wrap">
    <VBadge>草稿</VBadge>
    <VBadge Tone="VTone.Accent">进行中</VBadge>
    <VBadge Tone="VTone.Success">已完成</VBadge>
    <VBadge Tone="VTone.Warning">待审核</VBadge>
    <VBadge Tone="VTone.Danger">已失败</VBadge>
</div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Tone` | `VTone` | Neutral | 可选 Neutral、Accent、Success、Warning、Danger。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

标签渲染为 span，不自带交互。需要用户操作时使用按钮。不要只靠颜色区分成功和失败。
