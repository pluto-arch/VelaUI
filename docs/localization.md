# 语言与日期

## 文档站的语言偏好

点击页头的地球图标，在简体中文（zh-CN）和 English（en-US）之间切换。首次访问默认显示简体中文。导航、目录、搜索结果、参数说明、预览、可复制的 Razor 源码和后台模板使用指南跟随站点语言。搜索框和组件目录都支持中英文关键词。独立的 Vela.Admin 应用有自己的界面和配置。

示例使用虚构的英文姓名和 `example.com` 邮箱。切换语言后，同一位成员的姓名和邮箱保持不变。例如，在[项目表格](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridBasic)中搜索 `Sadie Wells`，两种语言下都会显示 Atlas 和 Drift。

切换时会重新加载当前地址，保留组件名、示例和锚点。请先复制 Playground 中尚未保存的修改。浏览器在当前主机下用 `vela-docs-language` Cookie 保存选择一年，清除该 Cookie 后恢复中文。localhost 和局域网 IP 各自保存偏好。站点使用 ASP.NET Core 请求本地化中间件，预渲染与交互连接使用同一个语言设置。

## 在局部切换组件语言

在[快速开始](https://velaui.dotnetgeek.club/start#locale)的日历示例中选一个日期，再用日历上方的按钮切换语言。月份、星期标题、周首日与日历的可访问名称会一起改变。选中的日期和当前月份会保留。完整代码见 [CalendarLocale.razor](../samples/Vela.Docs/Blocks/CalendarLocale.razor)。

## 从早期预览版升级

过去一部分标签写死为中文。现在支持本地化的可选文案参数默认是 `null`。组件先使用显式传入的文案，其次使用最近一层级联的 [VelaLocale](../src/Vela.Blazor/Components/VelaLocale.cs)，缺省时根据 `CultureInfo.CurrentUICulture` 选择语言。中文与不变区域性沿用简体中文，其余使用英语。空字符串也是显式值，请给图标按钮保留可访问名称。

如果已有应用希望始终显示中文，在交互式布局内包住子树即可。固定值才使用 `IsFixed`。

```razor
<CascadingValue Value="VelaLocale.Chinese" IsFixed>
    <section lang="zh-CN">@Body</section>
</CascadingValue>
```

## 自定义区域

使用 `with` 创建局部副本。下面的日历使用英语和周一作为每周起点。为避免不同用户的设置相互影响，请把可变的语言选择保存在组件或当前用户的作用域中。

```razor
@using Vela.Blazor
<CascadingValue Value="Language">
    <section lang="en-GB">
        <VCalendar @bind-Value="selected" />
    </section>
</CascadingValue>

@code {
    private DateOnly? selected;
    private static readonly VelaLocale Language = VelaLocale.English with
    {
        Calendar = "Delivery date",
        Culture = System.Globalization.CultureInfo.GetCultureInfo("en-GB"),
        FirstDayOfWeek = DayOfWeek.Monday,
        DateFormat = "dd/MM/yyyy",
        MonthFormat = "MMMM yyyy"
    };
}
```

- 中文预设周一开始，英语预设周日开始。月份标题使用 `MonthFormat`，日期区间使用 `DateFormat`。公历日期按钮的可访问名称保持 ISO 格式，交互日期输入使用 yyyy-MM-dd，时间使用 HH:mm 或 HH:mm:ss。静态 SSR 中的原生日期和时间面板由浏览器控制。
- 修改带参数的文案时请保留 `{0}`。单数和复数分别配置，例如 `Record` 和 `Records`。
- 宿主负责业务文案、数据注解校验消息、页面的 `lang` 和 `dir`，以及数字与表单的绑定区域性。
- 按页交互或 Auto 模式应在交互式根节点内部设置级联值。预渲染和客户端启动时用相同的语言选择。需要跨语言切换日期格式的 WASM 项目可参照[示例项目](../tests/RenderModes.Client/RenderModes.Client.csproj)加载完整区域性数据，注意下载体积。仅有不变区域性数据时，预设使用不变格式回退，星期名称等可能无法翻译。
- 从右向左布局已对标签页和日历方向键做浏览器验证。其他组件与第三种语言仍需结合具体页面检查。

## 维护文档站翻译

- 站点界面通过 `DocsLanguage.L` 选择中英文。组件说明、示例标题、参数和模板文案保留在 `Library*.cs`，英文对应项放入 [Guides.en.json](../samples/Vela.Docs/Localization/Guides.en.json)。`tests/verify.sh` 导出文档时也会检查英文目录。
- 修改 `Blocks/*.razor` 中的示例后，在 [Examples.en.tsv](../samples/Vela.Docs/Localization/Examples.en.tsv) 中补齐英文文本。每行用一个制表符分隔原文与译文。含数字或英文标识符的混合短语优先匹配完整条目，适合日期或有语序变化的提示。构建时生成的英文 Razor 同时用于交互预览和源码面板，缺少中文片段的译文时会报告对应文件。
- 运行文档站后执行 `VELA_LOCALIZATION_ONLY=1 node tests/browser/smoke.cjs`，检查语言切换、所有组件页的英文内容、双语搜索和不同浏览器会话之间的偏好隔离。
