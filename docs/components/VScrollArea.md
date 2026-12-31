<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VScrollArea · 滚动区域

在有限空间中浏览较长的内容。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VScrollArea) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 版本记录

聚焦区域后向下滚动。 [查看 ScrollAreaBasic.razor](../../samples/Vela.Docs/Blocks/ScrollAreaBasic.razor)

```razor
<VScrollArea Label="版本记录" MaxHeight="128">
    <div class="stack">
        @foreach (var item in new[] { "新增工作区", "邀请成员", "关联仓库", "开启预览", "发布文档", "归档项目" })
        {
            <div>@item</div>
        }
    </div>
</VScrollArea>
```

## 横向浏览

使用触控板或左右方向键查看完整路径。 [查看 ScrollAreaHorizontal.razor](../../samples/Vela.Docs/Blocks/ScrollAreaHorizontal.razor)

```razor
<VScrollArea Label="文件路径">
    <code style="white-space:nowrap">workspace / vela / samples / Vela.Docs / Blocks / ScrollAreaHorizontal.razor</code>
</VScrollArea>
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 为辅助技术提供可访问名称。 |
| `MaxHeight` | `int` | 240 | 最大高度，单位为像素。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

通过 Tab 聚焦后可用方向键滚动。默认限制高度，横向内容由子元素设置宽度。保留原生滚动与触摸手势。
