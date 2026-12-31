<!-- Generated from Library.Blocks.cs and Blocks. -->
# 身份验证 · Authentication

演示密码登录、验证码登录、注册和找回密码。

[打开交互预览](https://velaui.dotnetgeek.club/blocks?name=Authentication) · [接入 Vela](../../README.md)

## 操作示例

仅使用示例信息，切勿填写真实密码。演示邮箱 sadie@example.com，演示密码 vela-demo，验证码 246810。可输入错误验证码检查提示。注册和重置不会创建账户或修改演示密码。

## 接入步骤

1. 引用 Vela.Blazor 并加载 vela.css。复制 [blocks.css](../../samples/Vela.Docs/wwwroot/blocks.css)，在组件库样式之后引入。
2. 将下列文件放入同一组件目录。页面需要交互式渲染，模板沿用宿主的渲染模式。

   - [AuthBlock.razor](../../samples/Vela.Docs/Blocks/AuthBlock.razor)

3. 在 _Imports.razor 加入以下命名空间，并引入模板所在的命名空间。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

4. 在宿主页放置入口组件。

```razor
<AuthBlock />
```

## 数据与回调

表单只演示界面状态，交互式服务器模式下输入会传给示例宿主。不会发送邮件、持久化凭据或建立登录会话。正式使用前移除演示常量与分支，将 Submit 和 UseCode 接到宿主身份服务。OnComplete 仅用于页面跳转。

## AuthBlock.razor

```razor
@using System.ComponentModel.DataAnnotations

<div class="vb-page vb-auth">
    <div class="vb-art" aria-hidden="true">
        <strong>Vela Studio</strong>
        <svg viewBox="0 0 520 520" preserveAspectRatio="xMidYMid slice" fill="none">
            <circle cx="322" cy="185" r="92" fill="#ddf7d7"/>
            @for (var n = 0; n < 42; n++)
            {
                <path d="@($"M-40 {240 + n*6} Q95 {145 + n*11} 260 {273 + n*5} T560 {191 + n*8}")"
                      stroke="#92ead4" stroke-width="1.1"/>
            }
            <path d="M180 302 315 92 276 302Z" fill="#fff"/>
            <path d="M294 302 318 166 389 302Z" fill="#89d8c8"/>
            <path d="M170 315 Q280 333 405 311 Q276 376 170 315" fill="#fff"/>
        </svg>
    </div>
    <div class="vb-access">
        <div class="vb-stack" @key="step">
            <h2 aria-live="polite">@Heading</h2>
            <p>仅供界面演示，请勿输入真实密码。不会发送邮件或保存凭据。</p>
            @if (step == Step.Done)
            {
                <VAlert Tone="VTone.Success">@result</VAlert>
                <VButton OnClick="Finish">@(OnComplete.HasDelegate ? "进入工作区" : "返回登录")</VButton>
            }
            else
            {
                <EditForm Model="@this" OnSubmit="_ => Submit()" class="vb-stack" novalidate autocomplete="off">
                    @if (step == Step.Register)
                    {
                        <VField Label="显示名称" Error="@nameError">
                            <VTextInput @bind-Value="name" maxlength="32" />
                        </VField>
                    }
                    @if (step is Step.Login or Step.Register or Step.Forgot)
                    {
                        <VField Label="邮箱" Error="@emailError">
                            <VTextInput type="email" @bind-Value="email" placeholder="sadie@example.com" />
                        </VField>
                    }
                    @if (step is Step.Login or Step.Register or Step.Reset)
                    {
                        <VField Label="@(step == Step.Reset ? "新密码" : "密码")" Error="@passwordError"
                                Hint="@(step == Step.Login ? "演示密码为 vela-demo" : "请输入至少 8 位演示字符")">
                            <VTextInput type="password" @bind-Value="password" autocomplete="new-password" />
                        </VField>
                    }
                    @if (step == Step.Code)
                    {
                        <p>验证 @email</p>
                        <VField Label="六位验证码" Hint="本次演示使用 246810" Error="@codeError">
                            <VInputOtp @bind-Value="code" />
                        </VField>
                    }
                    <VButton Type="VButtonType.Submit">@SubmitLabel</VButton>
                </EditForm>
                @if (step == Step.Login)
                {
                    <div class="vb-row">
                        <VButton Variant="VVariant.Ghost" Size="VSize.Small" OnClick="() => Go(Step.Register)">注册账户</VButton>
                        <VButton Variant="VVariant.Ghost" Size="VSize.Small" OnClick="() => Go(Step.Forgot)">忘记密码</VButton>
                    </div>
                    <VButton Variant="VVariant.Outline" OnClick="UseCode">使用验证码登录</VButton>
                }
                else
                {
                    <VButton Variant="VVariant.Ghost" OnClick="() => Go(Step.Login)">返回登录</VButton>
                }
            }
        </div>
    </div>
</div>

@code {
    // A UI demonstration. Replace Submit with the host's identity flow before use.
    [Parameter] public EventCallback OnComplete { get; set; }

    enum Step { Login, Register, Forgot, Code, Reset, Done }
    Step step, origin;
    string? name, email = "sadie@example.com", password, code, result;
    string? nameError, emailError, passwordError, codeError;

    string Heading => step switch {
        Step.Register => "创建账户", Step.Forgot => "找回密码", Step.Reset => "设置新密码",
        Step.Code => "验证邮箱", Step.Done => "演示完成", _ => "登录工作区"
    };

    string SubmitLabel => step switch {
        Step.Login => "登录", Step.Forgot => "获取验证码", Step.Code => "验证",
        Step.Reset => "重置密码", _ => "继续注册"
    };

    void Go(Step next)
    {
        nameError = emailError = passwordError = codeError = password = code = null;
        step = next;
    }

    bool ValidEmail()
    {
        email = email?.Trim();
        emailError = !string.IsNullOrEmpty(email) && new EmailAddressAttribute().IsValid(email)
            ? null : "请输入有效邮箱";
        return emailError is null;
    }

    void UseCode()
    {
        if (!ValidEmail()) return;
        origin = step;
        Go(Step.Code);
    }

    void Submit()
    {
        switch (step)
        {
            case Step.Forgot:
                UseCode();
                return;
            case Step.Register:
            case Step.Login:
                nameError = step == Step.Register && string.IsNullOrWhiteSpace(name) ? "请输入显示名称" : null;
                passwordError = step == Step.Login
                    ? password == "vela-demo" ? null : "请输入演示密码 vela-demo"
                    : password?.Length >= 8 ? null : "请输入至少 8 位演示字符";
                if (!ValidEmail() || nameError is not null || passwordError is not null) return;
                if (step == Step.Register) { UseCode(); return; }
                result = "已完成登录演示。";
                break;
            case Step.Code:
                if (code != "246810") { codeError = "验证码不匹配"; return; }
                if (origin == Step.Forgot) { Go(Step.Reset); return; }
                result = origin == Step.Register ? "已完成注册演示。" : "已完成验证码登录演示。";
                break;
            case Step.Reset:
                if (password is not { Length: >= 8 }) { passwordError = "请输入至少 8 位演示字符"; return; }
                result = "已完成重置演示，演示密码保持不变。";
                break;
        }
        Go(Step.Done);
    }

    Task Finish()
    {
        Go(Step.Login);
        return OnComplete.InvokeAsync();
    }
}
```
