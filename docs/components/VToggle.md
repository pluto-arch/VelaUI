<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VToggle · 切换按钮

通过按钮的按下状态表达独立开关。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VToggle) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 收藏

点击按钮或按空格切换。 [查看 ToggleBasic.razor](../../samples/Vela.Docs/Blocks/ToggleBasic.razor)

```razor
<div class="wrap">
    <VToggle @bind-Pressed="saved">
        <svg viewBox="0 0 24 24" fill="@(saved ? "currentColor" : "none")" stroke="currentColor"
             stroke-width="1.8" stroke-linejoin="round" aria-hidden="true">
            <path d="m12 2 3 6.5 7 1-5 5 1.2 7-6.2-3.3-6.2 3.3 1.2-7-5-5 7-1Z" />
        </svg>
        收藏
    </VToggle>
    <small class="muted">@(saved ? "已加入收藏" : "尚未收藏")</small>
</div>
@code { bool saved; }
```

## 独立格式

加粗和斜体可以同时启用。 [查看 ToggleMulti.razor](../../samples/Vela.Docs/Blocks/ToggleMulti.razor)

```razor
<div class="wrap">
    <VToggle @bind-Pressed="bold"><b>加粗</b></VToggle>
    <VToggle @bind-Pressed="italic"><i>斜体</i></VToggle>
    <VToggle Disabled>删除线</VToggle>
</div>
@code { bool bold = true, italic; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Pressed` | `bool` | false | 按下状态。 |
| `PressedChanged` | `EventCallback<bool>` | 空 | 配合 @bind-Pressed 使用。 |
| `Disabled` | `bool` | false | 禁用交互。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。

绑定 Pressed，保持文字标签不变。使用 Enter 或空格切换，aria-pressed 传达选中状态。
