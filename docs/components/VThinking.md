<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VThinking · 思考状态

显示任务进度、用时以及可展开的公开摘要。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VThinking) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 用时与摘要

展开查看公开的工作摘要。 [查看 ThinkingBasic.razor](../../samples/Vela.Docs/Blocks/ThinkingBasic.razor)

```razor
<VThinking Title="整理变更" State="VRunState.Completed" Duration="@TimeSpan.FromSeconds(2.4)">
    已读取三份公开的版本记录，按组件汇总了变更。
</VThinking>
```

## 受控进度

切换运行状态，观察展开状态保留。 [查看 ThinkingBound.razor](../../samples/Vela.Docs/Blocks/ThinkingBound.razor)

```razor
<div class="stack">
    <VThinking @bind-Open="open" Title="检查文档" State="@state">
        @(state == VRunState.Running ? "检查示例链接…" : "链接检查完成。")
    </VThinking>
    <div class="wrap">
        <VButton Variant="VVariant.Outline" OnClick="Toggle">@(state == VRunState.Running ? "完成检查" : "重新检查")</VButton>
        <span>@(open ? "已展开" : "已收起")</span>
    </div>
</div>
@code {
    private bool open = true;
    private VRunState state = VRunState.Running;
    private void Toggle() => state = state == VRunState.Running ? VRunState.Completed : VRunState.Running;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string?` | 跟随语言（思考） | 摘要标题。 |
| `State` | `VRunState` | Running | 可选 Pending、Running、Completed、Failed、Cancelled。 |
| `Duration` | `TimeSpan?` | 空 | 已用时间，显示到十分之一秒。 |
| `Open` | `bool` | false | 原生 details 的初始状态，可用 @bind-Open 交给父级控制。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

聚焦标题后按 Enter 或空格展开。用宿主提供的任务事件和计时结果更新状态。仅展示可公开的进展信息，避免包含模型内部推理、凭据或隐私内容。
