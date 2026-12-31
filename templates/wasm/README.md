# Vela.Admin

[组件文档](https://velaui.dotnetgeek.club/components) · [导航接入](https://github.com/pluto-arch/VelaUI/blob/main/docs/navigation.md) · [模板包](https://www.nuget.org/packages/Vela.Blazor.Templates) · [问题反馈](https://github.com/pluto-arch/VelaUI/issues)

在这个目录执行 `dotnet run`。在 Components/Pages/Manage 添加页面，Components/Layout/MainLayout.razor 添加菜单，Components/Routes.razor 配置路由。VelaPackages.props 定义包版本。

执行 `dotnet publish -c Release`，将 bin/Release/net10.0/publish/wwwroot 部署到静态站点。启用 .wasm MIME 类型和 index.html 路由回退。部署到子目录时同步调整 index.html 中的 base href。

DemoSession.cs 将模拟身份与数据保存在当前标签页，关闭标签页或退出后清空。请勿保存真实凭据或敏感数据。正式应用必须由可信服务完成身份验证和业务授权。

## 框架和 AI Agent

项目目标为 `net10.0`。在此目录执行命令，检查预览列出的直接依赖，确认信任后再安装。工具只需安装一次。

```sh
dotnet restore
dotnet tool install --global dotnet-package-skills --version 0.1.0-beta.26530.1 --allow-roll-forward
dotnet-package-skills install --source Vela.Admin.csproj --dry-run
dotnet-package-skills install --source Vela.Admin.csproj
```

确认 `.agents/skills/vela-admin/SKILL.md` 存在。更新 VelaPackages.props 后重新还原和同步。可让 Agent 使用 vela-admin 为成员管理添加只读详情页，并验证访客权限和面包屑。详见 [AI Agent 集成](https://velaui.dotnetgeek.club/agents)。

## 许可

Vela 提供的模板和示例采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。分发时请保留根目录 `VELA-LICENSE.txt` 中的版权和许可声明。演示数据仅用于开发测试。
