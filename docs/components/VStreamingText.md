<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VStreamingText · 流式文本

展示逐步更新的文本，或直接消费异步字符串片段。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VStreamingText) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 逐段更新

追加三个片段，确认结束时隐藏光标。 [查看 StreamBasic.razor](../../samples/Vela.Docs/Blocks/StreamBasic.razor)

```razor
<div class="stack">
    <VStreamingText Text="@text" Streaming="@(index < chunks.Length)" />
    <div class="wrap"><VButton OnClick="Next">@(index == chunks.Length ? "重置" : "追加片段")</VButton></div>
</div>
@code {
    private readonly string[] chunks = ["流式", "回答", "已完成。"];
    private string text = "";
    private int index;
    private void Next()
    {
        if (index == chunks.Length) { index = 0; text = ""; }
        else text += chunks[index++];
    }
}
```

## 异步数据流

生成途中可重新生成或清空。模拟中断后可重试。 [查看 StreamRemote.razor](../../samples/Vela.Docs/Blocks/StreamRemote.razor)

```razor
<div class="stack">
    <VStreamingText Stream="@source" Markdown OnCompleted="Complete"
                    OnError="Fail" />
    <div class="wrap">
        <VButton OnClick="() => Start(false)">生成回答</VButton>
        <VButton Variant="VVariant.Outline" OnClick="() => Start(true)">模拟中断</VButton>
        <VButton Variant="VVariant.Ghost" OnClick="Clear">清空</VButton>
    </div>
    <span role="status">@status</span>
</div>
@code {
    private IAsyncEnumerable<string>? source;
    private string status = "";
    private void Complete(string text) => status = $"共 {text.Length} 个字符";
    private void Fail(Exception ex) => status = "可重新生成";
    private void Start(bool fail) { status = "生成中"; source = Read(fail); }
    private void Clear() { status = ""; source = null; }

    private static async IAsyncEnumerable<string> Read(bool fail,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellation = default)
    {
        foreach (var chunk in new[] { "推荐使用 ", "**VChat**", " 组合消息", "和输入框。" })
        {
            await Task.Delay(220, cancellation);
            yield return chunk;
            if (fail) throw new IOException();
        }
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Text` | `string` | 空字符串 | 宿主维护的完整文本。 |
| `Streaming` | `bool` | false | 受控模式下显示光标并设置 aria-busy。 |
| `Markdown` | `bool` | false | 使用 VMarkdown 渲染，否则按纯文本保留换行。 |
| `WrapCode` | `bool` | false | 允许 Markdown 中的代码块自动折行。 |
| `Stream` | `IAsyncEnumerable<string>?` | 空 | 非空时按片段追加，优先于 Text 和 Streaming。 |
| `OnCompleted` | `EventCallback<string>` | 空 | 当前流自然结束时接收全文。 |
| `OnError` | `EventCallback<Exception>` | 空 | 接收流异常，取消或替换不会触发。 |
| `ErrorText` | `string?` | 跟随语言（回答中断，请重试。） | 中断时展示给用户的提示。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可显示 Text。Stream 仅在交互渲染后开始读取。

受控模式下更新 Text 全文和 Streaming。异步模式下把流实例保存到字段，每次请求创建新实例，避免重新渲染时反复创建。切换实例、置空或卸载会取消旧流，忽略迟到结果。提供器需支持取消令牌。首片段立即显示，后续按约 40 毫秒间隔合并更新，结束时刷新尾段。错误保留已有内容。使用外层状态区播报完成情况。
