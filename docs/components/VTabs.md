<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTabs · 选项卡

在同一页面的关联视图间切换，保留各面板内的输入与组件状态。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTabs) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 项目视图

点击标签，或聚焦后按左右方向键切换。 [查看 TabsBasic.razor](../../samples/Vela.Docs/Blocks/TabsBasic.razor)

```razor
<VTabs Label="项目视图" Items="views" Context="tab">
    @if (tab.Value == "overview")
    {
        <span>已完成 8 项任务，还有 2 项待处理。</span>
    }
    else
    {
        <span>Miles Reed 补充了东码头的靠泊说明。</span>
    }
</VTabs>

@code {
    private readonly VTab[] views = [new("overview", "概览"), new("activity", "动态")];
}
```

## 绑定选中项

切换到常规并编辑名称，再查看成员。账单选项已禁用。 [查看 TabsBound.razor](../../samples/Vela.Docs/Blocks/TabsBound.razor)

```razor
<div class="stack">
    <VTabs Label="工作区设置" Items="options" @bind-Value="selected" Context="tab">
        @switch (tab.Value)
        {
            case "general":
                <VField Label="工作区名称">
                    <VTextInput @bind-Value="name" />
                </VField>
                break;
            case "members":
                <span>@name 目前有 3 名成员。</span>
                break;
        }
    </VTabs>
    <VButton Variant="VVariant.Outline" OnClick="Reset">返回常规设置</VButton>
</div>

@code {
    private readonly VTab[] options = [
        new("general", "常规"), new("billing", "账单", Disabled: true), new("members", "成员")
    ];
    private string selected = "members";
    private string? name = "Vela";
    private void Reset() => selected = "general";
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 选项组的可访问名称。 |
| `Items` | `IReadOnlyList<VTab>` | 必填 | 使用 new VTab(Value, Label, Disabled)。值须非空且唯一，标签须非空，Disabled 默认 false。 |
| `Value` | `string?` | 首个可用项 | 省略时由组件管理。值无效或被禁用时显示首个可用面板，全部禁用时无活动面板。 |
| `ValueChanged` | `EventCallback<string>` | 空 | 与 Value 配合使用，推荐 @bind-Value。程序设置值不会触发此回调。 |
| `ChildContent` | `RenderFragment<VTab>` | 必填 | 每个面板的模板，使用 Context 命名当前项。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

切换需要交互式渲染。静态 SSR 仅展示初始面板。方向键导航按需加载 tabs.js。

Tab 进入活动选项。左右方向键循环切换并跳过禁用项，Home 和 End 跳到首尾。所有面板都渲染，隐藏不等于卸载。不要用它隐藏未授权数据。
