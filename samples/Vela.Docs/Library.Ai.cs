using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Ai()
    {
        const string group = "AI 原生";
        var open = new Property("Open", "bool", "false", "原生 details 的初始状态，可用 @bind-Open 交给父级控制。");
        var state = new Property("State", "VRunState", "Pending", "可选 Pending、Running、Completed、Failed、Cancelled。");
        var wrap = new Property("WrapCode", "bool", "false", "允许 Markdown 中的代码块自动折行。");
        return [
            new("VChat", "对话容器", group, "组合多轮消息、工具记录、流式回答和输入框。阅读历史时暂停自动滚动。",
                "静态 SSR 可显示历史。跟随滚动、快捷键与状态更新需要交互模式。",
                "按时间顺序渲染消息，使用稳定的 @key。VMessageScroller 只在接近末尾时跟随，离开末尾后可点击回到最新。宿主管理历史、模型请求与取消，Status 仅播报阶段变化。示例使用两份固定回答，不发送网络请求。接入后端时为每轮请求保留独立的取消令牌。",
                [
                    new("Label", "string?", "跟随语言（对话记录）", "对话及滚动区的可访问名称。"),
                    new("MaxHeight", "int", "420", "历史区最大高度，单位为像素，最小 80。"),
                    new("JumpText", "string?", "跟随语言（回到最新）", "滚动至最新消息的按钮文字。"),
                    new("Header", "RenderFragment?", "空", "不随历史滚动的标题和操作。"),
                    Content, new("Empty", "bool", "false", "显式进入空状态。未提供正文时也显示空状态。"),
                    new("EmptyContent", "RenderFragment?", "空", "欢迎语和推荐提问。"),
                    new("Status", "string?", "空", "常驻的 role=status 区域，避免逐字播报。"),
                    new("Composer", "RenderFragment?", "空", "底部输入区，省略时适合只读历史。"), Class
                ],
                new("组件助手", typeof(ChatAssistant), "发送“如何提交消息？”，试着中途停止。点击新对话后可选快捷问题。"),
                new("只读历史", typeof(ChatHistory), "向上滚动查看早期记录，再回到最新消息。")),
            new("VPromptInput", "消息输入", group, "带有发送、停止、附件与工具插槽的多行消息输入框。", "需要交互模式，快捷键按需加载 interactions.js。",
                "Enter 发送，Shift + Enter 换行，输入法选词不发送。生成时仍可编辑下一条草稿，在输入框按 Esc 请求停止。空白、超长及重复发送被拦截。发送前清空草稿，回调收到保留缩进的原文，失败时可由宿主回填。适合对话输入，不参与 EditForm 验证。",
                [
                    new("Value", "string?", "空", "用 @bind-Value 同步草稿。未绑定时仅作初值。"),
                    new("ValueChanged", "EventCallback<string>", "空", "编辑或清空后回写新值。"),
                    new("OnSend", "EventCallback<string>", "空", "提交消息。未配置时禁用发送。"),
                    new("OnStop", "EventCallback", "空", "请求取消，宿主负责停止生成并复位 Busy。"),
                    new("Busy", "bool", "false", "将发送按钮切换成停止按钮。"),
                    new("Disabled", "bool", "false", "禁用输入和内置操作，自定义工具自行控制。"),
                    new("MaxLength", "int?", "空", "原生 maxlength 上限，按 UTF-16 单元计算。"),
                    new("Label", "string?", "跟随语言（消息）", "文本域的可访问名称。"),
                    new("Placeholder", "string?", "跟随语言（输入消息…）", "空草稿提示。"),
                    new("SendLabel", "string?", "跟随语言（发送）", "发送按钮名称。"),
                    new("StopLabel", "string?", "跟随语言（停止生成）", "停止按钮名称。"),
                    new("Attachments", "RenderFragment?", "空", "文本域上方的附件预览，文件处理由宿主负责。"),
                    new("Tools", "RenderFragment?", "空", "发送按钮旁的自定义操作。"), Class
                ],
                new("键盘发送", typeof(PromptBasic), "输入两行消息后按 Enter，检查换行和缩进。"),
                new("附件与停止", typeof(PromptBound), "移除文档或重新引用，发送后按 Esc 停止模拟任务。")),
            new("VThinking", "思考状态", group, "显示任务进度、用时以及可展开的公开摘要。", Native,
                "聚焦标题后按 Enter 或空格展开。用宿主提供的任务事件和计时结果更新状态。仅展示可公开的进展信息，避免包含模型内部推理、凭据或隐私内容。",
                [
                    new("Title", "string?", "跟随语言（思考）", "摘要标题。"), state with { Default = "Running" },
                    new("Duration", "TimeSpan?", "空", "已用时间，显示到十分之一秒。"),
                    open, OpenChanged, Content, Class
                ],
                new("用时与摘要", typeof(ThinkingBasic), "展开查看公开的工作摘要。"),
                new("受控进度", typeof(ThinkingBound), "切换运行状态，观察展开状态保留。")),
            new("VToolCall", "工具调用", group, "呈现一次工具调用的状态、输入、输出和失败恢复操作。", Native,
                "聚焦标题后按 Enter 或空格展开。输入和输出以纯文本显示，请先由后端授权和脱敏。组件不执行工具。失败后仅在绑定 OnRetry 时出现重试按钮，等待回调期间阻止重复点击。",
                [
                    new("Name", "string", "必填", "工具名。"), state,
                    new("Input", "string?", "空", "可展示的入参摘要。"),
                    new("Output", "string?", "空", "可展示的结果摘要。"),
                    new("Error", "string?", "空", "Failed 时显示的错误提示。"),
                    new("OnRetry", "EventCallback", "空", "由宿主发起重试并更新 State。"),
                    open, OpenChanged, Content, Class
                ],
                new("检索结果", typeof(ToolBasic), "可在输出下补充自定义内容。"),
                new("失败重试", typeof(ToolRetry), "点击重试，观察失败、运行中与完成三种状态。")),
            new("VMarkdown", "格式化回答", group, "将 Markdown 回答渲染为语义化内容，代码围栏自动使用 VCodeBlock。", Native,
                "使用 Markdig 解析标题、段落、强调、列表、引用、分隔线、行内代码与代码块。原始 HTML 编码显示，图片仅展示替代文字。仅允许无用户信息的绝对 HTTP 或 HTTPS 链接，其他地址只保留文字。未启用表格、数学公式和语法着色。宿主仍应限制输入长度并审核外部链接。",
                [
                    new("Text", "string", "必填", "Markdown 原文。"),
                    new("HeadingLevel", "int", "3", "一级标题映射到的 HTML 标题级别，最终范围为 1 至 6。"),
                    wrap, Class
                ],
                new("回答与代码", typeof(MarkdownBasic), "代码可复制，标记保持为文本。"),
                new("外部链接和原始标签", typeof(MarkdownLinks), "对比可点击的 HTTPS 链接和仅显示文字的内容。")),
            new("VSources", "参考来源", group, "以有序列表显示回答引用的来源、域名与摘要。", Native,
                "按传入顺序编号。聚焦摘要按 Enter 或空格展开，Tab 访问链接。无用户信息的绝对 HTTP 或 HTTPS 地址在新标签打开，其他地址仅显示标题。由宿主验证来源与答案的对应关系。",
                [
                    new("Items", "IReadOnlyList<VSource>", "必填", "每条为 VSource(Title, Url, Description)，摘要可省略。"),
                    new("Title", "string?", "跟随语言（参考来源）", "摘要标题，自动追加数量。"), open, OpenChanged,
                    new("EmptyContent", "RenderFragment?", "空", "没有来源时默认不渲染。"), Class
                ],
                new("文档引用", typeof(SourcesBasic), "展开来源查看标题、域名和摘要。"),
                new("空列表和本地资料", typeof(SourcesBound), "切换来源列表，本地文件不生成链接。")),
            new("VStreamingText", "流式文本", group, "展示逐步更新的文本，或直接消费异步字符串片段。", "静态 SSR 可显示 Text。Stream 仅在交互渲染后开始读取。",
                "受控模式下更新 Text 全文和 Streaming。异步模式下把流实例保存到字段，每次请求创建新实例，避免重新渲染时反复创建。切换实例、置空或卸载会取消旧流，忽略迟到结果。提供器需支持取消令牌。首片段立即显示，后续按约 40 毫秒间隔合并更新，结束时刷新尾段。错误保留已有内容。使用外层状态区播报完成情况。",
                [
                    new("Text", "string", "空字符串", "宿主维护的完整文本。"),
                    new("Streaming", "bool", "false", "受控模式下显示光标并设置 aria-busy。"),
                    new("Markdown", "bool", "false", "使用 VMarkdown 渲染，否则按纯文本保留换行。"), wrap,
                    new("Stream", "IAsyncEnumerable<string>?", "空", "非空时按片段追加，优先于 Text 和 Streaming。"),
                    new("OnCompleted", "EventCallback<string>", "空", "当前流自然结束时接收全文。"),
                    new("OnError", "EventCallback<Exception>", "空", "接收流异常，取消或替换不会触发。"),
                    new("ErrorText", "string?", "跟随语言（回答中断，请重试。）", "中断时展示给用户的提示。"), Class
                ],
                new("逐段更新", typeof(StreamBasic), "追加三个片段，确认结束时隐藏光标。"),
                new("异步数据流", typeof(StreamRemote), "生成途中可重新生成或清空。模拟中断后可重试。"))
        ];
    }
}
