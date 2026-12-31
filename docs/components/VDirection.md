<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDirection · 文字方向

在页面局部切换文字流向和逻辑边距。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDirection) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 从右到左

阿拉伯语文本与头像随容器排列。 [查看 DirectionRtl.razor](../../samples/Vela.Docs/Blocks/DirectionRtl.razor)

```razor
<VDirection Dir="rtl" lang="ar">
    <VItem Title="فريق التصميم" Description="مساحة العمل">
        <Media><VAvatar Name="Lily Rowe" /></Media>
    </VItem>
</VDirection>
```

## 自动方向

每一段独立决定方向。 [查看 DirectionAuto.razor](../../samples/Vela.Docs/Blocks/DirectionAuto.razor)

```razor
<VDirection lang="he">שלום עולם</VDirection>
<VDirection>Vela 工作区</VDirection>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Dir` | `string` | auto | 可选 ltr、rtl、auto。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

默认根据首个强方向字符判断。为多语言内容同时传 lang，子组件优先使用逻辑方向样式。
