# Vela 与 shadcn/ui 组件对照

沿用上一阶段查看的 [shadcn/ui Components](https://ui.shadcn.com/docs/components) 主目录为参照。本表保留 66 个参考项。Vela 现有 93 个公共组件，其中 [VTreeView](components/VTreeView.md) 和 [VVirtualList](components/VVirtualList.md) 提供额外的数据浏览能力。[VAppShell](components/VAppShell.md) 提供应用布局，另有 [九份可复制的页面模板](../README.md#页面模板-blocks)。表中按场景归类，API 和行为以各自的 Vela 文档为准。[AI 原生组件](../README.md#ai-原生组件)和 [AI Agent 应用组件](../README.md#ai-agent-应用组件)另列，单独的 AI Elements 目录不计入本表。

在[文档站](https://velaui.dotnetgeek.club/components)按 Ctrl + K 或 ⌘ + K 搜索。离线文档包含可编译的 Razor 示例、参数默认值和渲染要求。

| 参考项 | Vela 文档 | 本版支持范围 |
| --- | --- | --- |
| Accordion | [VAccordion](components/VAccordion.md) | 将多条可折叠说明组织为单开或多开分组。 |
| Alert | [VAlert](components/VAlert.md) | 在操作附近展示结果、风险或可恢复的错误。 |
| Alert Dialog | [VAlertDialog](components/VAlertDialog.md) | 要求用户确认会产生重要后果的操作。 |
| Aspect Ratio | [VAspectRatio](components/VAspectRatio.md) | 为图片、视频或自定义内容预留固定比例的区域。 |
| Attachment | [VAttachment](components/VAttachment.md) | 显示文件信息、链接和移除按钮，上传由宿主负责。 |
| Avatar | [VAvatar](components/VAvatar.md) | 显示用户图片，缺少图片时以姓名或缩写占位。 |
| Badge | [VBadge](components/VBadge.md) | 在名称旁用简短文字标明对象的状态。 |
| Breadcrumb | [VBreadcrumb](components/VBreadcrumb.md) | 显示当前位置以及可返回的上级路径。 |
| Bubble | [VBubble](components/VBubble.md) | 为短消息提供自然换行和气泡背景。 |
| Button | [VButton](components/VButton.md) | 触发操作、提交表单，或在异步任务执行期间阻止重复点击。 |
| Button Group | [VButtonGroup](components/VButtonGroup.md) | 合并一组紧密相关的操作。 |
| Calendar | [VCalendar](components/VCalendar.md) | 周起始日可配置的公历，支持单日选择、范围约束、方向键。日期区间使用 [VDateRangePicker](components/VDateRangePicker.md)。 |
| Card | [VCard](components/VCard.md) | 将一组相关信息和操作放在同一个有边界的容器中。 |
| Carousel | [VCarousel](components/VCarousel.md) | 模板轮播，支持循环与前后按钮，不含触摸拖动或自动播放。 |
| Chart | [VChart](components/VChart.md) | 条形、双系列折线与面积、环形、柱线组合图。支持非负数值、同单位对比和点选，未覆盖任意多轴与缩放。 |
| Checkbox | [VCheckbox](components/VCheckbox.md) | 在提交前独立勾选一个或多个选项，每个选项对应一个布尔值。 |
| Code Block | [VCodeBlock](components/VCodeBlock.md) | 支持复制、语言标识、行号和折行，不含语法着色。 |
| Collapsible | [VDisclosure](components/VDisclosure.md) | 按需展开说明、常见问题或次要设置。 |
| Combobox | [VCombobox](components/VCombobox.md) | 从本地列表中过滤并选择一项。搜索显示文字，表单保存选项值。 |
| Command | [VCommand](components/VCommand.md) | 本地文本过滤、方向键与回车执行。全局快捷键由宿主处理。 |
| Context Menu | [VContextMenu](components/VContextMenu.md) | 针对按钮的右键、轻触和 Shift+F10，单层操作列表。 |
| Data Table | [VDataGrid](components/VDataGrid.md) | 排序、搜索、分页、跨页多选、远程取数、固定首列、列宽调整、编辑、多列排序、列管理、CSV 导出及本地与远程虚拟滚动。自定义行可组合 VTable 与 VPagination。 |
| Date Picker | [VDatePicker](components/VDatePicker.md) + [VDateRangePicker](components/VDateRangePicker.md) | 单日使用主题日历，静态 SSR 保留原生输入，区间使用交互月历并绑定 VDateRange?。 |
| Dialog | [VDialog](components/VDialog.md) | 以模态方式请求用户确认、填写信息或完成一项短任务。 |
| Direction | [VDirection](components/VDirection.md) | 通过 dir 设置局部方向，不负责内容翻译或日期本地化。 |
| Drawer | [VDrawer](components/VDrawer.md) | 底部模态面板，支持关闭和 Esc，未实现手势拖拽。 |
| Dropdown Menu | [VDropdownMenu](components/VDropdownMenu.md) | 把与当前对象有关的命令放入菜单。选择后触发回调并关闭。 |
| Empty | [VEmpty](components/VEmpty.md) | 解释列表为空的原因，并提供下一步操作。 |
| Field | [VField](components/VField.md) | 把标签、提示、验证信息关联到同一个输入控件。配合 [VForm](components/VForm.md) 使用异步规则和动态字段。 |
| Hover Card | [VHoverCard](components/VHoverCard.md) | 悬停或聚焦触发元素时显示丰富的只读预览。 |
| Input | [VTextInput](components/VTextInput.md) | 单行文本。数值和时间分别见 [VNumberInput](components/VNumberInput.md)、[VTimePicker](components/VTimePicker.md)。 |
| Input Group | [VInputGroup](components/VInputGroup.md) | 在同一输入框两侧放置单位、协议或辅助按钮。 |
| Input OTP | [VInputOtp](components/VInputOtp.md) | 单输入框采集数字字符串，支持粘贴、自动填充和前导零。 |
| Item | [VItem](components/VItem.md) | 在一行中排列标题、描述、图标和操作。 |
| Kbd | [VKbd](components/VKbd.md) | 在文字或操作旁标注快捷键。 |
| Label | [VLabel](components/VLabel.md) | 为原生输入或已有控件提供可点击的文字标签。 |
| Marker | [VMarker](components/VMarker.md) | 在会话中插入时间分隔、状态或系统通知。 |
| Menubar | [VMenubar](components/VMenubar.md) | 多个菜单按钮组成工具栏，使用左右键切换；菜单为单层。 |
| Message | [VMessage](components/VMessage.md) | 作者、时间、正文和操作，支持用户、助手与系统角色。 |
| Message Scroller | [VMessageScroller](components/VMessageScroller.md) | 支持追加跟随、暂停跟随和回到底部。没有历史分页锚定与虚拟化。 |
| Native Select | [VSelect](components/VSelect.md) | 原生单选，支持 base-select 的浏览器可显示主题菜单。 |
| Navigation Menu | [VNavigationMenu](components/VNavigationMenu.md) | 单层链接导航，支持横排与纵排。 |
| Pagination | [VPagination](components/VPagination.md) | 根据记录总数显示页码，应用决定如何切片或请求下一页数据。 |
| Popover | [VPopover](components/VPopover.md) | 在触发按钮旁显示项目详情或少量设置，保留页面上下文。 |
| Progress | [VProgress](components/VProgress.md) | 显示任务进度，或在进度未知时显示等待状态。 |
| Questionnaire | [VQuestionnaire](components/VQuestionnaire.md) | 按步骤渲染模板，使用表单控件组合单选、多选或文本，宿主保管答案与校验。 |
| Radio Group | [VRadioGroup](components/VRadioGroup.md) | 从同一组可见选项中选择一个值。 |
| Resizable | [VResizable](components/VResizable.md) | 两个面板，提供水平和垂直方向以及键盘和拖动操作。 |
| Scroll Area | [VScrollArea](components/VScrollArea.md) | 在有限空间中浏览较长的内容。 |
| Select | [VSelect](components/VSelect.md) + [VCombobox](components/VCombobox.md) | 原生单选，或使用可搜索的本地单选框。多选与分层选择见 [VMultiSelect](components/VMultiSelect.md)、[VCascader](components/VCascader.md)、[VTreeSelect](components/VTreeSelect.md)。 |
| Separator | [VSeparator](components/VSeparator.md) | 在相邻内容间建立清晰的视觉边界。 |
| Sheet | [VSheet](components/VSheet.md) | 行首或行尾侧滑，底部弹层用 VDrawer。 |
| Sidebar | [VSidebar](components/VSidebar.md) | 可折叠的导航容器，移动端模态布局可组合 VSheet。 |
| Skeleton | [VSkeleton](components/VSkeleton.md) | 在加载期间为内容保留空间。 |
| Slider | [VSlider](components/VSlider.md) | 整数单滑块，使用原生 range。 |
| Spinner | [VSpinner](components/VSpinner.md) | 以小型旋转图标表示局部任务正在进行。 |
| Switch | [VSwitch](components/VSwitch.md) | 切换立即生效的双态设置，例如自动保存或邮件通知。 |
| Table | [VTable](components/VTable.md) | 用强类型行模板呈现列表，保留原生表头和单元格语义。 |
| Tabs | [VTabs](components/VTabs.md) | 在同一页面的关联视图间切换，保留各面板内的输入与组件状态。 |
| Textarea | [VTextarea](components/VTextarea.md) | 输入备注、任务说明和其他多行内容。 |
| Toast | [VToast](components/VToast.md) | 在视口边缘短暂显示操作结果，不抢走输入焦点。 |
| Toggle | [VToggle](components/VToggle.md) | 通过按钮的按下状态表达独立开关。 |
| Toggle Group | [VToggleGroup](components/VToggleGroup.md) | 互斥选择，支持取消。多个独立状态可组合 VToggle。 |
| Tooltip | [VTooltip](components/VTooltip.md) | 用简短的补充文字解释按钮或链接的作用。 |
| Trace | [VTrace](components/VTrace.md) | 展示应用提供的公开执行记录，不连接 Agent 服务。 |
| Typography | [VTypography](components/VTypography.md) | 局部排版规则，配合语义化 HTML 使用。 |
