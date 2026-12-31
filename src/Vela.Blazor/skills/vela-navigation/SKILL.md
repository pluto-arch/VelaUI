---
name: vela-navigation
description: Wire Vela.Blazor VAppShell, nested menus, icons, breadcrumbs and navigation progress into a Blazor Router and Layout. 用于 Vela 路由布局、侧栏和面包屑。
---

# Router and layout

Use the application's Router, RouteView and LayoutComponentBase. In a real layout, adapt the [shell](references/ShellBasic.razor.txt) with `@Body` inside ChildContent. Omit the sample's fixed Current value to follow the URL.

- Share a stable VLink tree between navigation and ShowBreadcrumbs. Use application-relative hrefs, VNavIcons for collapsed items, Children for groups and NavLinkMatch.Prefix on a parent route that also covers details. Use CurrentLabel when a detail title depends on route data.
- [Progress on navigation](references/NavigationProgressLinks.razor.txt) needs one VNavigationProgress in a persistent layout or before Router. Keep the host's Blazor startup script for enhanced navigation.
- For [explicit progress](references/NavigationProgressTasks.razor.txt), register VNavigationProgressService as scoped on every rendering host that uses it. Dispose each Start() handle even on cancellation.

Check direct links, refresh, history back, keyboard activation and collapsed submenus. Verify the URL, body, active link and breadcrumb change together.
