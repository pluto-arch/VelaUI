# Vela Admin

[模板文档](https://velaui.dotnetgeek.club/blocks) · [组件库](https://www.nuget.org/packages/Vela.Blazor) · [GitHub](https://github.com/pluto-arch/VelaUI) · [反馈问题](https://github.com/pluto-arch/VelaUI/issues)

面向 .NET 10 和 .NET 11 的 Blazor 后台模板。Web App 支持 Server、Auto 和 WebAssembly。独立 WebAssembly 可以直接部署到静态站点。

```sh
dotnet new install Vela.Blazor.Templates@0.1.0-preview.5
dotnet new vela-admin -n BackOffice
dotnet run --project BackOffice
```

本地运行 Web 项目时，`dotnet run` 会读取 `Properties/launchSettings.json`，请打开终端显示的地址。旧项目若缺少该文件且样式或 Blazor 脚本加载失败，可用 `dotnet run --project BackOffice -e ASPNETCORE_ENVIRONMENT=Development` 在本地验证。

两个模板默认使用 .NET 10。使用 .NET 11 SDK 时，在创建命令中加 `--framework net11.0`。例如 `dotnet new vela-admin -n Portal11 --framework net11.0 --interactivity Auto`。主机与 Client 的目标框架和 ASP.NET Core 包版本同步。

上面的命令创建 Interactive Server 项目。需要其他运行方式时，安装一次模板包后任选一条命令，再运行 `dotnet run --project 项目名`。

```sh
dotnet new vela-admin -n Portal --interactivity Auto
dotnet new vela-admin -n Hosted --interactivity WebAssembly
dotnet new vela-admin-wasm -n Dashboard
```

Server 与独立 WebAssembly 只生成一个项目。Auto 和托管 WebAssembly 把 UI 放在 Client 子目录，根目录的 Web 主机负责登录与演示数据。生成的应用引用同版 Vela.Blazor。

演示登录允许自行选择身份。上线前请替换身份认证、授权和数据存储。独立 WebAssembly 使用当前标签页的 sessionStorage，权限仅用于演示。静态服务器需将应用路由回退到 index.html。

## AI Agent 集成

在项目根目录先还原包。安装 [dotnet-package-skills](https://www.nuget.org/packages/dotnet-package-skills) 后，检查来源与预览结果，再将技能同步到 `.agents/skills`。升级组件库后重新同步。

```sh
dotnet restore
dotnet tool install --global dotnet-package-skills --version 0.1.0-beta.26530.1 --allow-roll-forward
dotnet-package-skills install --source BackOffice.csproj --dry-run
dotnet-package-skills install --source BackOffice.csproj
```

Server 和独立 WASM 使用根项目。Auto 使用 `Client/Portal.Client.csproj`，托管 WASM 使用 `Client/Hosted.Client.csproj`。按实际项目名调整路径。工具会检查该项目的所有直接依赖。只需本版 Vela 时，可改用 `dotnet-package-skills install --package Vela.Blazor@0.1.0-preview.5`。参阅 [AI Agent 集成](https://velaui.dotnetgeek.club/agents) 了解六个 Skill、安装目录与验证方法。

## 许可

模板和随附示例代码采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。新项目根目录包含 `VELA-LICENSE.txt`，分发使用这些代码的应用时请保留该声明。你可以为自己的代码选择许可条款。
