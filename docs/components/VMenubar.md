<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VMenubar · 菜单栏

将多组下拉命令组合为一行工具栏。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VMenubar) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 编辑器菜单

聚焦文件后按右键，再按下键。 [查看 MenubarBasic.razor](../../samples/Vela.Docs/Blocks/MenubarBasic.razor)

```razor
<VMenubar Label="编辑器" Menus="@menus" OnSelect="v => command = v" />
<small>命令 · @command</small>
@code {
    string command = "无";
    VMenu[] menus = [
        new("文件", [new("new", "新建"), new("save", "保存")]),
        new("编辑", [new("copy", "复制"), new("paste", "粘贴", true)])
    ];
}
```

## 危险命令

危险操作单独标色，示例仅显示选择结果。 [查看 MenubarDanger.razor](../../samples/Vela.Docs/Blocks/MenubarDanger.razor)

```razor
<VMenubar Label="项目操作" Menus="@menus" OnSelect="v => result = v" />
<span>@result</span>
@code {
    string? result;
    VMenu[] menus = [new("项目", [new("重命名", "重命名"), new("移除", "移除", Danger: true)])];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 提供可访问名称。 |
| `Menus` | `IReadOnlyList<VMenu>` | 必填 | 每组为 VMenu(Label, Items)，Items 使用 VMenuItem。 |
| `OnSelect` | `EventCallback<string>` | 空 | 接收所选命令值。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。静态 SSR 可呈现初始内容。

采用工具栏与菜单按钮语义。左右方向键切换菜单按钮，上下键打开菜单，Esc 返回按钮。所有组使用唯一命令值。
