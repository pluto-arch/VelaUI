<!-- Generated from Vela.Docs/Library*.cs and Blocks. -->
# VToast · 轻提示

在视口边缘短暂显示操作结果，不抢走输入焦点。

[打开交互预览](https://velaui.dotnetgeek.club/components?name=VToast) · [Vela 组件索引](../component-index.md)

[接入 Vela](../../README.md) 后，在 `_Imports.razor` 中引入以下命名空间。布局类见 [examples.css](../../samples/Vela.Docs/wwwroot/examples.css)。

```razor
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
```

## 操作反馈

点击按钮查看成功或失败反馈。提示在 3 秒后自动关闭。 [查看 ToastBasic.razor](../../samples/Vela.Docs/Blocks/ToastBasic.razor)

```razor
<div class="wrap">
    <VButton OnClick="Save">保存更改</VButton>
    <VButton Variant="VVariant.Outline" OnClick="Warn">模拟失败</VButton>
</div>
<VToast @ref="toast" Label="保存通知" Duration="3000" />

@code {
    private VToast? toast;
    private Task Save() => toast!.ShowAsync("更改已保存", VTone.Success);
    private Task Warn() => toast!.ShowAsync("网络中断，稍后重试", VTone.Danger);
}
```

## 手动清除

连续添加 3 次，右上方只保留最近 2 条。 [查看 ToastPersistent.razor](../../samples/Vela.Docs/Blocks/ToastPersistent.razor)

```razor
<div class="wrap">
    <VButton OnClick="Add">添加提醒</VButton>
    <VButton Variant="VVariant.Outline" OnClick="Clear">清空通知</VButton>
</div>
<VToast @ref="inbox" Label="任务提醒" Placement="VPlacement.Top" MaxVisible="2" Duration="0" />

@code {
    private VToast? inbox;
    private int count;
    private Task Add() => inbox!.ShowAsync($"任务 {++count} 等待确认", VTone.Warning);
    private Task Clear() => inbox!.ClearAsync();
}
```

## 参数与事件

| 参数 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Duration` | `int` | 4000 | 显示时长，单位为毫秒。小于等于零时仅手动关闭。 |
| `MaxVisible` | `int` | 3 | 新增时超过上限会移除最早的通知，最小值为 1。 |
| `Placement` | `VPlacement` | Bottom | 在行末靠下显示，Top 改为靠上。 |
| `Label` | `string?` | 跟随语言（通知） | 通知区域的可访问名称。 |
| `CloseLabel` | `string?` | 跟随语言（关闭通知） | 关闭按钮的可访问名称。 |
| `Class` | `string?` | 空 | 追加到根元素的类名。其他未匹配的属性透传到根元素。 |

## 渲染与交互

在交互区域内放置 VToast 并用 @ref 获取引用。无需注册全局服务。建议同一位置只放一个实例。

调用 await toast.ShowAsync(message, tone, duration) 追加通知。tone 默认 Neutral，duration 可覆盖实例时长。鼠标悬停或关闭按钮获得焦点时暂停，离开后重新计时。用 ClearAsync() 清空队列。Danger 使用 alert，其他使用 status。
