# Vela.Admin

在这个目录执行 `dotnet run`。在 Components/Pages/Manage 添加页面，Components/Layout/MainLayout.razor 添加菜单，Components/Routes.razor 配置路由。VelaPackages.props 定义包版本。

执行 `dotnet publish -c Release`，将 bin/Release/net10.0/publish/wwwroot 部署到静态站点。启用 .wasm MIME 类型和 index.html 路由回退。部署到子目录时同步调整 index.html 中的 base href。

DemoSession.cs 将模拟身份与数据保存在当前标签页，关闭标签页或退出后清空。请勿保存真实凭据或敏感数据。正式应用必须由可信服务完成身份验证和业务授权。
