<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VMarkdown · 格式化回答

将 Markdown 回答渲染为语义化内容，代码围栏自动使用 VCodeBlock。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VMarkdown) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 回答与代码

代码可复制，标记保持为文本。 [查看 MarkdownBasic.razor](../../samples/Vela.Docs/Blocks/MarkdownBasic.razor)

```razor
<VMarkdown Text="@answer" WrapCode />
@code {
    private const string answer = "# 添加按钮\n\n使用 **VButton**，设置 `Variant` 控制外观。\n\n- 主操作使用 Primary\n- 次操作使用 Outline\n\n```razor\n<VButton Variant=\"VVariant.Outline\">取消</VButton>\n```";
}
```

## 外部链接和原始标签

对比可点击的 HTTPS 链接和仅显示文字的内容。 [查看 MarkdownLinks.razor](../../samples/Vela.Docs/Blocks/MarkdownLinks.razor)

```razor
<VMarkdown Text="@answer" />
@code {
    private const string answer = "> 阅读 [Blazor 文档](https://learn.microsoft.com/aspnet/core/blazor/)。\n\n<b>原始标签</b>、[无效链接](javascript:void) 和 ![图片说明](https://example.org/photo.png) 只显示文字。";
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Text` | `string` | 必填 | Markdown 原文。 |
| `HeadingLevel` | `int` | 3 | 一级标题映射到的 HTML 标题级别，最终范围为 1 至 6。 |
| `WrapCode` | `bool` | false | 允许 Markdown 中的代码块自动折行。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

使用 Markdig 解析标题、段落、强调、列表、引用、分隔线、行内代码与代码块。原始 HTML 编码显示，图片仅展示替代文字。仅允许无用户信息的绝对 HTTP 或 HTTPS 链接，其他地址只保留文字。未启用表格、数学公式和语法着色。宿主仍应限制输入长度并审核外部链接。
