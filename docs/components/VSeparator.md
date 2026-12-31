<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSeparator · 分隔线

在相邻内容间建立清晰的视觉边界。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSeparator) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 划分内容

两段信息之间保留留白。 [查看 SeparatorBasic.razor](../../samples/Vela.Docs/Blocks/SeparatorBasic.razor)

```razor
<div class="stack">
    <strong>工作区</strong>
    <VSeparator Semantic />
    <span class="muted">仅项目成员可查看</span>
</div>
```

## 行内分隔

在弹性布局中分隔统计数据。 [查看 SeparatorVertical.razor](../../samples/Vela.Docs/Blocks/SeparatorVertical.razor)

```razor
<div class="wrap">12 个项目 <VSeparator Vertical /> 3 位成员 <VSeparator Vertical /> Pro</div>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Vertical` | `bool` | false | 改为纵向排列。 |
| `Semantic` | `bool` | false | 使用 separator 角色。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

默认是装饰线。需要读屏软件提示分段时设 Semantic。竖线会随父容器拉伸，行内使用时可指定高度。
