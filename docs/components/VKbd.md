<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VKbd · 按键提示

在文字或操作旁标注快捷键。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VKbd) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 组合键

用加号描述同时按下的键。 [查看 KbdBasic.razor](../../samples/Vela.Docs/Blocks/KbdBasic.razor)

```razor
<div class="wrap">搜索 <VKbd>Ctrl</VKbd> + <VKbd>K</VKbd></div>
```

## 方向键

为符号补充可访问名称。 [查看 KbdKeys.razor](../../samples/Vela.Docs/Blocks/KbdKeys.razor)

```razor
<div class="wrap"><VKbd aria-label="上移">↑</VKbd><VKbd aria-label="下移">↓</VKbd> 切换选项 <VKbd>Enter</VKbd> 确认</div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

每个键用独立的 kbd 表达。此组件只展示提示，快捷键由宿主处理。
