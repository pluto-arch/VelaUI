# Vela.Admin

[组件文档](https://velaui.dotnetgeek.club/components) · [导航接入](https://github.com/pluto-arch/VelaUI/blob/main/docs/navigation.md) · [模板包](https://www.nuget.org/packages/Vela.Blazor.Templates) · [问题反馈](https://github.com/pluto-arch/VelaUI/issues)

在这个目录执行 `dotnet run`。在 Components/Pages/Manage 添加页面，Components/Layout/MainLayout.razor 添加菜单，Components/Routes.razor 配置路由。VelaPackages.props 定义包版本。

执行 `dotnet publish -c Release`，将 bin/Release/net10.0/publish/wwwroot 部署到静态站点。启用 .wasm MIME 类型和 index.html 路由回退。部署到子目录时同步调整 index.html 中的 base href。

DemoSession.cs 将模拟身份与数据保存在当前标签页，关闭标签页或退出后清空。请勿保存真实凭据或敏感数据。正式应用必须由可信服务完成身份验证和业务授权。

## 许可

Vela 提供的模板和示例采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。分发时请保留根目录 `VELA-LICENSE.txt` 中的版权和许可声明。演示数据仅用于开发测试。
