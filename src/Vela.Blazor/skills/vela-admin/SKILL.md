---
name: vela-admin
description: Create or extend a Vela Admin template project, add a protected management page, or connect its demo workspace to real services. 用于 Vela 后台模板、成员管理和权限接入。
---

# Vela Admin

For a new app, select the Vela.Blazor.Templates version matching the intended Vela.Blazor version. Use `dotnet new vela-admin -n MyAdmin --framework net11.0` for Server, add `--interactivity Auto` or `--interactivity WebAssembly` for a hosted client, or use `vela-admin-wasm` for standalone WASM. The default is net10.0. For an existing app, follow its project structure.

- Check VelaPackages.props and the actual project references. Server and standalone place pages under Components/Pages/Manage. Auto and hosted WASM use Client/Components/Pages/Manage. Follow existing route authorization, menu registration in Components/Layout/MainLayout.razor and routing in Components/Routes.razor within that project.
- [Member administration](references/AdminCenter.razor.txt) shows interactive page composition. Its [layout CSS](references/blocks.css.txt) is optional. Reuse existing admin.css where possible. Replace simulated actions with the project's data service.
- For hosted clients keep endpoints and authorization checks on the Web host. Replace demo sign-in and in-memory state before deployment. Standalone DemoSession is browser state and cannot enforce access control.

Build and run the root project. Test a direct route as a viewer and as an administrator, including a denied mutation at the service boundary.
