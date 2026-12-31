using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Common() => [
        new("VSeparator", "分隔线", "布局与内容", "在相邻内容间建立清晰的视觉边界。", Native,
                "默认是装饰线。需要读屏软件提示分段时设 Semantic。竖线会随父容器拉伸，行内使用时可指定高度。",
                [
                    new("Vertical", "bool", "false", "改为纵向排列。"),
                    new("Semantic", "bool", "false", "使用 separator 角色。"),
                    Class
                ],
                new("划分内容", typeof(SeparatorBasic), "两段信息之间保留留白。"),
                new("行内分隔", typeof(SeparatorVertical), "在弹性布局中分隔统计数据。")),
        new("VAspectRatio", "宽高比", "布局与内容", "为图片、视频或自定义内容预留固定比例的区域。", Native,
                "按宽度除以高度传正数。图片和视频默认裁切填充，其他内容放在内部容器中。",
                [
                    new("Ratio", "double", "1", "宽高比，须为有限正数。"),
                    Content,
                    Class
                ],
                new("横版封面", typeof(AspectRatioWide), "分母带小数点，避免 C# 整数除法。"),
                new("方形缩略图", typeof(AspectRatioSquare), "外层限制最大宽度，缩略图保持正方形。")),
        new("VAvatar", "头像", "布局与内容", "显示用户图片，缺少图片时以姓名或缩写占位。", Native,
                "Name 用作读屏名称。图像加载失败后显示缩写，更换地址会重新加载。静态 SSR 下建议提前确认图片有效。",
                [
                    new("Name", "string", "必填", "用户或团队的完整名称。"),
                    new("Src", "string?", "空", "头像地址。"),
                    new("Fallback", "string?", "空", "省略时取姓名的第一个文本元素。"),
                    Size,
                    Class
                ],
                new("成员头像", typeof(AvatarBasic), "默认显示名字的首字母。用 Fallback 指定姓名缩写，例如 JE 和 RW。"),
                new("本地图片", typeof(AvatarImage), "这里内嵌一张矢量头像，实际应用可直接传图片路径。")),
        new("VKbd", "按键提示", "布局与内容", "在文字或操作旁标注快捷键。", Native,
                "每个键用独立的 kbd 表达。此组件只展示提示，快捷键由宿主处理。",
                [
                    Content,
                    Class
                ],
                new("组合键", typeof(KbdBasic), "用加号描述同时按下的键。"),
                new("方向键", typeof(KbdKeys), "为符号补充可访问名称。")),
        new("VScrollArea", "滚动区域", "布局与内容", "在有限空间中浏览较长的内容。", Native,
                "通过 Tab 聚焦后可用方向键滚动。默认限制高度，横向内容由子元素设置宽度。保留原生滚动与触摸手势。",
                [
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("MaxHeight", "int", "240", "最大高度，单位为像素。"),
                    Content,
                    Class
                ],
                new("版本记录", typeof(ScrollAreaBasic), "聚焦区域后向下滚动。"),
                new("横向浏览", typeof(ScrollAreaHorizontal), "使用触控板或左右方向键查看完整路径。")),
        new("VEmpty", "空状态", "布局与内容", "解释列表为空的原因，并提供下一步操作。", Native,
                "Title 说明为什么没有结果，Description 提示如何恢复。将清除筛选等操作放入 ChildContent，也可用 Media 添加图标。",
                [
                    new("Title", "string", "必填", "主标题。"),
                    new("Description", "string?", "空", "补充说明。"),
                    new("Media", "RenderFragment?", "空", "视觉标识或图标。"),
                    Content,
                    Class
                ],
                new("搜索无结果", typeof(EmptyBasic), "点击清除恢复列表。"),
                new("首次使用", typeof(EmptyMedia), "用插槽添加工作区标识。")),
        new("VItem", "列表项", "布局与内容", "在一行中排列标题、描述、图标和操作。", Native,
                "Media 放头像或图标，ChildContent 放操作。标题为普通文本，放入列表时由外层提供 ul 和 li 语义。",
                [
                    new("Title", "string", "必填", "主标题。"),
                    new("Description", "string?", "空", "补充说明。"),
                    new("Media", "RenderFragment?", "空", "视觉标识或图标。"),
                    Content,
                    Class
                ],
                new("成员与权限", typeof(ItemBasic), "用两个插槽分别展示头像与角色。"),
                new("列表内操作", typeof(ItemAction), "切换右侧的关注按钮。")),
        new("VDirection", "文字方向", "布局与内容", "在页面局部切换文字流向和逻辑边距。", Native,
                "默认根据首个强方向字符判断。为多语言内容同时传 lang，子组件优先使用逻辑方向样式。",
                [
                    new("Dir", "string", "auto", "可选 ltr、rtl、auto。"),
                    Content,
                    Class
                ],
                new("从右到左", typeof(DirectionRtl), "阿拉伯语文本与头像随容器排列。"),
                new("自动方向", typeof(DirectionAuto), "每一段独立决定方向。")),
        new("VLabel", "独立标签", "表单", "为原生输入或已有控件提供可点击的文字标签。", Native,
                "For 必须与目标的 id 一致。需要提示或自动校验信息时选用 VField。星号只做视觉提示，控件仍需 required。",
                [
                    new("For", "string", "必填", "目标控件的 id。"),
                    new("Required", "bool", "false", "显示必填标记。"),
                    Content,
                    Class
                ],
                new("独立输入", typeof(LabelBasic), "点击标签将焦点移入输入框。"),
                new("开关标签", typeof(LabelSwitch), "点击文字即可切换开关。")),
        new("VInputGroup", "输入组合", "表单", "在同一输入框两侧放置单位、协议或辅助按钮。", Native,
                "ChildContent 放一个 VTextInput 或 VTextarea。前后缀为可见文本，仍需要 VField 或 aria-label 提供完整名称。",
                [
                    new("Prefix", "RenderFragment?", "空", "输入前的内容。"),
                    new("Suffix", "RenderFragment?", "空", "输入后的内容。"),
                    Content,
                    Class
                ],
                new("地址前缀", typeof(InputGroupBasic), "先留空提交查看校验，再填写域名。值只保存主机名。"),
                new("快速清空", typeof(InputGroupClear), "点击末尾按钮清除关键词。")),
        new("VTextarea", "多行输入", "表单", "输入备注、任务说明和其他多行内容。", Form,
                "默认在 change 时回写。使用 Immediate 按输入回写，长文本可用 maxlength 限制长度。",
                [
                    .. Input("string?", "null"),
                    new("Rows", "int", "3", "可见行数。"),
                    new("Immediate", "bool", "false", "每次输入时回写。")
                ],
                new("实时字数", typeof(TextareaBasic), "输入一段任务说明，观察字数变化。"),
                new("只读摘要", typeof(TextareaRead), "只读状态仍可选择并复制内容。")),
        new("VSlider", "滑块", "表单", "用原生范围控件调整整数设置。", Form,
                "绑定值应与最小值和步长对齐。方向键改变一档，Home 和 End 到达边界。应用负责初始化范围内的值。",
                [
                    .. Input("int", "0"),
                    new("Min", "int", "0", "最小值。"),
                    new("Max", "int", "100", "最大值。"),
                    new("Step", "int", "1", "正整数步长。")
                ],
                new("调节不透明度", typeof(SliderBasic), "拖动或按方向键试试 5% 的步长。"),
                new("缩放范围", typeof(SliderRange), "将缩放限制为 50% 至 200%。")),
        new("VRadioGroup", "单选组", "表单", "从同一组可见选项中选择一个值。", Form,
                "Label 是组名称。方向键切换选项，浏览器跳过禁用项。静态表单可传 name，多个组应使用不同的名称。组外可配合 ValidationMessage。",
                [
                    .. Input("string?", "null"),
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("Options", "IReadOnlyList<VOption>", "必填", "VOption(Value, Label, Disabled) 列表，值须唯一。"),
                    new("Inline", "bool", "false", "横向排列，多余内容换行。")
                ],
                new("权限选择", typeof(RadioGroupBasic), "使用方向键切换，管理员选项已禁用。"),
                new("行内选择", typeof(RadioGroupInline), "用明确的 name 标识提交字段。")),
        new("VDatePicker", "日期选择", "表单", "使用跟随主题的日历选择日期，也可以直接输入。", Form,
                "交互模式下点击输入框、日历图标或按向下键打开 VCalendar。点击年份后依次选月、选日，也可点击月份直接跳转。选定日期前输入框保持原值。方向键移动，Enter 选取日期。Esc 从年份或月份面板返回月历，再按一次关闭。手动输入 yyyy-MM-dd，失焦时回写。清空得到 null。Min 和 Max 同时约束输入、日期按钮和今天操作。今天使用当前渲染环境的本地日期。静态 SSR 保留原生 date 输入框，样式由浏览器决定。",
                [
                    .. Input("DateOnly?", "null"),
                    new("Min", "DateOnly?", "空", "最早可选日期。"),
                    new("Max", "DateOnly?", "空", "最晚可选日期。")
                ],
                new("截止日期", typeof(DatePickerBasic), "切换强调色或深色主题再打开日历，试试今天和清空。"),
                new("限定日期", typeof(DatePickerLimit), "只允许选择活动所在周。")),
        new("VInputOtp", "验证码", "表单", "使用一个可粘贴、可自动填充的输入框收集数字验证码。", Form,
                "保留前导零，交互时过滤非 ASCII 数字。使用字符串绑定。pattern 约束完整长度，是否必填由 required 指定。示例只采集输入，实际验证由应用完成。",
                [
                    .. Input("string?", "null"),
                    new("Length", "int", "6", "验证码长度，支持 1 到 12 位。")
                ],
                new("短信验证码", typeof(InputOtpBasic), "粘贴包含前导零的六位数字。"),
                new("四位配对码", typeof(InputOtpShort), "填满四位后启用下一步。")),
        new("VButtonGroup", "按钮组", "交互与反馈", "合并一组紧密相关的操作。", Native,
                "建议使用相同尺寸的 Outline 按钮。每个按钮独立接收 Tab 焦点，需要互斥选择时使用 VToggleGroup。",
                [
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("Vertical", "bool", "false", "改为纵向排列。"),
                    Content,
                    Class
                ],
                new("缩放控制", typeof(ButtonGroupBasic), "用左右按钮按 10% 调整，中间恢复默认值。"),
                new("纵向操作", typeof(ButtonGroupVertical), "可单独禁用组内的按钮。")),
        new("VToggle", "切换按钮", "交互与反馈", "通过按钮的按下状态表达独立开关。", "静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。",
                "绑定 Pressed，保持文字标签不变。使用 Enter 或空格切换，aria-pressed 传达选中状态。",
                [
                    new("Pressed", "bool", "false", "按下状态。"),
                    new("PressedChanged", "EventCallback<bool>", "空", "配合 @bind-Pressed 使用。"),
                    new("Disabled", "bool", "false", "禁用交互。"),
                    Size,
                    Content,
                    Class
                ],
                new("收藏", typeof(ToggleBasic), "点击按钮或按空格切换。"),
                new("独立格式", typeof(ToggleMulti), "加粗和斜体可以同时启用。")),
        new("VToggleGroup", "切换组", "交互与反馈", "用一排按钮在几种显示方式之间切换。", "静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。",
                "绑定一个选项值。再次按当前项默认保留选择，开启 AllowEmpty 后可清空。需要多选时组合多个 VToggle。",
                [
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("Options", "IReadOnlyList<VOption>", "必填", "VOption(Value, Label, Disabled) 列表，值须唯一。"),
                    new("Value", "string?", "空", "当前选中值。"),
                    new("ValueChanged", "EventCallback<string?>", "空", "配合 @bind-Value 使用。"),
                    new("AllowEmpty", "bool", "false", "是否能取消当前选择。"),
                    Size,
                    new("Disabled", "bool", "false", "禁用交互。"),
                    Class
                ],
                new("时间窗口", typeof(ToggleGroupBasic), "切换统计范围。"),
                new("可取消选择", typeof(ToggleGroupClear), "再次点击已选项取消筛选。")),
        new("VProgress", "进度条", "交互与反馈", "显示任务进度，或在进度未知时显示等待状态。", Native,
                "使用原生 progress。省略 Value 表示不确定进度，已知值限制在零与最大值之间，数字说明可放在外部。",
                [
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("Value", "int?", "空", "当前完成量。"),
                    new("Max", "int", "100", "总工作量，至少为 1。"),
                    Class
                ],
                new("分步导入", typeof(ProgressBasic), "点击继续推进进度，到达终点后可重新开始。"),
                new("等待响应", typeof(ProgressBusy), "此时尚未获取任务总量。")),
        new("VSpinner", "加载指示", "交互与反馈", "以小型旋转图标表示局部任务正在进行。", Native,
                "单独使用时提供 Label。旁边已有文字说明可省略 Label，此时图标对读屏软件隐藏。加载按钮可直接用 VButton.Loading。",
                [
                    new("Label", "string?", "空", "状态名称。"),
                    Size,
                    Class
                ],
                new("行内等待", typeof(SpinnerBasic), "让可见文字充当状态消息。"),
                new("独立状态", typeof(SpinnerSizes), "三种尺寸使用同一主题色。")),
        new("VSkeleton", "骨架屏", "交互与反馈", "在加载期间为内容保留空间。", Native,
                "宽高使用可信的 CSS 长度，父级使用 aria-busy 或文字说明标识等待状态。骨架本身为装饰。",
                [
                    new("Width", "string", "100%", "占位宽度。"),
                    new("Height", "string", "1em", "占位高度。"),
                    new("Round", "bool", "false", "使用圆形边角。"),
                    Class
                ],
                new("成员占位", typeof(SkeletonBasic), "预留头像和两行文字的高度。"),
                new("替换真实内容", typeof(SkeletonSwap), "切换模拟的加载状态。")),
        new("VAccordion", "手风琴", "交互与反馈", "将多条可折叠说明组织为单开或多开分组。", Native,
                "使用原生 details。单开模式通过每组唯一的 name 隔离，Enter 或空格展开。需要复杂内容或双向控制每一项时使用 VDisclosure。",
                [
                    new("Items", "IReadOnlyList<VSection>", "必填", "VSection(Title, Text) 列表。"),
                    new("Multiple", "bool", "false", "允许同时展开多项。"),
                    Class
                ],
                new("常见问题", typeof(AccordionBasic), "依次展开两项，第一项会自动收起。"),
                new("同时查看多项", typeof(AccordionMultiple), "可同时展开两段说明。")),
        new("VBreadcrumb", "面包屑", "导航", "显示当前位置以及可返回的上级路径。", Native,
                "静态路径指定 Items。路由模式传入与菜单相同的 Routes，省略 Current 自动跟随地址。无地址的父组显示为文本。详情页使用 NavLinkMatch.Prefix 匹配列表，再通过 CurrentLabel 追加路由参数对应的业务名称。",
                [
                    new("Items", "IReadOnlyList<VLink>", "[]", "按顺序显示完整路径，最后一项标为当前页。"),
                    new("Routes", "IReadOnlyList<VLink>?", "空", "用导航树自动生成路径，优先于 Items。"),
                    new("Current", "string?", "当前地址", "覆盖 Routes 的匹配地址。"),
                    new("CurrentLabel", "string?", "空", "追加详情名，前面的可导航项保留链接。"),
                    new("Label", "string?", "跟随语言（面包屑）", "导航名称。"),
                    new("Separator", "string", "/", "路径分隔符。"),
                    Class
                ],
                new("文档路径", typeof(BreadcrumbBasic), "末项保留文本，前两项允许跳转。"),
                new("详情页与分隔符", typeof(BreadcrumbCustom), "模拟打开项目 1，点击全部项目可返回列表。")),
        new("VNavigationMenu", "导航菜单", "导航", "支持路由高亮、图标、分组与折叠的站点导航。", "静态 SSR 展开所有链接，交互模式支持悬浮与折叠。",
                "VLink 的 Icon 接收 RenderFragment，可用 VNavIcons 或自定义图标。Children 形成分组，Expanded 控制初始展开。默认按路径匹配，NavLinkMatch.Prefix 可覆盖详情子路径。链接写明查询或锚点时一并匹配。折叠后悬停或按 Enter 打开子菜单，上下键移动，Esc 关闭。",
                [
                    new("Label", "string?", "跟随语言", "为辅助技术提供可访问名称。"),
                    new("Items", "IReadOnlyList<VLink>", "必填", "VLink(Label, Href) 列表，使用受信任的地址。"),
                    new("Current", "string?", "当前地址", "手动指定地址或 OnSelect 对应的标识。"),
                    new("Vertical", "bool", "false", "纵向内联展开。侧栏中自动开启。"),
                    new("Collapsed", "bool?", "跟随侧栏", "图标栏模式。未提供图标时显示标签首字。"),
                    new("OnSelect", "EventCallback<VLink>", "空", "仅用于页内切换。提供时渲染按钮，回调接收选中的节点。"),
                    Class
                ],
                new("站点导航", typeof(NavigationMenuBasic), "悬停文档或用键盘打开子菜单。"),
                new("页内目录", typeof(NavigationMenuSections), "纵向排列的链接指向当前示例页的章节。")),
        new("VNavigationProgress", "导航进度条", "导航", "在页面顶部显示一条细线，提示用户正在切换页面或等待任务完成。",
                "支持 Interactive Server、WebAssembly、Auto 和静态 SSR 增强导航。保留 Blazor 启动脚本。整页刷新会重建进度条。",
                "快速跳转和页内锚点不会显示进度条。路由更新后细线填满并淡出。若还需等待业务数据，注入 VNavigationProgressService，在异步方法中用 using 管理 Start() 返回的句柄。最后一个句柄释放后进度条才会收起。IsBusy 仅表示手动任务。预渲染的 WebAssembly 或 Auto 应用需在服务端和客户端都注册服务。",
                [
                    new("Height", "int", "2", "顶部细线的高度，单位为像素，最小为 1。"),
                    new("Delay", "int", "120", "显示前的等待毫秒数。提前完成时不显示。"),
                    new("MinimumDuration", "int", "300", "从首次显示到开始收尾的最短毫秒数。"),
                    new("ShowSpinner", "bool", "false", "在页面顶部显示小型旋转指示器，默认靠右，从右到左布局时靠左。"),
                    new("Label", "string?", "跟随语言", "为辅助技术提供可访问名称。"),
                    Class
                ],
                new("跟随路由", typeof(NavigationProgressLinks), "本站已在 Router 前放置进度条。进入工作区后用浏览器后退，快速切换时进度条会保持隐藏。"),
                new("并发任务与取消", typeof(NavigationProgressTasks), "点击刷新报表，观察页面顶部。第一份返回后进度条仍在，第二份完成或点击取消后收起。")),
        new("VAlertDialog", "确认对话框", "浮层与反馈", "要求用户确认会产生重要后果的操作。", "需要交互模式。复用 VDialog 和原生模态焦点管理，关闭后卸载内容并将焦点还给触发按钮。",
                "使用 @bind-Open。取消、Esc 与关闭按钮均不触发确认。确认回调正常完成后关闭，等待时阻止重复提交。可恢复的表单错误建议使用 VDialog。",
                [
                    new("Title", "string", "必填", "标题，同时为对话框命名。"),
                    new("Open", "bool", "false", "控制模态显示。"),
                    OpenChanged,
                    new("Busy", "bool", "false", "阻止关闭，操作期间还需禁用自己的提交按钮。"),
                    new("CloseLabel", "string?", "跟随语言（关闭）", "关闭按钮的可访问名称。"),
                    new("Description", "string", "必填", "操作影响说明。"),
                    new("ConfirmText", "string?", "跟随语言（确认）", "确认文字。"),
                    new("CancelText", "string?", "跟随语言（取消）", "取消文字。"),
                    new("Danger", "bool", "false", "强调破坏性操作。"),
                    new("OnConfirm", "EventCallback", "空", "仅在确认时执行。"),
                    Class
                ],
                new("移除草稿", typeof(AlertDialogBasic), "模拟操作只改变当前示例状态。按 Esc 可取消。"),
                new("等待确认完成", typeof(AlertDialogAsync), "点击发布，等待期间不能重复确认。")),
        new("VSheet", "侧滑面板", "浮层与反馈", "从侧边打开详细信息或设置。", "需要交互模式。复用 VDialog 和原生模态焦点管理，关闭后卸载内容并将焦点还给触发按钮。",
                "通过 @bind-Open 控制，按 Esc 或关闭按钮收起。状态放在父组件以便重新打开时保留。使用 Start 选择逻辑起始侧。",
                [
                    new("Title", "string", "必填", "标题，同时为对话框命名。"),
                    new("Open", "bool", "false", "控制模态显示。"),
                    OpenChanged,
                    new("Busy", "bool", "false", "阻止关闭，操作期间还需禁用自己的提交按钮。"),
                    new("CloseLabel", "string?", "跟随语言（关闭）", "关闭按钮的可访问名称。"),
                    Content,
                    new("Start", "bool", "false", "从行首一侧打开。"),
                    Class
                ],
                new("调整偏好", typeof(SheetBasic), "关闭后再次打开，切换状态保存在父组件。"),
                new("查看工作区", typeof(SheetDetails), "打开后按 Esc，焦点返回原按钮。")),
        new("VDrawer", "底部抽屉", "浮层与反馈", "从屏幕下方呈现移动端操作或补充信息。", "需要交互模式。复用 VDialog 和原生模态焦点管理，关闭后卸载内容并将焦点还给触发按钮。",
                "通过 @bind-Open 控制，按 Esc 或关闭按钮收起。状态放在父组件以便重新打开时保留。保留底部安全区，长内容可滚动，暂不支持拖拽手势。",
                [
                    new("Title", "string", "必填", "标题，同时为对话框命名。"),
                    new("Open", "bool", "false", "控制模态显示。"),
                    OpenChanged,
                    new("Busy", "bool", "false", "阻止关闭，操作期间还需禁用自己的提交按钮。"),
                    new("CloseLabel", "string?", "跟随语言（关闭）", "关闭按钮的可访问名称。"),
                    Content,
                    Class
                ],
                new("调整偏好", typeof(DrawerBasic), "关闭后再次打开，切换状态保存在父组件。"),
                new("查看工作区", typeof(DrawerDetails), "打开后按 Esc，焦点返回原按钮。")),
        new("VHoverCard", "悬停卡片", "浮层与反馈", "悬停或聚焦触发元素时显示丰富的只读预览。", "需要交互模式。使用 Popover API，键盘聚焦无需等待。",
                "Trigger 只放一个可聚焦元素，内容中不要放交互控件。Esc 可关闭。触屏上应提供通往完整信息的链接。",
                [
                    new("Trigger", "RenderFragment?", "必填", "单个可聚焦元素。"),
                    new("Delay", "int", "250", "鼠标悬停等待毫秒数。"),
                    new("Placement", "VPlacement", "Bottom", "可选 Top 或 Bottom。"),
                    Content,
                    Class
                ],
                new("工作区预览", typeof(HoverCardBasic), "鼠标停留或用 Tab 聚焦链接。"),
                new("即时预览", typeof(HoverCardTop), "无需等待，在链接上方查看补充说明。")),
        new("VCommand", "命令搜索", "数据与选择", "在可搜索的列表中查找并执行一条命令。", "静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。",
                "按文字过滤，方向键循环选中可用项，Enter 执行，Esc 清空输入。也可用 Tab 访问每个可用按钮。可放在 VDialog 内。",
                [
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("Options", "IReadOnlyList<VOption>", "必填", "VOption(Value, Label, Disabled) 列表，值须唯一。"),
                    new("Placeholder", "string?", "跟随语言（搜索命令…）", "输入提示。"),
                    new("EmptyText", "string?", "跟随语言（没有匹配的命令）", "空状态。"),
                    new("OnSelect", "EventCallback<string>", "空", "执行时传递命令值。"),
                    Class
                ],
                new("工作区命令", typeof(CommandBasic), "搜索“项目”，用方向键切换，回车执行。"),
                new("命令面板", typeof(CommandDialog), "选择命令后关闭对话框。")),
        new("VCarousel", "轮播", "数据与选择", "按顺序浏览带自定义模板的一组内容。", "静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。",
                "使用强类型 Items 和 ChildContent，按上一项或下一项切换。默认不自动播放。省略 Index 时组件自行记录位置，绑定时由父级同步。",
                [
                    new("Label", "string", "必填", "为辅助技术提供可访问名称。"),
                    new("Items", "IReadOnlyList<TItem>", "必填", "轮播数据。"),
                    new("ChildContent", "RenderFragment<TItem>", "必填", "单项渲染模板。"),
                    new("EmptyContent", "RenderFragment?", "空", "无数据时的内容。"),
                    new("Index", "int?", "空", "从零开始的索引。"),
                    new("IndexChanged", "EventCallback<int?>", "空", "配合 @bind-Index 使用。"),
                    new("Loop", "bool", "false", "首尾循环。"),
                    new("PreviousLabel", "string?", "跟随语言（上一项）", "后退按钮名称。"),
                    new("NextLabel", "string?", "跟随语言（下一项）", "前进按钮名称。"),
                    Class
                ],
                new("系列封面", typeof(CarouselBasic), "点击箭头查看下一张封面。"),
                new("循环切换", typeof(CarouselLoop), "第一项可以向前切换到最后一项。")),
        new("VCalendar", "日历", "数据与选择", "在页面中直接显示月历，用于预约或选择单个日期。", "静态 SSR 可展示初始状态。按钮操作和状态同步需要交互模式。",
                "中文默认周一开始，英文默认周日开始，可用 VelaLocale.FirstDayOfWeek 调整，绑定 DateOnly?。点击年份，依次选择年、月、日。点击月份可直接选择当年的任意可用月份。年份面板每页 12 年，月份面板的左右按钮切换年份。Esc 取消本次浏览并返回月历。方向键移动焦点，回车或空格确认。月历中用 PageUp / PageDown 翻月，加按 Shift 切换上一年或下一年。选月后尽量保留原来的日号，例如从闰日切到平年 2 月时焦点落在 28 日。Min 和 Max 限制可选年份、月份和日期，超出范围时焦点停在最近的可选日期。仅允许同一年时隐藏选年入口。需要原生表单提交时使用 VDatePicker。",
                [
                    new("Label", "string?", "跟随语言（日历）", "日历的可访问名称。"),
                    new("Value", "DateOnly?", "空", "已选日期，初始显示所在月或本月。"),
                    new("ValueChanged", "EventCallback<DateOnly?>", "空", "配合 @bind-Value 使用。"),
                    new("Min", "DateOnly?", "空", "起始日期，含当天。"),
                    new("Max", "DateOnly?", "空", "最后日期，含当天。"),
                    Class
                ],
                new("选择日期", typeof(CalendarBasic), "点击顶部年份，依次选择年、月、日。只想换月份时，直接点击顶部月份。选定日期前，下方的已选日期保持不变。"),
                new("跨月预约", typeof(CalendarLimit), "点击月份，只有 2 月和 3 月可选。可预约日期为 2 月 26 日至 3 月 3 日，包含闰日。"),
                new("局部语言切换", typeof(CalendarLocale), "从 2028 年 2 月 29 日切到 2029 年 2 月，观察焦点日期。切换中英文查看月份、周起始日和按钮名称。")),
        new("VCodeBlock", "代码块", "AI 原生", "以等宽字体保留缩进和换行，并允许复制纯文本代码。", Native,
                "代码通过 Razor 文本编码显示。复制需要交互模式、浏览器剪贴板权限及安全上下文。失败时可手动选取。",
                [
                    new("Title", "string?", "跟随语言（代码）", "文件名或语言名称。"),
                    new("Text", "string", "必填", "以纯文本呈现的源代码，复制时始终保留原文。"),
                    new("Language", "string?", "空", "默认标题下显示为标题，指定文件名后单独显示。只标记语言，不做语法着色。"),
                    new("LineNumbers", "bool", "false", "以 CSS 标注行号，复制不含行号。"),
                    new("Wrap", "bool", "false", "允许长行折行，默认水平滚动。"),
                    Class
                ],
                new("命令行", typeof(CodeBlockBasic), "复制完整命令。"),
                new("展示标记", typeof(CodeBlockMarkup), "标签会被编码，不会被渲染为按钮。"),
                new("文件与行号", typeof(CodeBlockLines), "切换自动换行后复制，长行仍保留原始换行位置。")),
        new("VAttachment", "附件", "布局与内容", "展示文件名称、大小和可选的移除操作。", Native,
                "传递可信的文件地址即可提供链接。仅展示附件信息，不读取本地文件。由父级管理文件列表及上传状态。",
                [
                    new("Name", "string", "必填", "文件名。"),
                    new("Info", "string?", "空", "文件大小、类型或状态。"),
                    new("Href", "string?", "空", "可选文件地址。"),
                    new("OnRemove", "EventCallback", "空", "提供回调后显示移除按钮。"),
                    new("RemoveLabel", "string?", "跟随语言（移除）", "移除操作的可访问名称前缀。"),
                    Class
                ],
                new("文件信息", typeof(AttachmentBasic), "显示文件类型和大小。"),
                new("移除附件", typeof(AttachmentRemove), "点击删除标记，从待发送内容中移除附件。")),
        new("VBubble", "对话气泡", "对话", "为短消息提供自然换行和气泡背景。", Native,
                "Outgoing 将消息放在行尾，并使用强调色。消息作者、时间以及头像可由 VMessage 组织。",
                [
                    new("Outgoing", "bool", "false", "标记为发送方。"),
                    Content,
                    Class
                ],
                new("双向消息", typeof(BubbleBasic), "用逻辑方向排列收发消息。"),
                new("气泡中插入文件", typeof(BubbleFile), "复用附件组件呈现文件元数据。")),
        new("VMessage", "对话消息", "AI 原生", "将作者、时间、正文和可选操作组合成一条会话记录。", Native,
                "可在正文中嵌入代码、附件或格式化内容。由宿主管理消息顺序、流式更新和播报时机。",
                [
                    new("Author", "string", "必填", "作者名。"),
                    new("Time", "string?", "空", "显示时间。"),
                    new("Role", "VMessageRole", "Default", "Default 沿用 Outgoing。User 使用发送气泡，Assistant 为宽版正文，System 为居中通知。"),
                    new("Avatar", "RenderFragment?", "空", "替换作者头像，系统通知默认无头像。"),
                    new("Outgoing", "bool", "false", "标记为发送方。"),
                    new("Actions", "RenderFragment?", "空", "正文后的操作。"),
                    Content,
                    Class
                ],
                new("团队对话", typeof(MessageBasic), "结合文本气泡、时间和作者头像。"),
                new("回答反馈", typeof(MessageAction), "在消息下方独立收集反馈。"),
                new("助手与系统角色", typeof(MessageRoles), "为助手设置头像，在消息下收藏回答。"))
    ];
}
