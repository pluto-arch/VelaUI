<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCommand · 命令搜索

在可搜索的列表中查找并执行一条命令。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCommand) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 工作区命令

搜索“项目”，用方向键切换，回车执行。 [查看 CommandBasic.razor](../../samples/Vela.Docs/Blocks/CommandBasic.razor)

```razor
<VCommand Label="工作区命令" Options="@commands" OnSelect="v => result = v" />
<small role="status">上次命令 · @result</small>
@code {
    string result = "无";
    VOption[] commands = [new("create", "新建项目"), new("archive", "归档项目", true),
                          new("open", "打开项目"), new("settings", "打开设置")];
}
```

## 命令面板

选择命令后关闭对话框。 [查看 CommandDialog.razor](../../samples/Vela.Docs/Blocks/CommandDialog.razor)

```razor
<VButton OnClick="() => open = true">切换主题 · @theme</VButton>
<VDialog Title="选择主题" @bind-Open="open">
    <VCommand Label="主题" Options="@themes" Placeholder="查找主题" OnSelect="Choose" />
</VDialog>
@code {
    bool open;
    string theme = "默认";
    VOption[] themes = [new("海洋", "海洋"), new("石墨", "石墨")];
    void Choose(string key) { theme = key; open = false; }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `Options` | `IReadOnlyList<VOption>` | 必填 | VOption(Value, Label, Disabled) 列表，值须唯一。 |
| `Placeholder` | `string?` | 跟随语言（搜索命令…） | 输入提示。 |
| `EmptyText` | `string?` | 跟随语言（没有匹配的命令） | 空状态。 |
| `OnSelect` | `EventCallback<string>` | 空 | 执行时传递命令值。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。

按文字过滤，方向键循环选中可用项，Enter 执行，Esc 清空输入。也可用 Tab 访问每个可用按钮。可放在 VDialog 内。
