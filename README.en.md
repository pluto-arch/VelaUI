# Vela for Blazor

[简体中文](README.md) · **English**

[![Vela.Blazor NuGet version](https://img.shields.io/nuget/vpre/Vela.Blazor?logo=nuget&logoColor=white&label=Vela.Blazor&color=08796a)](https://www.nuget.org/packages/Vela.Blazor)
[![Vela.Blazor.Templates NuGet version](https://img.shields.io/nuget/vpre/Vela.Blazor.Templates?logo=nuget&logoColor=white&label=Vela.Blazor.Templates&color=08796a)](https://www.nuget.org/packages/Vela.Blazor.Templates)

[Documentation](https://velaui.dotnetgeek.club/) · [Changelog](https://velaui.dotnetgeek.club/changelog) · [NuGet package](https://www.nuget.org/packages/Vela.Blazor) · [Admin templates](https://www.nuget.org/packages/Vela.Blazor.Templates) · [Report an issue](https://github.com/pluto-arch/VelaUI/issues) · [MIT license](LICENSE)

Vela is an open-source Blazor UI library for .NET 10 and .NET 11. It includes forms, data grids, navigation, charts, AI chat components, and admin project templates. The NuGet package ships with styles, JavaScript modules, and six skills for coding agents.

[Quick start](#quick-start) · [Admin templates](#vela-admin-templates) · [Run from source](#run-from-source) · [Component reference](#component-reference) · [Coding agent integration](#coding-agent-integration)

## Quick start

The current source version is `0.1.0-preview.5`. To install Vela in an existing Blazor app, replace `MyApp` with the path to your project. For Interactive Auto or hosted WebAssembly, use the Client project that compiles your pages.

```sh
dotnet add MyApp package Vela.Blazor --version 0.1.0-preview.5
```

Add `@using Vela.Blazor` to `_Imports.razor` and load the stylesheet in your app’s `<head>`.

```html
<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />
```

Try this counter on a page with interactive rendering enabled.

```razor
<VButton OnClick="() => count++">Clicks: @count</VButton>

@code {
    private int count;
}
```

## Documentation

[Getting started](https://velaui.dotnetgeek.club/start) · [Components](https://velaui.dotnetgeek.club/components) · [Page templates](https://velaui.dotnetgeek.club/blocks) · [Design system](https://velaui.dotnetgeek.club/design) · [Playground](https://velaui.dotnetgeek.club/playground) · [Routing demo](https://velaui.dotnetgeek.club/workspace/projects)

Select **EN** beside the globe in the site header to read the documentation in English. The site remembers your choice and keeps the current page and example open. The offline guides linked below are in Simplified Chinese.

Press Ctrl + K or ⌘ K to search components, parameters, examples, and templates. In the Playground you can run any example, reset it, or copy a shareable link. The snippet editor accepts literal parameter values for 16 components. It cannot run arbitrary C# or HTML. Keep sensitive data out of the editor.

By default, the server prerenders the HTML. Blazor WebAssembly then runs the examples, search, and navigation in the browser. The first visit downloads the runtime. After that, counters, switches, and component navigation respond locally. Changing languages and refreshing the page still require a network connection.

To run the documentation site in Interactive Server mode, set `Vela__UseServerInteractivity=true`. See [performance checks](docs/deploy-docs.md#交互模式与性能检查). Apps that use Vela choose their own render mode.

## Vela Admin templates

[Sample source](samples/Vela.Admin) · [Setup guide](samples/Vela.Admin/README.md) · [Router](samples/Vela.Admin/Components/Routes.razor) · [Main layout](samples/Vela.Admin/Components/Layout/MainLayout.razor)

Run `dotnet run --project samples/Vela.Admin` from the repository root and open `http://localhost:5179`. Four pages share a single navigation configuration. Member details, search, and pagination support direct links and browser history. Administrators can edit members and system settings. Read-only guests can view members and roles. The sample uses a public demo sign-in page and isolated in-memory data. Replace authentication and storage before deploying it.

To export the Server source for offline use, run `dotnet run --project samples/Vela.Docs -- --export-admin Vela.Admin.zip` from the repository root. Run `dotnet new install .` in the extracted directory to register the separate `vela-admin-source` template. To show a preview link on the documentation site, start the admin app and set `Vela__AdminPreviewPort=5179` for the site.

### Create an admin app from NuGet

Follow the [admin template guide](https://velaui.dotnetgeek.club/start#templates) or install the template package below and choose one command from the table. Projects target .NET 10 by default. With the .NET 11 SDK, append `--framework net11.0` to the creation command to target .NET 11. Generated projects reference the matching version of Vela.Blazor. See [packaging and verification](docs/nuget.md) to build and try the packages locally.

```sh
dotnet new install Vela.Blazor.Templates@0.1.0-preview.5
```

| Render mode | Create a project | Project structure |
| --- | --- | --- |
| Interactive Server | `dotnet new vela-admin -n BackOffice` | One web project |
| Interactive Auto | `dotnet new vela-admin -n Portal --interactivity Auto` | Web host and Client project |
| Hosted WebAssembly | `dotnet new vela-admin -n Hosted --interactivity WebAssembly` | Web host and Client project |
| Standalone WebAssembly | `dotnet new vela-admin-wasm -n Dashboard` | One project suitable for static hosting |

The web templates share cookie-based demo authentication and in-memory data. When Auto runs in the browser, it reads and writes data through protected endpoints on the same host. The standalone app stores demo data in the current tab’s `sessionStorage`. Switching roles there only demonstrates the UI. Replace demo identities and data storage in every template before production use.

## Run from source

Install both the .NET 10 and .NET 11 SDKs for a full build. Run the following commands from the repository root. The documentation site listens on `http://127.0.0.1:5168` by default. Invitations and project creation use mock data held on the page.

```sh
dotnet build Vela.slnx
dotnet run --project samples/Vela.Docs
```

For the published package, follow the quick start above. When working on the library itself, you can reference the local project from the repository root. Replace `MyApp` with your project path.

```sh
dotnet add MyApp reference src/Vela.Blazor
```

Add `@using Vela.Blazor` to `_Imports.razor` and `<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />` to the host’s `<head>`. Blazor Web Apps using `MapStaticAssets()` can resolve the fingerprinted URL with `@Assets["_content/Vela.Blazor/vela.css"]`. The host controls interactivity.

```razor
<VCard>
    <VField Id="display-name" Label="Display name" Hint="Visible in the member list">
        <VTextInput @bind-Value="name" maxlength="40" />
    </VField>
    <VButton OnClick="Save" Loading="saving">Save</VButton>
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

## Languages and render modes

Vela includes English and Simplified Chinese. Use `CascadingValue` inside an interactive root component to set `VelaLocale` for a subtree. Set `VelaLocale.English` or `VelaLocale.Chinese` to keep a specific language regardless of the host culture. See [languages and dates](docs/localization.md), the [live example](https://velaui.dotnetgeek.club/start#locale), and [render mode tests](docs/engineering.md#渲染模式).

For static SSR forms, use `EditForm`, `FormName`, and `SupplyParameterFromForm`. Pass options through `VSelect.Items` to preserve the selection after validation fails. See the [invitation form that works without JavaScript](tests/RenderModes/Invite.razor).

## Forms and data editing

- [Async validation](https://velaui.dotnetgeek.club/components?name=VForm#FormAsync) checks a workspace ID. Return field or form errors from `ValidateAsync` and save changes in `OnValidSubmit`.
- [Dynamic forms](https://velaui.dotnetgeek.club/components?name=VForm#FormMembers) show how to add or remove members and detect duplicate entries across rows.
- [The 10,000-row grid](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridWindow) lets you pin the first column while scrolling horizontally and drag to resize columns. Set `VirtualHeight` to virtualize fixed-height rows in a local collection. Use `ItemsProvider` for remote paging or `WindowProvider` to [load a slice of 100,000 records on demand](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridStream).
- [Row editing](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridEdit) uses an in-memory data set to demonstrate editing a copy, cancelling, saving, and retrying.

## Enterprise applications

The [integration guide](docs/enterprise.md) covers form validation, remote data, CSV export scope, and approval states.

| Scenario | Components | Live example |
| --- | --- | --- |
| Schedules and quotas | [VNumberInput](docs/components/VNumberInput.md) · [VTimePicker](docs/components/VTimePicker.md) | [Schedule a task](https://velaui.dotnetgeek.club/components?name=VTimePicker#ScheduleRule) |
| Teams and permissions | [VMultiSelect](docs/components/VMultiSelect.md) · [VCascader](docs/components/VCascader.md) · [VTreeSelect](docs/components/VTreeSelect.md) | [Configure access](https://velaui.dotnetgeek.club/components?name=VMultiSelect#AccessRule) |
| Project creation | [VStepper](docs/components/VStepper.md) | [Validate each step](https://velaui.dotnetgeek.club/components?name=VStepper#StepperAsync) |
| Document management | [VFileManager](docs/components/VFileManager.md) | [Select and archive files across folders](https://velaui.dotnetgeek.club/components?name=VFileManager#FilesManage) |
| Task tracking | [VKanban](docs/components/VKanban.md) · [VTimeline](docs/components/VTimeline.md) | [View ticket history](https://velaui.dotnetgeek.club/components?name=VKanban#BoardHistory) |

## Page templates

[Preview the templates](https://velaui.dotnetgeek.club/blocks) in narrow or full-screen layouts and light or dark themes. Select **View source** to copy Razor files, imports, and shared styles. These examples require interactive rendering. Keep the [MIT license notice](LICENSE) when you integrate them into an app.

| Template | Entry point | Interactions |
| --- | --- | --- |
| [App shell](docs/blocks/AppShell.md) | [WorkspaceApp](samples/Vela.Docs/Blocks/WorkspaceApp.razor) | Responsive sidebar, mobile drawer, page navigation, and shared theme and profile settings |
| [AI workspace](docs/blocks/AIWorkspace.md) | [AgentWorkspace](samples/Vela.Docs/Blocks/AgentWorkspace.razor) | Switch conversations and models, attach files, stream replies, preview artifacts, and approve downloads |
| [Dashboard](docs/blocks/Dashboard.md) | [DashboardBlock](samples/Vela.Docs/Blocks/DashboardBlock.razor) | Compare periods, plot trends, inspect daily totals, and download CSV files |
| [Authentication](docs/blocks/Authentication.md) | [AuthBlock](samples/Vela.Docs/Blocks/AuthBlock.razor) | Simulated sign-in, registration, verification codes, and password recovery |
| [Personal settings](docs/blocks/Settings.md) | [SettingsBlock](samples/Vela.Docs/Blocks/SettingsBlock.razor) | Profile validation, device management, notification preferences, and a scoped theme |
| [Projects](docs/blocks/DataManagement.md) | [ProjectsBlock](samples/Vela.Docs/Blocks/ProjectsBlock.razor) | Search, create, edit, delete, select across pages, archive in bulk, and restore |
| [Members](docs/blocks/AdminCenter.md) | [AdminCenter](samples/Vela.Docs/Blocks/AdminCenter.razor) | Add members, assign roles, and enable or disable multiple accounts |
| [Usage analytics](docs/blocks/Analytics.md) | [AnalyticsCenter](samples/Vela.Docs/Blocks/AnalyticsCenter.razor) | Filter by period and model, view totals and charts, and export data |
| [Agent console](docs/blocks/AgentConsole.md) | [AgentConsole](samples/Vela.Docs/Blocks/AgentConsole.razor) | Task queues, human approvals, capacity limits, and history |

See the [Router and Layout guide](docs/navigation.md) for Blazor integration. The [workspace layout](samples/Vela.Docs/Workspace/WorkspaceLayout.razor) uses one navigation tree for both menus and breadcrumbs. It keeps the parent item highlighted on detail pages and supports an icon-only sidebar, flyout submenus, and a mobile drawer.

Place `<VNavigationProgress />` before `Router` in `Routes.razor` to show a progress bar at the top of the page during slow navigation. Both the documentation site and the admin templates use it. To keep it visible until an API request finishes, see [manual tasks and cancellation](docs/navigation.md#导航进度条).

The package provides the `VAppShell` layout component. Copy the nine page templates into your app as needed and maintain them there. `WorkspaceApp` uses five files together, covering the workspace, dashboard, authentication, settings, and projects. Each of the other eight entry points works independently. Copy [blocks.css](samples/Vela.Docs/wwwroot/blocks.css) into your static assets and load it after `vela.css`. The templates inherit Vela’s theme variables.

The templates use in-memory sample data. Changes persist while you switch workspace sections and disappear when you sign out, reset, or refresh. The authentication example uses a demo password and a fixed verification code. It has no authentication or email service. Never enter real credentials. Production apps need their own identity service, access controls, and persistent storage.

## Component reference

Browse all 93 components by task in the [Vela component index](docs/component-index.md). This version includes 204 component examples and nine page templates. Some examples combine several components and appear on more than one page.

The [online catalog](https://velaui.dotnetgeek.club/components) includes interactive demos, Razor source you can copy, parameter and event tables, rendering requirements, and keyboard controls. The tables below link to offline guides generated from the same data.

| Component | Typical uses |
| --- | --- |
| [VAppShell](docs/components/VAppShell.md) | App sidebar, header actions, collapsible desktop navigation, and a mobile drawer |
| [VButton](docs/components/VButton.md) | Actions, form submission, disabled and loading states |
| [VCard](docs/components/VCard.md) | Group related information and settings |
| [VBadge](docs/components/VBadge.md) | Inline status labels with semantic colors |
| [VForm](docs/components/VForm.md) | Data annotations, async validation, dynamic member lists, and protection against duplicate submissions |
| [VField](docs/components/VField.md) | Associate a field with its label, hint, and validation errors |
| [VTextInput](docs/components/VTextInput.md) | Text binding, read-only and disabled states |
| [VSelect](docs/components/VSelect.md) | Native single selection and binding to nullable numbers |
| [VCheckbox](docs/components/VCheckbox.md) | Independent choices, form confirmations, and validation |
| [VSwitch](docs/components/VSwitch.md) | Boolean settings that take effect immediately |
| [VAlert](docs/components/VAlert.md) | Action feedback and retries after failure |
| [VDialog](docs/components/VDialog.md) | Modal confirmations, focus management, and invitation forms |
| [VTabs](docs/components/VTabs.md) | Keyboard navigation, disabled tabs, and preserved panel state |
| [VDisclosure](docs/components/VDisclosure.md) | Native collapsible sections with optional external control |

| Advanced component | Typical uses |
| --- | --- |
| [VPopover](docs/components/VPopover.md) | Project details, nonmodal quick settings, and programmatic dismissal with `CloseAsync` |
| [VTooltip](docs/components/VTooltip.md) | Button and icon descriptions on hover or focus |
| [VDropdownMenu](docs/components/VDropdownMenu.md) | Commands, keyboard navigation, disabled items, and destructive actions |
| [VCombobox](docs/components/VCombobox.md) | Local filtering, single-value binding, and `EditForm` validation |
| [VToast](docs/components/VToast.md) | Multiple notifications, manual dismissal, display limits, and timeouts |
| [VTable](docs/components/VTable.md) | Strongly typed row templates, empty states, and local or remote virtualization |
| [VPagination](docs/components/VPagination.md) | Controlled page numbers, ellipses for long ranges, and compact navigation on narrow screens |

## Components for AI agents

[Open the AI workspace](https://velaui.dotnetgeek.club/blocks?name=AIWorkspace) · [Integrate the template](docs/blocks/AIWorkspace.md) · [Connect Microsoft.Extensions.AI](docs/agent-integration.md)

| Component | Typical uses |
| --- | --- |
| [VConversation](docs/components/VConversation.md) | Group, search, select, create, and rename conversations |
| [VModelSelector](docs/components/VModelSelector.md) | Switch models and show their capabilities and availability |
| [VSuggestion](docs/components/VSuggestion.md) | Insert a suggested question into a draft or run a shortcut |
| [VArtifact](docs/components/VArtifact.md) | Switch between a Markdown or custom preview and source code you can copy |
| [VFileUpload](docs/components/VFileUpload.md) | Select files, display thumbnails, enforce limits, track progress, cancel, and retry |
| [VAgentSteps](docs/components/VAgentSteps.md) | Show progress across steps, request approval, handle rejection, and recover from errors |

The site uses an offline implementation of `IChatClient`. The standalone template can use its local demo function or call your backend through `Respond`. File examples process test files in memory. In Interactive Server mode, the host receives the selected content. Avoid sensitive files. Approving a download reveals a link to the current draft.

## AI chat components

[Try the chat demo](https://velaui.dotnetgeek.club/components?name=VChat) · [Copy the complete example](samples/Vela.Docs/Blocks/ChatAssistant.razor) · [Connect an async stream](samples/Vela.Docs/Blocks/StreamRemote.razor)

| Component | Typical uses |
| --- | --- |
| [VChat](docs/components/VChat.md) | Multi-turn conversations, history, automatic scrolling, an empty state, and a composer |
| [VMessage](docs/components/VMessage.md) | User, assistant, and system messages with custom avatars and actions |
| [VPromptInput](docs/components/VPromptInput.md) | Two-way draft binding, attachment slots, Enter to send, Shift + Enter for a new line, and Esc to stop |
| [VThinking](docs/components/VThinking.md) | Expand a summary of visible task progress and elapsed time |
| [VToolCall](docs/components/VToolCall.md) | Inspect tool inputs and results and retry failed calls |
| [VCodeBlock](docs/components/VCodeBlock.md) | Code with a language label, line numbers, wrapping, and a button to copy the original text |
| [VMarkdown](docs/components/VMarkdown.md) | Headings, lists, quotes, inline code, and fenced code blocks with a copy button |
| [VSources](docs/components/VSources.md) | Citations with links, domains, and summaries |
| [VStreamingText](docs/components/VStreamingText.md) | Controlled text updates or an async stream of chunks with cancellation and error callbacks |

The live examples simulate responses and tool results in memory, so you can try them without an API key. The host handles model calls, conversation storage, tool authorization, and redaction of sensitive data.

To connect an existing stream, store an `IAsyncEnumerable<string>` in a field and pass it to `VStreamingText.Stream`. Replacing or clearing the instance cancels the previous read. To preserve a partial response when the user stops generation, follow `ChatAssistant`. Accumulate `Text` in the parent and use `Streaming` to indicate that generation is in progress.

Vela uses the Markdig NuGet package to parse Markdown. `VMarkdown` renders supported semantic elements, displays raw HTML as text, and shows only the alt text for remote images. `VMarkdown` and `VSources` create links only for absolute HTTP or HTTPS URLs without embedded user information. The host still needs to review domains and sources and limit input size. Static SSR can display existing content. Keyboard shortcuts, copying, and stream consumption require interactivity.

## Advanced data components

| Component | Features | Examples |
| --- | --- | --- |
| [VDataGrid](docs/components/VDataGrid.md) | Multi-column sorting, filtering, multi-select, remote paging, pinned and resizable columns, editing, virtualization, and CSV export | [Projects](samples/Vela.Docs/Blocks/GridBasic.razor) · [Selection](samples/Vela.Docs/Blocks/GridSelection.razor) · [Remote data](samples/Vela.Docs/Blocks/GridRemote.razor) · [10,000 rows](samples/Vela.Docs/Blocks/GridWindow.razor) · [Editing](samples/Vela.Docs/Blocks/GridEdit.razor) · [Columns and export](samples/Vela.Docs/Blocks/GridOperations.razor) · [Remote virtualization](samples/Vela.Docs/Blocks/GridStream.razor) |
| [VTreeView](docs/components/VTreeView.md) | Single selection, controlled expansion, disabled nodes, and keyboard navigation | [File tree](samples/Vela.Docs/Blocks/TreeBasic.razor) · [Team directory](samples/Vela.Docs/Blocks/TreeBound.razor) |
| [VVirtualList](docs/components/VVirtualList.md) | Load visible rows on demand from local or remote data with a fixed row height | [10,000 log entries](samples/Vela.Docs/Blocks/VirtualLocal.razor) · [100,000 records](samples/Vela.Docs/Blocks/VirtualRemote.razor) |
| [VDateRangePicker](docs/components/VDateRangePicker.md) | Inclusive ranges, date presets, and `EditForm` validation | [Across months](samples/Vela.Docs/Blocks/RangeBasic.razor) · [Booking form](samples/Vela.Docs/Blocks/RangeForm.razor) · [Presets](samples/Vela.Docs/Blocks/RangePreset.razor) |

The [release explorer](https://velaui.dotnetgeek.club/components?name=VDataGrid#ReleaseExplorer) combines all four components. Select a project and date range, then choose batches to inspect their logs. [View the full source](samples/Vela.Docs/Blocks/ReleaseExplorer.razor).

Use `VTable` for full control over header and row markup. `VDataGrid` manages paging and requires stable row and column keys. `VVirtualList` handles fixed-height lists independently. The async examples use in-memory data. When connecting to a real service, implement a data provider and pass cancellation tokens through to the underlying requests.

## Common components

| Component | Category | Typical uses |
| --- | --- | --- |
| [VButtonGroup](docs/components/VButtonGroup.md) | Interaction and feedback | Group closely related actions. |
| [VToggle](docs/components/VToggle.md) | Interaction and feedback | Represent an independent on/off choice with a button’s pressed state. |
| [VToggleGroup](docs/components/VToggleGroup.md) | Interaction and feedback | Switch between views with a row of buttons. |
| [VProgress](docs/components/VProgress.md) | Interaction and feedback | Show progress or an indeterminate wait state. |
| [VSpinner](docs/components/VSpinner.md) | Interaction and feedback | Show a small rotating indicator while a local task runs. |
| [VSkeleton](docs/components/VSkeleton.md) | Interaction and feedback | Reserve space for content while it loads. |
| [VAccordion](docs/components/VAccordion.md) | Interaction and feedback | Organize collapsible sections and allow one or several to stay open. |
| [VBubble](docs/components/VBubble.md) | Conversation | Wrap short messages in a chat bubble. |
| [VMarker](docs/components/VMarker.md) | Conversation | Add time separators, status updates, and system notices to a conversation. |
| [VTrace](docs/components/VTrace.md) | Conversation | Show tool calls, file changes, and visible results in a collapsible timeline. |
| [VMessageScroller](docs/components/VMessageScroller.md) | Conversation | Follow new messages at the bottom and preserve the scroll position while reading history. |
| [VQuestionnaire](docs/components/VQuestionnaire.md) | Conversation | Build a multi-step questionnaire with existing form controls and let users revisit earlier steps. |
| [VBreadcrumb](docs/components/VBreadcrumb.md) | Navigation | Show the current location and links to parent pages. |
| [VNavigationMenu](docs/components/VNavigationMenu.md) | Navigation | Link to pages or sections of a site. |
| [VNavigationProgress](docs/components/VNavigationProgress.md) | Navigation | Show a progress bar at the top of the page during navigation and concurrent tasks. |
| [VSidebar](docs/components/VSidebar.md) | Navigation | Provide a collapsible area for workspace navigation and related information. |
| [VMenubar](docs/components/VMenubar.md) | Navigation | Arrange several command menus in one toolbar. |
| [VSeparator](docs/components/VSeparator.md) | Layout and content | Separate adjacent sections visually. |
| [VAspectRatio](docs/components/VAspectRatio.md) | Layout and content | Reserve a fixed aspect ratio for images, video, or custom content. |
| [VAvatar](docs/components/VAvatar.md) | Layout and content | Show a profile photo with a name or initials as a fallback. |
| [VKbd](docs/components/VKbd.md) | Layout and content | Display keyboard shortcuts beside text or actions. |
| [VScrollArea](docs/components/VScrollArea.md) | Layout and content | Scroll through long content in a constrained space. |
| [VEmpty](docs/components/VEmpty.md) | Layout and content | Explain why a list is empty and suggest a next step. |
| [VItem](docs/components/VItem.md) | Layout and content | Arrange a title, description, icon, and actions in a row. |
| [VDirection](docs/components/VDirection.md) | Layout and content | Change text direction and logical spacing within a region. |
| [VAttachment](docs/components/VAttachment.md) | Layout and content | Show a file name, size, and optional remove action. |
| [VResizable](docs/components/VResizable.md) | Layout and content | Drag a divider to resize two adjacent panels. |
| [VTypography](docs/components/VTypography.md) | Layout and content | Apply consistent spacing to headings, paragraphs, quotes, and lists. |
| [VCommand](docs/components/VCommand.md) | Data and selection | Find and run a command in a searchable list. |
| [VCarousel](docs/components/VCarousel.md) | Data and selection | Browse a sequence of items using a custom template. |
| [VCalendar](docs/components/VCalendar.md) | Data and selection | Display an inline monthly calendar for booking or picking a date. |
| [VChart](docs/components/VChart.md) | Data and selection | Compare two series and select points on bar, line, area, doughnut, and mixed charts. |
| [VAlertDialog](docs/components/VAlertDialog.md) | Overlays and feedback | Ask for confirmation before a consequential action. |
| [VSheet](docs/components/VSheet.md) | Overlays and feedback | Slide details or settings in from the side. |
| [VDrawer](docs/components/VDrawer.md) | Overlays and feedback | Show mobile actions or additional information in a bottom drawer. |
| [VHoverCard](docs/components/VHoverCard.md) | Overlays and feedback | Show a rich, read-only preview on hover or focus. |
| [VContextMenu](docs/components/VContextMenu.md) | Overlays and feedback | Offer actions for a specific item in place. |
| [VLabel](docs/components/VLabel.md) | Forms | Provide a clickable label for a native input or existing control. |
| [VInputGroup](docs/components/VInputGroup.md) | Forms | Place units, protocol prefixes, or helper buttons on either side of an input. |
| [VTextarea](docs/components/VTextarea.md) | Forms | Enter notes, task descriptions, and other multiline text. |
| [VSlider](docs/components/VSlider.md) | Forms | Adjust integer settings with a native range input. |
| [VRadioGroup](docs/components/VRadioGroup.md) | Forms | Choose one value from a visible group of options. |
| [VDatePicker](docs/components/VDatePicker.md) | Forms | Pick a date with a themed interactive calendar or type it directly. |
| [VInputOtp](docs/components/VInputOtp.md) | Forms | Collect a numeric verification code in one input with paste and autofill support. |

Overlays use the native Popover API in modern browsers. Vela loads `_content/Vela.Blazor/floating.js` automatically when interactivity starts. `VCombobox` works with local data and keeps the search text separate from the confirmed value. `VTable` renders the rows you supply, and `VPagination` reports page changes. The host loads and sorts the data. See the [sortable, paged member list](samples/Vela.Docs/Blocks/PagedMembers.razor).

The documentation metadata lives in [Library.cs](samples/Vela.Docs/Library.cs), [Library.Advanced.cs](samples/Vela.Docs/Library.Advanced.cs), [Library.Common.cs](samples/Vela.Docs/Library.Common.cs), [Library.Workspace.cs](samples/Vela.Docs/Library.Workspace.cs), [Library.Data.cs](samples/Vela.Docs/Library.Data.cs), [Library.Business.cs](samples/Vela.Docs/Library.Business.cs), [Library.Ai.cs](samples/Vela.Docs/Library.Ai.cs), [Library.Agent.cs](samples/Vela.Docs/Library.Agent.cs), and [Library.Blocks.cs](samples/Vela.Docs/Library.Blocks.cs). After changing examples or parameters, run these commands from the repository root to regenerate the guides and check for missing public components or parameters.

```sh
dotnet run --project samples/Vela.Docs -- --export-docs "$PWD/docs/components"
dotnet run --project samples/Vela.Docs -- --export-blocks "$PWD/docs/blocks"
```

Input components derive from `InputBase`. Use `@bind-Value` or supply `Value`, `ValueChanged`, and `ValueExpression` together. The host defines validation rules for `EditForm`. Static SSR provides native HTML behavior. Callbacks, dialogs, and live state updates require interactive rendering. The examples are in `samples/Vela.Docs/Blocks` and their layout styles are in `samples/Vela.Docs/wwwroot/examples.css`.

## Charts and analytics

The [VChart examples](https://velaui.dotnetgeek.club/components?name=VChart) include a [two-series line chart](samples/Vela.Docs/Blocks/ChartLine.razor), an [area chart with point selection](samples/Vela.Docs/Blocks/ChartArea.razor), a [doughnut chart](samples/Vela.Docs/Blocks/ChartDonut.razor), and a [combined bar and line chart](samples/Vela.Docs/Blocks/ChartCombo.razor). The default chart is a bar chart. Open the [analytics dashboard](https://velaui.dotnetgeek.club/blocks?name=Analytics) and change the model or time period to see the totals, trends, breakdowns, and details update together.

## Theming

The [design system guide](docs/design-system.md) covers theme variables, scope, and previews. The [theme editor](https://velaui.dotnetgeek.club/design) offers four presets called Pine, Harbor, Iris, and Dune. Set accent colors for light and dark modes, adjust density, typeface, font size, corner radii, focus outlines, and animation duration, then download `vela-theme.css`. You can also [apply a preset directly](samples/Vela.Docs/Blocks/ThemeScope.razor).

```razor
<VCard data-vela-theme="system" style="@VTheme.Harbor.Style">
    <VButton>Create project</VButton>
</VCard>
```

Vela follows the system theme by default. To set a theme on a container, use `data-vela-theme="light"`, `"dark"`, or `"system"`. Component styles live in the `vela` CSS layer so your app can override them. Use a modern browser with CSS `light-dark()` support. The host supplies the fonts and keeps its own `body` styles.

```css
:root {
    --vela-accent: light-dark(#08796a, #5ddeca);
    --vela-radius: 8px;
    --vela-height: 36px;
    --vela-space: 4px;
}
```

## Verification

Run `bash tests/verify.sh` from the repository root to check the Release build, bUnit tests, API documentation, and templates. The [development and testing guide](docs/engineering.md) covers test hosts for different render modes, browser setup, and pre-commit checks.

After starting the preview site, run `npm ci`, `npx playwright install chromium`, and `npm test` in `tests/browser`. Set `CHROME_PATH` to use an existing browser, `VELA_URL` to choose a site, and `VELA_SHOTS` to choose a screenshot directory. The tests cover interactions, responsive layouts, and axe accessibility scans. Also test manually with screen readers and different browsers. Only the browser tests require Node.js.

Set `VELA_SITE_ONLY=1` to run just the documentation site checks. Run `node playground.cjs` to verify links, source consistency, and narrow layouts for every example.

Use the .NET 11 SDK to build the NuGet package targeting both `net10.0` and `net11.0`. With both SDKs installed, run `bash tests/nuget.sh` to verify the components and skills for both targets and all eight template combinations. Run `bash tests/package.sh net11.0` to test a consumer project for a single framework.

Run `bash tests/performance.sh` to compare initial server rendering and memory allocations for a 10,000-row grid and measure the published assembly size of the standalone WebAssembly test host. See [performance benchmarks and limits](docs/performance.md).

## Coding agent integration

Restore packages in the project directory, then install [dotnet-package-skills](https://www.nuget.org/packages/dotnet-package-skills). Review the sources and dry-run output before syncing skills to `.agents/skills`. Sync again after upgrading Vela.

```sh
dotnet restore
dotnet tool install --global dotnet-package-skills --version 0.1.0-beta.26530.1 --allow-roll-forward
dotnet-package-skills install --source MyApp.csproj --dry-run
dotnet-package-skills install --source MyApp.csproj
```

Replace `MyApp.csproj` with the project that references `Vela.Blazor` directly. The tool checks all direct dependencies of that project. To install only the skills from this version of Vela, use `dotnet-package-skills install --package Vela.Blazor@0.1.0-preview.5`. See [coding agent integration](https://velaui.dotnetgeek.club/agents) for details on the six skills, installation paths, and verification.

| Skill | Tasks |
| --- | --- |
| vela-blazor | Set up components and themes and browse the component index and examples |
| vela-forms | Validate forms and work with tree selection and date ranges |
| vela-data | Implement remote paging, selection, and virtual scrolling |
| vela-navigation | Connect the Router, layouts, menus, breadcrumbs, and navigation progress |
| vela-admin | Work with admin templates, members, and permissions |
| vela-ai | Build chat interfaces with streaming responses, tool status, and retries |

[Maintainer verification guide](docs/nuget.md) · [Skill sources](src/Vela.Blazor/skills)

## Contributing and support

[Open an issue](https://github.com/pluto-arch/VelaUI/issues) to report a problem or suggest an improvement. Include your Vela version, .NET SDK version, render mode, and minimal steps to reproduce the problem. Remove tokens, personal data, and server addresses. Read the [development and testing guide](docs/engineering.md) before submitting a pull request.

Maintainers can refer to the [NuGet publishing guide](docs/nuget.md) and the [documentation deployment guide](docs/deploy-docs.md). You can also support Vela by improving examples, translating documentation, or contributing fixes.

## License

Vela’s components, documentation, examples, and project templates are available under the [MIT license](LICENSE). You may use them in commercial and closed-source applications. Keep the copyright and license notices when distributing the software or substantial portions of it. Third-party dependencies retain their own licenses. Sponsorship is voluntary and does not affect these rights.
