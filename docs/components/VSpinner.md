<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSpinner · 加载指示

以小型旋转图标表示局部任务正在进行。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSpinner) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 行内等待

让可见文字充当状态消息。 [查看 SpinnerBasic.razor](../../samples/Vela.Docs/Blocks/SpinnerBasic.razor)

```razor
<div class="wrap" role="status"><VSpinner Size="VSize.Small" /> 正在同步更改…</div>
```

## 独立状态

三种尺寸使用同一主题色。 [查看 SpinnerSizes.razor](../../samples/Vela.Docs/Blocks/SpinnerSizes.razor)

```razor
<div class="wrap"><VSpinner Size="VSize.Small" Label="同步中" /><VSpinner Label="加载中" /><VSpinner Size="VSize.Large" Label="导入中" /></div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string?` | 空 | 状态名称。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

单独使用时提供 Label。旁边已有文字说明可省略 Label，此时图标对读屏软件隐藏。加载按钮可直接用 VButton.Loading。
