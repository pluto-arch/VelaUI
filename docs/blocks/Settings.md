<!-- Generated from Library.Blocks.cs and Blocks. -->
# 个人设置 · Settings

管理资料、设备、通知和局部主题。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=Settings) · [接入 Vela](../../README.md)

## 操作示例

试着修改邮箱后撤销，再保存新名称。安全页可移除演示设备。关闭邮件会保留子项选择。切换外观只影响当前预览。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [SettingsBlock.razor](../../samples/Vela.Docs/Blocks/SettingsBlock.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<SettingsBlock />
```

## 数据与回调

NameChanged 返回保存的显示名称，SchemeChanged 返回 light、dark 或 system。设置保存在当前组件实例内。设备、验证选项和通知都是演示数据，实际应用需接入自己的账户和偏好服务。

## SettingsBlock.razor

```razor
@using System.ComponentModel.DataAnnotations

<div class="vb-page vb-settings" data-vela-theme="@scheme">
    @if (!HideHeading)
    {
        <div><h2>个人设置</h2><p>管理你的工作区偏好。演示更改只在当前页面生效。</p></div>
    }
    <VTabs Label="设置分区" Items="@tabs" Context="tab">
        @switch (tab.Value)
        {
            case "profile":
                <VCard Class="vb-stack">
                    <div class="vb-inline">
                        <VAvatar Name="@saved.Name" Size="VSize.Large" />
                        <div><h3>@saved.Name</h3><p>@saved.Email</p></div>
                    </div>
                    <EditForm @key="editKey" Model="@draft" OnValidSubmit="Save" OnInvalidSubmit="() => notice = null"
                              class="vb-stack" novalidate>
                        <DataAnnotationsValidator />
                        <VField Label="显示名称"><VTextInput @bind-Value="draft.Name" maxlength="32" /></VField>
                        <VField Label="联系邮箱"><VTextInput type="email" @bind-Value="draft.Email" /></VField>
                        <VField Label="个人简介"><VTextarea @bind-Value="draft.Bio" maxlength="160" /></VField>
                        <div class="vb-row">
                            <span role="status">@(Changed ? "有未保存的修改" : notice)</span>
                            <div class="vb-inline">
                                <VButton Variant="VVariant.Outline" OnClick="Undo">撤销</VButton>
                                <VButton Type="VButtonType.Submit">保存资料</VButton>
                            </div>
                        </div>
                    </EditForm>
                </VCard>
                break;
            case "security":
                <VCard Class="vb-stack">
                    <h3>账户安全</h3>
                    <label class="vb-row">新设备登录时验证邮箱<VSwitch @bind-Value="verifyDevice" /></label>
                    <VSeparator />
                    <h3>登录设备</h3>
                    <VItem Title="Chrome · macOS" Description="当前设备"><VBadge>在线</VBadge></VItem>
                    @if (otherDevice)
                    {
                        <VItem Title="Safari · iPhone" Description="上次使用于昨天">
                            <VButton Variant="VVariant.Outline" Size="VSize.Small" OnClick="() => confirming = true">移除设备</VButton>
                        </VItem>
                    }
                    else { <span role="status">其他设备已移除（演示）</span> }
                    <VAlertDialog @bind-Open="confirming" Title="移除这台设备？" Description="此操作仅从演示列表中移除 iPhone。"
                                  Danger ConfirmText="确认移除" OnConfirm="() => otherDevice = false" />
                </VCard>
                break;
            case "notifications":
                <VCard Class="vb-stack">
                    <h3>通知偏好</h3>
                    <label class="vb-row">接收邮件通知<VSwitch @bind-Value="mail" /></label>
                    <VSeparator />
                    <label class="vb-row">任务失败<VSwitch @bind-Value="failures" disabled="@(!mail)" /></label>
                    <label class="vb-row">每周摘要<VSwitch @bind-Value="summary" disabled="@(!mail)" /></label>
                    <p role="status">@(mail ? $"已启用 {(failures ? 1 : 0) + (summary ? 1 : 0)} 类邮件" : "邮件通知已暂停，保留各项偏好。")</p>
                </VCard>
                break;
            case "appearance":
                <VCard Class="vb-stack">
                    <h3>外观</h3>
                    <VRadioGroup Label="显示模式" Inline Options="@modes" @bind-Value="scheme" @bind-Value:after="Apply" />
                    <p>立即切换当前预览的主题，文档站保持原有设置。</p>
                    <VItem Title="主题预览" Description="项目列表与对话框使用相同配色。"><VBadge Tone="VTone.Success">可用</VBadge></VItem>
                </VCard>
                break;
        }
    </VTabs>
</div>

@code {
    [Parameter] public bool HideHeading { get; set; }
    [Parameter] public EventCallback<string> NameChanged { get; set; }
    [Parameter] public EventCallback<string?> SchemeChanged { get; set; }

    sealed record Profile
    {
        [Required(ErrorMessage = "请输入显示名称")]
        public string Name { get; set; } = "Sadie Wells";
        [Required(ErrorMessage = "请输入联系邮箱"), EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; } = "sadie@example.com";
        public string? Bio { get; set; } = "负责沿岸航线规划和每周的航行简报。";
    }

    int editKey;
    Profile saved = new(), draft = new();
    bool verifyDevice = true, otherDevice = true, confirming, mail = true, failures = true, summary;
    string? notice, scheme;
    bool Changed => draft != saved;

    readonly VTab[] tabs = [new("profile", "资料"), new("security", "安全"),
                            new("notifications", "通知"), new("appearance", "外观")];
    readonly VOption[] modes = [new("light", "浅色"), new("dark", "深色"), new("system", "跟随系统")];

    async Task Save()
    {
        saved = draft with { Name = draft.Name.Trim(), Email = draft.Email.Trim() };
        draft = saved with { }; editKey++;
        notice = "资料已保存";
        await NameChanged.InvokeAsync(saved.Name);
    }

    void Undo() { draft = saved with { }; editKey++; notice = null; }
    Task Apply() => SchemeChanged.InvokeAsync(scheme);
}
```
