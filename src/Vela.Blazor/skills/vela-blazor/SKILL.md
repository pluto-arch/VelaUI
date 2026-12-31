---
name: vela-blazor
description: Integrate Vela.Blazor in .NET 10 or 11 Razor projects, choose components, diagnose styling and render-mode issues, or find a version-matched example. 适用于 Vela 组件接入、主题和交互问题。
---

# Vela for Blazor

Read the target project's `obj/project.assets.json` for the resolved Vela.Blazor version and target framework. Use the matching package's examples. In hosted WebAssembly and Auto, check the project compiling the page, usually Client. Project references use the checkout instead.

- Import `@using Vela.Blazor` in the applicable `_Imports.razor`. Load `_content/Vela.Blazor/vela.css` once in the host head (standalone WASM uses wwwroot/index.html). For a Web App verify `app.MapStaticAssets()`. Reuse the host's theme, locale, validation and services.
- For bindings, handlers, theme variables and example names, search [component contracts](references/components.md) for the component name. Read only the relevant example. Files ending in `.razor.txt` contain Razor code. Optional [sample layout](references/examples.css.txt) and [page styles](references/blocks.css.txt) are separate from the component stylesheet.
- For static SSR use native form submission and the host's form mapping. Event callbacks need an interactive subtree. Check the existing render boundary before changing the app's render mode.
- A [form](references/ProjectForm.razor.txt), [retryable dialog](references/Team.razor.txt), [bound tabs](references/TabsBound.razor.txt) and [full workspace](references/WorkspaceApp.razor.txt) illustrate composition. Replace mock data and delays with host operations. Scope any copied sample CSS.

For task-specific examples, look for the bundled vela-forms, vela-data, vela-navigation, vela-admin or vela-ai skills. With only this skill installed, use the example index above. Build the affected project and check the relevant keyboard, pending, error or narrow-screen behavior separately.
