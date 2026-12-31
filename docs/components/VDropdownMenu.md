<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDropdownMenu · 下拉菜单

把与当前对象有关的命令放入菜单。选择后触发回调并关闭。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDropdownMenu) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 项目操作

用方向键移动，注意菜单会跳过暂不可用的移动命令。 [查看 MenuBasic.razor](../../samples/Vela.Docs/Blocks/MenuBasic.razor)

```razor
<div class="between">
    <span role="status">@result</span>
    <VDropdownMenu Label="更多操作" Items="actions" OnSelect="Run" />
</div>

@code {
    private string result = "项目计划.md";
    private readonly VMenuItem[] actions = [
        new("copy", "创建副本"), new("move", "移动到", Disabled: true),
        new("archive", "归档", Danger: true)
    ];
    private void Run(string value) => result = value == "copy" ? "已创建副本" : "已归档";
}
```

## 切换排序

选择名称升序或降序，回调只接收命令值。 [查看 MenuSort.razor](../../samples/Vela.Docs/Blocks/MenuSort.razor)

```razor
<div class="stack">
    <VDropdownMenu Label="排序方式" Items="orders" OnSelect="Reorder"
                   Placement="VPlacement.Top" Variant="VVariant.Secondary" />
    <span>@string.Join(" · ", names)</span>
</div>

@code {
    private readonly VMenuItem[] orders = [new("asc", "名称升序"), new("desc", "名称降序")];
    private string[] names = ["Vela", "Blazor", "Razor"];
    private void Reorder(string order) =>
        names = (order == "asc" ? names.Order() : names.OrderDescending()).ToArray();
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 触发按钮文字，同时为浮层提供可访问名称。 |
| `Items` | `IReadOnlyList<VMenuItem>` | 必填 | 传入 VMenuItem(Value, Label, Disabled, Danger)。Value 唯一，两个布尔参数默认 false。没有可用项时禁用触发按钮。 |
| `OnSelect` | `EventCallback<string>` | 空 | 选中命令后回传 Value。 |
| `Placement` | `VPlacement` | Bottom | 优先在下方显示。可改为 Top，空间不足时自动翻转。 |
| `Variant` | `VVariant` | Outline | 触发按钮外观，取值与 VButton 相同。 |
| `Disabled` | `bool` | false | 禁用触发控件。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

使用浏览器原生 Popover API。交互模式下按需加载 floating.js，负责定位、边缘避让与焦点处理。

使用 Enter、空格或下方向键打开，向上键从末项开始。上下键循环并跳过禁用项，Home 和 End 跳到首尾。按 Esc 取消。危险外观只表达风险，删除等操作应由应用二次确认。
