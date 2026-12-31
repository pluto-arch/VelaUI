<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VMessage · 对话消息

将作者、时间、正文和可选操作组合成一条会话记录。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VMessage) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 团队对话

结合文本气泡、时间和作者头像。 [查看 MessageBasic.razor](../../samples/Vela.Docs/Blocks/MessageBasic.razor)

```razor
<div class="stack">
    <VMessage Author="我" Time="09:40" Outgoing>明早从哪个码头出发？</VMessage>
    <VMessage Author="Caleb Moss" Time="09:42">从东码头出发，七点在灯塔旁集合。</VMessage>
</div>
```

## 回答反馈

在消息下方独立收集反馈。 [查看 MessageAction.razor](../../samples/Vela.Docs/Blocks/MessageAction.razor)

```razor
<VMessage Author="Vela">
    <ChildContent>使用 VField 可以关联标签与错误提示。</ChildContent>
    <Actions><VToggle Size="VSize.Small" @bind-Pressed="helpful">有帮助</VToggle></Actions>
</VMessage>
@code { bool helpful; }
```

## 助手与系统角色

为助手设置头像，在消息下收藏回答。 [查看 MessageRoles.razor](../../samples/Vela.Docs/Blocks/MessageRoles.razor)

```razor
<div class="stack">
    <VMessage Role="VMessageRole.System" Author="系统">已切换到项目文档</VMessage>
    <VMessage Role="VMessageRole.User" Author="我">怎样显示运行进度？</VMessage>
    <VMessage Role="VMessageRole.Assistant" Author="文档助手">
        <Avatar><VAvatar Name="文档助手" Fallback="AI" Size="VSize.Small" /></Avatar>
        <ChildContent><VMarkdown Text="用 **VProgress** 表示进度，未知进度时可用 `VSpinner`。" /></ChildContent>
        <Actions><VToggle Size="VSize.Small" @bind-Pressed="saved">@(saved ? "已收藏" : "收藏")</VToggle></Actions>
    </VMessage>
</div>
@code { private bool saved; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Author` | `string` | 必填 | 作者名。 |
| `Time` | `string?` | 空 | 显示时间。 |
| `Role` | `VMessageRole` | Default | Default 沿用 Outgoing。User 使用发送气泡，Assistant 为宽版正文，System 为居中通知。 |
| `Avatar` | `RenderFragment?` | 空 | 替换作者头像，系统通知默认无头像。 |
| `Outgoing` | `bool` | false | 标记为发送方。 |
| `Actions` | `RenderFragment?` | 空 | 正文后的操作。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

可在正文中嵌入代码、附件或格式化内容。由宿主管理消息顺序、流式更新和播报时机。
