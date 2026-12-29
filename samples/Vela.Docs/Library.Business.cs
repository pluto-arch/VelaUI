using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Business()
    {
        const string forms = "高级表单", business = "业务组件";
        const string interactive = "示例需要交互式渲染。静态 SSR 可展示初始状态。";
        var disabled = new Property("Disabled", "bool", "false", "禁止用户修改。");
        var nodes = new Property("Items", "IReadOnlyList<VTreeNode>", "必填", "整棵树的 Key 必须唯一且非空。Disabled 禁用整条分支。");
        var label = new Property("Label", "string?", "跟随语言", "未提供 VField 标签时的可访问名称。");
        var placeholder = new Property("Placeholder", "string?", "跟随语言", "尚未选择时的提示。");
        var schedule = new Demo("组合示例 · 执行计划", typeof(ScheduleRule), "填入 101 或 19:00 后离开输入框，检查错误提示。改为范围内的值再保存。");
        var access = new Demo("组合示例 · 权限配置", typeof(AccessRule), "尝试空表单提交，再选择范围、分组和权限。");
        var history = new Demo("组合示例 · 工单流转", typeof(BoardHistory), "移动工单，检查顶部新增的变更记录。");
        return [
            new("VNumberInput","数字输入",forms,"用原生数字框录入金额、配额等十进制数据。",Form,
                "绑定 decimal?。清空得到 null。非空输入在 change 时检查范围与步长，步长基准为 Min 或零。使用 VField 在 EditForm 中显示错误。原生表单提交仍需在服务器验证精度和范围。",
                [.. Input("decimal?", "null"), new("Min","decimal?","空","下限，包含边界。"), new("Max","decimal?","空","上限，包含边界。"),
                 new("Step","decimal?","任意","正数，每次增加的单位。")],
                new("年度预算",typeof(NumberBudget),"修改月预算，离开输入框后观察年度预算。"),schedule),
            new("VTimePicker","时间选择",forms,"使用本地时钟录入时间，支持秒和跨午夜时段。",Form,
                "绑定 TimeOnly?，不做时区换算。Min 大于 Max 时表示跨午夜，起止时刻都可选。默认精确到分钟，使用秒级边界时请启用 Seconds。交互模式下点击输入框、时钟图标或按向下键展开。上下键选择，左右键切换列，Home 和 End 移到首末可选值。点击应用回写，Esc 或点击外部放弃面板草稿。也可输入 HH:mm 或启用秒后输入 HH:mm:ss，失焦时回写。静态 SSR 保留浏览器原生 time 输入框。",
                [.. Input("TimeOnly?", "null"), new("Min","TimeOnly?","空","允许时段的起点。"), new("Max","TimeOnly?","空","允许时段的终点。"),
                 new("Seconds","bool","false","启用秒级输入。")],
                new("夜间任务",typeof(TimeShift),"切换深色主题，选到 06 时观察分钟与秒的限制，点击应用确认。"),schedule),
            new("VMultiSelect","多选下拉",forms,"在可搜索的选项面板中选择多项并限制数量。",interactive,
                "将 string[] 初始化为空数组。VOption 的值唯一，Label 用于显示和搜索。选中后面板保持打开，Esc 关闭。过滤不会删除已选项，清空保留已禁用的固定项。服务端应重新校验实际允许的选项。",
                [.. Input("string[]","空").Select(p => p.Name == "Value" ? p with { Type = "string?[]?", Description = "绑定 string[] 并以空数组初始化。" } : p), new("Options","IReadOnlyList<VOption>","必填","值、标签和禁用状态。"),
                 new("Searchable","bool","true","在面板顶部搜索标签。"), new("MaxSelected","int?","无限制","正整数，达到上限后仍可取消选择。"),disabled,placeholder],
                new("服务区域",typeof(MultiRegions),"选择第二个区域，观察剩余选项。输入关键词筛选，点击清空恢复。"),access),
            new("VCascader","级联选择",forms,"按层级逐步选择，向表单回写最终叶子键。",interactive,
                "改变上级会清除下级选择。只选中分支时值为 null。绑定已有叶子键会展开对应路径。若需将未完成的选择也重置，可更换组件的 @key。",
                [.. Input("string?","null"),nodes,label,disabled],
                new("配送地区",typeof(CascadeRegion),"把浙江切换为江苏，再依次选择南京和玄武区。"),access),
            new("VTreeSelect","树形选择",forms,"在下拉树中搜索、单选或跨分支多选。搜索时自动展开匹配节点的父级。",interactive,
                "单选用 @bind-Value 绑定 string?，选中即收起，清空返回 null。多选用 Multiple 和 @bind-Values 绑定 string[]，每次勾选立即回写，选择框显示节点名称与总数。完成、Esc 或点击外部只收起面板，清空保留禁用项。默认父子节点独立选择，LeafOnly 让分支仅负责展开。Searchable 按标签进行不区分大小写的包含匹配，保留父级路径。清除关键词恢复完整树，已选项不受筛选影响。搜索框中按 Enter 选择首个可用匹配项。按 ↓ 打开或从搜索框进入树，左右键展开或折叠，上下键移动，Enter 或空格选择。",
                [.. Input("string?","null"),nodes,label,placeholder,disabled,
                 new("Searchable","bool","false","显示搜索框，自动展开匹配节点的所有上级。"),
                 new("Multiple","bool","false","启用多选。绑定 Values 时自动启用，不能同时绑定 Value。"),
                 new("Values","string[]","[]","已选节点键，建议用 @bind-Values 绑定初始化为空数组的字段。"),
                 new("ValuesChanged","EventCallback<string[]>","空","多选切换或清空后返回新的键数组。"),
                 new("ValuesExpression","Expression<Func<string[]>>?","绑定生成","关联多选表单字段及校验信息，手动绑定时必须提供。"),
                 new("LeafOnly","bool","false","只允许选择末级节点。")],
                new("部门选择",typeof(TreeDepartment),"打开当前路径，切换开发组或清空选择。"),
                new("搜索目录",typeof(TreeSearch),"输入 api，查看自动展开的工作区和开发文档。清除搜索词后可继续浏览。"),
                new("跨部门多选与校验",typeof(TreeMultiple),"搜索后端组并勾选，再搜索测试组。点击完成后保存，或清空后提交以查看必填校验。"),access),
            new("VFileManager","文件管理器",business,"展示目录层次、面包屑、文件搜索、选择和自定义操作。",interactive,
                "传入扁平 VFileEntry(Id, Name, ParentId, IsFolder, Detail) 列表，根目录的 ParentId 为 null。父项必须是存在的文件夹，不允许循环。组件只展示元数据。由宿主处理上传、打开、重命名和归档，删除节点后同步清理已选键。",
                [new("Items","IReadOnlyList<VFileEntry>","必填","文件及文件夹元数据。"),label,
                 new("FolderId","string?","根目录","使用 @bind-FolderId 记录当前目录。"),new("FolderIdChanged","EventCallback<string?>","空","目录切换时通知宿主。"),
                 new("SelectedIds","string[]?","空","绑定空数组启用跨目录选择。"),new("SelectedIdsChanged","EventCallback<string[]>","空","选择变更。"),
                 new("OnOpen","EventCallback<VFileEntry>","空","打开文件时触发。未设置时仅允许打开文件夹。"),
                 new("Toolbar","RenderFragment<string?>?","空","接收当前目录键。"),new("Actions","RenderFragment<VFileEntry>?","空","每一行的操作区。"),Class],
                new("浏览与搜索",typeof(FilesBasic),"进入设计资料，搜索 pdf 并打开文件。"),
                new("选择与归档",typeof(FilesManage),"进入共享目录，新建文档并勾选。返回根目录，检查跨目录选择。")),
            new("VTimeline","时间轴",business,"按提供的顺序展示历史、任务进度与事件详情。",Native,
                "VTimelineEvent(Id, Title, Time, Description, Tone) 使用唯一 Id。Time 是宿主格式化后的文字，Reverse 翻转输入顺序，不解析日期。用文字描述状态，颜色只作为辅助。",
                [new("Label","string","必填","列表的可访问名称。"),new("Items","IReadOnlyList<VTimelineEvent>","必填","事件列表。"),
                 new("Reverse","bool","false","反向展示。"),new("Detail","RenderFragment<VTimelineEvent>?","空","在说明下追加内容。"),Class],
                new("部署记录",typeof(TimelineBasic),"展开测试结果，切换最新在前。"),history),
            new("VKanban","任务看板",business,"按工作状态组织卡片，支持跨列拖动、键盘和触屏移动。",interactive,
                "VKanbanLane(Id, Title, Limit) 定义列和正数容量。VKanbanCard(Id, LaneId, Title, Detail, Locked) 关联已有列。移动只通知宿主，宿主确认后更新 Items。已满的目标列不可选，锁定卡片不能移动。卡片的下拉框可代替拖动。",
                [new("Label","string","必填","看板的可访问名称。"),new("Lanes","IReadOnlyList<VKanbanLane>","必填","从左到右的列定义。"),
                 new("Items","IReadOnlyList<VKanbanCard>","必填","卡片集合，标识唯一。"),new("OnMove","EventCallback<VKanbanMove>","空","接收 CardId、From、To，省略时只读。"),
                 new("CardTemplate","RenderFragment<VKanbanCard>?","空","自定义卡片正文。"),Class],
                new("限制进行中任务",typeof(BoardBasic),"先将表单联调移到完成，再把整理反馈移入处理中。"),history),
            new("VStepper","分步表单",business,"分阶段填写信息，前进时支持异步校验，已完成步骤可以返回修改。",interactive,
                "索引从零开始。当前页之外的内容不挂载，把表单模型保存在父组件。ValidateStep 返回 null 放行，返回文字则留在原步骤。最后一次校验通过后调用 OnFinish。更换流程时用 @key 重建实例。",
                [new("Steps","IReadOnlyList<string>","必填","按顺序排列的步骤标题。"),new("ChildContent","RenderFragment<int>","必填","接收当前步骤索引。"),
                 label,new("FinishText","string?","跟随语言","最后一步按钮文字。"),new("ValidateStep","Func<int, CancellationToken, Task<string?>>?","空","前进和完成前的校验，组件卸载时取消。"),
                 new("OnFinish","EventCallback","空","完成回调，缺省时禁用完成按钮。"),new("OnError","EventCallback<Exception>","空","接收校验或完成回调抛出的异常。"),Class],
                new("创建项目",typeof(StepperBasic),"填写代号、选择环境，在核对页返回修改。"),
                new("异步检查配额",typeof(StepperAsync),"先使用默认值，再将配额调到 50 以内提交。"))
        ];
    }
}
