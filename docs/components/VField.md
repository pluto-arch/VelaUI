<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VField · 表单字段

把标签、提示、验证信息关联到同一个输入控件。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VField) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 自定义校验

补足 3 个字符后移开焦点，错误提示会自动消失。 [查看 FieldBasic.razor](../../samples/Vela.Docs/Blocks/FieldBasic.razor)

```razor
<VField Id="workspace" Label="工作区标识" Hint="用于项目地址，至少 3 个字符。" Error="@error">
    <VTextInput @bind-Value="slug" placeholder="my-team" />
</VField>

@code {
    private string? slug = "ui";
    private string? error => (slug?.Trim().Length ?? 0) < 3 ? "标识太短，请补充字符。" : null;
}
```

## 创建项目

不填写名称直接提交，查看 EditForm 的必填校验。 [查看 ProjectForm.razor](../../samples/Vela.Docs/Blocks/ProjectForm.razor)

```razor
@using System.ComponentModel.DataAnnotations

<EditForm Model="project" OnValidSubmit="Create" class="stack" novalidate>
    <DataAnnotationsValidator />
    <VField Id="project-name" Label="项目名称">
        <VTextInput @bind-Value="project.Name" placeholder="输入项目名称" maxlength="40" />
    </VField>
    <VField Id="project-template" Label="项目模板">
        <VSelect @bind-Value="project.Template">
            <option>Blazor Web App</option>
            <option>Blazor WebAssembly</option>
            <option>Razor Class Library</option>
        </VSelect>
    </VField>
    <label class="between">
        <span>私有项目</span>
        <VSwitch @bind-Value="project.Private" />
    </label>
    <VButton Type="VButtonType.Submit" Loading="saving">
        <svg aria-hidden="true" width="16" height="16" viewBox="0 0 16 16" stroke="currentColor" stroke-width="1.5"><path d="M2 8h12M8 2v12"/></svg>
        创建项目
    </VButton>
    @if (created is not null)
    {
        <VAlert Tone="VTone.Success">@created</VAlert>
    }
</EditForm>

@code {
    private readonly Project project = new();
    private bool saving;
    private string? created;

    private async Task Create()
    {
        if (saving) return;
        saving = true;
        created = null;
        var summary = $"{project.Name!.Trim()} · {project.Template} · {(project.Private ? "私有" : "公开")}";
        await Task.Delay(700);
        created = $"已模拟创建 {summary}";
        saving = false;
    }

    private sealed class Project
    {
        [Required(ErrorMessage = "请输入项目名称")]
        public string? Name { get; set; }
        public string Template { get; set; } = "Blazor Web App";
        public bool Private { get; set; } = true;
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Label` | `string` | 必填 | 控件的可见标签。 |
| `Id` | `string` | 自动生成 | 分配给输入控件，并用于 label 与说明关联。页面内须唯一。 |
| `Hint` | `string?` | 空 | 辅助说明，自动加入 aria-describedby。 |
| `Error` | `string?` | 空 | 覆盖验证消息，同时设置控件 aria-invalid。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

每个字段放一个 Vela 输入组件。点击标签可以聚焦控件。Error 优先于 EditContext 的首条错误，清除时传 null。无需重复添加 ValidationMessage。
