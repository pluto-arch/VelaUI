# Vela Admin

.NET 10 Blazor 后台模板。Web App 支持 Server、Auto 和 WebAssembly。独立 WebAssembly 可以直接部署到静态站点。

```sh
dotnet new install Vela.Blazor.Templates@0.1.0-preview.1
dotnet new vela-admin -n BackOffice
dotnet new vela-admin -n Portal --interactivity Auto
dotnet new vela-admin -n Hosted --interactivity WebAssembly
dotnet new vela-admin-wasm -n Dashboard
dotnet run --project BackOffice
```

Server 与独立 WebAssembly 只生成一个项目。Auto 和托管 WebAssembly 把 UI 放在 Client 子目录，根目录的 Web 主机负责登录与演示数据。生成的应用引用同版 Vela.Blazor。

演示登录允许自行选择身份。上线前请替换身份认证、授权和数据存储。独立 WebAssembly 使用当前标签页的 sessionStorage，权限仅用于演示。静态服务器需将应用路由回退到 index.html。
