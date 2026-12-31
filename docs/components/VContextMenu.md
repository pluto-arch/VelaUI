<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VContextMenu · 右键菜单

为指定对象提供就地操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VContextMenu) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 文件操作

在文件名上点右键，或者用键盘打开菜单。 [查看 ContextMenuBasic.razor](../../samples/Vela.Docs/Blocks/ContextMenuBasic.razor)

```razor
<VContextMenu Label="文件操作" Items="@items" OnSelect="v => result = v">
    README.md
</VContextMenu>
<small role="status">@result</small>
@code {
    string? result;
    VMenuItem[] items = [new("复制路径", "复制路径"), new("下载", "下载")];
}
```

## 权限与状态

重命名不可用，键盘会直接跳到查看。 [查看 ContextMenuDisabled.razor](../../samples/Vela.Docs/Blocks/ContextMenuDisabled.razor)

```razor
<VContextMenu Label="归档操作" Items="@items" OnSelect="v => status = v">
    已归档项目
</VContextMenu>
<span>@status</span>
@code {
    string? status;
    VMenuItem[] items = [new("rename", "重命名", true), new("已查看", "查看")];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 提供可访问名称。 |
| `Items` | `IReadOnlyList<VMenuItem>` | 必填 | 菜单项，值须唯一。 |
| `OnSelect` | `EventCallback<string>` | 空 | 选择可用项后触发。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。静态 SSR 可呈现初始内容。

仅拦截触发按钮的右键。也支持 Shift+F10、普通点击或触屏轻触。使用方向键选择，Esc 关闭。ChildContent 放非交互内容。
