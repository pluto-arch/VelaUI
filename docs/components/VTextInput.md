<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VTextInput · 文本输入

通过 @bind-Value 编辑单行文本，支持原生输入属性和 Blazor 表单验证。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VTextInput) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 名称绑定

输入名称并离开输入框，观察回写结果。 [查看 TextBasic.razor](../../samples/Vela.Docs/Blocks/TextBasic.razor)

```razor
<VField Label="显示名称" Hint="输入后按 Tab 离开输入框。">
    <VTextInput @bind-Value="name" placeholder="输入名称" maxlength="24" autocomplete="nickname" />
</VField>
<p>你好，@(string.IsNullOrWhiteSpace(name) ? "访客" : name)。</p>

@code {
    private string? name;
}
```

## 输入状态

对比大号、只读和禁用输入。 [查看 TextStates.razor](../../samples/Vela.Docs/Blocks/TextStates.razor)

```razor
<div class="stack">
    <VField Label="联系邮箱">
        <VTextInput Size="VSize.Large" type="email" @bind-Value="email" autocomplete="email" />
    </VField>
    <VField Label="用户编号" Hint="只读字段可以选中和复制。">
        <VTextInput @bind-Value="number" readonly />
    </VField>
    <VField Label="所属组织">
        <VTextInput @bind-Value="team" disabled />
    </VField>
</div>

@code {
    private string? email = "ava@example.com", number = "VELA-08", team = "Vela";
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
| `Value` | `string?` | null | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<string?>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<string?>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `type` | `HTML 属性` | text | 适用于 text、email、password、search 等文本类型。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

使用原生 change 事件。按 Tab 离开已修改的字段时回写。readonly 可以复制和提交，disabled 不随原生表单提交。placeholder 不能替代标签。
