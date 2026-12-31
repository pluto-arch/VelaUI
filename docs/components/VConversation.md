<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VConversation · 历史会话

按分组浏览、搜索和重命名会话，使用稳定的标识切换上下文。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VConversation) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 分组和搜索

搜索“计划”并选择结果，清空搜索后仍保留选择。 [查看 ConversationBasic.razor](../../samples/Vela.Docs/Blocks/ConversationBasic.razor)

```razor
<div class="stack">
    <VConversation Items="@items" @bind-Value="selected" />
    <span role="status">当前会话 · @items.Single(x => x.Id == selected).Title</span>
</div>
@code {
    private string selected = "week";
    private readonly VConversationItem[] items = [
        new("week", "生成项目周报", "今天"), new("mail", "起草邀请邮件", "今天"),
        new("plan", "整理迭代计划", "昨天")
    ];
}
```

## 创建和重命名

新建会话，再点铅笔按钮编辑标题。 [查看 ConversationEdit.razor](../../samples/Vela.Docs/Blocks/ConversationEdit.razor)

```razor
<VConversation Items="@items" @bind-Value="selected" OnCreate="Create" OnRename="Rename" />
@code {
    private string selected = "report";
    private readonly List<VConversationItem> items = [new("report", "每周总结")];
    private void Create()
    {
        selected = Guid.NewGuid().ToString("N");
        items.Insert(0, new(selected, "新会话"));
    }
    private void Rename(VConversationItem item) => items[items.FindIndex(x => x.Id == item.Id)] = item;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VConversationItem>` | 必填 | VConversationItem(Id, Title, Group)，分组名可省略，Id 唯一非空。 |
| `Value` | `string?` | 空 | 当前条目的 Id，使用 @bind-Value 绑定。 |
| `ValueChanged` | `EventCallback<string>` | 空 | 选择后回传 Id，父级负责保存选中状态。 |
| `OnCreate` | `EventCallback` | 空 | 绑定后显示新建按钮。 |
| `OnRename` | `EventCallback<VConversationItem>` | 空 | 绑定后显示重命名按钮，保存时接收修改后的副本。 |
| `Searchable` | `bool` | true | 显示本地搜索框。 |
| `Label` | `string?` | 跟随语言（历史会话） | 导航区名称。 |
| `SearchLabel` | `string?` | 跟随语言（搜索会话） | 搜索框名称。 |
| `CreateText` | `string?` | 跟随语言（新建会话） | 新建按钮文字。 |
| `EmptyText` | `string?` | 跟随语言（暂无匹配会话） | 没有结果时的提示。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

按 Group 首次出现顺序分组，按标题过滤，搜索不改变选中项。Tab 聚焦列表按钮，Enter 选择。编辑时按 Esc 取消，点击保存回传新记录。新建和重命名均由宿主更新 Items。切换时宿主应取消旧请求并隔离草稿。
