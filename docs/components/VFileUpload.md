<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VFileUpload · 文件上传

选择文件，显示图片缩略图和上传进度，支持取消、重试与移除。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VFileUpload) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 图片预览与进度

最多 3 张，每张 1 MiB。示例仅读取，不保存。 [查看 UploadBasic.razor](../../samples/Vela.Docs/Blocks/UploadBasic.razor)

```razor
<VFileUpload Label="选择图片" Accept="image/png,image/jpeg,image/webp" PreviewImages
             MaxFiles="3" MaxBytes="1048576" Upload="Read" />
@code {
    private static async Task Read(VUploadRequest request)
    {
        var buffer = new byte[16384];
        long total = 0;
        int count;
        while ((count = await request.Content.ReadAsync(buffer, request.CancellationToken)) > 0)
        {
            total += count;
            request.Progress.Report((int)(100 * total / Math.Max(1, request.Size)));
        }
    }
}
```

## 取消和重试

选择小于 64 KiB 的文件。首次完整上传模拟失败，重试可成功。 [查看 UploadRetry.razor](../../samples/Vela.Docs/Blocks/UploadRetry.razor)

```razor
<VFileUpload MaxBytes="65536" Upload="Upload" OnRemove="id => attempts.Remove(id)" />
@code {
    private readonly HashSet<string> attempts = [];
    private async Task Upload(VUploadRequest request)
    {
        await request.Content.CopyToAsync(Stream.Null, request.CancellationToken);
        for (var i = 1; i <= 4; i++)
        {
            request.Progress.Report(i * 25);
            await Task.Delay(240, request.CancellationToken);
        }
        if (attempts.Add(request.Id)) throw new IOException("模拟中断");
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Upload` | `Func<VUploadRequest, Task>` | 必填 | 异步处理文件流，成功返回标记为完成，抛出异常允许重试。 |
| `Label` | `string?` | 跟随语言（选择文件） | 选择按钮的名称。 |
| `Accept` | `string?` | 空 | 原生 accept 提示。 |
| `MaxFiles` | `int` | 1 | 单批数量上限，超出时整批拒绝。 |
| `MaxBytes` | `long` | 5242880 | 单文件字节上限，超出时该项不进入回调。 |
| `PreviewImages` | `bool` | false | 尝试为 PNG、JPEG 和 WebP 生成最长边 96 像素的缩略图。 |
| `Disabled` | `bool` | false | 禁用操作。 |
| `BusyChanged` | `EventCallback<bool>` | 空 | 通知宿主批次开始和结束。 |
| `OnRemove` | `EventCallback<string>` | 空 | 移除或替换时回传旧条目 Id。 |
| `OnError` | `EventCallback<Exception>` | 空 | 流打开或回调失败时通知宿主。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互模式。底层使用 Blazor InputFile，示例由文档站在内存中读取文件，请仅选择测试文件。

Tab 聚焦后用键盘打开文件选择器。每次选择替换上一批，按顺序调用 Upload。VUploadRequest 提供 Id、Name、Size、ContentType、Content、Progress 和 CancellationToken。流仅在回调中有效，请等待写入完成并传递取消令牌，用 Progress.Report 报告 0 至 100。取消当前文件后继续下一项。Accept 和文件元数据仅用于提示，服务端仍需校验内容、限制实际读取量并自行生成存储名。移除列表项不会自动删除服务器文件。
