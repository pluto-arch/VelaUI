# Vela for Blazor

[快速开始](https://velaui.dotnetgeek.club/start) · [组件示例](https://velaui.dotnetgeek.club/components) · [GitHub](https://github.com/pluto-arch/VelaUI) · [反馈问题](https://github.com/pluto-arch/VelaUI/issues)

Vela 是基于 .NET 10 的 Blazor 组件库，提供表单、导航、数据表格、图表、对话和 AI Agent 界面组件。包内包含样式、JavaScript 模块、Coding Agent Skill 和 Razor 示例。

## 安装

将 MyApp 替换成 Blazor 项目的路径。在支持浏览器交互的 Blazor Web App 中，向编译页面组件的 Client 项目添加引用。

```sh
dotnet add MyApp package Vela.Blazor --version 0.1.0-preview.2
```

在组件目录的 `_Imports.razor` 中添加命名空间。

```razor
@using Vela.Blazor
```

在宿主的 `App.razor` 或独立 WebAssembly 项目的 `wwwroot/index.html` 中，将样式表放入 `<head>`。

```html
<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />
```

## 第一个组件

在已启用交互式渲染的页面中添加计数按钮。Blazor Web App 可使用 Interactive Server、Interactive Auto 或 Interactive WebAssembly。

```razor
<VButton OnClick="() => count++">已点击 @count 次</VButton>

@code {
    private int count;
}
```

需要完整的后台项目时，可以安装 [Vela.Blazor.Templates](https://www.nuget.org/packages/Vela.Blazor.Templates)。

## 许可

组件库、Skill 和示例采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。分发时请保留包中 `LICENSE` 的版权及许可声明。第三方依赖遵循各自的许可证。
