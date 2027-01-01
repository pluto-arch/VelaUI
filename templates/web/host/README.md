# Vela.Admin

[组件文档](https://velaui.dotnetgeek.club/components) · [导航接入](https://github.com/pluto-arch/VelaUI/blob/main/docs/navigation.md) · [模板包](https://www.nuget.org/packages/Vela.Blazor.Templates) · [问题反馈](https://github.com/pluto-arch/VelaUI/issues)

在这个目录执行 `dotnet run`。选择演示身份后尝试成员编辑、角色筛选和主题切换。运行 `dotnet publish -c Release` 可发布整个应用。

本地启动时请保留 `Properties/launchSettings.json`，打开终端输出的地址。部署时请保留完整的发布目录和其中的 `wwwroot`，并将服务工作目录设为发布目录，确保应用能加载样式和 Blazor 脚本。

- 应用入口在 Program.cs，演示登录和工作区缓存在 Data/DemoWorkspace.cs。
- 交互式页面在 Components/Pages/Manage。使用浏览器运行时时，Components 位于 Client 下，TeamEndpoints.cs 在同一 Web 主机中处理数据请求。
- 在 Components/Layout/MainLayout.razor 添加菜单，Components/Routes.razor 管理授权、路由和进度条。
- VelaPackages.props 定义 Vela 与 ASP.NET Core 包版本。

公开的演示入口允许自行选择管理员身份。上线前替换演示登录和内存数据，保留服务端授权和防伪校验。

## 框架和 AI Agent

项目目标为 `net10.0`。在此目录执行命令，检查预览列出的直接依赖，确认信任后再安装。工具只需安装一次。

```sh
dotnet restore
dotnet tool install --global dotnet-package-skills --version 0.1.0-beta.26530.1 --allow-roll-forward
<!--#if (browser) -->
dotnet-package-skills install --source Client/Vela.Admin.Client.csproj --dry-run
dotnet-package-skills install --source Client/Vela.Admin.Client.csproj
<!--#else -->
dotnet-package-skills install --source Vela.Admin.csproj --dry-run
dotnet-package-skills install --source Vela.Admin.csproj
<!--#endif -->
```

确认 `.agents/skills/vela-admin/SKILL.md` 存在。更新 VelaPackages.props 后重新还原和同步。可让 Agent 使用 vela-admin 为成员管理添加只读详情页，并验证访客权限和面包屑。详见 [AI Agent 集成](https://velaui.dotnetgeek.club/agents)。

## 许可

Vela 提供的模板和示例采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。分发时请保留根目录 `VELA-LICENSE.txt` 中的版权和许可声明。演示数据仅用于开发测试。
