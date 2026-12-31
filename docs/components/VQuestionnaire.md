<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VQuestionnaire · 分步问卷

把多个问题组织为可回退的步骤，复用现有表单控件。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VQuestionnaire) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 选择与补充说明

先选一项再继续。回退时保留输入，第二题可以留空。 [查看 QuestionnaireBasic.razor](../../samples/Vela.Docs/Blocks/QuestionnaireBasic.razor)

```razor
@if (!done)
{
    <VQuestionnaire Steps="@questions" CanAdvance="@(choice != null)" OnFinish="() => done = true">
        @if (context == 0)
        {
            <VRadioGroup Label="目标平台" Options="@platforms" @bind-Value="choice" />
        }
        else
        {
            <VTextarea aria-label="补充要求" @bind-Value="notes" />
        }
    </VQuestionnaire>
}
else { <p>已记录 · @choice @notes</p> }
@code {
    string[] questions = ["要构建什么？", "还有其他要求吗？"];
    VOption[] platforms = [new("Web", "网站"), new("App", "移动应用")];
    string? choice, notes;
    bool done;
}
```

## 多选需求

至少选择一项才允许提交。 [查看 QuestionnaireMulti.razor](../../samples/Vela.Docs/Blocks/QuestionnaireMulti.razor)

```razor
<VQuestionnaire Steps="@questions" CanAdvance="@(search || theme)" FinishText="保存" OnFinish="() => saved = true">
    <div class="stack">
        <label class="choice"><VCheckbox @bind-Value="search" />搜索</label>
        <label class="choice"><VCheckbox @bind-Value="theme" />主题</label>
    </div>
</VQuestionnaire>
@if (saved) { <span role="status">已保存</span> }
@code {
    string[] questions = ["需要哪些功能？"];
    bool search, theme, saved;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Steps` | `IReadOnlyList<string>` | 必填 | 按顺序列出每步问题。 |
| `ChildContent` | `RenderFragment<int>` | 必填 | 按索引提供问题内容。 |
| `CanAdvance` | `bool` | true | 允许进入下一步或提交。 |
| `OnFinish` | `EventCallback` | 空 | 最后一步提交回调，等待期间禁用导航。 |
| `ProgressLabel` | `string?` | 跟随语言（问卷进度） | 进度条名称。 |
| `BackText` | `string?` | 跟随语言（上一步） | 返回文字。 |
| `NextText` | `string?` | 跟随语言（下一步） | 前进文字。 |
| `FinishText` | `string?` | 跟随语言（完成） | 提交文字。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。静态 SSR 可呈现初始内容。

使用 Steps 传问题，模板中的 context 是从零开始的索引。答案由父级保存，CanAdvance 用于必填判断，选填步骤可保留空答案。OnFinish 负责提交，外层用 @key 重置问卷。
