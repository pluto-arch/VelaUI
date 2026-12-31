<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VPopover · 弹出面板

在触发按钮旁显示项目详情或少量设置，保留页面上下文。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VPopover) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 查看项目详情

点击项目详情，试试 Esc 关闭和滚动重新定位。 [查看 PopoverBasic.razor](../../samples/Vela.Docs/Blocks/PopoverBasic.razor)

```razor
<div class="between">
    <strong>Vela Studio</strong>
    <VPopover Label="项目详情">
        <div class="stack">
            <div class="between"><strong>设计系统</strong><VBadge Tone="VTone.Success">正常</VBadge></div>
            <span>包含 Blazor 组件与使用示例。当前使用预览版。</span>
        </div>
    </VPopover>
</div>
```

## 面板内修改设置

切换布局后点击完成。示例用组件引用调用 CloseAsync()。 [查看 PopoverSettings.razor](../../samples/Vela.Docs/Blocks/PopoverSettings.razor)

```razor
<div class="between">
    <span>视图 · @(dense ? "紧凑" : "舒适")</span>
    <VPopover @ref="panel" Label="显示设置" Placement="VPlacement.Top" Variant="VVariant.Secondary">
        <div class="stack">
            <label class="between">紧凑布局 <VSwitch @bind-Value="dense" /></label>
            <VButton OnClick="Done">完成</VButton>
        </div>
    </VPopover>
</div>

@code {
    private VPopover? panel;
    private bool dense;
    private async Task Done() => await panel!.CloseAsync();
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 触发按钮文字，同时为浮层提供可访问名称。 |
| `Placement` | `VPlacement` | Bottom | 优先在下方显示。可改为 Top，空间不足时自动翻转。 |
| `Variant` | `VVariant` | Outline | 触发按钮外观，取值与 VButton 相同。 |
| `Disabled` | `bool` | false | 禁用触发控件。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

使用浏览器原生 Popover API。交互模式下按需加载 floating.js，负责定位、边缘避让与焦点处理。

使用 Enter 或空格打开，Esc 或点击外部关闭。焦点可通过 Tab 离开。面板始终挂载，收起后保留输入。通过 @ref 调用 CloseAsync() 可主动收起并将焦点还给按钮。需要限制背景交互时用 VDialog。
