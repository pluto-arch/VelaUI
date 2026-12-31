# 开发与验证

从仓库根目录执行命令。组件库和 bUnit 测试同时面向 .NET 10 与 .NET 11。文档站和测试宿主继续使用 .NET 10。仅安装 .NET 10 SDK 时，项目引用和本地测试只编译 net10.0，打包会拒绝产出不完整的 UI 包。版本和 ASP.NET Core 包补丁在 [Directory.Build.props](../Directory.Build.props) 管理。文档站与模板安装说明从组件程序集读取版本。

## 日常检查

```sh
bash tests/verify.sh
```

脚本对整个解决方案执行 Release 构建并把警告视为错误，运行 [bUnit 测试](../tests/Vela.Tests/ComponentTests.cs)，再在临时目录生成文档并与仓库比对。它还检查 README 的安装版本。导出时校验公开组件、参数名称、类型与可空性，并检查非泛型组件的部分枚举、布尔和整数默认值。HTML 透传属性、动态默认值与行为说明需要人工审阅。

修改组件时，更新 [Library 系列文件](../samples/Vela.Docs/Library.cs) 和 [Blocks 示例](../samples/Vela.Docs/Blocks)，然后重新生成文档。删除或改名时要单独检查是否遗留旧文件。

```sh
dotnet build Vela.slnx -c Release -warnaserror
dotnet samples/Vela.Docs/bin/Release/net10.0/Vela.Docs.dll --export-docs docs/components
dotnet samples/Vela.Docs/bin/Release/net10.0/Vela.Docs.dll --export-blocks docs/blocks
bash tests/verify.sh
```

## 渲染模式

组件沿用宿主选择。下表是代表性场景的测试范围。个别组件的限制以对应文档的“渲染与交互”为准。

| 路径 | 验证内容 |
| --- | --- |
| 5181 / | [静态表单](../tests/RenderModes/Invite.razor)禁用 JavaScript，检查原生折叠、VForm 数据注解与异步校验、重复地址、重试以及下拉框和复选框回填 |
| 5181 /server | Interactive Server，另用 Chromium 断开 WebSocket 并验证同一会话重连后草稿、弹窗、计数、标签页和流式内容 |
| 5181 /wasm | 先返回静态 HTML，随后在 WebAssembly 中交互 |
| 5181 /auto | 新浏览器上下文记录首访的实际渲染器，加载 WASM 后重访并断言运行在 WebAssembly |
| 5182 / | 独立 WebAssembly 应用直接挂载同一份组件树 |

[共享页面](../tests/RenderModes.Client/Probe.razor)验证组件挂载与移除、焦点、键盘、语言切换、审批、流式内容、异步表单重试、列宽键盘操作、虚拟行定位、局部主题和图表选点。预渲染阶段不应开始枚举流。Chromium 还在 360 和 1280 像素宽度下比较明暗两种主题的日历截图，以同次运行的 Server 截图比对两种 WASM 宿主。该检查能发现不同宿主的渲染差异，无法发现三个宿主同步发生的样式变化。

静态表单由宿主配置防伪中间件、唯一表单名和映射模型。选择项用 `VSelect.Items`，不能同时传入子内容。自写 `option` 时需要自行输出与模型匹配的 `selected`。示例仅模拟邀请。需要 C# 事件、焦点管理或即时回写的页面启用交互模式。

## 浏览器回归

先通过日常检查。以下三个宿主分别在独立终端运行。文档站和两个测试应用都只监听本机回环地址。

```sh
ASPNETCORE_ENVIRONMENT=Development dotnet run --project samples/Vela.Docs -c Release --no-build --no-launch-profile --urls http://127.0.0.1:5168
ASPNETCORE_ENVIRONMENT=Development dotnet run --project tests/RenderModes -c Release --no-build --no-launch-profile --urls http://127.0.0.1:5181
ASPNETCORE_ENVIRONMENT=Development dotnet run --project tests/Standalone -c Release --no-build --no-launch-profile --urls http://127.0.0.1:5182
```

然后在另一终端运行以下检查。文档站使用 Chromium。渲染模式默认使用 Chromium、Firefox 和 WebKit。

```sh
cd tests/browser
npm ci
npx playwright install chromium firefox webkit
npm test
npm run test:playground
npm run test:modes
```

- `VELA_BROWSERS=chromium,webkit npm run test:modes` 可缩小范围。通过 `VELA_MODES` 和 `VELA_STANDALONE` 更改测试地址，`CHROME_PATH` 可指定本地 Chrome。
- 文档站检查涵盖站内真实导航、历史记录、主题、表单、模板、AI 交互与 axe 扫描。Playground 逐项检查源码和窄屏布局。
- 安装包验证使用 `bash tests/package.sh`。在 .NET 11 SDK 下可用 `bash tests/package.sh net11.0` 验证独立消费项目。设置 `VELA_PACKAGE` 为已生成包的绝对路径可复用同一包。完整的 [NuGet 发布前验证](nuget.md#skill-验证) 还会调用两个独立工具检查包内 Skill。

## 选择面板专项测试

在 tests/browser 运行 `VELA_PICKERS_ONLY=1 npm test`，检查深色与自定义强调色、日历边界、时间草稿、键盘选择、窄屏定位与下拉菜单。多渲染模式测试同时检查预渲染原生输入和接管后的面板回写。

## 设计系统专项测试

启动文档站后，在 tests/browser 运行 `VELA_VISUAL_ONLY=1 npm test`。覆盖预设和字体持久化、CSS 下载、明暗图表、状态预览、减少动态效果、键盘点选、窄屏刻度和模板局部主题。组件侧的 [VisualTests](../tests/Vela.Tests/VisualTests.cs) 检查输入归一化、预设对比度、坐标格式、数据对齐、零值、环形比例和选择状态。

## 企业应用专项测试

启动文档站后，在 tests/browser 中运行 `VELA_ENTERPRISE_ONLY=1 npm test`，检查高级表单绑定、级联路径、列管理和 CSV 内容、十万行远程滚动与重试、文件归档、看板拖动、分步校验及三个业务模板。这组检查已纳入 `npm test`。多渲染模式宿主另测数字输入和从本地数据切换到远程窗口。

## 表单、表格和主题专项测试

启动文档站后，在 tests/browser 中运行 `VELA_PRODUCTION_ONLY=1 npm test`。测试包含跨行重复校验、移除字段、提交锁定、拖动调宽、万行定位、编辑与取消、主题覆盖与恢复。该组也包含在常规 `npm test` 中。性能数据单独采集，详见[性能基准](performance.md)。

## 组件变更检查表

1. 保持受控值与事件配对，覆盖禁用、空值、重复键、取消与重试。新增默认文案时同步[中英文及格式占位符](localization.md)。
2. 只在进入交互后绑定 DOM 和启动流。绑定按实例释放，处理导入期间组件被移除以及 Server 断开连接，保留其他异常供诊断。
3. 为组件添加可运行示例与边界案例，核对代码、参数表、示例索引与下载文件。新增第三方脚本前检查对静态宿主和 WASM 客户端的影响。
4. 手动用键盘和读屏软件验证标签、错误提示、弹窗焦点返回和流式播报。在真机检查触摸目标、软键盘、缩放、深色主题及长文案。记录浏览器、辅助技术版本和复现步骤。
