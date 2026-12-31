<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDisclosure · 折叠面板

按需展开说明、常见问题或次要设置。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDisclosure) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 常见问题

同名的原生折叠项构成互斥组，展开一项会收起另一项。 [查看 DisclosureBasic.razor](../../samples/Vela.Docs/Blocks/DisclosureBasic.razor)

```razor
<VDisclosure Name="install-faq" Summary="需要安装 Node.js 吗？">
    使用组件库只需要 .NET。浏览器自动化测试才需要 Node.js。
</VDisclosure>
<VDisclosure Name="install-faq" Summary="怎样启用暗色主题？">
    在容器上添加 <code>data-vela-theme="dark"</code>。
</VDisclosure>
```

## 外部控制

标题与外部按钮共享同一个展开状态。 [查看 DisclosureBound.razor](../../samples/Vela.Docs/Blocks/DisclosureBound.razor)

```razor
<div class="stack">
    <VDisclosure Summary="部署详情" @bind-Open="expanded">
        预览环境 · 3 个实例 · 最近一次部署成功
    </VDisclosure>
    <VButton Variant="VVariant.Outline" OnClick="() => expanded = !expanded">
        @(expanded ? "收起详情" : "查看详情")
    </VButton>
</div>

@code {
    private bool expanded = true;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Summary` | `string` | 必填 | 始终可见的标题。 |
| `Name` | `string?` | 空 | 原生互斥组名称，应避免与其他组重名。 |
| `Open` | `bool` | false | 不绑定时设置初始展开状态，绑定时反映父组件的状态。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

原生 details 和 summary 支持静态 SSR。通过父组件绑定展开状态时需要交互模式。

聚焦标题后按 Enter 或空格切换。静态页面可给多个面板相同的 Name 组成互斥组。绑定 Open 时由父组件负责状态，不可同时设置 Name。
