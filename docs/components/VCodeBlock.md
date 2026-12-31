<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCodeBlock · 代码块

以等宽字体保留缩进和换行，并允许复制纯文本代码。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCodeBlock) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 命令行

复制完整命令。 [查看 CodeBlockBasic.razor](../../samples/Vela.Docs/Blocks/CodeBlockBasic.razor)

```razor
<VCodeBlock Title="终端" Text="dotnet build Vela.slnx" />
```

## 展示标记

标签会被编码，不会被渲染为按钮。 [查看 CodeBlockMarkup.razor](../../samples/Vela.Docs/Blocks/CodeBlockMarkup.razor)

```razor
<VCodeBlock Title="示例.razor" Text="@sample" />
@code { string sample = "<VButton>保存</VButton>"; }
```

## 文件与行号

切换自动换行后复制，长行仍保留原始换行位置。 [查看 CodeBlockLines.razor](../../samples/Vela.Docs/Blocks/CodeBlockLines.razor)

```razor
<div class="stack">
    <VCodeBlock Title="Program.cs" Language="csharp" LineNumbers Wrap="@wrap" Text="@snippet" />
    <VToggle @bind-Pressed="wrap">自动换行</VToggle>
</div>
@code {
    private bool wrap;
    private const string snippet = "var builder = WebApplication.CreateBuilder(args);\nbuilder.Services.AddRazorComponents().AddInteractiveServerComponents();";
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string?` | 跟随语言（代码） | 文件名或语言名称。 |
| `Text` | `string` | 必填 | 以纯文本呈现的源代码，复制时始终保留原文。 |
| `Language` | `string?` | 空 | 默认标题下显示为标题，指定文件名后单独显示。只标记语言，不做语法着色。 |
| `LineNumbers` | `bool` | false | 以 CSS 标注行号，复制不含行号。 |
| `Wrap` | `bool` | false | 允许长行折行，默认水平滚动。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

代码通过 Razor 文本编码显示。复制需要交互模式、浏览器剪贴板权限及安全上下文。失败时可手动选取。
