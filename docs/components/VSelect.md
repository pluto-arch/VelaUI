<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VSelect · 下拉选择

使用浏览器原生单选菜单，绑定字符串、数字或其他可解析的值。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VSelect) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 选择角色

切换角色查看权限说明。 [查看 SelectBasic.razor](../../samples/Vela.Docs/Blocks/SelectBasic.razor)

```razor
<VField Label="默认角色">
    <VSelect Items="roles" @bind-Value="role" />
</VField>
<p>@(role == "write" ? "可以修改项目内容。" : "只能查看项目内容。")</p>

@code {
    private string role = "read";
    private readonly VOption[] roles = [
        new("read", "查看者"), new("write", "编辑者"), new("admin", "管理员", Disabled: true)
    ];
}
```

## 可空数字

显示文本与实际绑定的数值相互独立。 [查看 SelectNumber.razor](../../samples/Vela.Docs/Blocks/SelectNumber.razor)

```razor
<VField Label="每页显示" Hint="选择自动时，绑定值为 null。">
    <VSelect TValue="int?" @bind-Value="limit">
        <option value="">自动</option>
        @foreach (var size in new[] { 10, 25, 50 })
        {
            <option value="@size">@size 条</option>
        }
    </VSelect>
</VField>
<p>当前设置 · @(limit?.ToString() ?? "自动")</p>

@code {
    private int? limit = 25;
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `TValue` | `泛型参数` | 由绑定推断 | 选项的目标类型。 |
| `Value` | `TValue` | default | 推荐使用 @bind-Value，同时生成回调与字段表达式。 |
| `ValueChanged` | `EventCallback<TValue>` | 空 | 值变更后通知父组件。 |
| `ValueExpression` | `Expression<Func<TValue>>?` | 绑定生成 | 关联 EditContext 的字段。手动绑定时必须提供。 |
| `DisplayName` | `string?` | 空 | 可读的字段名，供验证或解析错误使用。 |
| `Size` | `VSize` | Medium | 可选 Small、Medium、Large。 |
| `AdditionalAttributes` | `属性字典` | 空 | class、disabled、name、aria-* 等传给原生控件。包在 VField 内时由字段提供 id。 |
| `Items` | `IReadOnlyList<VOption>?` | 空 | 原生选项列表，使用可解析的唯一 Value。与 ChildContent 二选一。 |
| `ParsingErrorMessage` | `string?` | 自动生成 | 转换失败时显示的消息。 |
| `ChildContent` | `RenderFragment?` | 空 | 原生 option 或 optgroup。 |

## 渲染与交互

静态 SSR 可使用原生表单提交，由宿主提供 FormName 和表单映射。即时回写与客户端校验需要交互模式。

支持 base-select 和 ::picker(select) 的浏览器使用 Vela 配色、圆角和阴影绘制菜单，其他浏览器使用系统菜单。保留原生键盘操作。option 的 value 应能转换为 TValue。空字符串可映射为可空数字的 null。只支持单选。静态 SSR 表单推荐使用 Items，回发时由组件标记选中项。手写静态 option 需自行设置 selected。
