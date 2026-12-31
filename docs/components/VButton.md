<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VButton · 按钮

触发操作、提交表单，或在异步任务执行期间阻止重复点击。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VButton) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 基础操作

点击加入清单，再清空计数。 [查看 ButtonBasic.razor](../../samples/Vela.Docs/Blocks/ButtonBasic.razor)

```razor
<div class="wrap">
    <VButton OnClick="() => count++">加入清单 (@count)</VButton>
    <VButton Variant="VVariant.Outline" Disabled="@(count == 0)" OnClick="() => count = 0">清空</VButton>
</div>

@code {
    private int count;
}
```

## 外观与禁用

比较五种外观与禁用状态。删除按钮仅演示外观。 [查看 Buttons.razor](../../samples/Vela.Docs/Blocks/Buttons.razor)

```razor
<div class="wrap">
    <VButton OnClick="() => Pick(VVariant.Primary)">主要按钮</VButton>
    <VButton Variant="VVariant.Secondary" OnClick="() => Pick(VVariant.Secondary)">次要按钮</VButton>
    <VButton Variant="VVariant.Outline" OnClick="() => Pick(VVariant.Outline)">描边按钮</VButton>
    <VButton Variant="VVariant.Ghost" OnClick="() => Pick(VVariant.Ghost)">幽灵按钮</VButton>
    <VButton Variant="VVariant.Danger" OnClick="() => Pick(VVariant.Danger)">
        <svg width="15" height="15" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" fill="none" aria-hidden="true">
            <path d="M3 6h18M9 6V3h6v3M6 6l1 15h10l1-15M10 10v7m4-7v7"/>
        </svg>
        删除
    </VButton>
    <VButton Disabled>已禁用</VButton>
</div>
@if (selected is not null)
{
    <small role="status">已预览 @selected 样式</small>
}

@code {
    private VVariant? selected;
    private void Pick(VVariant variant) => selected = variant;
}
```

## 图标与文字

将 SVG 直接放在文字前后，按钮会将两者一起居中。省略图标宽高可跟随字号缩放。纯图标按钮请设置 aria-label。 [查看 ButtonIcons.razor](../../samples/Vela.Docs/Blocks/ButtonIcons.razor)

```razor
<div class="wrap">
    <VButton Variant="VVariant.Outline" Disabled="@(zoom <= 50)" OnClick="() => zoom -= 10">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
            <path d="M5 12h14" />
        </svg>
        缩小
    </VButton>
    <VButton Variant="VVariant.Outline" Disabled="@(zoom >= 200)" OnClick="() => zoom += 10">
        放大
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
            <path d="M5 12h14M12 5v14" />
        </svg>
    </VButton>
    <VButton Variant="VVariant.Outline" aria-label="重置缩放" OnClick="() => zoom = 100">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">
            <path d="M3 10a9 9 0 1 1 2 8M3 4v6h6" />
        </svg>
    </VButton>
    <output>@zoom%</output>
</div>

@code { private int zoom = 100; }
```

## 尺寸与加载

选择尺寸，再触发加载。等待期间按钮保留原有宽度。 [查看 Sizes.razor](../../samples/Vela.Docs/Blocks/Sizes.razor)

```razor
<div class="stack">
    <div class="wrap">
        @foreach (var size in Enum.GetValues<VSize>())
        {
            <VButton Size="@size" Variant="@(size == chosen ? VVariant.Primary : VVariant.Outline)"
                     aria-pressed="@(size == chosen ? "true" : "false")" OnClick="() => chosen = size">
                @(size switch { VSize.Small => "小号", VSize.Medium => "默认", _ => "大号" })
            </VButton>
        }
    </div>
    <VButton Size="@chosen" Variant="VVariant.Secondary" OnClick="Load" Loading="loading">
        试试加载状态
    </VButton>
</div>

@code {
    private VSize chosen = VSize.Medium;
    private bool loading;

    private async Task Load()
    {
        loading = true;
        await Task.Delay(1200);
        loading = false;
    }
}
```

## 局部覆盖

在局部容器设置 --vela-button-radius 和 --vela-primary，其他按钮仍继承全局主题。 [查看 ButtonTheme.razor](../../samples/Vela.Docs/Blocks/ButtonTheme.razor)

```razor
<div class="stack">
    <div class="wrap" style="--vela-button-radius:999px;--vela-primary:var(--vela-accent)">
        <VButton OnClick="() => count++">收藏 · @count</VButton>
        <VButton Variant="VVariant.Outline" OnClick="() => count = 0">清空</VButton>
    </div>
    <div><VButton Variant="VVariant.Outline">默认圆角</VButton></div>
</div>

@code { private int count; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `OnClick` | `EventCallback<MouseEventArgs>` | 空 | 接收点击事件，禁用或加载时不调用。 |
| `Type` | `VButtonType` | Button | Button、Submit 或 Reset，对应原生按钮类型。 |
| `Variant` | `VVariant` | Primary | Primary、Secondary、Outline、Ghost 或 Danger。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `Disabled` | `bool` | false | 禁止点击并移出 Tab 顺序。 |
| `Loading` | `bool` | false | 显示旋转指示器，设置 aria-busy 并禁用按钮。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

聚焦后按 Enter 或空格触发。表单内默认不提交，提交按钮请明确指定 Submit。异步回调中仍需防重入，并在 finally 中结束加载。
