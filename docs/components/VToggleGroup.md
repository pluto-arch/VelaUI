<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VToggleGroup · 切换组

用一排按钮在几种显示方式之间切换。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VToggleGroup) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 时间窗口

切换统计范围。 [查看 ToggleGroupBasic.razor](../../samples/Vela.Docs/Blocks/ToggleGroupBasic.razor)

```razor
<VToggleGroup Label="统计范围" Options="@periods" @bind-Value="period" />
@code {
    string? period = "week";
    VOption[] periods = [new("day", "日"), new("week", "周"), new("month", "月")];
}
```

## 可取消选择

再次点击已选项取消筛选。 [查看 ToggleGroupClear.razor](../../samples/Vela.Docs/Blocks/ToggleGroupClear.razor)

```razor
<div class="wrap">
    <VToggleGroup Label="按类型筛选" AllowEmpty Options="@kinds" @bind-Value="kind" />
    <small>@(kind ?? "全部")</small>
</div>
@code {
    string? kind = "PDF";
    VOption[] kinds = [new("PDF", "PDF"), new("TXT", "TXT"), new("ZIP", "ZIP", true)];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Options` | `IReadOnlyList<VOption>` | 必填 | VOption(Value, Label, Disabled) 列表，值须唯一。 |
| `Value` | `string?` | 空 | 当前选中值。 |
| `ValueChanged` | `EventCallback<string?>` | 空 | 配合 @bind-Value 使用。 |
| `AllowEmpty` | `bool` | false | 是否能取消当前选择。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `Disabled` | `bool` | false | 禁用交互。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。

绑定一个选项值。再次按当前项默认保留选择，开启 AllowEmpty 后可清空。需要多选时组合多个 VToggle。
