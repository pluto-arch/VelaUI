<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VAvatar · 头像

显示用户图片，缺少图片时以姓名或缩写占位。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VAvatar) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 成员头像

默认显示名字的首字母。用 Fallback 指定姓名缩写，例如 JE 和 RW。 [查看 AvatarBasic.razor](../../samples/Vela.Docs/Blocks/AvatarBasic.razor)

```razor
<div class="wrap">
    <VAvatar Name="Iris Lane" Size="VSize.Small" />
    <VAvatar Name="Jude Ellis" Fallback="JE" />
    <VAvatar Name="Ruby West" Size="VSize.Large" Fallback="RW" />
</div>
```

## 本地图片

这里内嵌一张矢量头像，实际应用可直接传图片路径。 [查看 AvatarImage.razor](../../samples/Vela.Docs/Blocks/AvatarImage.razor)

```razor
<div class="person">
    <VAvatar Name="Vela Studio" Src="@logo" />
    <strong>Vela Studio</strong>
</div>
@code {
    const string logo = "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 40 40'%3E%3Cpath fill='%23156962' d='M0 0h40v40H0z'/%3E%3Cpath fill='white' d='M8 28 26 7 23 28z'/%3E%3C/svg%3E";
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Name` | `string` | 必填 | 用户或团队的完整名称。 |
| `Src` | `string?` | 空 | 头像地址。 |
| `Fallback` | `string?` | 空 | 省略时取姓名的第一个文本元素。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。

Name 用作读屏名称。图像加载失败后显示缩写，更换地址会重新加载。静态 SSR 下建议提前确认图片有效。
