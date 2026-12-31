<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTrace · 执行记录

用可折叠时间线展示工具调用、文件变更和公开的执行结果。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTrace) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 构建过程

展开步骤查看输出摘要。 [查看 TraceBasic.razor](../../samples/Vela.Docs/Blocks/TraceBasic.razor)

```razor
<VTrace Title="生成预览" Steps="@steps">
    <VBadge Tone="VTone.Success">完成</VBadge>
</VTrace>
@code {
    VSection[] steps = [new("读取项目", "识别到 Razor 组件库。"), new("运行构建", "构建成功，无警告。")];
}
```

## 长任务

组件仅展示传入的任务状态。 [查看 TraceRunning.razor](../../samples/Vela.Docs/Blocks/TraceRunning.razor)

```razor
<VTrace Title="检查文档" Running Steps="@steps" />
@code { VSection[] steps = [new("扫描参数", "正在核对公开参数和使用示例。")]; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 任务标题。 |
| `Steps` | `IReadOnlyList<VSection>` | 必填 | 每步为 VSection(Title, Text)。 |
| `Running` | `bool` | false | 显示进行中状态。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Steps 按发生顺序提供。每一步可以单独展开。只展示应用授权公开的事件摘要，避免放入凭据或请求原文。
