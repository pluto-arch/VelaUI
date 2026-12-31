<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAccordion · 手风琴

将多条可折叠说明组织为单开或多开分组。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAccordion) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 常见问题

依次展开两项，第一项会自动收起。 [查看 AccordionBasic.razor](../../samples/Vela.Docs/Blocks/AccordionBasic.razor)

```razor
<VAccordion Items="@questions" />
@code {
    VSection[] questions = [
        new("预览页需要加载外部样式吗？", "组件样式随包提供，加载项目里的样式文件即可。"),
        new("如何覆盖主题色？", "在工作区容器上设置 --vela-accent。"),
        new("能使用静态 SSR 吗？", "手风琴由浏览器原生处理。")
    ];
}
```

## 同时查看多项

可同时展开两段说明。 [查看 AccordionMultiple.razor](../../samples/Vela.Docs/Blocks/AccordionMultiple.razor)

```razor
<VAccordion Multiple Items="@details" />
@code {
    VSection[] details = [new("出航前", "核对潮汐表，标出浅滩和备用泊位。"), new("返航后", "记录靠岸时间，把航线交给下一班船员。")];
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VSection>` | 必填 | VSection(Title, Text) 列表。 |
| `Multiple` | `bool` | false | 允许同时展开多项。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

使用原生 details。单开模式通过每组唯一的 name 隔离，Enter 或空格展开。需要复杂内容或双向控制每一项时使用 VDisclosure。
