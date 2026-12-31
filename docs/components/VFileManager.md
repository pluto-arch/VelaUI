<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VFileManager · 文件管理器

展示目录层次、面包屑、文件搜索、选择和自定义操作。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VFileManager) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 浏览与搜索

进入设计资料，搜索 pdf 并打开文件。 [查看 FilesBasic.razor](../../samples/Vela.Docs/Blocks/FilesBasic.razor)

```razor
<VFileManager Items="files" OnOpen="file => preview = file.Name" />
@if (preview is not null) { <p role="status">正在预览 · @preview</p> }

@code {
    private string? preview;
    private readonly VFileEntry[] files = [
        new("design", "设计资料", IsFolder:true), new("guide", "使用指南.md", Detail:"9 KB"),
        new("spec", "规范.pdf", "design", Detail:"240 KB"), new("logo", "标志.svg", "design", Detail:"3 KB")
    ];
}
```

## 选择与归档

进入共享目录，新建文档并勾选。返回根目录，检查跨目录选择。 [查看 FilesManage.razor](../../samples/Vela.Docs/Blocks/FilesManage.razor)

```razor
<VFileManager Items="files" @bind-FolderId="folder" @bind-SelectedIds="selected">
    <Toolbar Context="parent">
        <VButton Size="VSize.Small" OnClick="() => Add(parent)">新建文档</VButton>
    </Toolbar>
    <Actions Context="entry">
        @if (!entry.IsFolder)
        {
            <VButton Variant="VVariant.Ghost" Size="VSize.Small" aria-label="@($"归档 {entry.Name}")"
                     OnClick="() => Archive(entry)">归档</VButton>
        }
    </Actions>
</VFileManager>
<p>已选 @selected.Length 项</p>

@code {
    private readonly List<VFileEntry> files = [new("team","共享目录",IsFolder:true),new("draft","草稿.md")];
    private string? folder;
    private string[] selected = [];
    private int serial;
    private void Add(string? parent) => files.Add(new(Guid.NewGuid().ToString(), $"文档 {++serial}.md", parent));
    private void Archive(VFileEntry entry)
    {
        files.Remove(entry);
        selected = selected.Where(id => id != entry.Id).ToArray();
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VFileEntry>` | 必填 | 文件及文件夹元数据。 |
| `Label` | `string?` | 跟随语言 | 未提供 VField 标签时的可访问名称。 |
| `FolderId` | `string?` | 根目录 | 使用 @bind-FolderId 记录当前目录。 |
| `FolderIdChanged` | `EventCallback<string?>` | 空 | 目录切换时通知宿主。 |
| `SelectedIds` | `string[]?` | 空 | 绑定空数组启用跨目录选择。 |
| `SelectedIdsChanged` | `EventCallback<string[]>` | 空 | 选择变更。 |
| `OnOpen` | `EventCallback<VFileEntry>` | 空 | 打开文件时触发。未设置时仅允许打开文件夹。 |
| `Toolbar` | `RenderFragment<string?>?` | 空 | 接收当前目录键。 |
| `Actions` | `RenderFragment<VFileEntry>?` | 空 | 每一行的操作区。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

示例需要交互式渲染。静态 SSR 可展示初始状态。

传入扁平 VFileEntry(Id, Name, ParentId, IsFolder, Detail) 列表，根目录的 ParentId 为 null。父项必须是存在的文件夹，不允许循环。组件只展示元数据。由宿主处理上传、打开、重命名和归档，删除节点后同步清理已选键。
