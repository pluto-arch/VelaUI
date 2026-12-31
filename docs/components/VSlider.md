<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSlider · 滑块

用原生范围控件调整整数设置。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSlider) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 调节不透明度

拖动或按方向键试试 5% 的步长。 [查看 SliderBasic.razor](../../samples/Vela.Docs/Blocks/SliderBasic.razor)

```razor
<VField Label="@($"不透明度 · {opacity}%")">
    <VSlider @bind-Value="opacity" Step="5" />
</VField>
@code { int opacity = 65; }
```

## 缩放范围

将缩放限制为 50% 至 200%。 [查看 SliderRange.razor](../../samples/Vela.Docs/Blocks/SliderRange.razor)

```razor
<VField Label="@($"画布缩放 · {zoom}%")">
    <VSlider Min="50" Max="200" Step="10" Size="VSize.Large" @bind-Value="zoom" />
</VField>
@code { int zoom = 100; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Value` | `int` | 0 | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<int>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<int>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Min` | `int` | 0 | 最小值。 |
| `Max` | `int` | 100 | 最大值。 |
| `Step` | `int` | 1 | 正整数步长。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

绑定值应与最小值和步长对齐。方向键改变一档，Home 和 End 到达边界。应用负责初始化范围内的值。
