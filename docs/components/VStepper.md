<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VStepper · 分步表单

分阶段填写信息，前进时支持异步校验，已完成步骤可以返回修改。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VStepper) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 创建项目

填写代号、选择环境，在核对页返回修改。 [查看 StepperBasic.razor](../../samples/Vela.Docs/Blocks/StepperBasic.razor)

```razor
@if (!finished)
{
    <VStepper Steps="steps" ValidateStep="Check" OnFinish="() => finished = true" FinishText="确认创建">
        @if (context == 0)
        {
            <VField Label="项目代号"><VTextInput @bind-Value="name" /></VField>
        }
        else if (context == 1)
        {
            <VField Label="部署环境">
                <VSelect Items="environments" @bind-Value="environment" />
            </VField>
        }
        else { <p>即将创建 @name · @environment</p> }
    </VStepper>
}
else { <VAlert Tone="VTone.Success">已创建 @name</VAlert> }

@code {
    private readonly string[] steps = ["命名","环境","确认"];
    private readonly VOption[] environments = [new("dev","开发"),new("test","测试")];
    private string? name;
    private string environment = "dev";
    private bool finished;
    private static string? Missing(string? value) => string.IsNullOrWhiteSpace(value) ? "请填写项目代号" : null;
    private Task<string?> Check(int index, CancellationToken token) => Task.FromResult(index == 0 ? Missing(name) : null);
}
```

## 异步检查配额

先使用默认值，再将配额调到 50 以内提交。 [查看 StepperAsync.razor](../../samples/Vela.Docs/Blocks/StepperAsync.razor)

```razor
<VStepper Steps="steps" ValidateStep="Check" OnFinish="() => sent = true" FinishText="提交申请">
    @if (context == 0)
    {
        <VField Label="资源配额" Hint="剩余 50 个单位">
            <VNumberInput @bind-Value="units" />
        </VField>
    }
    else { <p>申请 @units 个单位</p> }
</VStepper>
@if (sent) { <p role="status">申请已提交</p> }

@code {
    private readonly string[] steps = ["填写配额","核对"];
    private decimal? units = 60;
    private bool sent;
    private async Task<string?> Check(int index, CancellationToken token)
    {
        sent = false;
        await Task.Delay(300, token);
        return units is > 0 and <= 50 ? null : "请输入 0 到 50 之间的正数";
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Steps` | `IReadOnlyList<string>` | 必填 | 按顺序排列的步骤标题。 |
| `ChildContent` | `RenderFragment<int>` | 必填 | 接收当前步骤索引。 |
| `Label` | `string?` | 跟随语言 | 未提供 VField 标签时的可访问名称。 |
| `FinishText` | `string?` | 跟随语言 | 最后一步按钮文字。 |
| `ValidateStep` | `Func<int, CancellationToken, Task<string?>>?` | 空 | 前进和完成前的校验，组件卸载时取消。 |
| `OnFinish` | `EventCallback` | 空 | 完成回调，缺省时禁用完成按钮。 |
| `OnError` | `EventCallback<Exception>` | 空 | 接收校验或完成回调抛出的异常。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

示例需要交互式渲染。静态 SSR 可展示初始状态。

索引从零开始。当前页之外的内容不挂载，把表单模型保存在父组件。ValidateStep 返回 null 放行，返回文字则留在原步骤。最后一次校验通过后调用 OnFinish。更换流程时用 @key 重建实例。
