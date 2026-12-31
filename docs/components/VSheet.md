<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSheet · 侧滑面板

从侧边打开详细信息或设置。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSheet) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 调整偏好

关闭后再次打开，切换状态保存在父组件。 [查看 SheetBasic.razor](../../samples/Vela.Docs/Blocks/SheetBasic.razor)

```razor
<VButton Variant="VVariant.Outline" OnClick="() => open = true">编辑偏好</VButton>
<VSheet Title="阅读设置" @bind-Open="open">
    <div class="stack">
        <label class="between">紧凑布局 <VSwitch @bind-Value="compact" /></label>
        <VButton OnClick="() => open = false">完成设置</VButton>
    </div>
</VSheet>
@code { bool open, compact; }
```

## 查看工作区

打开后按 Esc，焦点返回原按钮。 [查看 SheetDetails.razor](../../samples/Vela.Docs/Blocks/SheetDetails.razor)

```razor
<VButton OnClick="() => open = true">工作区信息</VButton>
<VSheet Start Title="团队" @bind-Open="open">
    <VItem Title="Vela" Description="3 位成员 · 12 个项目" />
</VSheet>
@code { bool open; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 标题，同时为对话框命名。 |
| `Open` | `bool` | false | 控制模态显示。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `Busy` | `bool` | false | 阻止关闭，操作期间还需禁用自己的提交按钮。 |
| `CloseLabel` | `string?` | 跟随语言（关闭） | 关闭按钮的可访问名称。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Start` | `bool` | false | 从行首一侧打开。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。复用 VDialog 和原生模态焦点管理，关闭后卸载内容并将焦点还给触发按钮。

通过 @bind-Open 控制，按 Esc 或关闭按钮收起。状态放在父组件以便重新打开时保留。使用 Start 选择逻辑起始侧。
