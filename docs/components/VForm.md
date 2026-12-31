<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VForm · 表单

在 EditForm 上组合数据注解、异步规则与动态字段。提交时自动禁用字段并拦截重复提交。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VForm) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 异步检查标识

先提交空值，再输入 vela 并离开输入框。改为 studio 后提交。 [查看 FormAsync.razor](../../samples/Vela.Docs/Blocks/FormAsync.razor)

```razor
@using System.ComponentModel.DataAnnotations

<VForm TModel="Workspace" Model="workspace" ValidateAsync="CheckName" ValidateOnChange OnValidSubmit="Create">
    <VField Label="工作区标识" Class="validation-slot" Hint="使用 3–20 位小写字母。输入 vela 测试重名。">
        <VTextInput @bind-Value="workspace.Slug" autocomplete="off" />
    </VField>
    <div><VButton Type="VButtonType.Submit">创建工作区</VButton></div>
</VForm>
@if (created == workspace.Slug && created is not null)
{
    <VAlert Tone="VTone.Success">已创建工作区 @created</VAlert>
}

@code {
    private readonly Workspace workspace = new();
    private string? created;

    private sealed class Workspace
    {
        [Required(ErrorMessage = "请输入工作区标识")]
        [RegularExpression("[a-z]{3,20}", ErrorMessage = "请使用 3–20 位小写字母")]
        public string? Slug { get; set; }
    }

    private static async Task<IReadOnlyList<VFormError>> CheckName(Workspace model, CancellationToken token)
    {
        var slug = model.Slug;
        await Task.Delay(350, token);
        return slug == "vela" ? [new("标识已被使用", new FieldIdentifier(model, nameof(model.Slug)))] : [];
    }

    private async Task Create(Workspace model)
    {
        await Task.Delay(300);
        created = model.Slug;
    }
}
```

## 动态成员与跨行校验

添加成员并输入两个相同邮箱，再移除一行或修改第二个地址。 [查看 FormMembers.razor](../../samples/Vela.Docs/Blocks/FormMembers.razor)

```razor
@using System.ComponentModel.DataAnnotations

<VForm TModel="TeamModel" @key="revision" Model="team" ValidateAsync="CheckMembers" OnValidSubmit="Save">
    @foreach (var member in team.Members)
    {
        <div class="stack" @key="member">
            <VField Label="@($"成员 {team.Members.IndexOf(member) + 1} 邮箱")">
                <VTextInput type="email" @bind-Value="member.Email" />
            </VField>
            @if (team.Members.Count > 1)
            {
                <div><VButton Size="VSize.Small" Variant="VVariant.Ghost" OnClick="() => Remove(member)">移除成员</VButton></div>
            }
        </div>
    }
    <div class="wrap">
        <VButton Variant="VVariant.Outline" OnClick="Add" Disabled="@(team.Members.Count >= 5)">添加成员</VButton>
        <VButton Type="VButtonType.Submit">检查名单</VButton>
    </div>
</VForm>
@if (result is not null) { <span role="status">上次通过校验 · @result</span> }

@code {
    private sealed class Member { public string? Email { get; set; } }
    private sealed class TeamModel { public List<Member> Members { get; } = [new()]; }
    private readonly TeamModel team = new();
    private int revision;
    private string? result;

    private void Add() { team.Members.Add(new()); revision++; }
    private void Remove(Member member) { team.Members.Remove(member); revision++; }
    private void Save(TeamModel model) => result = string.Join("、", model.Members.Select(m => m.Email));

    private static Task<IReadOnlyList<VFormError>> CheckMembers(TeamModel model, CancellationToken token)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var errors = new List<VFormError>();
        foreach (var member in model.Members)
        {
            var email = member.Email?.Trim() ?? "";
            var field = new FieldIdentifier(member, nameof(member.Email));
            if (!new EmailAddressAttribute().IsValid(email)) errors.Add(new("请填写有效邮箱", field));
            else if (!seen.Add(email)) errors.Add(new("名单中已有该邮箱", field));
        }
        return Task.FromResult<IReadOnlyList<VFormError>>(errors);
    }
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `TModel` | `泛型参数` | 自动推断 | 引用类型。传递方法组时可显式指定。 |
| `Model` | `TModel` | 必填 | 模型实例。更换实例将重建 EditContext 并取消异步校验。 |
| `ChildContent` | `RenderFragment` | 必填 | 字段和提交按钮。不要嵌套其他表单。 |
| `FormName` | `string?` | 空 | 静态表单映射名称。 |
| `ValidateAsync` | `Func<TModel, CancellationToken, Task<IReadOnlyList<VFormError>>>?` | 空 | 返回错误列表，空列表表示通过。 |
| `ValidateOnChange` | `bool` | false | 字段值变化后也执行异步规则。 |
| `Debounce` | `int` | 300 | 变更校验等待毫秒数，提交跳过等待。 |
| `OnValidSubmit` | `EventCallback<TModel>` | 空 | 校验通过后接收模型。 |
| `OnError` | `EventCallback<Exception>` | 空 | 异步校验异常时通知，显示通用错误并阻止提交。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

交互模式支持变更校验与提交。静态 SSR 需提供 FormName、宿主表单映射和防伪配置，只在提交时验证。动态增删需要交互模式。

使用引用类型模型，内置 DataAnnotationsValidator。先执行数据注解，再执行完整异步校验。字段错误用 new VFormError(消息, new FieldIdentifier(实际绑定对象, 属性名))，省略 Field 时显示在表单底部。编辑会清除上一轮异步错误；变更校验以字段通知为准，文本框通常在失焦时触发。传递取消令牌，组件会丢弃过期结果。增删列表项时用稳定行键，并通过 @key 重建表单以清理已删除字段。提交回调负责持久化及处理业务异常，服务端仍需独立校验。
