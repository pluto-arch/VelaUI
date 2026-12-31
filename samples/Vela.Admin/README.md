# Vela.Admin

[组件文档](https://velaui.dotnetgeek.club/components) · [导航接入](https://github.com/pluto-arch/VelaUI/blob/main/docs/navigation.md) · [模板包](https://www.nuget.org/packages/Vela.Blazor.Templates) · [问题反馈](https://github.com/pluto-arch/VelaUI/issues)

一个可单独运行的 .NET 10 Blazor Web App，使用 Interactive Server、Vela.Blazor 和中文界面。模板包含登录、工作台、成员与角色管理、系统设置、无权限和未找到页面。

## 启动

安装 .NET 10 SDK，在仓库或源码 ZIP 解压后包含 Directory.Build.props 的根目录执行以下命令。首次还原需要连接 NuGet 或使用已有的依赖缓存。Vela.Blazor 随源码提供，无需单独安装。

```sh
dotnet run --project samples/Vela.Admin
```

在本机打开 `http://localhost:5179`。用 Visual Studio 时可直接打开解压目录中的解决方案，将 Web 项目设为启动项目。

## 用自己的项目名创建应用

在解压后的根目录中运行以下命令。ZIP 内的源码模板使用 `vela-admin-source`，与 NuGet 包 `Vela.Blazor.Templates` 的 `vela-admin` 和 `vela-admin-wasm` 分开安装。安装目录须保留，卸载时使用安装目录的绝对路径。

```sh
dotnet new install .
dotnet new vela-admin-source -n Northwind.Admin -o ../Northwind
dotnet run --project ../Northwind/samples/Northwind.Admin
```

## 接入业务

| 文件 | 修改位置 |
| --- | --- |
| Program.cs | 渲染模式、服务注册和中间件 |
| Data/DemoWorkspace.cs | Cookie 验证、登录与退出端点、演示工作区 |
| Components/Routes.razor | VNavigationProgress、Router、AuthorizeRouteView、RouteData 和页面切换焦点 |
| Components/Layout/MainLayout.razor | VAppShell、图标与菜单树、面包屑、账户和外观 |
| Components/Pages/Manage | 受保护的业务页面，目录中的 _Imports.razor 统一要求登录 |
| Components/Shared | 成员列表和带校验的编辑表单 |
| Data/Team.cs | 示例数据、成员操作及工作区偏好 |
| wwwroot/admin.css | 后台布局、配色与响应式样式 |

导航超过 120ms 时，顶部会显示进度条。修改 `Components/Routes.razor` 中的 `VNavigationProgress` 可调整 `Height`、`Delay` 和 `MinimumDuration`。模板已注册作用域服务，在页面注入 `@inject VNavigationProgressService Progress`，在异步方法开头写 `using var loading = Progress.Start();` 即可让进度条等到数据加载完成。

增加业务页时，在 Manage 下创建带 `@page "/orders"` 的组件，在布局的 links 中加入 `new VLink("订单管理", "orders") { Icon = VNavIcons.Inbox, Match = NavLinkMatch.Prefix }`。为详情页设置 `@page "/orders/{OrderId:int}"`，在布局的 Detail 中读取 OrderId 并返回业务标题。常规链接由 Blazor 路由处理，导航和面包屑共用一份配置。

## 演示边界

- 登录入口允许自行选择管理员或只读访客。管理员可编辑成员和系统设置。访客只能查看，直接访问 /settings 会进入无权限页。首次打开成员详情地址，登录后会返回该页。
- 每次登录分配独立的内存数据。刷新保留当前会话，退出、进程重启或缓存失效后恢复示例数据。登录有效期为两小时。请勿录入真实信息。
- 角色页展示预设角色和分配人数，点击角色可筛选成员。修改演示成员的角色不会创建或修改实际登录账户。
- **上线前必须移除公开的演示登录端点**，改接自己的身份提供方，并在服务端校验业务权限。将内存数据换成持久化存储，按部署环境配置 HTTPS、密钥持久化与会话失效处理。

## 许可

Vela 提供的模板和示例采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。分发时请保留根目录 `LICENSE` 中的版权和许可声明。演示数据仅用于开发测试。
