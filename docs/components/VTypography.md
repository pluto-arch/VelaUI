<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTypography · 排版

为富文本片段统一标题、段落、引用和列表间距。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTypography) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 正文与引用

组合原生标题、段落和引用。 [查看 TypographyBasic.razor](../../samples/Vela.Docs/Blocks/TypographyBasic.razor)

```razor
<VTypography>
    <h3>航行日志</h3>
    <p>清晨六点，我们从北岸出发。</p>
    <blockquote>午后转南风，适合返航。</blockquote>
</VTypography>
```

## 紧凑列表

在侧栏里标注配置项。 [查看 TypographyCompact.razor](../../samples/Vela.Docs/Blocks/TypographyCompact.razor)

```razor
<VTypography Compact>
    <strong>主题变量</strong>
    <ul><li><code>--vela-accent</code> 强调色</li><li><code>--vela-radius</code> 圆角</li></ul>
</VTypography>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Compact` | `bool` | false | 缩小字体和段落间距。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

在内部使用语义化 HTML，自行选择符合当前文档层级的标题。只在容器内应用样式，Compact 可用于帮助信息或侧栏。
