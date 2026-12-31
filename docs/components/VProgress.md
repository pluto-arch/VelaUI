<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VProgress · 进度条

显示任务进度，或在进度未知时显示等待状态。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VProgress) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 分步导入

点击继续推进进度，到达终点后可重新开始。 [查看 ProgressBasic.razor](../../samples/Vela.Docs/Blocks/ProgressBasic.razor)

```razor
<div class="stack">
    <div class="between"><strong>导入文件</strong><span>@done / 8</span></div>
    <VProgress Label="导入文件" Value="@done" Max="8" />
    <div><VButton Size="VSize.Small" Variant="VVariant.Outline" OnClick="() => done = (done + 1) % 9">@(done == 8 ? "重新开始" : "继续导入")</VButton></div>
</div>
@code { int done = 5; }
```

## 等待响应

此时尚未获取任务总量。 [查看 ProgressBusy.razor](../../samples/Vela.Docs/Blocks/ProgressBusy.razor)

```razor
<div class="stack">正在连接…<VProgress Label="正在连接" /></div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Value` | `int?` | 空 | 当前完成量。 |
| `Max` | `int` | 100 | 总工作量，至少为 1。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

使用原生 progress。省略 Value 表示不确定进度，已知值限制在零与最大值之间，数字说明可放在外部。
