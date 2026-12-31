# Vela.Blazor component contracts

Import `@using Vela.Blazor` in Razor. Load `_content/Vela.Blazor/vela.css` once in the host with static web assets enabled. There is no service registration step. Use the host's existing typography. No Tailwind or JS setup is required.

- VButton accepts ChildContent, OnClick (MouseEventArgs), Loading, Disabled, Type (VButtonType.Button, Submit, Reset), Variant (VVariant.Primary, Secondary, Outline, Ghost, Danger) and Size (VSize.Small, Medium, Large). Use Type="VButtonType.Submit" inside EditForm. Keep an in-flight guard in your handler.
- VForm<TModel> wraps EditForm with data annotations. Specify TModel for method groups. ValidateAsync returns a list of VFormError with optional FieldIdentifier. Pass the cancellation token through, use OnValidSubmit for persistence.
- VField wraps one control. Set Label. Id, Hint and Error are optional. Put the HTML id on VField when wrapping. The field links its input, label, hint and error, showing one error from EditContext unless Error overrides it. Do not duplicate it with ValidationMessage.
- Use @bind-Value with VTextInput (string, native change), VSelect (single TValue, native option children), VSwitch (bool, put inside a label). Each uses InputBase and accepts native input attributes. Supply ValueExpression if binding manually. VSelect accepts ParsingErrorMessage. For native SSR form posts prefer Items (VOption[]) so the correct option is marked selected on validation errors. The host provides FormName and SupplyParameterFromForm.
- Localized labels default to null and resolve from a cascading VelaLocale, then CurrentUICulture. Prefer existing explicit labels. Use VelaLocale.Chinese or VelaLocale.English with init-only overrides inside the interactive root. See CalendarLocale.razor.txt.
- VCheckbox uses @bind-Value (bool) for choices confirmed on submit. Pair it with VField or a wrapping label. To require acceptance, validate true rather than only requiring a non-null value. Use VSwitch for settings that apply immediately.
- VTabs takes Label, Items (IReadOnlyList<VTab>) and a RenderFragment<VTab> via ChildContent. Each VTab(Value, Label, Disabled = false) needs a stable unique nonempty string value. Optionally use @bind-Value (string). Interactive mode enables switching and keyboard navigation. Panels stay mounted even when hidden.
- VDisclosure takes Summary, ChildContent and an optional initial Open. Use the same Name for a native, mutually exclusive group in static SSR, or use @bind-Open without Name to control the panel in interactive mode.
- VDialog needs an interactive ancestor, Title and @bind-Open (bool). Optional CloseLabel defaults to 关闭. Busy disables Escape and close. Use autofocus on the initial input. Put actions in ChildContent. No dialog service is needed.
- VCard accepts ChildContent. VBadge and VAlert accept ChildContent and Tone (VTone.Neutral, Accent, Success, Warning, Danger). VAlert optionally takes Title.
- Prefer Class on non-input components and class on inputs. For one-off customization use a wrapper with --vela-accent, --vela-radius, --vela-height or --vela-space. For a scoped theme set data-vela-theme="dark", "light" or "system" on that wrapper. Prefer light-dark() pairs to fixed colors. Do not reach into generated DOM positions.

## Design tokens

- Use VTheme.Default, VTheme.Harbor, VTheme.Iris or VTheme.Dune with data-vela-theme and style="@VTheme.Harbor.Style". Customize immutable records with `with`. VTheme.Css exports the stylesheet. Use VTypeface and Speed (0 to 300 ms) for typography and transitions. Respect reduced motion.

- Load the application theme after vela.css. Set custom properties on a wrapper for a local theme. For a global override that includes nested theme boundaries use both :root and [data-vela-theme]. Respect the host's current theme and render mode.
- Default controls have --vela-height: 36px, --vela-space: 4px and --vela-radius: 8px. VCard and VDialog use --vela-panel-radius when set, otherwise the control radius plus 4px. --vela-font defaults to 14px. Optional --vela-font-sm and --vela-font-lg override the derived small and large sizes.
- VButton defaults to an ink primary button. Set --vela-primary and --vela-on-primary together to change its fill and text. Preserve visible keyboard focus using --vela-focus-width (default 2px). Check both color schemes with real text, focus and disabled states. The design editor exports these settings as CSS. Vela needs no runtime theme provider.

## Overlays and data

- VPopover takes Label, ChildContent, Placement (VPlacement.Bottom or Top), Variant and Disabled. Use an @ref and await CloseAsync() after applying changes. Use VDialog for a modal.
- VTooltip wraps one focusable button or link. Provide Text, optionally Delay (ms) and Placement. Give icon buttons their own accessible label. VDropdownMenu takes Label, Items (VMenuItem with unique Value, Label, optional Disabled and Danger) and OnSelect (string value).
- VCombobox is a single-select InputBase<string?>. Use VField, @bind-Value and Items (VOption with unique string Value, Label, optional Disabled). Filtering is local by label. The hidden form field posts the value. For static forms prefer VSelect. These four overlays use the native Popover API and load floating.js on interactive render.
- Place one VToast per notification position, use @ref, then await ShowAsync(message, tone, duration) or ClearAsync(). Duration is in milliseconds, zero keeps the message until dismissed. MaxVisible defaults to three.
- VTable<TItem> needs Caption, Items, ColumnCount, Header (th cells) and RowTemplate (td/th cells). Optional RowKey must be unique. Provide EmptyContent or use the default. Sort the data before slicing. VPagination uses TotalItems, PageSize and one-based @bind-Page. Reset the page after filtering or sorting. Do not page an already paged server result twice.

## Forms, layout and conversations

- VTextarea and VInputOtp take @bind-Value (string?). OTP keeps leading zeros. VSlider binds int. VDatePicker binds DateOnly?. Use VField to associate a label and error with a single input. VRadioGroup takes its own Label and Options (VOption[]). Use ValidationMessage for group errors. VCalendar uses DateOnly? without InputBase.
- VToggle uses @bind-Pressed. VToggleGroup takes Label, Options and a single string @bind-Value. Use VButtonGroup to group independent actions. VCommand takes Label, Options and OnSelect. VContextMenu takes Items (VMenuItem[]) while VMenubar takes Menus (VMenu[]).
- VSheet, VDrawer and VAlertDialog share VDialog's Title and @bind-Open. Use OnConfirm for confirmation. VHoverCard is a read-only preview. Use VPopover for focusable content.
- VAccordion and VTrace use VSection(Title, Text) via Items and Steps respectively. VBreadcrumb and VNavigationMenu use VLink(Label, Href). VResizable has First and Second fragments. VCarousel uses a generic item template. VChart defaults to horizontal bars with VDataPoint(Label, Value). All values must be non-negative.
- VChartKind.Line and Area allow an optional Comparison with identical labels in the same order. Combo requires it. Use SeriesName and ComparisonName with one shared Unit. Donut computes shares from the total and rejects Max. OnSelect receives the primary point when pinned. Provide accessible titles and preserve the numeric alternative.
- VMessageScroller follows appended messages when pinned. VMessage takes Author and ChildContent. Supply public event summaries for VTrace. VQuestionnaire takes Steps, a zero-based ChildContent template, CanAdvance and OnFinish. Keep form values outside changing templates.

## AI conversations

- VChat accepts Header, ChildContent, EmptyContent, Composer and a short Status announcement. Set Empty for a zero-length history. Use stable keys for messages. VMessage requires Author. Role takes VMessageRole.User, Assistant, System or Default. Default preserves Outgoing. Avatar and Actions are fragments.
- VPromptInput uses optional @bind-Value and OnSend(string). Preserve whitespace. The component clears the draft on submission. Set Busy during generation and use OnStop to cancel the host request. Tools and Attachments are presentation slots. Enter sends, Shift+Enter inserts a newline and Escape requests cancellation.
- VThinking and VToolCall take VRunState (Pending, Running, Completed, Failed, Cancelled) and optional @bind-Open. Supply public summaries and sanitized Input, Output and Error strings. Handle OnRetry in the application.
- VStreamingText accepts Text and Streaming, or a stable IAsyncEnumerable<string> Stream. Changing the instance cancels the previous read. Honor the cancellation token. OnCompleted(string) and OnError(Exception) report the current stream result. Use Markdown for formatted output.
- VMarkdown takes Text, HeadingLevel and WrapCode. It renders an allowlist of elements and uses VCodeBlock for code fences. Avoid MarkupString for model output. VCodeBlock takes Text, Title, Language, LineNumbers and Wrap. VSources takes Items of VSource(Title, Url, Description). Check external destinations in the host.

## Agent applications

- VConversation binds Value to a stable Id from VConversationItem(Id, Title, Group). Apply the replacement item from OnRename and handle OnCreate in the host. Cancel active requests and isolate drafts when switching history.
- VModelSelector binds Value to a VModelOption(Id, Name, Capabilities, Disabled) Id. Use Details to render the selected model. VSuggestion takes VOption entries and passes Value to OnSelect. Fill the draft before submitting sensitive requests.
- VArtifact takes Title, Source and Language. Default preview supports Markdown and plain text. Preview is a RenderFragment<string>. Keep it trusted. View is preview or source. Hidden source is still in the page.
- VFileUpload requires an asynchronous Upload callback. Consume VUploadRequest.Content within that callback. Pass CancellationToken through, report integers via Progress.Report and handle OnRemove by Id. Each selection replaces the previous batch. Validate data and enforce storage policies on the server.
- VAgentSteps takes VAgentStep(Id, Title, State, Detail, RequiresApproval) items. OnDecision receives VAgentDecision(StepId, Approved) for pending approval steps. OnRetry receives a failed step Id. Revalidate authorization server-side before executing any action.
- AgentWorkspace.razor.txt uses the shared block styles and runs standalone. The optional Respond delegate consumes AgentWorkspace.Request and CancellationToken and returns IAsyncEnumerable<string> deltas. The sample holds data in memory and approval only prepares a local download.

## Advanced data

- VDataGrid<TItem> needs Caption, Columns (VGridColumn<TItem> with Key, Title, Value, Sortable, Searchable) and a stable string RowKey. Choose exactly one of Items, ItemsProvider (paging) or WindowProvider (virtual scrolling). Initialize string[] to [] and use @bind-SelectedKeys for cross-page selection. CellTemplate receives a VGridCell with Item, Column, Value. The paged provider receives VGridQuery and CancellationToken. Use Search, SortKey and Descending before slicing by one-based Page and PageSize. Return VGridResult<TItem>(rows, filteredTotal). Use RefreshAsync() to reload. VTable and VDataGrid support VirtualHeight and RowHeight for fixed-height local rows. VDataGrid accepts FreezeFirstColumn, Resizable, and EditTemplate paired with CreateDraft and SaveAsync. Return null for success, otherwise an error string.
- VTreeView takes Label and Items (VTreeNode with unique Key, Label, optional Children and Disabled). Bind @bind-Value to string? and @bind-ExpandedKeys to string[]. Keep NodeTemplate free of nested interactive elements.
- VVirtualList<TItem> renders a fixed-height ChildContent template. Specify Label, Height, ItemSize and one of Items or ItemsProvider. Import Microsoft.AspNetCore.Components.Web.Virtualization for providers. Fetch the requested zero-based StartIndex and Count using CancellationToken. Return ItemsProviderResult<TItem>(window, total). Call RefreshAsync() for external changes.
- VDateRangePicker uses @bind-Value with VDateRange?, including in interactive EditForm. Pass DateOnly? Min and Max. VDateRange sorts endpoints and counts both dates in Days. Clear writes null. Use VField for labels and validation.

- For remote scrolling, provide VirtualHeight and WindowProvider. VDataGrid passes VGridWindow and a cancellation token. VTable takes an ItemsProviderDelegate and empty Items. Apply Search and ordered Sorts before slicing by zero-based StartIndex and Count. Return the filtered total. MultiSort keeps the primary sort in VGridQuery.SortKey and Descending. ColumnPicker changes visible columns. Exportable includes visible columns across filtered local rows or the current server page. Use a backend export for remote windows.

## Business components

- Bind VNumberInput to decimal? and VTimePicker to TimeOnly?. Use positive Step for numbers and Seconds for second precision. Min after Max indicates an overnight time range. VDatePicker and VTimePicker provide themed interactive panels with editable ISO date or 24-hour time text and use native inputs in static SSR. Scope tokens on a shared ancestor. Native single selects use themed menus where base-select is supported.
- VMultiSelect uses VOption entries and a string[] initialized to []. VCascader and VTreeSelect take VTreeNode entries with globally unique keys and a string? value. VCascader writes a leaf key, or null while incomplete. For VTreeSelect use Searchable to filter and expand matching paths. Use Multiple with @bind-Values (string[] initialized to []) instead of @bind-Value for immediate independent toggles. LeafOnly restricts selection to leaves.
- VStepper uses zero-based ChildContent, ValidateStep(index, token) returning a message or null, and OnFinish. Keep draft data in the host.
- VFileManager consumes VFileEntry metadata, optionally bind FolderId and SelectedIds. VKanban raises OnMove with CardId, From and To. Authorize moves, update Items, and append VTimelineEvent entries to VTimeline in the host.

## Application pages

- AdminCenter.razor.txt, AnalyticsCenter.razor.txt and AgentConsole.razor.txt use local sample records for member management, usage reporting and task approvals. Supply persistence and authorization in the application.

- In a Blazor LayoutComponentBase put @Body inside VAppShell ChildContent. Supply Title, Items (VLink[]) and ShowBreadcrumbs. Use a stable RouteView with DefaultLayout. Avoid keying the layout by URL. The shell closes the mobile sheet on route changes. Bind @bind-Collapsed (bool?) for controlled state. Supply CollapsedBrand, CollapsedFooter and optionally CollapsedNavigation for custom content.
- Place one <VNavigationProgress /> before Router or in a persistent layout. Keep the Blazor startup script for enhanced SSR. Automatic navigation needs no service. For manual operations register builder.Services.AddScoped<VNavigationProgressService>() on every rendering host, inject it as Progress and wrap each awaited operation with using var loading = Progress.Start(). The final disposal ends the shared indicator.
- VLink supports Icon (RenderFragment, e.g. VNavIcons.Folder), Children (nested links), Expanded and Match (NavLinkMatch.All by default, Prefix for detail routes). Omit Href for groups. Use base-relative URLs. Omit Current to follow NavigationManager. Reuse the tree with VNavigationMenu Items, VSidebar Items or VBreadcrumb Routes. CurrentLabel appends a detail name. VBreadcrumb Items still accepts a fixed path. Use OnSelect on VNavigationMenu only for local sections, as it renders buttons instead of links.
- The page sources are standalone templates for interactive hosts. Copy them as .razor files and load blocks.css.txt as blocks.css after vela.css. WorkspaceApp.razor.txt composes DashboardBlock.razor.txt, ProjectsBlock.razor.txt, SettingsBlock.razor.txt and AuthBlock.razor.txt. Keep the five files in one namespace. Each of the four individual pages can also be used independently.
- SettingsBlock exposes NameChanged and SchemeChanged. AuthBlock.OnComplete only navigates the mock flow. Never treat demo codes, the mock form or hidden panels as authorization. Connect the application identity and persistence layers.

## Example index

Files in this directory are copied directly from the compiled documentation project with a .txt suffix. Import Vela.Blazor, Microsoft.AspNetCore.Components.Forms and Microsoft.AspNetCore.Components.Web in _Imports.razor.

| Component | Basic | Additional |
| --- | --- | --- |
| VButton | ButtonBasic.razor.txt | ButtonIcons.razor.txt, Buttons.razor.txt, Sizes.razor.txt, ButtonTheme.razor.txt |
| VCard | CardBasic.razor.txt | CardSample.razor.txt, ThemeScope.razor.txt |
| VBadge | BadgeBasic.razor.txt | Badges.razor.txt |
| VForm | FormAsync.razor.txt | FormMembers.razor.txt |
| VField | FieldBasic.razor.txt | ProjectForm.razor.txt |
| VTextInput | TextBasic.razor.txt | TextStates.razor.txt, ProjectForm.razor.txt |
| VSelect | SelectBasic.razor.txt | SelectNumber.razor.txt |
| VCheckbox | CheckboxBasic.razor.txt | CheckboxForm.razor.txt |
| VSwitch | SwitchBasic.razor.txt | Preferences.razor.txt |
| VAlert | Alerts.razor.txt | AlertRetry.razor.txt |
| VDialog | DialogBasic.razor.txt | Team.razor.txt |
| VTabs | TabsBasic.razor.txt | TabsBound.razor.txt |
| VDisclosure | DisclosureBasic.razor.txt | DisclosureBound.razor.txt |
| VPopover | PopoverBasic.razor.txt | PopoverSettings.razor.txt |
| VTooltip | TooltipBasic.razor.txt | TooltipIcon.razor.txt |
| VDropdownMenu | MenuBasic.razor.txt | MenuSort.razor.txt |
| VCombobox | ComboBasic.razor.txt | ComboForm.razor.txt |
| VToast | ToastBasic.razor.txt | ToastPersistent.razor.txt |
| VTable | TableBasic.razor.txt | TableEmpty.razor.txt, PagedMembers.razor.txt, TableWindow.razor.txt, TableRemote.razor.txt |
| VPagination | PaginationBasic.razor.txt | PagedMembers.razor.txt |
| VSeparator | SeparatorBasic.razor.txt | SeparatorVertical.razor.txt |
| VAspectRatio | AspectRatioWide.razor.txt | AspectRatioSquare.razor.txt |
| VAvatar | AvatarBasic.razor.txt | AvatarImage.razor.txt |
| VKbd | KbdBasic.razor.txt | KbdKeys.razor.txt |
| VScrollArea | ScrollAreaBasic.razor.txt | ScrollAreaHorizontal.razor.txt |
| VEmpty | EmptyBasic.razor.txt | EmptyMedia.razor.txt |
| VItem | ItemBasic.razor.txt | ItemAction.razor.txt |
| VDirection | DirectionRtl.razor.txt | DirectionAuto.razor.txt |
| VLabel | LabelBasic.razor.txt | LabelSwitch.razor.txt |
| VInputGroup | InputGroupBasic.razor.txt | InputGroupClear.razor.txt |
| VTextarea | TextareaBasic.razor.txt | TextareaRead.razor.txt |
| VSlider | SliderBasic.razor.txt | SliderRange.razor.txt |
| VRadioGroup | RadioGroupBasic.razor.txt | RadioGroupInline.razor.txt |
| VDatePicker | DatePickerBasic.razor.txt | DatePickerLimit.razor.txt |
| VInputOtp | InputOtpBasic.razor.txt | InputOtpShort.razor.txt |
| VButtonGroup | ButtonGroupBasic.razor.txt | ButtonGroupVertical.razor.txt |
| VToggle | ToggleBasic.razor.txt | ToggleMulti.razor.txt |
| VToggleGroup | ToggleGroupBasic.razor.txt | ToggleGroupClear.razor.txt |
| VProgress | ProgressBasic.razor.txt | ProgressBusy.razor.txt |
| VSpinner | SpinnerBasic.razor.txt | SpinnerSizes.razor.txt |
| VSkeleton | SkeletonBasic.razor.txt | SkeletonSwap.razor.txt |
| VAccordion | AccordionBasic.razor.txt | AccordionMultiple.razor.txt |
| VBreadcrumb | BreadcrumbBasic.razor.txt | BreadcrumbCustom.razor.txt |
| VNavigationMenu | NavigationMenuBasic.razor.txt | NavigationMenuSections.razor.txt |
| VNavigationProgress | NavigationProgressLinks.razor.txt | NavigationProgressTasks.razor.txt |
| VAlertDialog | AlertDialogBasic.razor.txt | AlertDialogAsync.razor.txt |
| VSheet | SheetBasic.razor.txt | SheetDetails.razor.txt |
| VDrawer | DrawerBasic.razor.txt | DrawerDetails.razor.txt |
| VHoverCard | HoverCardBasic.razor.txt | HoverCardTop.razor.txt |
| VCommand | CommandBasic.razor.txt | CommandDialog.razor.txt |
| VCarousel | CarouselBasic.razor.txt | CarouselLoop.razor.txt |
| VCalendar | CalendarBasic.razor.txt | CalendarLimit.razor.txt, CalendarLocale.razor.txt |
| VCodeBlock | CodeBlockBasic.razor.txt | CodeBlockMarkup.razor.txt, CodeBlockLines.razor.txt |
| VAttachment | AttachmentBasic.razor.txt | AttachmentRemove.razor.txt |
| VBubble | BubbleBasic.razor.txt | BubbleFile.razor.txt |
| VMessage | MessageBasic.razor.txt | MessageAction.razor.txt, MessageRoles.razor.txt |
| VSidebar | SidebarBasic.razor.txt | SidebarBound.razor.txt |
| VMenubar | MenubarBasic.razor.txt | MenubarDanger.razor.txt |
| VContextMenu | ContextMenuBasic.razor.txt | ContextMenuDisabled.razor.txt |
| VResizable | ResizableBasic.razor.txt | ResizableVertical.razor.txt |
| VTypography | TypographyBasic.razor.txt | TypographyCompact.razor.txt |
| VChart | ChartBasic.razor.txt | ChartMax.razor.txt, ChartLine.razor.txt, ChartArea.razor.txt, ChartDonut.razor.txt, ChartCombo.razor.txt |
| VMarker | MarkerBasic.razor.txt | MarkerStatus.razor.txt |
| VTrace | TraceBasic.razor.txt | TraceRunning.razor.txt |
| VMessageScroller | MessageScrollerBasic.razor.txt | MessageScrollerHistory.razor.txt |
| VQuestionnaire | QuestionnaireBasic.razor.txt | QuestionnaireMulti.razor.txt |
| VDataGrid | GridBasic.razor.txt | GridSelection.razor.txt, GridRemote.razor.txt, ReleaseExplorer.razor.txt, GridWindow.razor.txt, GridEdit.razor.txt, GridOperations.razor.txt, GridStream.razor.txt |
| VTreeView | TreeBasic.razor.txt | TreeBound.razor.txt, ReleaseExplorer.razor.txt |
| VVirtualList | VirtualLocal.razor.txt | VirtualRemote.razor.txt, ReleaseExplorer.razor.txt |
| VDateRangePicker | RangeBasic.razor.txt | RangeForm.razor.txt, RangePreset.razor.txt, ReleaseExplorer.razor.txt |
| VAppShell | ShellBasic.razor.txt | ShellBound.razor.txt, WorkspaceApp.razor.txt |
| VChat | ChatAssistant.razor.txt | ChatHistory.razor.txt |
| VPromptInput | PromptBasic.razor.txt | PromptBound.razor.txt |
| VThinking | ThinkingBasic.razor.txt | ThinkingBound.razor.txt |
| VToolCall | ToolBasic.razor.txt | ToolRetry.razor.txt |
| VMarkdown | MarkdownBasic.razor.txt | MarkdownLinks.razor.txt |
| VSources | SourcesBasic.razor.txt | SourcesBound.razor.txt |
| VStreamingText | StreamBasic.razor.txt | StreamRemote.razor.txt |
| VConversation | ConversationBasic.razor.txt | ConversationEdit.razor.txt, AgentWorkspace.razor.txt |
| VModelSelector | ModelBasic.razor.txt | ModelDetails.razor.txt |
| VSuggestion | SuggestionBasic.razor.txt | SuggestionCommands.razor.txt |
| VArtifact | ArtifactBasic.razor.txt | ArtifactCustom.razor.txt |
| VFileUpload | UploadBasic.razor.txt | UploadRetry.razor.txt |
| VAgentSteps | StepsApproval.razor.txt | StepsRetry.razor.txt |
| VNumberInput | NumberBudget.razor.txt | ScheduleRule.razor.txt |
| VTimePicker | TimeShift.razor.txt | ScheduleRule.razor.txt |
| VMultiSelect | MultiRegions.razor.txt | AccessRule.razor.txt |
| VCascader | CascadeRegion.razor.txt | AccessRule.razor.txt |
| VTreeSelect | TreeDepartment.razor.txt | TreeSearch.razor.txt, TreeMultiple.razor.txt, AccessRule.razor.txt |
| VStepper | StepperBasic.razor.txt | StepperAsync.razor.txt |
| VFileManager | FilesBasic.razor.txt | FilesManage.razor.txt |
| VKanban | BoardBasic.razor.txt | BoardHistory.razor.txt |
| VTimeline | TimelineBasic.razor.txt | BoardHistory.razor.txt |
