namespace Vela.Docs;

internal sealed record ReleaseText(string Title, string Components, string Templates);

internal sealed record PackageRelease(string Version, DateOnly Date, ReleaseText Zh, ReleaseText En, bool Listed = true)
{
    internal string Anchor => $"v{Version}";
    internal string Url => $"changelog#{Anchor}";
    internal ReleaseText Text => DocsLanguage.IsEnglish ? En : Zh;
}

public static partial class Library
{
    // Newest first. Each release describes both NuGet packages in both languages.
    internal static readonly PackageRelease[] Releases =
    [
        new("0.1.0-preview.5", new(2027, 1, 2),
            new("修复 VChart 点击后提示框不消失的问题",
                "在折线图、面积图和柱线组合图中点击数据点后，移出鼠标即可收起提示框。点击仍会选中数据点并触发 OnSelect，也可以用 Tab 查看数值、Esc 关闭提示。",
                "新建的后台项目已引用修复版。已有项目只需在 VelaPackages.props 中更新 VelaVersion，无需重新生成项目。"),
            new("VChart tooltips close when the pointer leaves",
                "After you click a point on a line, area or combo chart, moving the pointer off the chart now hides the tooltip. Clicking still selects the point and triggers OnSelect. Use Tab to inspect values and Escape to dismiss the tooltip.",
                "New admin projects reference the fixed library. In existing projects, update VelaVersion in VelaPackages.props without regenerating the app.")),

        new("0.1.0-preview.4", new(2027, 1, 1),
            new("修复后台模板本地启动时样式缺失的问题",
                "组件库的 API 和运行行为保持不变。",
                "Web 模板补齐了 Properties/launchSettings.json。使用 dotnet run 启动时，登录页可以正常加载组件样式和 Blazor 脚本。已有项目需单独补上启动配置。"),
            new("Admin styles and scripts load during local development",
                "The component API and runtime behavior are unchanged.",
                "Web templates now include Properties/launchSettings.json so the login page loads Vela styles and Blazor scripts with dotnet run. Add the launch profile separately to existing projects.")),

        new("0.1.0-preview.3", new(2026, 12, 31),
            new("支持 .NET 11，随包提供 6 个 Skill",
                "组件库同时面向 .NET 10 和 .NET 11。编程助手可以读取随版本发布的组件、表单、数据、导航、后台和 AI 开发指南及 Razor 示例。",
                "四种运行模式都可通过 --framework net11.0 创建 .NET 11 项目，默认仍为 .NET 10。生成的 README 提供对应项目的 Skill 安装命令。"),
            new(".NET 11 support and six bundled skills",
                "The library targets both .NET 10 and .NET 11. Coding agents can use versioned Razor examples and guidance on components, forms, data, navigation, admin apps and AI.",
                "All four modes accept --framework net11.0 and still default to .NET 10. Each generated README includes skill installation commands for that project.")),

        new("0.1.0-preview.2", new(2026, 12, 31),
            new("采用 MIT 开源协议",
                "组件包加入 MIT 许可证和版权声明，更新了项目主页、源码仓库及文档链接。",
                "模板包和新建的后台项目包含 MIT 许可声明，使用说明补充了源码与文档入口。"),
            new("MIT licensing and project links",
                "The library package now includes the MIT license and copyright notice, with updated links to the project, source code and documentation.",
                "The template package and generated projects include the MIT notice. The README links to the source and documentation.")),

        new("0.1.0-preview.1", new(2026, 12, 31),
            new("首次发布 Blazor 组件库与后台模板",
                "面向 .NET 10 发布组件库，提供主题样式、表单、数据展示、路由导航和 AI 对话界面。",
                "提供 vela-admin 和 vela-admin-wasm 两个模板，支持 Server、Auto、托管及独立 WebAssembly。"),
            new("First preview of the component library and admin templates",
                "The .NET 10 library includes themes, forms, data views, routing and navigation, and AI chat interfaces.",
                "The vela-admin and vela-admin-wasm templates support Server, Auto, hosted WebAssembly and standalone WebAssembly."),
            Listed: false)
    ];
}
