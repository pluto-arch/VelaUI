# Vela 组件索引

按页面任务选择组件。点击组件名查看 Razor 示例、交互说明和 API 参数，也可以在[文档站](https://velaui.dotnetgeek.club/components)按 Ctrl + K 或 ⌘ + K 搜索。

从完整页面开始，可以先看[带路由的工作区](https://velaui.dotnetgeek.club/workspace)、[项目管理](blocks/DataManagement.md)和 [AI 工作区](blocks/AIWorkspace.md)。

## 搭建页面与导航

| 组件 | 用途 |
| --- | --- |
| [VAppShell · 应用外壳](components/VAppShell.md) | 将品牌、导航、页面内容和常用操作组织为响应式工作区。 |
| [VSidebar · 侧边栏](components/VSidebar.md) | 可折叠的导航容器，移动端模态布局可组合 VSheet。 |
| [VNavigationMenu · 导航菜单](components/VNavigationMenu.md) | 单层链接导航，支持横排与纵排。 |
| [VBreadcrumb · 面包屑](components/VBreadcrumb.md) | 显示当前位置以及可返回的上级路径。 |
| [VNavigationProgress · 导航进度条](components/VNavigationProgress.md) | 在页面顶部显示一条细线，提示用户正在切换页面或等待任务完成。 |
| [VTabs · 选项卡](components/VTabs.md) | 在同一页面的关联视图间切换，保留各面板内的输入与组件状态。 |
| [VMenubar · 菜单栏](components/VMenubar.md) | 多个菜单按钮组成工具栏，使用左右键切换；菜单为单层。 |
| [VCommand · 命令搜索](components/VCommand.md) | 本地文本过滤、方向键与回车执行。全局快捷键由宿主处理。 |
| [VResizable · 可调整面板](components/VResizable.md) | 两个面板，提供水平和垂直方向以及键盘和拖动操作。 |
| [VScrollArea · 滚动区域](components/VScrollArea.md) | 在有限空间中浏览较长的内容。 |

## 组织内容

| 组件 | 用途 |
| --- | --- |
| [VCard · 卡片](components/VCard.md) | 将一组相关信息和操作放在同一个有边界的容器中。 |
| [VItem · 列表项](components/VItem.md) | 在一行中排列标题、描述、图标和操作。 |
| [VAvatar · 头像](components/VAvatar.md) | 显示用户图片，缺少图片时以姓名或缩写占位。 |
| [VBadge · 标签](components/VBadge.md) | 在名称旁用简短文字标明对象的状态。 |
| [VAspectRatio · 宽高比](components/VAspectRatio.md) | 为图片、视频或自定义内容预留固定比例的区域。 |
| [VTypography · 排版](components/VTypography.md) | 局部排版规则，配合语义化 HTML 使用。 |
| [VDirection · 文字方向](components/VDirection.md) | 通过 dir 设置局部方向，不负责内容翻译或日期本地化。 |
| [VSeparator · 分隔线](components/VSeparator.md) | 在相邻内容间建立清晰的视觉边界。 |
| [VAccordion · 手风琴](components/VAccordion.md) | 将多条可折叠说明组织为单开或多开分组。 |
| [VDisclosure · 折叠面板](components/VDisclosure.md) | 按需展开说明、常见问题或次要设置。 |
| [VCarousel · 轮播](components/VCarousel.md) | 模板轮播，支持循环与前后按钮，不含触摸拖动或自动播放。 |
| [VEmpty · 空状态](components/VEmpty.md) | 解释列表为空的原因，并提供下一步操作。 |
| [VKbd · 按键提示](components/VKbd.md) | 在文字或操作旁标注快捷键。 |

## 提供操作与菜单

| 组件 | 用途 |
| --- | --- |
| [VButton · 按钮](components/VButton.md) | 触发操作、提交表单，或在异步任务执行期间阻止重复点击。 |
| [VButtonGroup · 按钮组](components/VButtonGroup.md) | 合并一组紧密相关的操作。 |
| [VToggle · 切换按钮](components/VToggle.md) | 通过按钮的按下状态表达独立开关。 |
| [VToggleGroup · 切换组](components/VToggleGroup.md) | 互斥选择，支持取消。多个独立状态可组合 VToggle。 |
| [VDropdownMenu · 下拉菜单](components/VDropdownMenu.md) | 把与当前对象有关的命令放入菜单。选择后触发回调并关闭。 |
| [VContextMenu · 右键菜单](components/VContextMenu.md) | 针对按钮的右键、轻触和 Shift+F10，单层操作列表。 |
| [VTooltip · 工具提示](components/VTooltip.md) | 用简短的补充文字解释按钮或链接的作用。 |
| [VHoverCard · 悬停卡片](components/VHoverCard.md) | 悬停或聚焦触发元素时显示丰富的只读预览。 |
| [VPopover · 弹出面板](components/VPopover.md) | 在触发按钮旁显示项目详情或少量设置，保留页面上下文。 |

## 创建表单

| 组件 | 用途 |
| --- | --- |
| [VForm · 表单](components/VForm.md) | 在 EditForm 上组合数据注解、异步规则与动态字段。提交时自动禁用字段并拦截重复提交。 |
| [VField · 表单字段](components/VField.md) | 把标签、提示、验证信息关联到同一个输入控件。配合 [VForm](components/VForm.md) 使用异步规则和动态字段。 |
| [VLabel · 独立标签](components/VLabel.md) | 为原生输入或已有控件提供可点击的文字标签。 |
| [VTextInput · 文本输入](components/VTextInput.md) | 单行文本。数值和时间分别见 [VNumberInput](components/VNumberInput.md)、[VTimePicker](components/VTimePicker.md)。 |
| [VTextarea · 多行输入](components/VTextarea.md) | 输入备注、任务说明和其他多行内容。 |
| [VInputGroup · 输入组合](components/VInputGroup.md) | 在同一输入框两侧放置单位、协议或辅助按钮。 |
| [VInputOtp · 验证码](components/VInputOtp.md) | 单输入框采集数字字符串，支持粘贴、自动填充和前导零。 |
| [VNumberInput · 数字输入](components/VNumberInput.md) | 用原生数字框录入金额、配额等十进制数据。 |
| [VCheckbox · 复选框](components/VCheckbox.md) | 在提交前独立勾选一个或多个选项，每个选项对应一个布尔值。 |
| [VRadioGroup · 单选组](components/VRadioGroup.md) | 从同一组可见选项中选择一个值。 |
| [VSwitch · 开关](components/VSwitch.md) | 切换立即生效的双态设置，例如自动保存或邮件通知。 |
| [VSlider · 滑块](components/VSlider.md) | 整数单滑块，使用原生 range。 |
| [VStepper · 分步表单](components/VStepper.md) | 分阶段填写信息，前进时支持异步校验，已完成步骤可以返回修改。 |
| [VQuestionnaire · 分步问卷](components/VQuestionnaire.md) | 按步骤渲染模板，使用表单控件组合单选、多选或文本，宿主保管答案与校验。 |

## 选择选项与日期

| 组件 | 用途 |
| --- | --- |
| [VSelect · 下拉选择](components/VSelect.md) | 原生单选，支持 base-select 的浏览器可显示主题菜单。 |
| [VCombobox · 组合框](components/VCombobox.md) | 从本地列表中过滤并选择一项。搜索显示文字，表单保存选项值。 |
| [VMultiSelect · 多选下拉](components/VMultiSelect.md) | 在可搜索的选项面板中选择多项并限制数量。 |
| [VCascader · 级联选择](components/VCascader.md) | 按层级逐步选择，向表单回写最终叶子键。 |
| [VTreeSelect · 树形选择](components/VTreeSelect.md) | 在下拉树中搜索、单选或跨分支多选。搜索时自动展开匹配节点的父级。 |
| [VCalendar · 日历](components/VCalendar.md) | 周起始日可配置的公历，支持单日选择、范围约束、方向键。日期区间使用 [VDateRangePicker](components/VDateRangePicker.md)。 |
| [VDatePicker · 日期选择](components/VDatePicker.md) | 使用跟随主题的日历选择日期，也可以直接输入。 |
| [VDateRangePicker · 日期范围](components/VDateRangePicker.md) | 在字段下方的月历中选取一段日期，支持跨月、反向选择和同一天。 |
| [VTimePicker · 时间选择](components/VTimePicker.md) | 使用本地时钟录入时间，支持秒和跨午夜时段。 |

## 浏览和管理数据

| 组件 | 用途 |
| --- | --- |
| [VTable · 表格](components/VTable.md) | 用强类型行模板呈现列表，保留原生表头和单元格语义。 |
| [VDataGrid · 数据表格](components/VDataGrid.md) | 排序、搜索、分页、跨页多选、远程取数、固定首列、列宽调整、编辑、多列排序、列管理、CSV 导出及本地与远程虚拟滚动。自定义行可组合 VTable 与 VPagination。 |
| [VPagination · 分页](components/VPagination.md) | 根据记录总数显示页码，应用决定如何切片或请求下一页数据。 |
| [VVirtualList · 虚拟滚动](components/VVirtualList.md) | 使用固定高度的可视窗口浏览大列表，只渲染屏幕附近的行。 |
| [VTreeView · 树形视图](components/VTreeView.md) | 用可展开的层级节点浏览文件、组织和分类，分别维护焦点、单选值与展开状态。 |
| [VFileManager · 文件管理器](components/VFileManager.md) | 展示目录层次、面包屑、文件搜索、选择和自定义操作。 |
| [VFileUpload · 文件上传](components/VFileUpload.md) | 选择文件，显示图片缩略图和上传进度，支持取消、重试与移除。 |
| [VKanban · 任务看板](components/VKanban.md) | 按工作状态组织卡片，支持跨列拖动、键盘和触屏移动。 |
| [VTimeline · 时间轴](components/VTimeline.md) | 按提供的顺序展示历史、任务进度与事件详情。 |
| [VChart · 图表](components/VChart.md) | 条形、双系列折线与面积、环形、柱线组合图。支持非负数值、同单位对比和点选，未覆盖任意多轴与缩放。 |

## 展示反馈与确认操作

| 组件 | 用途 |
| --- | --- |
| [VAlert · 消息提示](components/VAlert.md) | 在操作附近展示结果、风险或可恢复的错误。 |
| [VToast · 轻提示](components/VToast.md) | 在视口边缘短暂显示操作结果，不抢走输入焦点。 |
| [VDialog · 对话框](components/VDialog.md) | 以模态方式请求用户确认、填写信息或完成一项短任务。 |
| [VAlertDialog · 确认对话框](components/VAlertDialog.md) | 要求用户确认会产生重要后果的操作。 |
| [VSheet · 侧滑面板](components/VSheet.md) | 行首或行尾侧滑，底部弹层用 VDrawer。 |
| [VDrawer · 底部抽屉](components/VDrawer.md) | 底部模态面板，支持关闭和 Esc，未实现手势拖拽。 |
| [VProgress · 进度条](components/VProgress.md) | 显示任务进度，或在进度未知时显示等待状态。 |
| [VSpinner · 加载指示](components/VSpinner.md) | 以小型旋转图标表示局部任务正在进行。 |
| [VSkeleton · 骨架屏](components/VSkeleton.md) | 在加载期间为内容保留空间。 |

## 构建对话界面

| 组件 | 用途 |
| --- | --- |
| [VChat · 对话容器](components/VChat.md) | 组合多轮消息、工具记录、流式回答和输入框。阅读历史时暂停自动滚动。 |
| [VConversation · 历史会话](components/VConversation.md) | 按分组浏览、搜索和重命名会话，使用稳定的标识切换上下文。 |
| [VMessage · 对话消息](components/VMessage.md) | 作者、时间、正文和操作，支持用户、助手与系统角色。 |
| [VMessageScroller · 消息滚动](components/VMessageScroller.md) | 支持追加跟随、暂停跟随和回到底部。没有历史分页锚定与虚拟化。 |
| [VBubble · 对话气泡](components/VBubble.md) | 为短消息提供自然换行和气泡背景。 |
| [VMarker · 对话标记](components/VMarker.md) | 在会话中插入时间分隔、状态或系统通知。 |
| [VPromptInput · 消息输入](components/VPromptInput.md) | 带有发送、停止、附件与工具插槽的多行消息输入框。 |
| [VModelSelector · 模型选择](components/VModelSelector.md) | 用原生选择框切换可用模型，显示当前模型的能力。 |
| [VSuggestion · 快捷建议](components/VSuggestion.md) | 把推荐问题或快捷指令呈现为一组可换行的按钮。 |
| [VAttachment · 附件](components/VAttachment.md) | 显示文件信息、链接和移除按钮，上传由宿主负责。 |
| [VMarkdown · 格式化回答](components/VMarkdown.md) | 将 Markdown 回答渲染为语义化内容，代码围栏自动使用 VCodeBlock。 |
| [VCodeBlock · 代码块](components/VCodeBlock.md) | 支持复制、语言标识、行号和折行，不含语法着色。 |
| [VStreamingText · 流式文本](components/VStreamingText.md) | 展示逐步更新的文本，或直接消费异步字符串片段。 |

## 跟踪 Agent 任务与成果

| 组件 | 用途 |
| --- | --- |
| [VAgentSteps · 任务步骤](components/VAgentSteps.md) | 按顺序显示任务进度，向宿主报告人工确认、拒绝和重试请求。 |
| [VThinking · 思考状态](components/VThinking.md) | 显示任务进度、用时以及可展开的公开摘要。 |
| [VToolCall · 工具调用](components/VToolCall.md) | 呈现一次工具调用的状态、输入、输出和失败恢复操作。 |
| [VTrace · 执行记录](components/VTrace.md) | 展示应用提供的公开执行记录，不连接 Agent 服务。 |
| [VSources · 参考来源](components/VSources.md) | 以有序列表显示回答引用的来源、域名与摘要。 |
| [VArtifact · 生成成果](components/VArtifact.md) | 在同一面板中查看生成成果、切换源码并复制原文。 |
