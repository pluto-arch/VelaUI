# Vela for Blazor

**简体中文** · [English](README.en.md)

[![Vela.Blazor 的 NuGet 版本](https://img.shields.io/nuget/vpre/Vela.Blazor?logo=nuget&logoColor=white&label=Vela.Blazor&color=08796a)](https://www.nuget.org/packages/Vela.Blazor)
[![Vela.Blazor.Templates 的 NuGet 版本](https://img.shields.io/nuget/vpre/Vela.Blazor.Templates?logo=nuget&logoColor=white&label=Vela.Blazor.Templates&color=08796a)](https://www.nuget.org/packages/Vela.Blazor.Templates)

[官方文档](https://velaui.dotnetgeek.club/) · [更新日志](https://velaui.dotnetgeek.club/changelog) · [组件库](https://www.nuget.org/packages/Vela.Blazor) · [后台模板](https://www.nuget.org/packages/Vela.Blazor.Templates) · [问题反馈](https://github.com/pluto-arch/VelaUI/issues) · [MIT 许可](LICENSE)

Vela 是支持 .NET 10 和 .NET 11 的开源 Blazor UI 组件库，提供表单、数据表格、导航、图表、AI 对话组件和后台项目模板。NuGet 包内包含样式、交互脚本和面向编程助手的六个 Skill。

[快速开始](#快速开始) · [后台项目模板](#vela-admin-后台项目模板) · [从源码运行](#从源码运行) · [组件文档](#组件文档) · [AI Agent 集成](#ai-agent-集成)

## 快速开始

当前源码版本 `0.1.0-preview.5`。在已有的 Blazor 项目中安装组件库，将 MyApp 替换为项目路径。使用 Auto 或托管 WebAssembly 时，选择编译页面的 Client 项目。

```sh
dotnet add MyApp package Vela.Blazor --version 0.1.0-preview.5
```

在 `_Imports.razor` 中添加 `@using Vela.Blazor`，并在应用的 `<head>` 中加载样式。

```html
<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />
```

在已启用交互的页面里试试计数按钮。

```razor
<VButton OnClick="() => count++">已点击 @count 次</VButton>

@code {
    private int count;
}
```

## 文档站

[快速开始](https://velaui.dotnetgeek.club/start) · [组件目录](https://velaui.dotnetgeek.club/components) · [页面模板](https://velaui.dotnetgeek.club/blocks) · [设计系统](https://velaui.dotnetgeek.club/design) · [Playground](https://velaui.dotnetgeek.club/playground) · [路由工作区](https://velaui.dotnetgeek.club/workspace/projects)

点击页头的地球图标可在简体中文和英文之间切换。文档站会记住语言偏好，并保留当前页面和示例位置。

按 Ctrl + K 或 ⌘ K 搜索组件、参数、示例和模板。每个示例都能在 Playground 中运行、重置和复制链接。片段编辑器支持 16 个组件的常量参数，不执行任意 C# 或 HTML。请勿在编辑器中粘贴敏感数据。

文档站默认由服务器预渲染 HTML，随后由 Blazor WebAssembly 在浏览器中运行示例、搜索和站内导航。第一次访问要下载运行时，后续点击计数、开关和切换组件无需等待服务器响应。切换语言和刷新页面仍需网络。可用 `Vela__UseServerInteractivity=true` 切回 Interactive Server，详见[性能检查](docs/deploy-docs.md#交互模式与性能检查)。这个设置只影响文档站，使用 Vela 的应用自行选择渲染模式。

## Vela Admin 后台项目模板

[后台示例源码](samples/Vela.Admin) · [启动说明](samples/Vela.Admin/README.md) · [路由入口](samples/Vela.Admin/Components/Routes.razor) · [主布局](samples/Vela.Admin/Components/Layout/MainLayout.razor)

在仓库根目录运行 `dotnet run --project samples/Vela.Admin`，在本机访问 `http://localhost:5179`。四个页面共用一份导航配置。成员详情、搜索和分页都支持地址栏与浏览器历史。管理员可编辑成员和系统设置，只读访客可查看成员与角色。示例使用公开的演示登录入口和隔离的内存数据，接入正式业务前请替换身份验证和数据层。

如需离线 Server 源码，在仓库根目录运行 `dotnet run --project samples/Vela.Docs -- --export-admin Vela.Admin.zip`。要显示预览入口，启动后台后为文档站设置环境变量 `Vela__AdminPreviewPort=5179`。在解压目录执行 `dotnet new install .` 可注册独立的源码模板 `vela-admin-source`。

### 从 NuGet 模板创建后台

参见[快速开始中的后台模板指南](https://velaui.dotnetgeek.club/start#templates)。先安装模板包，再从下表任选一个命令创建后台项目。默认生成 .NET 10 项目。使用 .NET 11 SDK 时，在命令末尾加 `--framework net11.0` 即可切换目标框架。生成的项目引用同版组件库。源码打包和离线试用见[本地安装、验证与发布配置](docs/nuget.md)。

```sh
dotnet new install Vela.Blazor.Templates@0.1.0-preview.5
```

| 运行模式 | 创建命令 | 生成结构 |
| --- | --- | --- |
| Interactive Server | `dotnet new vela-admin -n BackOffice` | 单 Web 项目 |
| Interactive Auto | `dotnet new vela-admin -n Portal --interactivity Auto` | Web 主机和 Client 浏览器入口 |
| 托管 WebAssembly | `dotnet new vela-admin -n Hosted --interactivity WebAssembly` | Web 主机和 Client 浏览器入口 |
| 独立 WebAssembly | `dotnet new vela-admin-wasm -n Dashboard` | 单项目，可静态部署 |

Web 模板使用同一套 Cookie 演示身份和内存数据。Auto 切换到浏览器后通过同一主机的授权端点读写。独立版把示例数据放在当前标签页的 sessionStorage，角色切换仅供界面演示。所有模板都需要在正式使用前替换演示身份和数据存储。

## 从源码运行

完整构建请安装 .NET 10 和 .NET 11 SDK，在仓库根目录运行以下命令。开发站默认监听 `http://127.0.0.1:5168`。邀请和创建项目均使用页面内的模拟数据。

```sh
dotnet build Vela.slnx
dotnet run --project samples/Vela.Docs
```

使用 NuGet.org 时执行本文开头的安装命令。开发组件库时也可以从仓库根目录添加项目引用，将 MyApp 替换成实际项目路径。

```sh
dotnet add MyApp reference src/Vela.Blazor
```

在 `_Imports.razor` 加入 `@using Vela.Blazor`。宿主在 head 引入 `<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />`。Blazor Web App 使用 `MapStaticAssets()` 时也可从 `@Assets["_content/Vela.Blazor/vela.css"]` 获取指纹路径。交互由宿主选择，库内不设置渲染模式。

```razor
<VCard>
    <VField Id="display-name" Label="显示名称" Hint="成员列表中可见">
        <VTextInput @bind-Value="name" maxlength="40" />
    </VField>
    <VButton OnClick="Save" Loading="saving">保存</VButton>
</VCard>

@code {
    private string? name;
    private bool saving;
    private async Task Save()
    {
        if (saving) return;
        saving = true;
        try { await Task.Delay(500); }
        finally { saving = false; }
    }
}
```

## 语言与渲染模式

组件内置简体中文与英语，默认跟随宿主的界面语言。在交互式根组件内通过 `CascadingValue` 传递 `VelaLocale`，可为局部区域指定 `VelaLocale.Chinese` 或 `VelaLocale.English`。见[语言与日期](docs/localization.md)、[可运行示例](https://velaui.dotnetgeek.club/start#locale)及[渲染模式验证](docs/engineering.md#渲染模式)。

静态 SSR 表单使用 `EditForm`、`FormName` 与 `SupplyParameterFromForm`。用 `VSelect.Items` 传入选项可在校验失败后保留选择。见[禁用 JavaScript 的邀请表单](tests/RenderModes/Invite.razor)。

## 表单与数据维护

- [异步校验](https://velaui.dotnetgeek.club/components?name=VForm#FormAsync)演示工作区标识检查。用 `ValidateAsync` 返回字段或表单错误，`OnValidSubmit` 负责保存。
- [动态表单](https://velaui.dotnetgeek.club/components?name=VForm#FormMembers)演示增删成员和跨行重复校验。
- [万行表格](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridWindow)支持横向冻结首列和拖动调宽。设置 `VirtualHeight` 后，本地集合按固定行高渲染。远程数据可用 `ItemsProvider` 分页，或用 `WindowProvider` [按需读取十万行流水](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridStream)。
- [编辑记录](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridEdit)演示编辑副本、取消、保存和重试。示例使用内存数据。

## 企业应用

[业务场景接入指南](docs/enterprise.md)介绍表单校验、远程取数、CSV 范围和审批状态的处理方式。

| 场景 | 组件 | 可运行示例 |
| --- | --- | --- |
| 计划与配额 | [VNumberInput](docs/components/VNumberInput.md) · [VTimePicker](docs/components/VTimePicker.md) | [执行计划](https://velaui.dotnetgeek.club/components?name=VTimePicker#ScheduleRule) |
| 组织与权限 | [VMultiSelect](docs/components/VMultiSelect.md) · [VCascader](docs/components/VCascader.md) · [VTreeSelect](docs/components/VTreeSelect.md) | [权限配置](https://velaui.dotnetgeek.club/components?name=VMultiSelect#AccessRule) |
| 项目创建 | [VStepper](docs/components/VStepper.md) | [分步校验](https://velaui.dotnetgeek.club/components?name=VStepper#StepperAsync) |
| 文档管理 | [VFileManager](docs/components/VFileManager.md) | [跨目录选择与归档](https://velaui.dotnetgeek.club/components?name=VFileManager#FilesManage) |
| 任务流转 | [VKanban](docs/components/VKanban.md) · [VTimeline](docs/components/VTimeline.md) | [工单历史](https://velaui.dotnetgeek.club/components?name=VKanban#BoardHistory) |

## 页面模板 Blocks

[打开模板预览](https://velaui.dotnetgeek.club/blocks)。可以切换窄屏、全屏和明暗主题，点击“查看源码”复制 Razor 文件、导入声明和公共样式。将页面示例集成到应用中时，请保留 [MIT 许可声明](LICENSE)。页面示例需要交互式渲染。

| 模板 | 入口文件 | 主要交互 |
| --- | --- | --- |
| [应用外壳](docs/blocks/AppShell.md) | [WorkspaceApp](samples/Vela.Docs/Blocks/WorkspaceApp.razor) | 响应式侧栏、移动抽屉、切换页面、主题和资料联动 |
| [AI 工作区](docs/blocks/AIWorkspace.md) | [AgentWorkspace](samples/Vela.Docs/Blocks/AgentWorkspace.razor) | 会话与模型切换、附件、流式回答、成果预览和确认下载 |
| [仪表盘](docs/blocks/Dashboard.md) | [DashboardBlock](samples/Vela.Docs/Blocks/DashboardBlock.razor) | 周期对比、趋势图、每日明细和 CSV 下载 |
| [身份验证](docs/blocks/Authentication.md) | [AuthBlock](samples/Vela.Docs/Blocks/AuthBlock.razor) | 登录、注册、验证码和找回密码的界面模拟 |
| [个人设置](docs/blocks/Settings.md) | [SettingsBlock](samples/Vela.Docs/Blocks/SettingsBlock.razor) | 资料验证、设备管理、通知偏好与局部主题 |
| [项目管理](docs/blocks/DataManagement.md) | [ProjectsBlock](samples/Vela.Docs/Blocks/ProjectsBlock.razor) | 搜索、增删改、跨页多选、批量归档和恢复 |
| [成员管理](docs/blocks/AdminCenter.md) | [AdminCenter](samples/Vela.Docs/Blocks/AdminCenter.razor) | 添加成员、分配角色、批量启停 |
| [用量分析](docs/blocks/Analytics.md) | [AnalyticsCenter](samples/Vela.Docs/Blocks/AnalyticsCenter.razor) | 周期与模型筛选、统计、图表和导出 |
| [Agent 调度台](docs/blocks/AgentConsole.md) | [AgentConsole](samples/Vela.Docs/Blocks/AgentConsole.razor) | 任务队列、人工审批、容量限制和历史记录 |

在 Blazor 应用中使用 [Router 与 Layout 接入指南](docs/navigation.md)。[工作区布局](samples/Vela.Docs/Workspace/WorkspaceLayout.razor) 将菜单和面包屑绑定到同一份导航树，支持详情页高亮、折叠图标、悬浮子菜单和移动抽屉。

在 `Routes.razor` 的 `Router` 前放置一个 `<VNavigationProgress />`，即可为慢导航显示顶部进度条。文档站和后台模板均已接入。需要等到接口请求完成时，可使用[手动任务与取消](docs/navigation.md#导航进度条)。

VAppShell 是包内布局组件。上表的九个模板由应用复制和维护。单独使用时，WorkspaceApp 需要原有的工作区、仪表盘、身份验证、个人设置与项目管理五个文件。其余八个入口页面均可分别复制。将 [blocks.css](samples/Vela.Docs/wwwroot/blocks.css) 放入应用静态目录，并在 vela.css 后面加载。Vela 的主题变量在模板中继续生效。

模板使用内存示例数据。切换工作区分区保留编辑状态，退出、重置或刷新会清空修改。身份页使用演示密码和固定示例验证码，不提供账户认证或邮件服务，请勿输入真实凭据。正式应用需要接入宿主的身份服务、访问控制与持久化。

## 组件文档

在 [Vela 组件索引](docs/component-index.md) 里按使用场景查找 93 个组件。当前版本提供 204 份组件示例和 9 份页面模板，部分组合示例在多个组件页面展示。

在线[组件目录](https://velaui.dotnetgeek.club/components)提供交互示例、可复制的 Razor 源码、参数与事件表、渲染方式和键盘操作说明。下表链接到同一份数据生成的离线文档。

| 组件 | 典型用法 |
| --- | --- |
| [VAppShell](docs/components/VAppShell.md) | 应用侧栏、顶部操作、桌面折叠与移动端导航 |
| [VButton](docs/components/VButton.md) | 触发操作、提交表单、禁用与加载 |
| [VCard](docs/components/VCard.md) | 组合信息与局部设置 |
| [VBadge](docs/components/VBadge.md) | 行内状态和颜色语义 |
| [VForm](docs/components/VForm.md) | 数据注解、异步校验、动态成员列表、重复提交保护 |
| [VField](docs/components/VField.md) | 字段标签、提示与校验错误关联 |
| [VTextInput](docs/components/VTextInput.md) | 文本绑定、只读和禁用状态 |
| [VSelect](docs/components/VSelect.md) | 原生单选和可空数值绑定 |
| [VCheckbox](docs/components/VCheckbox.md) | 独立多项选择，表单确认与验证 |
| [VSwitch](docs/components/VSwitch.md) | 即时生效的布尔设置 |
| [VAlert](docs/components/VAlert.md) | 操作反馈与失败重试 |
| [VDialog](docs/components/VDialog.md) | 模态确认、焦点管理、邀请表单 |
| [VTabs](docs/components/VTabs.md) | 选项卡、键盘切换、禁用项和状态保留 |
| [VDisclosure](docs/components/VDisclosure.md) | 原生折叠组及外部控制 |

| 进阶组件 | 典型用法 |
| --- | --- |
| [VPopover](docs/components/VPopover.md) | 项目详情、非模态快捷设置与 CloseAsync |
| [VTooltip](docs/components/VTooltip.md) | 按钮与图标的悬停、聚焦说明 |
| [VDropdownMenu](docs/components/VDropdownMenu.md) | 命令选择、键盘导航、禁用和危险操作 |
| [VCombobox](docs/components/VCombobox.md) | 本地过滤、单选值绑定与 EditForm 验证 |
| [VToast](docs/components/VToast.md) | 多条通知、手动关闭、限量与自动过期 |
| [VTable](docs/components/VTable.md) | 强类型行模板、空状态、本地与远程虚拟滚动 |
| [VPagination](docs/components/VPagination.md) | 受控页码、长列表省略、窄屏翻页 |

## AI Agent 应用组件

[打开 AI 工作区](https://velaui.dotnetgeek.club/blocks?name=AIWorkspace) · [模板接入](docs/blocks/AIWorkspace.md) · [Microsoft.Extensions.AI 接入示例](docs/agent-integration.md)

| 组件 | 用法 |
| --- | --- |
| [VConversation](docs/components/VConversation.md) | 按组展示、搜索、选择、创建和重命名会话 |
| [VModelSelector](docs/components/VModelSelector.md) | 切换模型、标注能力和不可用项 |
| [VSuggestion](docs/components/VSuggestion.md) | 把推荐问题填入草稿，触发快捷指令 |
| [VArtifact](docs/components/VArtifact.md) | 切换 Markdown 或自定义预览与可复制源码 |
| [VFileUpload](docs/components/VFileUpload.md) | 文件选择、缩略图、限额、上传进度、取消和重试 |
| [VAgentSteps](docs/components/VAgentSteps.md) | 多步骤进度、人工确认、拒绝和失败恢复 |

文档站通过 IChatClient 接入离线客户端。下载的独立模板可直接使用本地演示函数，或通过 Respond 连接自己的后端。文件示例在内存中处理测试文件，交互式服务器模式会把所选内容传给宿主。不要选择敏感资料。批准操作只显示当前草稿的下载链接。

## AI 原生组件

[打开对话演示](https://velaui.dotnetgeek.club/components?name=VChat) · [复制完整示例](samples/Vela.Docs/Blocks/ChatAssistant.razor) · [异步流接入](samples/Vela.Docs/Blocks/StreamRemote.razor)

| 组件 | 用法 |
| --- | --- |
| [VChat](docs/components/VChat.md) | 多轮消息、阅读历史、自动跟随、空状态与输入区 |
| [VMessage](docs/components/VMessage.md) | 用户、助手、系统角色，自定义头像和消息操作 |
| [VPromptInput](docs/components/VPromptInput.md) | 双向绑定草稿、附件插槽、Enter 发送、Shift + Enter 换行、Esc 停止 |
| [VThinking](docs/components/VThinking.md) | 展开任务的公开进展与用时 |
| [VToolCall](docs/components/VToolCall.md) | 工具输入与结果、失败重试 |
| [VCodeBlock](docs/components/VCodeBlock.md) | 代码、语言标识、行号、折行和复制原文 |
| [VMarkdown](docs/components/VMarkdown.md) | 标题、列表、引用、行内代码和可复制的围栏代码 |
| [VSources](docs/components/VSources.md) | 引用链接、域名和摘要 |
| [VStreamingText](docs/components/VStreamingText.md) | 受控全文更新或异步片段流，支持取消和错误回调 |

交互示例在内存中模拟回答和工具结果，无需 API Key。宿主负责实际模型调用、历史持久化、工具授权和内容脱敏。接入已有流时，将 IAsyncEnumerable&lt;string&gt; 实例保存到字段并传给 VStreamingText 的 Stream。更换或清空实例会取消前一次读取。需要保留停止时的部分回答，可按 ChatAssistant 的写法由父级累积 Text，并用 Streaming 标记生成状态。

包通过 NuGet 引用 Markdig 解析 Markdown。VMarkdown 仅渲染支持的语义元素，原始 HTML 显示为文本，远程图片只显示替代文字。VMarkdown 与 VSources 只为不含用户信息的绝对 HTTP 和 HTTPS 地址生成链接。宿主仍需审核域名和来源，限制输入大小。静态 SSR 可以展示已有内容，快捷键、复制及异步流消费需要交互模式。

## 高级数据组件

| 组件 | 适用场景 | 示例 |
| --- | --- | --- |
| [VDataGrid](docs/components/VDataGrid.md) | 多列排序、筛选、多选、远程分页、固定列、调宽、编辑、虚拟滚动和 CSV 导出 | [项目概览](samples/Vela.Docs/Blocks/GridBasic.razor) · [多选](samples/Vela.Docs/Blocks/GridSelection.razor) · [远程请求](samples/Vela.Docs/Blocks/GridRemote.razor) · [万行表格](samples/Vela.Docs/Blocks/GridWindow.razor) · [编辑](samples/Vela.Docs/Blocks/GridEdit.razor) · [列管理与导出](samples/Vela.Docs/Blocks/GridOperations.razor) · [远程窗口](samples/Vela.Docs/Blocks/GridStream.razor) |
| [VTreeView](docs/components/VTreeView.md) | 单选树、受控展开、禁用节点和键盘导航 | [文件树](samples/Vela.Docs/Blocks/TreeBasic.razor) · [团队目录](samples/Vela.Docs/Blocks/TreeBound.razor) |
| [VVirtualList](docs/components/VVirtualList.md) | 固定行高的本地或远程窗口，按需加载 | [一万条日志](samples/Vela.Docs/Blocks/VirtualLocal.razor) · [十万条记录](samples/Vela.Docs/Blocks/VirtualRemote.razor) |
| [VDateRangePicker](docs/components/VDateRangePicker.md) | 闭区间选择、快捷日期和 EditForm 校验 | [跨月](samples/Vela.Docs/Blocks/RangeBasic.razor) · [预订表单](samples/Vela.Docs/Blocks/RangeForm.razor) · [快捷范围](samples/Vela.Docs/Blocks/RangePreset.razor) |

[发布记录联动示例](https://velaui.dotnetgeek.club/components?name=VDataGrid#ReleaseExplorer)将四个组件组合在一起。先选项目和日期，再勾选批次查看日志。[查看完整源码](samples/Vela.Docs/Blocks/ReleaseExplorer.razor)。

需要完全控制表头和每一行的标记时可继续使用 VTable。VDataGrid 要求稳定的行键和列键，分页由表格管理。VVirtualList 单独处理固定高度的列表。异步示例使用内存中的模拟数据，实际接入需实现数据提供器并传递取消令牌。

## 常用组件

| 组件 | 分组 | 典型用法 |
| --- | --- | --- |
| [VButtonGroup](docs/components/VButtonGroup.md) · 按钮组 | 交互与反馈 | 合并一组紧密相关的操作。 |
| [VToggle](docs/components/VToggle.md) · 切换按钮 | 交互与反馈 | 通过按钮的按下状态表达独立开关。 |
| [VToggleGroup](docs/components/VToggleGroup.md) · 切换组 | 交互与反馈 | 用一排按钮在几种显示方式之间切换。 |
| [VProgress](docs/components/VProgress.md) · 进度条 | 交互与反馈 | 显示任务进度，或在进度未知时显示等待状态。 |
| [VSpinner](docs/components/VSpinner.md) · 加载指示 | 交互与反馈 | 以小型旋转图标表示局部任务正在进行。 |
| [VSkeleton](docs/components/VSkeleton.md) · 骨架屏 | 交互与反馈 | 在加载期间为内容保留空间。 |
| [VAccordion](docs/components/VAccordion.md) · 手风琴 | 交互与反馈 | 将多条可折叠说明组织为单开或多开分组。 |
| [VBubble](docs/components/VBubble.md) · 对话气泡 | 对话 | 为短消息提供自然换行和气泡背景。 |
| [VMarker](docs/components/VMarker.md) · 对话标记 | 对话 | 在会话中插入时间分隔、状态或系统通知。 |
| [VTrace](docs/components/VTrace.md) · 执行记录 | 对话 | 用可折叠时间线展示工具调用、文件变更和公开的执行结果。 |
| [VMessageScroller](docs/components/VMessageScroller.md) · 消息滚动 | 对话 | 在会话底部跟随新增消息，向上阅读时保留浏览位置。 |
| [VQuestionnaire](docs/components/VQuestionnaire.md) · 分步问卷 | 对话 | 把多个问题组织为可回退的步骤，复用现有表单控件。 |
| [VBreadcrumb](docs/components/VBreadcrumb.md) · 面包屑 | 导航 | 显示当前位置以及可返回的上级路径。 |
| [VNavigationMenu](docs/components/VNavigationMenu.md) · 导航菜单 | 导航 | 呈现一组可跳转的站点或章节链接。 |
| [VNavigationProgress](docs/components/VNavigationProgress.md) · 导航进度条 | 导航 | 在页面顶部显示路由切换与并发任务的等待状态。 |
| [VSidebar](docs/components/VSidebar.md) · 侧边栏 | 导航 | 为工作区提供可折叠的导航和辅助信息区。 |
| [VMenubar](docs/components/VMenubar.md) · 菜单栏 | 导航 | 将多组下拉命令组合为一行工具栏。 |
| [VSeparator](docs/components/VSeparator.md) · 分隔线 | 布局与内容 | 在相邻内容间建立清晰的视觉边界。 |
| [VAspectRatio](docs/components/VAspectRatio.md) · 宽高比 | 布局与内容 | 为图片、视频或自定义内容预留固定比例的区域。 |
| [VAvatar](docs/components/VAvatar.md) · 头像 | 布局与内容 | 显示用户图片，缺少图片时以姓名或缩写占位。 |
| [VKbd](docs/components/VKbd.md) · 按键提示 | 布局与内容 | 在文字或操作旁标注快捷键。 |
| [VScrollArea](docs/components/VScrollArea.md) · 滚动区域 | 布局与内容 | 在有限空间中浏览较长的内容。 |
| [VEmpty](docs/components/VEmpty.md) · 空状态 | 布局与内容 | 解释列表为空的原因，并提供下一步操作。 |
| [VItem](docs/components/VItem.md) · 列表项 | 布局与内容 | 在一行中排列标题、描述、图标和操作。 |
| [VDirection](docs/components/VDirection.md) · 文字方向 | 布局与内容 | 在页面局部切换文字流向和逻辑边距。 |
| [VAttachment](docs/components/VAttachment.md) · 附件 | 布局与内容 | 展示文件名称、大小和可选的移除操作。 |
| [VResizable](docs/components/VResizable.md) · 可调整面板 | 布局与内容 | 拖动分隔条，改变两个面板的相对大小。 |
| [VTypography](docs/components/VTypography.md) · 排版 | 布局与内容 | 为富文本片段统一标题、段落、引用和列表间距。 |
| [VCommand](docs/components/VCommand.md) · 命令搜索 | 数据与选择 | 在可搜索的列表中查找并执行一条命令。 |
| [VCarousel](docs/components/VCarousel.md) · 轮播 | 数据与选择 | 按顺序浏览带自定义模板的一组内容。 |
| [VCalendar](docs/components/VCalendar.md) · 日历 | 数据与选择 | 在页面中直接显示月历，用于预约或选择单个日期。 |
| [VChart](docs/components/VChart.md) · 图表 | 数据与选择 | 条形、折线、面积、环形与柱线组合图，支持双系列比较和数据点选择。 |
| [VAlertDialog](docs/components/VAlertDialog.md) · 确认对话框 | 浮层与反馈 | 要求用户确认会产生重要后果的操作。 |
| [VSheet](docs/components/VSheet.md) · 侧滑面板 | 浮层与反馈 | 从侧边打开详细信息或设置。 |
| [VDrawer](docs/components/VDrawer.md) · 底部抽屉 | 浮层与反馈 | 从屏幕下方呈现移动端操作或补充信息。 |
| [VHoverCard](docs/components/VHoverCard.md) · 悬停卡片 | 浮层与反馈 | 悬停或聚焦触发元素时显示丰富的只读预览。 |
| [VContextMenu](docs/components/VContextMenu.md) · 右键菜单 | 浮层与反馈 | 为指定对象提供就地操作。 |
| [VLabel](docs/components/VLabel.md) · 独立标签 | 表单 | 为原生输入或已有控件提供可点击的文字标签。 |
| [VInputGroup](docs/components/VInputGroup.md) · 输入组合 | 表单 | 在同一输入框两侧放置单位、协议或辅助按钮。 |
| [VTextarea](docs/components/VTextarea.md) · 多行输入 | 表单 | 输入备注、任务说明和其他多行内容。 |
| [VSlider](docs/components/VSlider.md) · 滑块 | 表单 | 用原生范围控件调整整数设置。 |
| [VRadioGroup](docs/components/VRadioGroup.md) · 单选组 | 表单 | 从同一组可见选项中选择一个值。 |
| [VDatePicker](docs/components/VDatePicker.md) · 日期选择 | 表单 | 交互模式下使用主题日历，可直接输入日期。 |
| [VInputOtp](docs/components/VInputOtp.md) · 验证码 | 表单 | 使用一个可粘贴、可自动填充的输入框收集数字验证码。 |

浮层使用现代浏览器的原生 Popover API。启用交互后自动加载 `_content/Vela.Blazor/floating.js`。组合框适合本地数据，搜索词不会覆盖已确认的值。表格只渲染传入的记录，分页器只发出页码变更，数据加载和排序由宿主负责。见[可排序的分页示例](samples/Vela.Docs/Blocks/PagedMembers.razor)。

文档元数据保存在 [Library.cs](samples/Vela.Docs/Library.cs)、[Library.Advanced.cs](samples/Vela.Docs/Library.Advanced.cs)、[Library.Common.cs](samples/Vela.Docs/Library.Common.cs)、[Library.Workspace.cs](samples/Vela.Docs/Library.Workspace.cs)、[Library.Data.cs](samples/Vela.Docs/Library.Data.cs)、[Library.Business.cs](samples/Vela.Docs/Library.Business.cs)、[Library.Ai.cs](samples/Vela.Docs/Library.Ai.cs)、[Library.Agent.cs](samples/Vela.Docs/Library.Agent.cs) 和 [Library.Blocks.cs](samples/Vela.Docs/Library.Blocks.cs)。更新示例或参数后，在仓库根目录运行以下命令重新生成文档，并检查公开组件和参数是否有遗漏。

```sh
dotnet run --project samples/Vela.Docs -- --export-docs "$PWD/docs/components"
dotnet run --project samples/Vela.Docs -- --export-blocks "$PWD/docs/blocks"
```

输入组件继承 InputBase，使用 @bind-Value 或同时提供 Value、ValueChanged、ValueExpression。EditForm 的验证规则由宿主提供。静态 SSR 只有原生 HTML 的行为，回调、弹窗和即时状态更新需要交互模式。示例源码位于 samples/Vela.Docs/Blocks，布局样式位于 samples/Vela.Docs/wwwroot/examples.css。

## 图表与数据分析

[VChart 示例](https://velaui.dotnetgeek.club/components?name=VChart)包含[双系列折线图](samples/Vela.Docs/Blocks/ChartLine.razor)、[面积图与点选](samples/Vela.Docs/Blocks/ChartArea.razor)、[环形图](samples/Vela.Docs/Blocks/ChartDonut.razor)和[柱线组合图](samples/Vela.Docs/Blocks/ChartCombo.razor)。默认仍绘制条形图。打开[数据分析中心](https://velaui.dotnetgeek.club/blocks?name=Analytics)，切换模型与周期，查看汇总、趋势、占比和明细联动。

## 主题

[设计系统与主题接入指南](docs/design-system.md)说明变量、作用范围和预览方法。[主题编辑器](https://velaui.dotnetgeek.club/design)提供海松、港湾、鸢尾、沙丘四套预设。可成对设置明暗强调色，调整密度、字体、字号、各组件圆角、焦点描边和动效时长，再下载 vela-theme.css。也可在应用中[直接引用预设](samples/Vela.Docs/Blocks/ThemeScope.razor)。

```razor
<VCard data-vela-theme="system" style="@VTheme.Harbor.Style">
    <VButton>创建项目</VButton>
</VCard>
```

默认跟随系统，局部容器使用 `data-vela-theme="light"`、`"dark"` 或 `"system"`。组件 CSS 放在 vela 层，应用可直接覆盖。使用支持 CSS light-dark() 的现代浏览器。宿主提供字体，主题不会重置 body。

```css
:root {
    --vela-accent: light-dark(#08796a, #5ddeca);
    --vela-radius: 8px;
    --vela-height: 36px;
    --vela-space: 4px;
}
```

## 验证

在仓库根目录运行 `bash tests/verify.sh`，检查 Release 构建、bUnit 测试、API 文档及模板。多渲染模式的测试宿主、浏览器配置、提交前检查见[开发与验证指南](docs/engineering.md)。

运行预览站后在 tests/browser 内执行 `npm ci`、`npx playwright install chromium` 和 `npm test`。也可通过 CHROME_PATH 指定现有浏览器，VELA_URL 指定站点，VELA_SHOTS 指定截图目录。浏览器测试包含交互、响应式布局和 axe 扫描，不能替代人工读屏与跨浏览器验收。Node 仅供测试。设置 VELA_SITE_ONLY=1 可单独运行文档站专项测试。执行 node playground.cjs 可以逐项检查所有示例的页面链接、源码一致性与窄屏布局。

使用 .NET 11 SDK 构建同时包含 `net10.0` 与 `net11.0` 的 NuGet 包。安装两个 SDK 后，执行 `bash tests/nuget.sh` 验证两个目标的组件、Skill 与八种模板组合。使用 `bash tests/package.sh net11.0` 可单独验证指定框架的消费项目。

运行 `bash tests/performance.sh` 可对比万行表格的服务端首屏渲染与分配量，并测量独立 WASM 测试宿主发布后的程序集体积。见[性能基准与使用边界](docs/performance.md)。

## AI Agent 集成

在项目根目录先还原包。安装 [dotnet-package-skills](https://www.nuget.org/packages/dotnet-package-skills) 后，检查来源与预览结果，再将技能同步到 `.agents/skills`。升级组件库后重新同步。

```sh
dotnet restore
dotnet tool install --global dotnet-package-skills --version 0.1.0-beta.26530.1 --allow-roll-forward
dotnet-package-skills install --source MyApp.csproj --dry-run
dotnet-package-skills install --source MyApp.csproj
```

将 MyApp.csproj 替换为直接引用 Vela.Blazor 的项目。工具会检查该项目的所有直接依赖。只需本版 Vela 时，可改用 `dotnet-package-skills install --package Vela.Blazor@0.1.0-preview.5`。参阅 [AI Agent 集成](https://velaui.dotnetgeek.club/agents) 了解六个 Skill、安装目录与验证方法。

| Skill | 适用任务 |
| --- | --- |
| vela-blazor | 组件接入、主题、组件索引与全部示例 |
| vela-forms | 表单验证、树选择和日期范围 |
| vela-data | 表格远程分页、选择和虚拟滚动 |
| vela-navigation | Router、布局、菜单、面包屑和进度条 |
| vela-admin | 后台模板、成员管理与权限 |
| vela-ai | 对话、流式输出、工具状态和重试 |

[维护者验证指南](docs/nuget.md) · [Skill 源码](src/Vela.Blazor/skills)

## 贡献与支持

欢迎通过 [Issues](https://github.com/pluto-arch/VelaUI/issues) 报告问题或提出建议。提交问题时请附上 Vela 版本、.NET SDK 版本、渲染模式和最小复现步骤。请移除令牌、个人数据和服务器地址。提交 PR 前请阅读[开发与验证指南](docs/engineering.md)。

维护者可参考 [NuGet 发布指南](docs/nuget.md) 和[文档站部署指南](docs/deploy-docs.md)。你也可以通过改进示例、翻译文档和提交修复支持项目。

## 许可

Vela 的组件、文档、示例和项目模板采用 [MIT 许可证](LICENSE)。允许商用和闭源集成。分发软件或其实质性部分时，请保留版权和许可声明。第三方依赖沿用各自的许可证。赞助完全自愿，不影响上述权利。
