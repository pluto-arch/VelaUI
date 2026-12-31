# Vela 企业应用接入指南

从[快速开始](../README.md#快速开始)接入组件库。下列示例使用交互式渲染和内存数据，刷新后重置。在页面模板的“查看源码”中复制 Razor 文件到应用，并在 vela.css 后加载 blocks.css。可在[在线文档站](https://velaui.dotnetgeek.club/blocks)切换窄屏和深色模式。

## 成员与权限

[成员管理](blocks/AdminCenter.md)把成员邮箱作为演示行键。试着添加成员、按部门筛选、跨页勾选，再批量停用。接入真实目录时建议用稳定的成员 ID。搜索条件改变后仍保留选中项，执行批量操作前应展示所影响的总人数。部分失败时只清除已成功的 ID，并展示其余项目的处理结果。

[权限配置](../samples/Vela.Docs/Blocks/AccessRule.razor)展示了三种选择方式。

- [VTreeSelect](components/VTreeSelect.md) 适合从组织树中选择可见范围。开启 LeafOnly 后只能提交末级分组。[搜索目录](../samples/Vela.Docs/Blocks/TreeSearch.razor)演示自动展开匹配路径。[跨部门多选](../samples/Vela.Docs/Blocks/TreeMultiple.razor)演示用 Multiple、Searchable 和 `@bind-Values` 绑定数组并校验。
- [VCascader](components/VCascader.md) 适合按层级定位一个末级分组。更换上级后绑定值立即变为 null，选到叶子才回写新键。两种控件都要求整棵树内的键唯一。
- [VMultiSelect](components/VMultiSelect.md) 的初始值可用 `string[] Permissions = []`。至少选一项可用 `[MinLength(1)]`。禁用且已选的项在点击“清空”时保留。应用保存时还需核对目标分组、操作者和允许分配的权限。

## 计划、预算和分步申请

[执行计划](../samples/Vela.Docs/Blocks/ScheduleRule.razor)用 [VNumberInput](components/VNumberInput.md) 编辑可空十进制数，用 [VTimePicker](components/VTimePicker.md) 设置本地时刻。把输入框放在 VForm 的 VField 中可显示解析错误。数字步长以 Min 或零为起点。夜班时间可以设为 22 点到次日 6 点。时间只包含时分秒，日期、时区和夏令时规则由应用决定。

[分步申请](../samples/Vela.Docs/Blocks/StepperAsync.razor)通过 [VStepper](components/VStepper.md) 的 ValidateStep 校验配额。每一步从零开始编号，切换时会重建当步内容，把草稿放在父组件中。前进和完成都会调用校验，返回 null 表示通过。将取消令牌传给查询，最终写入放在 OnFinish。完成后可像[创建项目](../samples/Vela.Docs/Blocks/StepperBasic.razor)一样切换到结果页。

## 用量分析与大表格

[用量分析](blocks/Analytics.md)将统计周期和模型范围同时应用到指标、图表和导出明细。根据数据规模为 [VDataGrid](components/VDataGrid.md) 选择一个来源。

| 来源 | 请求范围 | CSV 导出 |
| --- | --- | --- |
| [Items](../samples/Vela.Docs/Blocks/GridOperations.razor) | 本地集合，VirtualHeight 可限制渲染行数 | 全部匹配记录，按排序结果导出 |
| [ItemsProvider](../samples/Vela.Docs/Blocks/GridRemote.razor) | Page 从 1 开始，PageSize 指定每页数量 | 仅当前页 |
| [WindowProvider](../samples/Vela.Docs/Blocks/GridStream.razor) | 需要 VirtualHeight，StartIndex 从 0 开始，Count 为本次请求上限 | 不允许启用 Exportable，全量导出由后端负责 |

1. 先应用可见范围和 Search，统计匹配总数。按 Sorts 顺序处理主次排序，将列键映射到允许的字段。最后用唯一 ID 确保相同值的行顺序稳定。旧分页接口仍能读取第一项 SortKey 和 Descending。
2. 对排好序的结果截取窗口。返回 `new VGridResult<TItem>(rows, filteredTotal)`。请求超出末尾时返回空行和真实总数。把 CancellationToken 一直传给实际查询。数据变化后可调用 RefreshAsync 重新加载。
3. 设置合适的 RowHeight，避免单元格换行改变行高。窗口包含可见区附近的预加载行。需要完全控制行标记时，可参考 [VTable 远程窗口](../samples/Vela.Docs/Blocks/TableRemote.razor)。
4. 打开 MultiSort 后按点击顺序追加排序条件，同列依次升序、降序、取消。ColumnPicker 隐藏列时会移除其排序条件。隐藏列仍可参与本地搜索。避免向浏览器发送操作者无权读取的字段。
5. Exportable 使用可见列的 Value 生成 CSV，不包含单元格模板标记。VGridCsv.Write 处理引号、逗号和换行，数值使用固定文化格式。大批量导出应在服务端按同一筛选、排序和列权限生成。

可在[十万行流水](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridStream)中滚动到底，搜索 66881，点击“模拟窗口失败”再重新加载。示例按请求计算行号，未连接数据库。

## 任务流转与文件操作

[Agent 调度台](blocks/AgentConsole.md)演示待审任务的锁定、批准或拒绝、队列容量与历史记录。可用拖放或下拉框移动卡片。[VKanban](components/VKanban.md) 通过 OnMove 传递 CardId、From 和 To。接入真实队列时，服务端检查审批结果、当前阶段与容量，成功后再更新 Items 并追加 [VTimeline](components/VTimeline.md) 记录。发生并发冲突时重新读取任务。示例不会调用模型或执行发布。

[文件管理器](components/VFileManager.md)接收扁平的文件元数据，ParentId 为 null 的项位于根目录。搜索仅作用于当前目录，SelectedIds 可以跨目录保留。参考[选择与归档](../samples/Vela.Docs/Blocks/FilesManage.razor)，文件移除后同步清理选中键。上传、下载、文件访问授权和实际存储由应用提供。
