<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VDialog · 对话框

以模态方式请求用户确认、填写信息或完成一项短任务。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VDialog) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 确认操作

打开后，取消按钮首先获得焦点。 [查看 DialogBasic.razor](../../samples/Vela.Docs/Blocks/DialogBasic.razor)

```razor
<VButton OnClick="() => open = true">打开对话框</VButton>
<VDialog Title="保存草稿？" @bind-Open="open">
    <p>关闭编辑器后，可以在草稿箱中继续编辑。</p>
    <div class="actions">
        <VButton Variant="VVariant.Outline" autofocus OnClick="() => open = false">取消</VButton>
        <VButton OnClick="Save">保存草稿</VButton>
    </div>
</VDialog>
@if (saved)
{
    <p role="status">草稿已保存（演示）。</p>
}

@code {
    private bool open, saved;
    private void Save()
    {
        saved = true;
        open = false;
    }
}
```

## 团队成员

点击邀请成员，输入 ava@example.com 触发重复提示，再更换邮箱重试。 [查看 Team.razor](../../samples/Vela.Docs/Blocks/Team.razor)

```razor
@using System.ComponentModel.DataAnnotations

<div class="stack">
    @foreach (var member in members)
    {
        <div class="person" @key="member.Email">
            <span aria-hidden="true" class="portrait"></span>
            <div><strong>@member.Name</strong><small>@member.Email</small></div>
            <VBadge>@member.Role</VBadge>
        </div>
    }
    <VButton Variant="VVariant.Outline" OnClick="Start">
        <svg width="16" height="16" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.75" fill="none" aria-hidden="true">
            <path d="M14 7a4 4 0 1 1-8 0 4 4 0 1 1 8 0ZM3 21v-2a5 5 0 0 1 5-5h4a5 5 0 0 1 5 5v2m2-15v7m-3.5-3.5h7"/>
        </svg>
        邀请成员
    </VButton>
    @if (added is not null)
    {
        <VAlert Tone="VTone.Success">已添加 @added（本地演示）</VAlert>
    }
</div>
<VDialog Title="邀请成员" @bind-Open="open" Busy="sending">
    <EditForm Model="invite" OnValidSubmit="Invite" class="stack" novalidate>
        <DataAnnotationsValidator />
        <span class="muted">仅预览邀请流程，不会发送邮件。</span>
        <VField Id="invite-email" Label="邮箱地址">
            <VTextInput @bind-Value="invite.Email" type="email" placeholder="ava@example.com" autofocus disabled="@sending" />
        </VField>
        <VField Id="invite-role" Label="项目角色">
            <VSelect @bind-Value="invite.Role" disabled="@sending">
                <option>编辑者</option>
                <option>查看者</option>
            </VSelect>
        </VField>
        @if (failed)
        {
            <VAlert Tone="VTone.Danger">该成员已在团队中，请更换邮箱。</VAlert>
        }
        <div class="actions">
            <VButton Variant="VVariant.Outline" Disabled="sending" OnClick="() => open = false">取消</VButton>
            <VButton Type="VButtonType.Submit" Loading="sending">发送邀请</VButton>
        </div>
    </EditForm>
</VDialog>

@code {
    private readonly List<(string Name, string Email, string Role)> members = [
        ("Ava Quinn", "ava@example.com", "所有者"),
        ("Sadie Wells", "sadie@example.com", "编辑者"),
        ("Theo Frost", "theo@example.com", "查看者")
    ];
    private bool open, sending, failed;
    private string? added;
    private Invitation invite = new();

    private void Start()
    {
        invite = new();
        added = null;
        failed = false;
        open = true;
    }

    private async Task Invite()
    {
        if (sending) return;
        sending = true;
        var email = invite.Email!.Trim();
        await Task.Delay(650);
        sending = false;
        failed = members.Any(m => string.Equals(m.Email, email, StringComparison.OrdinalIgnoreCase));
        if (failed) return;
        added = email;
        members.Add((email.Split('@')[0], email, invite.Role));
        open = false;
    }

    private sealed class Invitation
    {
        [Required(ErrorMessage = "请输入邮箱地址"), EmailAddress(ErrorMessage = "请输入有效的邮箱地址")]
        public string? Email { get; set; }
        public string Role { get; set; } = "编辑者";
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Title` | `string` | 必填 | 可见标题，同时提供对话框的可访问名称。 |
| `Open` | `bool` | false | 由调用方维护的显示状态。 |
| `OpenChanged` | `EventCallback<bool>` | 空 | 使用 @bind-Open 时由 Razor 生成，手动处理时需更新父组件的值。 |
| `Busy` | `bool` | false | 忙碌时阻止内置关闭。 |
| `CloseLabel` | `string?` | 跟随语言（关闭） | 关闭按钮的可访问名称。 |
| `ChildContent` | `RenderFragment?` | 空 | 放在开始和结束标签之间的内容。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

需要交互式渲染。首次打开时按需加载 dialog.js。

使用 @bind-Open。autofocus 设置首个焦点，Tab 在弹窗内导航，Esc 请求关闭。关闭后焦点返回触发器。Busy 仅锁定关闭按钮和 Esc，自定义取消按钮也要显式禁用。
