<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSources · 参考来源

以有序列表显示回答引用的来源、域名与摘要。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSources) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 文档引用

展开来源查看标题、域名和摘要。 [查看 SourcesBasic.razor](../../samples/Vela.Docs/Blocks/SourcesBasic.razor)

```razor
<VSources Items="@links" Open />
@code {
    private readonly VSource[] links = [
        new("Blazor 组件", "https://learn.microsoft.com/aspnet/core/blazor/components/", "组件参数与渲染"),
        new("NuGet", "https://www.nuget.org/")
    ];
}
```

## 空列表和本地资料

切换来源列表，本地文件不生成链接。 [查看 SourcesBound.razor](../../samples/Vela.Docs/Blocks/SourcesBound.razor)

```razor
<div class="stack">
    <VToggle @bind-Pressed="show">显示本地条目</VToggle>
    <VSources Items="@(show ? files : Array.Empty<VSource>())" @bind-Open="open" Title="项目资料">
        <EmptyContent>暂无来源</EmptyContent>
    </VSources>
</div>
@code {
    private bool show, open = true;
    private readonly VSource[] files = [new("设计记录", "file:///notes.md", "仅供参考，无法在线打开")];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VSource>` | 必填 | 每条为 VSource(Title, Url, Description)，摘要可省略。 |
| `Title` | `string?` | 跟随语言（参考来源） | 摘要标题，自动追加数量。 |
| `Open` | `bool` | false | 原生 details 的初始状态，可用 @bind-Open 交给父级控制。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `EmptyContent` | `RenderFragment?` | 空 | 没有来源时默认不渲染。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

按传入顺序编号。聚焦摘要按 Enter 或空格展开，Tab 访问链接。无用户信息的绝对 HTTP 或 HTTPS 地址在新标签打开，其他地址仅显示标题。由宿主验证来源与答案的对应关系。
