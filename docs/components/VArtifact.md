<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VArtifact · 生成成果

在同一面板中查看生成成果、切换源码并复制原文。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VArtifact) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## Markdown 草稿

在预览与源码之间切换，复制 Markdown。 [查看 ArtifactBasic.razor](../../samples/Vela.Docs/Blocks/ArtifactBasic.razor)

```razor
<VArtifact Title="迭代小结.md" Source="@content" />
@code {
    private const string content = "# 迭代小结\n\n本周完成 **8** 个任务。\n\n- 修复搜索框焦点\n- 新增暗色主题";
}
```

## 自定义图表

用已知格式的 CSV 示例生成图表。 [查看 ArtifactCustom.razor](../../samples/Vela.Docs/Blocks/ArtifactCustom.razor)

```razor
<VArtifact Title="构建统计.csv" Source="@csv" Language="csv" @bind-View="view">
    <Preview>
        <VChart Title="构建次数" Items="@Parse(context)" />
    </Preview>
    <Actions><VBadge>@(view == "preview" ? "图表" : "文本")</VBadge></Actions>
</VArtifact>
@code {
    private string view = "preview";
    private const string csv = "主分支,12\n预览分支,7";
    private static VDataPoint[] Parse(string data) => data.Split('\n').Select(line =>
    {
        var cells = line.Split(',');
        return new VDataPoint(cells[0], int.Parse(cells[1]));
    }).ToArray();
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 成果标题和选项卡名称。 |
| `Source` | `string` | 必填 | 源码与预览共享的原文。 |
| `Language` | `string` | markdown | 文档格式或代码语言。 |
| `View` | `string?` | preview | 可选 preview、source。省略时内部管理。 |
| `ViewChanged` | `EventCallback<string>` | 空 | 配合 @bind-View 控制页面。 |
| `Preview` | `RenderFragment<string>?` | 空 | 接收 Source 作为模板上下文。 |
| `Actions` | `RenderFragment?` | 空 | 标题旁的操作或标记。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

使用 VTabs 的左右方向键、Home 和 End。markdown 和 md 由 VMarkdown 渲染，其他格式默认按纯文本显示。自定义预览只使用可信模板。两块内容都会渲染，隐藏的源码仍可访问，请勿传入敏感数据。
