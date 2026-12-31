<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VMessageScroller · 消息滚动

在会话底部跟随新增消息，向上阅读时保留浏览位置。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VMessageScroller) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 追加消息

向上滚动再追加消息，点击回到最新恢复跟随。 [查看 MessageScrollerBasic.razor](../../samples/Vela.Docs/Blocks/MessageScrollerBasic.razor)

```razor
<div class="stack">
    <VMessageScroller Label="任务记录" MaxHeight="170">
        @foreach (var i in Enumerable.Range(1, count))
        {
            <VBubble>完成步骤 @i</VBubble>
        }
    </VMessageScroller>
    <VButton Variant="VVariant.Outline" OnClick="() => count++">追加消息</VButton>
</div>
@code { int count = 8; }
```

## 阅读历史

滚动容器可通过键盘聚焦。 [查看 MessageScrollerHistory.razor](../../samples/Vela.Docs/Blocks/MessageScrollerHistory.razor)

```razor
<VMessageScroller Label="团队会话" MaxHeight="180" JumpText="最新消息">
    <VMarker>周一</VMarker>
    <VMessage Author="Wren Porter">新的航线图已经发到工作区了。</VMessage>
    <VMessage Author="我" Outgoing>我来核对沿途的补给点。</VMessage>
    <VMessage Author="Wren Porter">北岸的加油站周一休息，我标了备用点。</VMessage>
</VMessageScroller>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 提供可访问名称。 |
| `MaxHeight` | `int` | 300 | 最大高度，单位为像素。 |
| `JumpText` | `string?` | 跟随语言（回到最新） | 跳转按钮文字。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 支持原生滚动。自动跟随与返回末尾需要交互模式。

内容增长时只在原先靠近底部的情况下跟随。向上滚动后可点击按钮返回末尾。适合追加记录或逐字更新，长历史的分页与虚拟化由宿主负责。
