<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VModelSelector · 模型选择

用原生选择框切换可用模型，显示当前模型的能力。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VModelSelector) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 切换模型

切换模型，查看对应能力和不可用选项。 [查看 ModelBasic.razor](../../samples/Vela.Docs/Blocks/ModelBasic.razor)

```razor
<VModelSelector Items="@models" @bind-Value="model" />
@code {
    private string model = "fast";
    private readonly VModelOption[] models = [
        new("fast", "Swift", "文本 · 快速回答"),
        new("deep", "Atlas", "文本 · 长文分析"),
        new("image", "Prism（暂不可用）", "图像", Disabled: true)
    ];
}
```

## 自定义能力标记

从空选择开始，展示模型代号与标签。 [查看 ModelDetails.razor](../../samples/Vela.Docs/Blocks/ModelDetails.razor)

```razor
<VModelSelector Items="@models" @bind-Value="model" Label="选择写作模型">
    <Details><div><VBadge Tone="VTone.Accent">@context.Capabilities</VBadge> · @context.Id</div></Details>
</VModelSelector>
@code {
    private string? model;
    private readonly VModelOption[] models = [new("draft", "草稿助手", "写作"), new("review", "审校助手", "校对")];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VModelOption>` | 必填 | VModelOption(Id, Name, Capabilities, Disabled)，后两项可省略，Id 唯一非空。 |
| `Value` | `string?` | 空 | 当前条目的 Id，使用 @bind-Value 绑定。 |
| `ValueChanged` | `EventCallback<string>` | 空 | 选择后回传 Id，父级负责保存选中状态。 |
| `Label` | `string?` | 跟随语言（选择模型） | 可访问名称。 |
| `Placeholder` | `string?` | 跟随语言（请选择模型） | 无可用选择时的提示。 |
| `Disabled` | `bool` | false | 禁用操作。 |
| `Details` | `RenderFragment<VModelOption>?` | 空 | 自定义当前项的能力说明。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

方向键选择，禁用选项不可选。未选择或选项失效时显示占位提示。示例使用本地模型名，宿主应检查所选 Id 并在服务端匹配实际模型。
