<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAgentSteps · 任务步骤

按顺序显示任务进度，向宿主报告人工确认、拒绝和重试请求。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAgentSteps) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 人工确认

批准或拒绝本次模拟操作。 [查看 StepsApproval.razor](../../samples/Vela.Docs/Blocks/StepsApproval.razor)

```razor
<VAgentSteps Items="@steps" OnDecision="Decide" Title="生成草稿" />
@code {
    private readonly VAgentStep[] steps = [
        new("read", "读取公开资料", VRunState.Completed),
        new("save", "保存草稿", VRunState.Pending, "仅在本页模拟保存。", RequiresApproval: true)
    ];
    private void Decide(VAgentDecision choice)
    {
        if (choice.StepId != "save" || steps[1].State != VRunState.Pending) return;
        steps[1] = steps[1] with { State = choice.Approved ? VRunState.Completed : VRunState.Cancelled, Detail = null };
    }
}
```

## 失败恢复

点击重试，观察计数与运行状态变化。 [查看 StepsRetry.razor](../../samples/Vela.Docs/Blocks/StepsRetry.razor)

```razor
<VAgentSteps Items="@steps" OnRetry="Retry" />
@code {
    private readonly VAgentStep[] steps = [new("index", "建立索引", VRunState.Failed, "连接超时")];
    private async Task Retry(string id)
    {
        if (id != steps[0].Id) return;
        steps[0] = steps[0] with { State = VRunState.Running, Detail = null };
        await Task.Delay(700);
        steps[0] = steps[0] with { State = VRunState.Completed };
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VAgentStep>` | 必填 | VAgentStep(Id, Title, State, Detail, RequiresApproval)。Id 唯一非空，State 使用 VRunState，后两项可省略。 |
| `Title` | `string?` | 跟随语言（任务进度） | 标题，右侧显示完成数和总数。 |
| `OnDecision` | `EventCallback<VAgentDecision>` | 空 | 接收 StepId、Approved，省略时隐藏批准和拒绝按钮。 |
| `OnRetry` | `EventCallback<string>` | 空 | 接收失败的步骤 Id。 |
| `Disabled` | `bool` | false | 禁用操作。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

仅 Pending 且 RequiresApproval 为 true 的步骤可确认，Failed 步骤可重试。操作回调等待期间会禁用其他操作。宿主应更新对应步骤，并在执行端重新验证权限、请求版本和幂等性。界面按钮不授予执行权限。
