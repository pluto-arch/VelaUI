<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VLabel · 独立标签

为原生输入或已有控件提供可点击的文字标签。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VLabel) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 独立输入

点击标签将焦点移入输入框。 [查看 LabelBasic.razor](../../samples/Vela.Docs/Blocks/LabelBasic.razor)

```razor
<VLabel For="display" Required>显示名称</VLabel>
<VTextInput id="display" required @bind-Value="name" />
@code { string? name; }
```

## 开关标签

点击文字即可切换开关。 [查看 LabelSwitch.razor](../../samples/Vela.Docs/Blocks/LabelSwitch.razor)

```razor
<div class="between">
    <VLabel For="offline">离线模式</VLabel>
    <VSwitch id="offline" @bind-Value="offline" />
</div>
@code { bool offline; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `For` | `string` | 必填 | 目标控件的 id。 |
| `Required` | `bool` | false | 显示必填标记。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

For 必须与目标的 id 一致。需要提示或自动校验信息时选用 VField。星号只做视觉提示，控件仍需 required。
