<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VCard · 卡片

将一组相关信息和操作放在同一个有边界的容器中。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VCard) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 信息卡片

内容继承当前容器的主题和间距。 [查看 CardBasic.razor](../../samples/Vela.Docs/Blocks/CardBasic.razor)

```razor
<VCard>
    <strong>Vela Studio · 设计系统</strong>
    <p>在同一张色板上检查日间与夜间的文字对比度。</p>
</VCard>
```

## 设置卡片

插入标题与开关，让设置和说明保持在一起。 [查看 CardSample.razor](../../samples/Vela.Docs/Blocks/CardSample.razor)

```razor
<VCard Class="stack">
    <h2>项目设置</h2>
    <label class="between">允许成员编辑 <VSwitch @bind-Value="enabled" /></label>
</VCard>

@code {
    private bool enabled = true;
}
```

## 局部主题预设

在不同容器应用 VTheme.Harbor 和 VTheme.Iris，通过 with 覆盖高度和字号。 [查看 ThemeScope.razor](../../samples/Vela.Docs/Blocks/ThemeScope.razor)

```razor
<div class="stack">
    <VCard data-vela-theme="light" style="@VTheme.Harbor.Style">
        <VButton OnClick="() => count++">港湾 · @count</VButton>
    </VCard>
    <VCard data-vela-theme="dark" style="@iris.Style">
        <VButton OnClick="() => count++">鸢尾 · @count</VButton>
    </VCard>
</div>
@code {
    private int count;
    private readonly VTheme iris = VTheme.Iris with { Height = 42, Font = 15 };
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

根元素是 div。使用实际标题标明区域，在卡片内放入独立链接或按钮。卡片本身不进入键盘焦点顺序。
