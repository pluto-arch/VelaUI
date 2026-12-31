using System.Reflection;
using Vela.Blazor;
using Vela.Docs.Blocks;

namespace Vela.Docs;

public record Demo(string Title, Type Type, string Hint, string Category = "交互")
{
    public string File => Type.Name + ".razor";
    private readonly Lazy<string> source = new(() => DocsLanguage.BlockSource(Type));
    public string Source => source.Value;
}

public record Property(string Name, string Type, string Default, string Description);

public record Guide(string Name, string Title, string Group, string Intro, string Rendering,
    string Usage, Property[] Parameters, params Demo[] Examples)
{
    public string Aliases => Name switch
    {
        "VConversation" or "VModelSelector" or "VSuggestion" or "VArtifact" or "VFileUpload" or "VAgentSteps" => "AI Agent 工作区",
        "VChat" or "VMessage" or "VPromptInput" or "VThinking" or "VToolCall" or "VCodeBlock" or "VMarkdown" or "VSources" or "VStreamingText" => "AI Agent 对话",
        "VForm" => "EditForm 动态表单 异步校验 Validation",
        "VDataGrid" => "DataTable 表格 虚拟滚动 固定列 列宽 编辑 远程窗口 CSV 多列排序",
        "VChart" => "条形图 折线图 面积图 环形图 柱线组合图 Line Area Donut Combo",
        "VTreeView" => "Tree 树形控件",
        "VNavigationProgress" => "NProgress 路由加载 顶部进度条",
        "VVirtualList" => "VirtualScroll Virtualize 虚拟列表",
        "VDateRangePicker" => "RangeCalendar 日期区间",
        "VDisclosure" => "Collapsible",
        "VSelect" => "NativeSelect",
        "VCalendar" => "国际化 本地化 多语言 i18n VelaLocale",
        "VTable" or "VPagination" => "DataTable",
        "VCombobox" => "Select",
        _ => ""
    };

    public string Url => $"components?name={Name}";
}

public static partial class Library
{
    public static readonly string Version = typeof(VButton).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];

    public static string Resource(string path)
    {
        using var stream = typeof(Library).Assembly.GetManifestResourceStream("Vela.Docs." + path)
            ?? throw new InvalidOperationException($"Missing embedded example: {path}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static readonly string Layout = Resource("wwwroot.examples.css");
    private static readonly Property Size = new("Size", "VSize", "Medium", "可选 Small、Medium、Large。");
    private static readonly Property Tone = new("Tone", "VTone", "Neutral", "可选 Neutral、Accent、Success、Warning、Danger。");
    private static readonly Property Content = new("ChildContent", "RenderFragment?", "空", "放在开始和结束标签之间的内容。");
    private static readonly Property Class = new("Class", "string?", "空", "追加到根元素的类名。其他未匹配的属性透传到根元素。");
    private static readonly Property OpenChanged = new("OpenChanged", "EventCallback<bool>", "空", "使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。");
    private const string Native = "支持静态 SSR。示例中的 C# 回调与即时状态更新需要交互模式。";
    private const string Form = "静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。";

    private static Property[] Input(string type, string initial) => [
        new("Value", type, initial, "推荐使用 @bind-Value，同时生成回调与字段表达式。"),
        new("ValueChanged", $"EventCallback<{type}>", "空", "值变更后通知父组件。"),
        new("ValueExpression", $"Expression<Func<{type}>>?", "绑定生成", "关联 EditContext 的字段。手动绑定时必须提供。"),
        new("DisplayName", "string?", "空", "可读的字段名，供验证或解析错误使用。"),
        Size,
        new("AdditionalAttributes", "属性字典", "空", "class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。")
    ];

    private static readonly Demo Project = new("创建项目", typeof(ProjectForm), "不填写名称直接提交，查看 EditForm 的必填校验。", "表单");
    private static readonly Demo TeamDemo = new("团队成员", typeof(Team), "点击邀请成员，输入 alex@example.com 触发重复提示，再更换邮箱重试。");
    private static readonly Demo ButtonVariants = new("按钮", typeof(Buttons), "比较五种外观与禁用状态。删除按钮仅演示外观。");
    private static readonly Demo ButtonSizes = new("尺寸与加载", typeof(Sizes), "选择尺寸，再触发加载。等待期间按钮保留原有宽度。");
    private static readonly Demo Status = new("状态标签", typeof(Badges), "颜色表示语义，文字说明具体状态。", "反馈");
    private static readonly Demo Notice = new("消息提示", typeof(Alerts), "用标题概括结果，正文说明用户接下来可以做什么。", "反馈");
    private static readonly Demo Notifications = new("通知设置", typeof(Preferences), "每个开关单独绑定一个布尔值，点击文字也能切换。", "表单");
    private static readonly Demo Export = new("导出内容", typeof(CheckboxBasic), "独立勾选要导出的内容。标题始终选中，无法取消。", "表单");
    private static readonly Demo Views = new("项目视图", typeof(TabsBasic), "点击标签，或聚焦后按左右方向键切换。");
    private static readonly Demo Questions = new("常见问题", typeof(DisclosureBasic), "同名的原生折叠项构成互斥组，展开一项会收起另一项。");

    private static Guide[] Guides() => [
        new("VButton", "按钮", "基础", "触发操作、提交表单，或在异步任务执行期间阻止重复点击。", Native,
            "聚焦后按 Enter 或空格触发。表单内默认不提交，提交按钮请明确指定 Submit。异步回调中仍需防重入，并在 finally 中结束加载。",
            [
                new("OnClick", "EventCallback<MouseEventArgs>", "空", "接收点击事件，禁用或加载时不调用。"),
                new("Type", "VButtonType", "Button", "Button、Submit 或 Reset，对应原生按钮类型。"),
                new("Variant", "VVariant", "Primary", "Primary、Secondary、Outline、Ghost 或 Danger。"),
                Size, new("Disabled", "bool", "false", "禁止点击并移出 Tab 顺序。"),
                new("Loading", "bool", "false", "显示旋转指示器，设置 aria-busy 并禁用按钮。"), Content, Class
            ], new("基础操作", typeof(ButtonBasic), "点击加入清单，再清空计数。"), ButtonVariants with { Title = "外观与禁用" },
            new("图标与文字", typeof(ButtonIcons), "将 SVG 直接放在文字前后，按钮会将两者一起居中。省略图标宽高可跟随字号缩放。纯图标按钮请设置 aria-label。"),
            ButtonSizes,
            new("局部覆盖", typeof(ButtonTheme), "在局部容器设置 --vela-button-radius 和 --vela-primary，其他按钮仍继承全局主题。")),
        new("VCard", "卡片", "基础", "将一组相关信息和操作放在同一个有边界的容器中。", Native,
            "根元素是 div。使用实际标题标明区域，在卡片内放入独立链接或按钮。卡片本身不进入键盘焦点顺序。",
            [Content, Class], new("信息卡片", typeof(CardBasic), "内容继承当前容器的主题和间距。"),
            new("设置卡片", typeof(CardSample), "插入标题与开关，让设置和说明保持在一起。"),
            new("局部主题预设", typeof(ThemeScope), "在不同容器应用 VTheme.Harbor 和 VTheme.Iris，通过 with 覆盖高度和字号。")),
        new("VBadge", "标签", "基础", "在名称旁用简短文字标明对象的状态。", Native,
            "标签渲染为 span，不自带交互。需要用户操作时使用按钮。不要只靠颜色区分成功和失败。",
            [Tone, Content, Class], new("行内状态", typeof(BadgeBasic), "用一个简短标签标明构建结果。"), Status),
        new("VForm", "表单", "表单", "在 EditForm 上组合数据注解、异步规则与动态字段。提交时自动禁用字段并拦截重复提交。",
            "交互模式支持变更校验与提交。静态 SSR 需提供 FormName、宿主表单映射和防伪配置，只在提交时验证。动态增删需要交互模式。",
            "使用引用类型模型，内置 DataAnnotationsValidator。先执行数据注解，再执行完整异步校验。字段错误用 new VFormError(消息, new FieldIdentifier(实际绑定对象, 属性名))，省略 Field 时显示在表单底部。编辑会清除上一轮异步错误；变更校验以字段通知为准，文本框通常在失焦时触发。传递取消令牌，组件会丢弃过期结果。增删列表项时用稳定行键，并通过 @key 重建表单以清理已删除字段。提交回调负责持久化及处理业务异常，服务端仍需独立校验。",
            [
                new("TModel", "泛型参数", "自动推断", "引用类型。传递方法组时可显式指定。"),
                new("Model", "TModel", "必填", "模型实例。更换实例将重建 EditContext 并取消异步校验。"),
                new("ChildContent", "RenderFragment", "必填", "字段和提交按钮。不要嵌套其他表单。"),
                new("FormName", "string?", "空", "静态表单映射名称。"),
                new("ValidateAsync", "Func<TModel, CancellationToken, Task<IReadOnlyList<VFormError>>>?", "空", "返回错误列表，空列表表示通过。"),
                new("ValidateOnChange", "bool", "false", "字段值变化后也执行异步规则。"),
                new("Debounce", "int", "300", "变更校验等待毫秒数，提交跳过等待。"),
                new("OnValidSubmit", "EventCallback<TModel>", "空", "校验通过后接收模型。"),
                new("OnError", "EventCallback<Exception>", "空", "异步校验异常时通知，显示通用错误并阻止提交。"), Class
            ],
            new("异步检查标识", typeof(FormAsync), "先提交空值，再输入 vela 并离开输入框。改为 studio 后提交。"),
            new("动态成员与跨行校验", typeof(FormMembers), "添加成员并输入两个相同邮箱，再移除一行或修改第二个地址。")),
        new("VField", "表单字段", "表单", "把标签、提示、验证信息关联到同一个输入控件。", Form,
            "每个字段放一个 Vela 输入组件。点击标签可以聚焦控件。Error 优先于 EditContext 的首条错误，清除时传 null。无需重复添加 ValidationMessage。",
            [
                new("Label", "string", "必填", "控件的可见标签。"), new("Id", "string", "自动生成", "分配给输入控件，并用于 label 与说明关联。页面内须唯一。"),
                new("Hint", "string?", "空", "辅助说明，自动加入 aria-describedby。"),
                new("Error", "string?", "空", "覆盖验证消息，同时设置控件 aria-invalid。"), Content, Class
            ], new("自定义校验", typeof(FieldBasic), "补足 3 个字符后移开焦点，错误提示会自动消失。"), Project),
        new("VTextInput", "文本输入", "表单", "通过 @bind-Value 编辑单行文本，支持原生输入属性和 Blazor 表单验证。", Form,
            "使用原生 change 事件。按 Tab 离开已修改的字段时回写。readonly 可以复制和提交，disabled 不随原生表单提交。placeholder 不能替代标签。",
            [.. Input("string?", "null"), new("type", "HTML 属性", "text", "适用于 text、email、password、search 等文本类型。")],
            new("名称绑定", typeof(TextBasic), "输入名称并离开输入框，观察回写结果。"),
            new("输入状态", typeof(TextStates), "对比大号、只读和禁用输入。"), Project),
        new("VSelect", "下拉选择", "表单", "使用浏览器原生单选菜单，绑定字符串、数字或其他可解析的值。", Form,
            "支持 base-select 和 ::picker(select) 的浏览器使用 Vela 配色、圆角和阴影绘制菜单，其他浏览器使用系统菜单。保留原生键盘操作。option 的 value 应能转换为 TValue。空字符串可映射为可空数字的 null。只支持单选。静态 SSR 表单推荐使用 Items，回发时由组件标记选中项。手写静态 option 需自行设置 selected。",
            [new("TValue", "泛型参数", "由绑定推断", "选项的目标类型。"), .. Input("TValue", "default"),
             new("Items", "IReadOnlyList<VOption>?", "空", "原生选项列表，使用可解析的唯一 Value。与 ChildContent 二选一。"),
             new("ParsingErrorMessage", "string?", "自动生成", "转换失败时显示的消息。"),
             new("ChildContent", "RenderFragment?", "空", "原生 option 或 optgroup。")],
            new("选择角色", typeof(SelectBasic), "切换角色查看权限说明。"), new("可空数字", typeof(SelectNumber), "显示文本与实际绑定的数值相互独立。")),
        new("VCheckbox", "复选框", "表单", "在提交前独立勾选一个或多个选项，每个选项对应一个布尔值。", Form,
            "用 label 包裹复选框，或通过 VField 提供标签。按空格切换。原生表单不会提交未选中的复选框。要求必须勾选时验证 true，仅使用 Required 无法排除 false。",
            Input("bool", "false"), Export, new("必选确认", typeof(CheckboxForm), "直接确认以触发错误，再勾选后提交。")),
        new("VSwitch", "开关", "表单", "切换立即生效的双态设置，例如自动保存或邮件通知。", Form,
            "点击关联的标签或按空格切换。使用稳定的设置名称，另用文字说明开关结果。需要等待表单确认的选择更适合 VCheckbox。",
            Input("bool", "false"), new("自动保存", typeof(SwitchBasic), "切换后立即更新说明。"), Notifications),
        new("VAlert", "消息提示", "交互与反馈", "在操作附近展示结果、风险或可恢复的错误。", Native,
            "Danger 默认使用 role=alert，其余使用 status。避免反复播报相同的提示。需要恢复操作时在消息旁提供明确的按钮。",
            [Tone, new("Title", "string?", "空", "可选的简短标题。"), Content, Class],
            Notice, new("失败后重试", typeof(AlertRetry), "重试后切换到成功提示，可再次模拟失败。")),
        new("VDialog", "对话框", "交互与反馈", "以模态方式请求用户确认、填写信息或完成一项短任务。",
            "需要交互式渲染。首次打开时按需加载 dialog.js。", 
            "使用 @bind-Open。autofocus 设置首个焦点，Tab 在弹窗内导航，Esc 请求关闭。关闭后焦点返回触发器。Busy 仅锁定关闭按钮和 Esc，自定义取消按钮也要显式禁用。",
            [
                new("Title", "string", "必填", "可见标题，同时提供对话框的可访问名称。"),
                new("Open", "bool", "false", "由调用方维护的显示状态。"), OpenChanged,
                new("Busy", "bool", "false", "忙碌时阻止内置关闭。"), new("CloseLabel", "string?", "跟随语言（关闭）", "关闭按钮的可访问名称。"), Content, Class
            ], new("确认操作", typeof(DialogBasic), "打开后，取消按钮首先获得焦点。"), TeamDemo),
        new("VTabs", "选项卡", "交互与反馈", "在同一页面的关联视图间切换，保留各面板内的输入与组件状态。",
            "切换需要交互式渲染。静态 SSR 仅展示初始面板。方向键导航按需加载 tabs.js。",
            "Tab 进入活动选项。左右方向键循环切换并跳过禁用项，Home 和 End 跳到首尾。所有面板都渲染，隐藏不等于卸载。不要用它隐藏未授权数据。",
            [
                new("Label", "string", "必填", "选项组的可访问名称。"),
                new("Items", "IReadOnlyList<VTab>", "必填", "使用 new VTab(Value, Label, Disabled)。值须非空且唯一，标签须非空，Disabled 默认 false。"),
                new("Value", "string?", "首个可用项", "省略时由组件管理。值无效或被禁用时显示首个可用面板，全部禁用时无活动面板。"),
                new("ValueChanged", "EventCallback<string>", "空", "与 Value 配合使用，推荐 @bind-Value。程序设置值不会触发此回调。"),
                new("ChildContent", "RenderFragment<VTab>", "必填", "每个面板的模板，使用 Context 命名当前项。"), Class
            ], Views, new("绑定选中项", typeof(TabsBound), "切换到常规并编辑名称，再查看成员。账单选项已禁用。")),
        new("VDisclosure", "折叠面板", "交互与反馈", "按需展开说明、常见问题或次要设置。",
            "原生 details 和 summary 支持静态 SSR。通过父组件绑定展开状态时需要交互模式。",
            "聚焦标题后按 Enter 或空格切换。静态页面可给多个面板相同的 Name 组成互斥组。绑定 Open 时由父组件负责状态，不可同时设置 Name。",
            [
                new("Summary", "string", "必填", "始终可见的标题。"), new("Name", "string?", "空", "原生互斥组名称，应避免与其他组重名。"),
                new("Open", "bool", "false", "不绑定时设置初始展开状态，绑定时反映父组件的状态。"), OpenChanged, Content, Class
            ], Questions, new("外部控制", typeof(DisclosureBound), "标题与外部按钮共享同一个展开状态。")),
        .. Advanced(),
        .. Ai(),
        .. Agent(),
        .. Common(),
        .. Workspace(),
        .. Data(),
        .. Business(),
        AppShellGuide()
    ];

    // Keep previous/next links, the mobile picker and the directory in the same order.
    public static readonly Guide[] All = Guides().GroupBy(g => g.Group).SelectMany(group => group).ToArray();

    private static Demo Featured(string name, string title, string category = "进阶") =>
        All.Single(g => g.Name == name).Examples[0] with { Title = title, Category = category };

    public static readonly Demo[][] Columns = [
        [Project, Notice, Export, Featured("VPopover", "弹出面板"), Featured("VCombobox", "组合框"),
            Featured("VCalendar", "日历", "常用"), Featured("VProgress", "进度条", "常用"),
            Featured("VDataGrid", "数据表格", "数据"), Featured("VPromptInput", "消息输入", "AI"), Featured("VModelSelector", "模型选择", "AI")],
        [TeamDemo, new("服务负载", typeof(ChartArea), "按时段查看负载。", "数据"), Notifications, Questions, Featured("VDropdownMenu", "下拉菜单"), Featured("VTable", "表格"),
            Featured("VCarousel", "轮播", "常用"), Featured("VMessage", "对话消息", "常用"),
            Featured("VTreeView", "项目文件", "数据"), Featured("VDateRangePicker", "日期范围", "数据"), Featured("VToolCall", "工具调用", "AI"), Featured("VAgentSteps", "任务进度", "AI")],
        [ButtonVariants, Status, ButtonSizes, Views, Featured("VTooltip", "工具提示"), Featured("VToast", "轻提示"), Featured("VPagination", "分页"),
            Featured("VCommand", "命令搜索", "常用"), Featured("VAccordion", "手风琴", "常用"),
            Featured("VVirtualList", "虚拟滚动", "数据"), Featured("VSources", "参考来源", "AI"), Featured("VArtifact", "生成成果", "AI")]
    ];
}
