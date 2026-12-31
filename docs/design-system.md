# Vela 设计系统

[打开主题编辑器](https://velaui.dotnetgeek.club/design) · [交互示例](https://velaui.dotnetgeek.club/playground) · [首次接入](https://velaui.dotnetgeek.club/start)

## 制作主题

1. 点击顶部预设会替换当前整套设置。只想调色时，在左栏选择强调色，或分别设置浅色和深色色值。默认主按钮使用墨色。需要突出品牌时开启“主按钮使用强调色”。
2. 在表单、图表和交互状态之间切换，对照两张预览卡，检查文字、按钮、开关、校验错误和焦点的可读性。面板下方显示强调色与对应面板色的对比度。该数值只针对这两种颜色，无法代表徽标、悬停、错误、禁用等所有状态。
3. 选择布局密度，再调整圆角、字号、基础间距、控件高度和焦点描边。展开“组件圆角”分别调整按钮、输入框和面板，点击“跟随控件圆角”清除局部覆盖。密度预设只修改高度与间距。点击“恢复默认”会同时恢复跟随系统。
4. 切换到组件、模板或 Playground 继续预览。编辑值保存在当前标签页的 sessionStorage 中，明暗模式使用 localStorage。浏览器禁止存储时，设置只在当前页面内有效。
5. 下载 vela-theme.css 或复制 CSS，在 vela.css 后面加载。下载内容包含设计变量。明暗模式由应用在容器上设置。

```html
<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />
<link rel="stylesheet" href="vela-theme.css" />
```

## 在 Razor 中使用预设

预设随 Vela.Blazor 一同提供，无需注册服务。将 Style 放到带 data-vela-theme 的容器上，或将 Css 保存为样式表。可运行的[局部主题示例](https://velaui.dotnetgeek.club/components?name=VCard#ThemeScope)在同一页面使用两套主题。

| 预设 | C# | 字体 | 高度 / 基础间距 | 动效 |
| --- | --- | --- | --- | --- |
| 海松 | VTheme.Default | 跟随应用 | 36 / 4 px | 150 ms |
| 港湾 | VTheme.Harbor | 无衬线 | 32 / 3 px | 100 ms |
| 鸢尾 | VTheme.Iris | 圆体 | 38 / 4 px | 200 ms |
| 沙丘 | VTheme.Dune | 衬线 | 42 / 5 px | 220 ms |

```razor
<section data-vela-theme="system" style="@theme.Style">
    <VCard>
        <VButton>保存更改</VButton>
    </VCard>
</section>

@code {
    private readonly VTheme theme = VTheme.Iris with
    {
        Light = "#6941bd", Dark = "#c9afff", ButtonRadius = 10,
        Typeface = VTypeface.Sans, Speed = 120
    };
}
```

VTheme 通过 with 生成新配置。Style 和 Css 输出前会调用 Normalize，将数值限制在编辑器范围内。强调色使用六位十六进制，格式错误时回退到默认颜色。开启 AccentButton 后，主按钮在浅色和深色下分别选取对比度较高的黑字或白字。VTheme.Contrast 可以比较两个六位色值。字体选项依赖设备已有字体，缺少圆体或衬线字形时浏览器会使用后备字体。

## 作用范围

导出文件的选择器为 `:root, [data-vela-theme]`，覆盖全局及局部主题。仅定制一块工作区时，将选择器换成局部类。具有 data-vela-theme 的子容器会重新声明基础变量，需要时在子容器上也指定该类。

```razor
<section class="project-theme" data-vela-theme="dark">
    <VCard>
        <VButton>创建项目</VButton>
    </VCard>
</section>
```

```css
.project-theme {
  --vela-accent: light-dark(#2563d9, #87baff);
  --vela-primary: var(--vela-accent);
  --vela-on-primary: var(--vela-background);
  --vela-radius: 10px;
  --vela-panel-radius: 16px;
  --vela-height: 40px;
  --vela-space: 5px;
  --vela-font: 15px;
  --vela-focus-width: 3px;
}
```

## 语义与尺度

| CSS 变量 | 默认值或计算方式 | 用途 |
| --- | --- | --- |
| `--vela-background` / `--vela-surface` / `--vela-subtle` | 见编辑器的语义色表 | 页面、卡片与浮层、次级背景 |
| `--vela-text` / `--vela-muted` | 正文、辅助文字 | 使用系统字体，宿主可指定字体族 |
| `--vela-line` / `--vela-edge` | 分隔线、控件边界 | 输入框和需清晰辨认的边界使用 edge |
| `--vela-accent` | 浅色 #08796a，深色 #5ddeca | 选中、焦点与强调状态 |
| `--vela-danger` / `--vela-warning` / `--vela-success` | 见语义色表 | 状态色，搭配明确文字 |
| `--vela-primary` / `--vela-on-primary` | 回退到 text / background | VButton 主按钮背景和文字，需配对设置 |
| `--vela-family` | 跟随应用 | 可选字体栈，VTypeface 支持 Inherit、Sans、Rounded、Serif、Mono |
| `--vela-font` | 14px | 组件基础字号 |
| `--vela-font-sm` / `--vela-font-lg` | 基础字号 − 1px / + 2px | 小号与大号字的可选覆盖值 |
| `--vela-height` | 36px | 标准控件最小高度，触控与各尺寸有单独规则 |
| `--vela-space` | 4px | 作为 VField 间距、VCard 内边距等的倍数基准 |
| `--vela-radius` / `--vela-panel-radius` | 8px / 控件圆角 + 4px | 控件与 VCard、VDialog 圆角 |
| `--vela-button-radius` | 回退到控件圆角 | VButton 的独立圆角 |
| `--vela-input-radius` | 回退到控件圆角 | 使用 v-input 或 v-select 的输入框和原生下拉框 |
| `--vela-focus-width` | 2px | 按钮、选项卡与其他键盘焦点轮廓宽度 |
| `--vela-shadow` | 双层软阴影 | 弹出面板阴影 |
| `--vela-speed` | 150ms | 控件过渡时间，默认遵循减少动态效果偏好 |
| `--vela-ease` | cubic-bezier(.2,.72,.25,1) | 入场与控件过渡曲线 |
| `--vela-chart-1` 至 `--vela-chart-6` | 第一色跟随强调色 | 主系列、对比系列、环形分段 |
| `--vela-chart-height` | 168px | 折线图、面积图、组合图的绘图区高度 |

## 选择面板

[日期选择](components/VDatePicker.md)和[时间选择](components/VTimePicker.md)在交互模式下使用 Vela 浮层。选中日期和时间使用 `--vela-accent`，文字使用 `--vela-on-accent`。VTheme 会按强调色自动选取黑字或白字。主题样式应设置在输入框与面板共同的容器上，例如 VField 外的 section。静态 SSR 使用原生日期和时间输入。

[VSelect](components/VSelect.md)、级联选择、模型选择和看板中的单选菜单会在支持 `appearance: base-select` 与 `::picker(select)` 的浏览器中采用主题样式。其他浏览器保留系统菜单。需要跨浏览器一致的可搜索选项列表时可使用 [VCombobox](components/VCombobox.md)。

## 交互与动效

在“动效预览”分别打开弹窗、侧栏和浮层。Speed 可设为 0 到 300 毫秒，控制界面过渡和入场持续时间。设为 0 仍会保留加载指示。系统开启减少动态效果时，组件停用过渡、滑入和持续旋转，按钮加载指示改用静态虚线。弹窗关闭沿用原生焦点恢复，无需等待过渡结束。

[图表示例](https://velaui.dotnetgeek.club/components?name=VChart)支持鼠标悬停、键盘聚焦和触屏点选。趋势图的“查看数据”可展开完整数值，在静态 SSR 下也能使用。选择浅色和深色时都要检查两个系列能否分辨。双折线使用实线和虚线区分，组合图用柱和线区分。窄屏会抽取关键刻度，原始数据点全部保留。

## 按组件覆盖

在应用的局部容器上声明变量，可只改变一个工具栏中的按钮和输入框。没有设置覆盖值的组件继续跟随通用圆角。查看[可运行的按钮示例](https://velaui.dotnetgeek.club/components?name=VButton#ButtonTheme)。

```css
.project-tools {
    --vela-button-radius: 20px;
    --vela-input-radius: 4px;
    --vela-panel-radius: 16px;
}
```

## 文档站操作

用 Ctrl + K 或 ⌘ K 搜索组件名、中文标题、参数、示例文件名、模板和指南。上下方向键选择，Enter 打开，Esc 关闭。组件页左侧可单独筛选目录。

点击示例上方的“窄屏”把当前演示区域限制到 300px，点击井号链接定位到该示例。模板页可单独切换预览主题，模板内部声明的局部主题仍然生效。每一处示例标题旁都有 Playground 链接。示例库运行已编译的 Razor 组件，可以重置当前示例、复制链接或切换到最大宽度 390px 的预览容器。窄屏模式不能替代真正的移动浏览器测试。

“编辑片段”支持 16 个组件的常量参数和有限的嵌套，面板下方可查看支持清单。使用引号包裹属性值，空标签需要自闭合。示例布局类 stack 和 wrap 来自 examples.css。输入不合法时保留最近一次有效预览。编辑区不会执行 C# 表达式、事件或任意 HTML。切换起始片段会替换当前内容，离开页面前请先复制。交互式服务器模式会把编辑内容发送到文档站，请勿输入密钥。
