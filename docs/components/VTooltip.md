<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTooltip · 工具提示

用简短的补充文字解释按钮或链接的作用。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTooltip) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 按钮说明

悬停保存草稿，或用 Tab 聚焦按钮。 [查看 TooltipBasic.razor](../../samples/Vela.Docs/Blocks/TooltipBasic.razor)

```razor
<div class="wrap">
    <VTooltip Text="仅保存在当前浏览器中">
        <VButton Variant="VVariant.Outline" OnClick="() => saved = true">保存草稿</VButton>
    </VTooltip>
    @if (saved) { <VBadge Tone="VTone.Success">已保存（演示）</VBadge> }
</div>

@code {
    private bool saved;
}
```

## 图标按钮

图标单独提供 aria-label，提示出现在下方。 [查看 TooltipIcon.razor](../../samples/Vela.Docs/Blocks/TooltipIcon.razor)

```razor
<div class="between">
    <span>自动同步 · @(sync ? "已开启" : "已关闭")</span>
    <VTooltip Text="切换自动同步" Placement="VPlacement.Bottom" Delay="0">
        <VButton Variant="VVariant.Outline" aria-label="自动同步" aria-pressed="@(sync ? "true" : "false")"
                 OnClick="() => sync = !sync">
            <svg width="16" height="16" viewBox="0 0 24 24" aria-hidden="true" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M3 11a9 9 0 0 1 16-4l2 3m0-7v7h-7M21 13a9 9 0 0 1-16 4l-2-3m0 7v-7h7"/>
            </svg>
        </VButton>
    </VTooltip>
</div>

@code {
    private bool sync = true;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Text` | `string` | 必填 | 纯文本说明，不能包含交互内容。 |
| `Placement` | `VPlacement` | Top | 默认显示在上方，可设 Bottom，空间不足时翻转。 |
| `Delay` | `int` | 300 | 悬停延迟毫秒数，零表示立即显示。键盘聚焦不等待。 |
| `ChildContent` | `RenderFragment?` | 必填 | 单个可聚焦的触发元素。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式和支持 Popover API 的浏览器。提示与触发器通过 aria-describedby 关联。

只放一个原生可聚焦元素或渲染单个按钮的组件。悬停或键盘聚焦时显示，移开、失焦或按 Esc 时隐藏。触屏上不能依赖悬停，重要说明应直接可见。提示内需要操作时用 VPopover。
