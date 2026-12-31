<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VHoverCard · 悬停卡片

悬停或聚焦触发元素时显示丰富的只读预览。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VHoverCard) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 工作区预览

鼠标停留或用 Tab 聚焦链接。 [查看 HoverCardBasic.razor](../../samples/Vela.Docs/Blocks/HoverCardBasic.razor)

```razor
<VHoverCard>
    <Trigger><a href="components">Vela 团队 ↗</a></Trigger>
    <ChildContent>
        <VItem Title="Vela 团队" Description="维护 Blazor 组件与设计系统">
            <Media><VAvatar Name="Vela" /></Media>
        </VItem>
    </ChildContent>
</VHoverCard>
```

## 即时预览

无需等待，在链接上方查看补充说明。 [查看 HoverCardTop.razor](../../samples/Vela.Docs/Blocks/HoverCardTop.razor)

```razor
<VHoverCard Delay="0" Placement="VPlacement.Top">
    <Trigger><a href="design">主题文档 ↗</a></Trigger>
    <ChildContent><strong>设计变量</strong><div>颜色、间距与圆角均可局部覆盖。</div></ChildContent>
</VHoverCard>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Trigger` | `RenderFragment?` | 必填 | 单个可聚焦元素。 |
| `Delay` | `int` | 250 | 鼠标悬停等待毫秒数。 |
| `Placement` | `VPlacement` | Bottom | 可选 Top 或 Bottom。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。使用 Popover API，键盘聚焦无需等待。

Trigger 只放一个可聚焦元素，内容中不要放交互控件。Esc 可关闭。触屏上应提供通往完整信息的链接。
