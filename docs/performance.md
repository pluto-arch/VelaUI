# 表格渲染和 WebAssembly 体积

## 如何选取数据模式

| 场景 | 建议 | 需要注意 |
| --- | --- | --- |
| 每页几十条记录、显示总页数 | 使用 [VDataGrid](components/VDataGrid.md) 的 PageSize | 远程接口接收当前页、筛选词和排序条件，返回当前页及总数 |
| 本地已有大量等高行 | 设置 VirtualHeight 和 RowHeight | 搜索和排序仍作用于整个本地集合，全选作用于全部匹配记录 |
| 远程表格按滚动位置加载 | [VDataGrid](components/VDataGrid.md) 配合 WindowProvider 和 VirtualHeight | 使用从零开始的索引与过滤后总数，按稳定顺序截取。详见[业务场景](enterprise.md) |
| 自定义表头与行 | [VTable](components/VTable.md) 配合 VirtualHeight | 宿主控制筛选和排序。传数组或列表，避免每次渲染枚举远程查询 |
| 后端只读取可见区数据 | [VVirtualList](components/VVirtualList.md) 的 ItemsProvider | 使用起始索引、数量和取消令牌请求窗口 |

虚拟行的高度按内容最高的状态设置。多行说明、展开详情或可变高度编辑器建议使用分页，或在独立弹窗中编辑。可试用[万行明细](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridWindow)和[编辑项目](https://velaui.dotnetgeek.club/components?name=VDataGrid#GridEdit)。

## 复现方法

在仓库根目录执行以下命令。完整脚本会将独立 WASM 测试宿主发布到临时目录，并在结束后删除临时产物。JSON 写入标准输出，构建日志写入标准错误。

```sh
mkdir -p artifacts/performance
bash tests/performance.sh > artifacts/performance/current.json
```

仅测服务端渲染可以运行 `dotnet run -c Release --project tests/Performance`。建议在同一台机器上使用相同 SDK、架构与发布配置，关闭其他负载后多次比较。

## preview.11 的本地测量

本次环境为 macOS Arm64、.NET SDK 10.0.405 和运行时 10.0.16。[测试程序](../tests/Performance/Program.cs)使用同一组 10,000 条本地记录和三列数据，每种模式预热 3 次，采样 11 次。每轮新建 HtmlRenderer，计时从创建渲染任务前开始，到 HTML 字符串生成结束。行数作为断言，耗时和分配量记录中位数。

| 模式 | 首次输出行数 | HTML 字节 | 渲染耗时 | 进程分配量（字节） |
| --- | ---: | ---: | ---: | ---: |
| 每页 25 行 | 25 | 4,442 | 0.052 ms | 59,136 |
| 288 px 窗口，行高 48 px | 6 | 1,365 | 0.016 ms | 14,864 |
| 单页全部输出 | 10,000 | 769,758 | 8.015 ms | 5,766,416 |

测量覆盖组件静态渲染和 HTML 序列化。网络、数据查询、浏览器绘制和交互接管耗时另计。分配量使用进程计数器差值，可能包含其他线程的分配。交互接管后会渲染邻近行以支持滚动，实际挂载数量随视口变化。[浏览器测试](../tests/browser/production.cjs)会滚动到最后一行、检查挂载数量并重新筛选。

## WASM 文件

[独立宿主](../tests/Standalone/Standalone.csproj)使用 Release 发布和默认程序集裁剪，开启完整区域性数据。本次未安装可选的 wasm-tools 工作负载。统计发布目录 `wwwroot/_framework` 下的 `.wasm` 文件及其对应的 `.br` 文件。

| 范围 | 文件数 | 原始字节 | Brotli 字节 |
| --- | ---: | ---: | ---: |
| 全部 WASM 文件 | 46 | 7,304,855 | 2,408,664 |
| 其中 Vela.Blazor | 1 | 339,733 | 99,408 |

Vela.Blazor 一行是已裁剪的单个程序集。应用实际加载量还受组件引用、依赖、区域性数据、其他静态资源、服务器压缩与缓存策略影响。部署前请对目标应用重新测量。

验证发布后的交互时，先按[开发与验证指南](engineering.md)启动 5181 的宿主，再在独立终端执行以下命令。

```sh
dotnet publish tests/Standalone -c Release -o artifacts/standalone
python3 -m http.server 5183 --bind 127.0.0.1 --directory artifacts/standalone/wwwroot
```

在 tests/browser 目录执行 `VELA_STANDALONE=http://127.0.0.1:5183 npm run test:modes`。此处静态服务器用于本地功能验证。
