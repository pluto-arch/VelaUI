# Vela.Admin

在这个目录执行 `dotnet run`。选择演示身份后尝试成员编辑、角色筛选和主题切换。运行 `dotnet publish -c Release` 可发布整个应用。

- 应用入口在 Program.cs，演示登录和工作区缓存在 Data/DemoWorkspace.cs。
- 交互式页面在 Components/Pages/Manage。使用浏览器运行时时，Components 位于 Client 下，TeamEndpoints.cs 在同一 Web 主机中处理数据请求。
- 在 Components/Layout/MainLayout.razor 添加菜单，Components/Routes.razor 管理授权、路由和进度条。
- VelaPackages.props 定义 Vela 与 ASP.NET Core 包版本。

公开的演示入口允许自行选择管理员身份。上线前替换演示登录和内存数据，保留服务端授权和防伪校验。
