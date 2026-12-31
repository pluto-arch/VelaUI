# Vela Admin

[模板文档](https://velaui.dotnetgeek.club/blocks) · [组件库](https://www.nuget.org/packages/Vela.Blazor) · [GitHub](https://github.com/pluto-arch/VelaUI) · [反馈问题](https://github.com/pluto-arch/VelaUI/issues)

.NET 10 Blazor 后台模板。Web App 支持 Server、Auto 和 WebAssembly。独立 WebAssembly 可以直接部署到静态站点。

```sh
dotnet new install Vela.Blazor.Templates@0.1.0-preview.2
dotnet new vela-admin -n BackOffice
dotnet run --project BackOffice
```

上面的命令创建 Interactive Server 项目。需要其他运行方式时，安装一次模板包后任选一条命令，再运行 `dotnet run --project 项目名`。

```sh
dotnet new vela-admin -n Portal --interactivity Auto
dotnet new vela-admin -n Hosted --interactivity WebAssembly
dotnet new vela-admin-wasm -n Dashboard
```

Server 与独立 WebAssembly 只生成一个项目。Auto 和托管 WebAssembly 把 UI 放在 Client 子目录，根目录的 Web 主机负责登录与演示数据。生成的应用引用同版 Vela.Blazor。

演示登录允许自行选择身份。上线前请替换身份认证、授权和数据存储。独立 WebAssembly 使用当前标签页的 sessionStorage，权限仅用于演示。静态服务器需将应用路由回退到 index.html。

## 许可

模板和随附示例代码采用 [MIT 许可证](https://github.com/pluto-arch/VelaUI/blob/main/LICENSE)。新项目根目录包含 `VELA-LICENSE.txt`，分发使用这些代码的应用时请保留该声明。你可以为自己的代码选择许可条款。
