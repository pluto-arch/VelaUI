<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAttachment · 附件

展示文件名称、大小和可选的移除操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAttachment) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 文件信息

显示文件类型和大小。 [查看 AttachmentBasic.razor](../../samples/Vela.Docs/Blocks/AttachmentBasic.razor)

```razor
<VAttachment Name="设计规范.pdf" Info="PDF · 1.8 MB" />
```

## 移除附件

点击删除标记，从待发送内容中移除附件。 [查看 AttachmentRemove.razor](../../samples/Vela.Docs/Blocks/AttachmentRemove.razor)

```razor
@if (attached)
{
    <VAttachment Name="brief.txt" Info="12 KB" OnRemove="() => attached = false" />
}
else
{
    <VButton OnClick="() => attached = true">重新附加</VButton>
}
@code { bool attached = true; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Name` | `string` | 必填 | 文件名。 |
| `Info` | `string?` | 空 | 文件大小、类型或状态。 |
| `Href` | `string?` | 空 | 可选文件地址。 |
| `OnRemove` | `EventCallback` | 空 | 提供回调后显示移除按钮。 |
| `RemoveLabel` | `string?` | 跟随语言（移除） | 移除操作的可访问名称前缀。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

传递可信的文件地址即可提供链接。仅展示附件信息，不读取本地文件。由父级管理文件列表及上传状态。
