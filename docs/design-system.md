# Vela 设计系统

[打开主题编辑器](http://127.0.0.1:5168/design) · [交互示例](http://127.0.0.1:5168/playground) · [首次接入](http://127.0.0.1:5168/start)

## 制作主题

1. 选择一种预设强调色，或分别设置浅色和深色的色值。默认主按钮使用墨色。需要突出品牌时开启“主按钮使用强调色”。
2. 对照两张预览卡，检查文字、按钮、开关和焦点的可读性。面板下方显示强调色与对应面板色的对比度。该数值只针对这两种颜色，无法代表徽标、悬停、错误、禁用等所有状态。
3. 选择布局密度，再调整圆角、字号、基础间距、控件高度和焦点描边。密度预设只修改高度与间距。点击“恢复默认”会同时恢复跟随系统。
4. 切换到组件、模板或 Playground 继续预览。编辑值保存在当前标签页的 sessionStorage 中，明暗模式使用 localStorage。浏览器禁止存储时，设置只在当前页面内有效。
5. 下载 vela-theme.css 或复制 CSS，在 vela.css 后面加载。下载内容包含设计变量。明暗模式由应用在容器上设置。

```html
<link rel="stylesheet" href="_content/Vela.Blazor/vela.css" />
<link rel="stylesheet" href="vela-theme.css" />
```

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
| `--vela-font` | 14px | 组件基础字号 |
| `--vela-font-sm` / `--vela-font-lg` | 基础字号 − 1px / + 2px | 小号与大号字的可选覆盖值 |
| `--vela-height` | 36px | 标准控件最小高度，触控与各尺寸有单独规则 |
| `--vela-space` | 4px | 作为 VField 间距、VCard 内边距等的倍数基准 |
| `--vela-radius` / `--vela-panel-radius` | 8px / 控件圆角 + 4px | 控件与 VCard、VDialog 圆角 |
| `--vela-focus-width` | 2px | 按钮、选项卡与其他键盘焦点轮廓宽度 |
| `--vela-shadow` | 双层软阴影 | 弹出面板阴影 |
| `--vela-speed` | 150ms | 控件过渡时间，默认遵循减少动态效果偏好 |

## 文档站操作

用 Ctrl + K 或 ⌘ K 搜索组件名、中文标题、参数、示例文件名、模板和指南。上下方向键选择，Enter 打开，Esc 关闭。组件页左侧可单独筛选目录。

每一处示例标题旁都有 Playground 链接。示例库运行已编译的 Razor 组件，可以重置当前示例、复制链接或切换到最大宽度 390px 的预览容器。窄屏模式不能替代真正的移动浏览器测试。

“编辑片段”支持 16 个组件的常量参数和有限的嵌套，面板下方可查看支持清单。使用引号包裹属性值，空标签需要自闭合。示例布局类 stack 和 wrap 来自 examples.css。输入不合法时保留最近一次有效预览。编辑区不会执行 C# 表达式、事件或任意 HTML。切换起始片段会替换当前内容，离开页面前请先复制。交互式服务器模式会把编辑内容发送到文档站，请勿输入密钥。
