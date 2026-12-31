<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VInputGroup · 输入组合

在同一输入框两侧放置单位、协议或辅助按钮。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VInputGroup) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 地址前缀

先留空提交查看校验，再填写域名。值只保存主机名。 [查看 InputGroupBasic.razor](../../samples/Vela.Docs/Blocks/InputGroupBasic.razor)

```razor
@using System.ComponentModel.DataAnnotations

<EditForm Model="site" class="stack" OnValidSubmit="() => saved = site.Host" novalidate>
    <DataAnnotationsValidator />
    <VField Label="站点域名" Id="site-host" Class="validation-slot">
        <VInputGroup>
            <Prefix>https://</Prefix>
            <ChildContent><VTextInput @bind-Value="site.Host" placeholder="vela.example" /></ChildContent>
        </VInputGroup>
    </VField>
    <VButton Type="VButtonType.Submit">保存域名</VButton>
    @if (saved is not null) { <span role="status">已保存 https://@saved</span> }
</EditForm>
@code {
    readonly Site site = new();
    string? saved;
    sealed class Site
    {
        [Required(ErrorMessage = "请输入域名")]
        public string? Host { get; set; }
    }
}
```

## 快速清空

点击末尾按钮清除关键词。 [查看 InputGroupClear.razor](../../samples/Vela.Docs/Blocks/InputGroupClear.razor)

```razor
<VInputGroup>
    <Prefix>
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" aria-hidden="true">
            <circle cx="10.5" cy="10.5" r="7.5" /><path d="m16 16 5 5" />
        </svg>
    </Prefix>
    <ChildContent><VTextInput aria-label="文件名" @bind-Value="query" /></ChildContent>
    <Suffix><VButton Variant="VVariant.Ghost" Size="VSize.Small" OnClick="() => query = null">清空</VButton></Suffix>
</VInputGroup>
@code { string? query = "README.md"; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Prefix` | `RenderFragment?` | 空 | 输入前的内容。 |
| `Suffix` | `RenderFragment?` | 空 | 输入后的内容。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

ChildContent 放一个 VTextInput 或 VTextarea。前后缀为可见文本，仍需要 VField 或 aria-label 提供完整名称。
