<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAlertDialog · 确认对话框

要求用户确认会产生重要后果的操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAlertDialog) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 移除草稿

模拟操作只改变当前示例状态。按 Esc 可取消。 [查看 AlertDialogBasic.razor](../../samples/Vela.Docs/Blocks/AlertDialogBasic.razor)

```razor
<VButton Variant="VVariant.Outline" OnClick="() => open = true">移除草稿</VButton>
<VAlertDialog @bind-Open="open" Title="移除这份草稿？" Description="未保存的修改将丢失。"
              Danger ConfirmText="移除" OnConfirm="() => removed = true" />
@if (removed) { <span role="status">草稿已移除</span> }
@code { bool open, removed; }
```

## 等待确认完成

点击发布，等待期间不能重复确认。 [查看 AlertDialogAsync.razor](../../samples/Vela.Docs/Blocks/AlertDialogAsync.razor)

```razor
<VButton OnClick="() => open = true">发布预览</VButton>
<VAlertDialog @bind-Open="open" Title="发布预览？" Description="团队成员将看到最新内容。"
              ConfirmText="发布" OnConfirm="Publish" />
@if (published) { <span role="status">已发布</span> }
@code {
    bool open, published;
    async Task Publish()
    {
        await Task.Delay(800);
        published = true;
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 标题，同时为对话框命名。 |
| `Open` | `bool` | false | 控制模态显示。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `Busy` | `bool` | false | 阻止关闭，操作期间还需禁用自己的提交按钮。 |
| `CloseLabel` | `string?` | 跟随语言（关闭） | 关闭按钮的可访问名称。 |
| `Description` | `string` | 必填 | 操作影响说明。 |
| `ConfirmText` | `string?` | 跟随语言（确认） | 确认文字。 |
| `CancelText` | `string?` | 跟随语言（取消） | 取消文字。 |
| `Danger` | `bool` | false | 强调破坏性操作。 |
| `OnConfirm` | `EventCallback` | 空 | 仅在确认时执行。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。复用 VDialog 和原生模态焦点管理，关闭后卸载内容并将焦点还给触发按钮。

使用 @bind-Open。取消、Esc 与关闭按钮均不触发确认。确认回调正常完成后关闭，等待时阻止重复提交。可恢复的表单错误建议使用 VDialog。
