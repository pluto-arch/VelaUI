using Vela.Docs.Blocks;

namespace Vela.Docs;

public static partial class Library
{
    private static Guide[] Agent()
    {
        const string group = "AI Agent";
        var value = new Property("Value", "string?", "空", "当前条目的 Id，使用 @bind-Value 绑定。");
        var changed = new Property("ValueChanged", "EventCallback<string>", "空", "选择后回传 Id，父级负责保存选中状态。");
        var disabled = new Property("Disabled", "bool", "false", "禁用操作。");
        return [
            new("VConversation", "历史会话", group, "按分组浏览、搜索和重命名会话，使用稳定的标识切换上下文。", Native,
                "按 Group 首次出现顺序分组，按标题过滤，搜索不改变选中项。Tab 聚焦列表按钮，Enter 选择。编辑时按 Esc 取消，点击保存回传新记录。新建和重命名均由宿主更新 Items。切换时宿主应取消旧请求并隔离草稿。",
                [
                    new("Items", "IReadOnlyList<VConversationItem>", "必填", "VConversationItem(Id, Title, Group)，分组名可省略，Id 唯一非空。"),
                    value, changed, new("OnCreate", "EventCallback", "空", "绑定后显示新建按钮。"),
                    new("OnRename", "EventCallback<VConversationItem>", "空", "绑定后显示重命名按钮，保存时接收修改后的副本。"),
                    new("Searchable", "bool", "true", "显示本地搜索框。"),
                    new("Label", "string?", "跟随语言（历史会话）", "导航区名称。"),
                    new("SearchLabel", "string?", "跟随语言（搜索会话）", "搜索框名称。"),
                    new("CreateText", "string?", "跟随语言（新建会话）", "新建按钮文字。"),
                    new("EmptyText", "string?", "跟随语言（暂无匹配会话）", "没有结果时的提示。"), Class
                ],
                new("分组和搜索", typeof(ConversationBasic), "搜索“计划”并选择结果，清空搜索后仍保留选择。"),
                new("创建和重命名", typeof(ConversationEdit), "新建会话，再点铅笔按钮编辑标题。")),
            new("VModelSelector", "模型选择", group, "用原生选择框切换可用模型，显示当前模型的能力。", Native,
                "方向键选择，禁用选项不可选。未选择或选项失效时显示占位提示。示例使用本地模型名，宿主应检查所选 Id 并在服务端匹配实际模型。",
                [
                    new("Items", "IReadOnlyList<VModelOption>", "必填", "VModelOption(Id, Name, Capabilities, Disabled)，后两项可省略，Id 唯一非空。"),
                    value, changed, new("Label", "string?", "跟随语言（选择模型）", "可访问名称。"),
                    new("Placeholder", "string?", "跟随语言（请选择模型）", "无可用选择时的提示。"), disabled,
                    new("Details", "RenderFragment<VModelOption>?", "空", "自定义当前项的能力说明。"), Class
                ],
                new("切换模型", typeof(ModelBasic), "切换模型，查看对应能力和不可用选项。"),
                new("自定义能力标记", typeof(ModelDetails), "从空选择开始，展示模型代号与标签。")),
            new("VSuggestion", "快捷建议", group, "把推荐问题或快捷指令呈现为一组可换行的按钮。", Native,
                "Tab 导航，Enter 或空格选择。按钮只返回选项值，宿主可决定填入草稿还是直接处理。异步回调执行期间锁定整组按钮。模板中避免嵌套交互元素。",
                [
                    new("Items", "IReadOnlyList<VOption>", "必填", "VOption(Value, Label, Disabled)，Value 唯一非空。"),
                    new("OnSelect", "EventCallback<string>", "空", "选择后接收 Value。"),
                    new("Label", "string?", "跟随语言（推荐问题）", "按钮组名称。"), disabled,
                    new("ItemTemplate", "RenderFragment<VOption>?", "空", "替换按钮文字。"), Class
                ],
                new("填入草稿", typeof(SuggestionBasic), "选择建议，再修改和发送。"),
                new("快捷指令", typeof(SuggestionCommands), "展示指令键名和禁用状态。")),
            new("VArtifact", "生成成果", group, "在同一面板中查看生成成果、切换源码并复制原文。", Native,
                "使用 VTabs 的左右方向键、Home 和 End。markdown 和 md 由 VMarkdown 渲染，其他格式默认按纯文本显示。自定义预览只使用可信模板。两块内容都会渲染，隐藏的源码仍可访问，请勿传入敏感数据。",
                [
                    new("Title", "string", "必填", "成果标题和选项卡名称。"),
                    new("Source", "string", "必填", "源码与预览共享的原文。"),
                    new("Language", "string", "markdown", "文档格式或代码语言。"),
                    new("View", "string?", "preview", "可选 preview、source。省略时内部管理。"),
                    new("ViewChanged", "EventCallback<string>", "空", "配合 @bind-View 控制页面。"),
                    new("Preview", "RenderFragment<string>?", "空", "接收 Source 作为模板上下文。"),
                    new("Actions", "RenderFragment?", "空", "标题旁的操作或标记。"), Class
                ],
                new("Markdown 草稿", typeof(ArtifactBasic), "在预览与源码之间切换，复制 Markdown。"),
                new("自定义图表", typeof(ArtifactCustom), "用已知格式的 CSV 示例生成图表。")),
            new("VFileUpload", "文件上传", group, "选择文件，显示图片缩略图和上传进度，支持取消、重试与移除。",
                "需要交互模式。底层使用 Blazor InputFile，示例由文档站在内存中读取文件，请仅选择测试文件。",
                "Tab 聚焦后用键盘打开文件选择器。每次选择替换上一批，按顺序调用 Upload。VUploadRequest 提供 Id、Name、Size、ContentType、Content、Progress 和 CancellationToken。流仅在回调中有效，请等待写入完成并传递取消令牌，用 Progress.Report 报告 0 至 100。取消当前文件后继续下一项。Accept 和文件元数据仅用于提示，服务端仍需校验内容、限制实际读取量并自行生成存储名。移除列表项不会自动删除服务器文件。",
                [
                    new("Upload", "Func<VUploadRequest, Task>", "必填", "异步处理文件流，成功返回标记为完成，抛出异常允许重试。"),
                    new("Label", "string?", "跟随语言（选择文件）", "选择按钮的名称。"),
                    new("Accept", "string?", "空", "原生 accept 提示。"),
                    new("MaxFiles", "int", "1", "单批数量上限，超出时整批拒绝。"),
                    new("MaxBytes", "long", "5242880", "单文件字节上限，超出时该项不进入回调。"),
                    new("PreviewImages", "bool", "false", "尝试为 PNG、JPEG 和 WebP 生成最长边 96 像素的缩略图。"),
                    disabled, new("BusyChanged", "EventCallback<bool>", "空", "通知宿主批次开始和结束。"),
                    new("OnRemove", "EventCallback<string>", "空", "移除或替换时回传旧条目 Id。"),
                    new("OnError", "EventCallback<Exception>", "空", "流打开或回调失败时通知宿主。"), Class
                ],
                new("图片预览与进度", typeof(UploadBasic), "最多 3 张，每张 1 MiB。示例仅读取，不保存。"),
                new("取消和重试", typeof(UploadRetry), "选择小于 64 KiB 的文件。首次完整上传模拟失败，重试可成功。")),
            new("VAgentSteps", "任务步骤", group, "按顺序显示任务进度，向宿主报告人工确认、拒绝和重试请求。", Native,
                "仅 Pending 且 RequiresApproval 为 true 的步骤可确认，Failed 步骤可重试。操作回调等待期间会禁用其他操作。宿主应更新对应步骤，并在执行端重新验证权限、请求版本和幂等性。界面按钮不授予执行权限。",
                [
                    new("Items", "IReadOnlyList<VAgentStep>", "必填", "VAgentStep(Id, Title, State, Detail, RequiresApproval)。Id 唯一非空，State 使用 VRunState，后两项可省略。"),
                    new("Title", "string?", "跟随语言（任务进度）", "标题，右侧显示完成数和总数。"),
                    new("OnDecision", "EventCallback<VAgentDecision>", "空", "接收 StepId、Approved，省略时隐藏批准和拒绝按钮。"),
                    new("OnRetry", "EventCallback<string>", "空", "接收失败的步骤 Id。"), disabled, Class
                ],
                new("人工确认", typeof(StepsApproval), "批准或拒绝本次模拟操作。"),
                new("失败恢复", typeof(StepsRetry), "点击重试，观察计数与运行状态变化。"))
        ];
    }
}
