using Vela.Docs.Blocks;

namespace Vela.Docs;

public record PageBlock(string Key, string Title, Type Component, string Intro, string Usage, string Integration)
{
    public string Url => $"blocks?name={Key}";
    public string File => Component.Name + ".razor";
    public string Source => DocsLanguage.BlockSource(Component);
    public IEnumerable<PageBlock> Files => Key == "AppShell" ? DocsLanguage.TemplatesFor(Component).Where(t => t.Key is "AppShell" or "Dashboard" or "Authentication" or "Settings" or "DataManagement") : [this];
}

public static partial class Library
{
    public static readonly string BlockStyles = Resource("wwwroot.blocks.css");
    public static readonly PageBlock[] Templates = [
        new("AppShell", "应用外壳", typeof(WorkspaceApp),
            "在同一个工作区内体验仪表盘、项目管理、设置与登录。",
            "点击左上角按钮切换侧栏。窄屏使用抽屉导航。修改个人资料和外观后返回仪表盘，侧栏和工作区会同步更新。退出演示会重置页面数据，完成登录演示可重新进入。",
            "复制全部五个 Razor 文件到同一目录。入口为 WorkspaceApp。示例使用内存状态和隐藏面板保留输入，切换时组件仍在运行。生产应用可改用路由布局和宿主提供的登录状态，退出前处理未保存的数据。"),
        new("AIWorkspace", "AI 工作区", typeof(AgentWorkspace),
            "管理多个会话，选择模型并生成 Markdown 草稿。在成果区检查源码后确认导出。",
            "切换 Swift 和 Atlas，点击“提取待办”并发送。可附加不超过 64 KiB 的演示用 UTF-8 文本（.md、.txt）。批准后出现下载链接，拒绝则保留预览。切换会话会停止生成并清空待发附件，保留文字草稿和历史。请勿提交敏感内容。",
            "复制 AgentWorkspace.razor 即可运行内存演示。文档站通过 Microsoft.Extensions.AI 的 IChatClient 连接本地模拟客户端，模板独立运行时使用同一模拟逻辑，只统计附件字符。通过 Respond 传入异步文本流提供器，Models 至少包含一个可用项。实际接入前替换预置会话、模型标识和环境标签，在服务端处理授权、附件内容、模型调用与存储。确认操作只控制本地下载链接。"),
        new("Dashboard", "仪表盘", typeof(DashboardBlock),
            "比较相邻周期的运行指标，查看趋势、触发来源和最近动态。",
            "切换 7、14、30 天，展开每日明细核对趋势，点击导出下载所选周期的 CSV。相同天数的上一周期用作对比基准。",
            "模板在本地生成 60 天的演示数据。触发方式按示例比例分配，最近动态独立于周期。接入业务时替换 runs、failures、Sources 和 activity，并按业务时区生成日期。自定义数据时同步调整图表纵轴和上期为零时的比较逻辑。"),
        new("Authentication", "身份验证", typeof(AuthBlock),
            "演示密码登录、验证码登录、注册和找回密码。",
            "仅使用示例信息，切勿填写真实密码。演示邮箱 sadie@example.com，演示密码 vela-demo，验证码 246810。可输入错误验证码检查提示。注册和重置不会创建账户或修改演示密码。",
            "表单只演示界面状态，交互式服务器模式下输入会传给示例宿主。不会发送邮件、持久化凭据或建立登录会话。正式使用前移除演示常量与分支，将 Submit 和 UseCode 接到宿主身份服务。OnComplete 仅用于页面跳转。"),
        new("Settings", "个人设置", typeof(SettingsBlock),
            "管理资料、设备、通知和局部主题。",
            "试着修改邮箱后撤销，再保存新名称。安全页可移除演示设备。关闭邮件会保留子项选择。切换外观只影响当前预览。",
            "NameChanged 返回保存的显示名称，SchemeChanged 返回 light、dark 或 system。设置保存在当前组件实例内。设备、验证选项和通知都是演示数据，实际应用需接入自己的账户和偏好服务。"),
        new("DataManagement", "数据管理", typeof(ProjectsBlock),
            "在一张项目表中完成筛选、分页、增删改和批量处理。",
            "输入名称、编号或负责人查询。可以跨页勾选并归档、恢复或批量删除。搜索会保留选择，切换状态筛选会清空选择。新增或编辑时检查重名，删除前列出具体项目。",
            "示例使用内存集合，刷新后恢复。将 Save、Archive 和 Delete 替换为业务请求。远程表格请使用 VDataGrid 的 ItemsProvider，提交成功后调用 RefreshAsync，保留项目的稳定唯一键。"),
        new("AdminCenter","后台管理",typeof(AdminCenter),
            "在成员表中管理部门、角色与账号状态。",
            "新增成员，选择部门与多项角色。勾选成员批量停用，再启用。可用 sadie@example.com 检查重复邮箱。",
            "示例仅修改内存数据，不授予真实权限。接入时替换 Check、Add 和 Set，使用稳定的用户标识并在服务端验证角色和部门。"),
        new("Analytics","数据分析中心",typeof(AnalyticsCenter),
            "按模型和周期分析调用次数、费用及明细。",
            "切换近两周，选择 Swift。对照每周趋势和各模型占比，核对汇总与明细，隐藏不需要的列后导出 CSV。",
            "Report 生成模拟用量。替换为业务查询并明确时区和币种，保持指标和明细使用同一筛选范围。示例仅导出当前筛选的本地数据。"),
        new("AgentConsole","Agent 管理平台",typeof(AgentConsole),
            "查看 Agent 队列、审批受限任务并追踪每次流转。",
            "添加分析任务并移到执行中。批准发布报告可解除锁定，拒绝则进入已结束。操作记录按时间倒序排列。",
            "仅模拟本地状态。将 Enqueue、Move、Decide 对接调度服务，在服务端执行权限、并发容量与重复审批检查。操作记录由应用持久化。")
    ];

    private static Guide AppShellGuide() =>
        new("VAppShell", "应用外壳", "布局与内容", "将品牌、导航、页面内容和常用操作组织为响应式工作区。",
            "折叠侧栏和抽屉需要交互模式。布局使用 CSS 容器查询，默认以 600 像素为切换点。",
            "在 LayoutComponentBase 中把 @Body 放入 ChildContent，传 Items 并开启 ShowBreadcrumbs。示例中的 Current 仅用于预览，接入 Router 后省略。折叠时保留图标，悬停或按 Enter 展开。移动抽屉在路由切换后关闭，自定义按钮可调用 CloseNavigation()。用 --vela-sidebar-width、--vela-rail-width、--vela-shell-height 和 --vela-shell-padding 调整布局。",
            [
                new("Title", "string", "必填", "顶部栏显示的当前页面名。"),
                new("Items", "IReadOnlyList<VLink>?", "空", "供侧栏和面包屑共用的导航树。"),
                new("Current", "string?", "当前地址", "覆盖自动路由匹配。"),
                new("ShowBreadcrumbs", "bool", "false", "按 Items 生成顶栏路径，未匹配时显示 Title。"),
                new("CurrentLabel", "string?", "空", "面包屑追加的详情页名。"),
                new("Navigation", "RenderFragment?", "空", "自定义导航优先于默认菜单。内嵌 VNavigationMenu 自动跟随折叠状态。"),
                new("CollapsedNavigation", "RenderFragment?", "空", "自定义内容折叠后的替代导航。"),
                new("CollapsedBrand", "RenderFragment?", "空", "折叠后的品牌图标。"),
                new("CollapsedFooter", "RenderFragment?", "空", "折叠后的底栏，例如头像。"),
                new("Brand", "RenderFragment?", "空", "侧栏顶部的品牌区。"),
                new("Actions", "RenderFragment?", "空", "顶部栏右侧的操作。"),
                new("Footer", "RenderFragment?", "空", "侧栏底部内容。"),
                new("Collapsed", "bool?", "空", "桌面侧栏折叠状态。默认内部管理，初始展开。"),
                new("CollapsedChanged", "EventCallback<bool?>", "空", "使用 @bind-Collapsed 同步桌面侧栏状态。"),
                new("NavigationLabel", "string?", "跟随语言（工作区导航）", "移动端按钮、抽屉和侧栏的可访问名称。"),
                new("ToggleLabel", "string?", "跟随语言（切换侧栏）", "桌面开关的可访问名称。"), Content, Class
            ],
            new("品牌与导航", typeof(ShellBasic), "折叠后悬停文件夹查看二级菜单。窄屏自动切换为抽屉。"),
            new("受控布局", typeof(ShellBound), "切换收件箱与已归档。移动端选择后自动关闭抽屉。"));
}
