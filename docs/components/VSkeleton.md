<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSkeleton · 骨架屏

在加载期间为内容保留空间。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSkeleton) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 成员占位

预留头像和两行文字的高度。 [查看 SkeletonBasic.razor](../../samples/Vela.Docs/Blocks/SkeletonBasic.razor)

```razor
<div class="person" aria-busy="true">
    <VSkeleton Round Width="40px" Height="40px" />
    <div class="stack" style="flex:1;gap:8px">
        <VSkeleton Width="45%" />
        <VSkeleton Width="80%" Height="10px" />
    </div>
</div>
```

## 替换真实内容

切换模拟的加载状态。 [查看 SkeletonSwap.razor](../../samples/Vela.Docs/Blocks/SkeletonSwap.razor)

```razor
<div class="stack">
    @if (busy) { <VSkeleton Height="70px" /> }
    else { <VItem Title="工作区就绪" Description="已同步文件" /> }
    <VToggle @bind-Pressed="busy">模拟加载</VToggle>
</div>
@code { bool busy = true; }
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Width` | `string` | 100% | 占位宽度。 |
| `Height` | `string` | 1em | 占位高度。 |
| `Round` | `bool` | false | 使用圆形边角。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

宽高使用可信的 CSS 长度，父级使用 aria-busy 或文字说明标识等待状态。骨架本身为装饰。
