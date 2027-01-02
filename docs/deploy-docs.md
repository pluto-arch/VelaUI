# 发布 Vela 文档站

站点使用 `https://velaui.dotnetgeek.club/`。GitHub Actions 负责测试文档站并推送镜像。宝塔计划任务以 `deploy` 用户在服务器上拉取更新。整条更新流程无需远程 SSH 登录，可以保留腾讯云扫码验证。后台模板通过 NuGet 分发，文档站的快速开始页提供安装与运行命令。

## GitHub 和腾讯云

在腾讯云 TCR 创建独立的私有镜像仓库。在 仓库的 Settings → Secrets and variables → Actions 或 `production` 环境配置以下项目。

| 位置 | 名称 | 配置值 |
| --- | --- | --- |
| Variables | `TCR_REGISTRY` | 镜像仓库登录域名，去掉协议和路径 |
| Variables | `TCR_NAMESPACE` | TCR 命名空间 |
| Variables | `TCR_DOCS_REPOSITORY` | 可选，默认 `vela-docs` |
| Secrets | `TCR_USERNAME`、`TCR_PASSWORD` | 具有推送权限的 TCR 账号与凭据 |

推送新的 `v*` 标签，或在 [Actions](https://github.com/pluto-arch/VelaUI/actions/workflows/build-push-deploy.yml) 选择 main 手动运行。分支提交不发布。工作流先运行测试和容器检查，再推送版本标签（如有）、`sha-<12 位提交号>`，最后推送 `latest`。工作流摘要显示服务器要拉取的完整镜像名。

从旧版迁移时，确认不再使用 SSH 发布后，可以在 VelaUI 的仓库或环境中移除 `DEPLOY_SSH_PRIVATE_KEY`、`DEPLOY_SSH_KNOWN_HOSTS` 和旧的 `DEPLOY_*`、`ENABLE_DEPLOY`、`DOCS_PORT` 变量。不要改动其他仓库或共享账号的密钥。重试发布请运行新版工作流，旧运行记录会使用当时的脚本。

## 首次安装

服务器需要 Linux x86-64、Bash、curl、flock、timeout、Docker 和支持 `up --wait --wait-timeout` 的 Compose 插件。用拥有 Docker 权限的部署用户操作，确保服务器本机端口 5168 空闲。

在仓库根目录生成安装包。通过宝塔文件管理上传到服务器的 `/tmp/vela-docs.tar.gz`，或者在已登录的会话中直接传送下列文件。

```bash
git archive --format=tar.gz -o vela-docs.tar.gz HEAD docker-compose.prod.yml deploy
```

在宝塔终端切换到部署用户。已经使用 `deploy` 时跳过切换。

```bash
su - deploy
```

将下面的镜像名和登录域名替换为工作流摘要中的地址。服务器只需要拉取权限。使用独立的 Docker 配置目录，保留同一用户对其他应用的登录凭据。脚本会自动使用此目录。请勿将密码写进计划任务。

```bash
mkdir -p -m 700 "$HOME/vela-docs"
cd "$HOME/vela-docs"
tar -xzf /tmp/vela-docs.tar.gz
printf '%s\n' 'ccr.ccs.tencentyun.com/你的命名空间/vela-docs:latest' > image.txt
mkdir -p -m 700 .docker
DOCKER_CONFIG="$PWD/.docker" docker login ccr.ccs.tencentyun.com
bash deploy/update-docs.sh
curl -fsS http://127.0.0.1:5168/healthz
```

首次成功会输出 `Healthy`。遇到 401 时，在安装目录重新执行上面的登录命令并确认有目标仓库的拉取权限。没有创建 `.docker` 目录的安装沿用用户原有的 Docker 配置。需要固定版本时，把 `image.txt` 的 `latest` 换成已发布的标签。若要更换宿主机端口，在首次运行及计划任务里都设置 `VELA_DOCS_PORT`，并同步调整 Nginx。

## 宝塔计划任务

在[计划任务](https://docs.bt.cn/user-guide/crontab/task/)中添加 Shell 脚本，名称为 `Vela Docs 自动更新`，执行周期选每周一次，执行用户选 `deploy`。脚本内容如下。

```bash
bash "$HOME/vela-docs/deploy/update-docs.sh"
```

若面板只以 root 执行任务，使用下面的命令切换用户，确保 Docker 读取 `deploy` 的登录信息。两种方式只需添加一个任务。

```bash
su - deploy -c 'bash "$HOME/vela-docs/deploy/update-docs.sh"'
```

服务器每周检查一次 `latest`。一周内有多次发布时，服务器只拉取检查时的最新版本。需要提前上线时，等 GitHub Actions 推送镜像成功后，在宝塔点击该任务的「执行」即可。手动执行不会改变每周的计划，自动执行结果可在下一次计划时间后查看任务日志。

执行成功后刷新页面，页脚显示文档站版本和 UTC 构建时间。标签构建使用原始版本标签，从 `main` 手动构建时使用 `build-运行编号.尝试次数`。本地未注入版本信息时显示“本地构建”。首页标题上方显示组件库版本。点击页脚版本号可打开 [version.json](https://velaui.dotnetgeek.club/version.json)，查看部署核对所需的提交号、组件库版本和构建时间。

脚本加锁防止任务重叠。镜像和端口未变化、服务健康时，日志显示 `already healthy`，容器继续运行。新版本按摘要启动，单实例切换时现有的 Blazor 会话可能需要刷新。脚本只管理 Compose 项目 `vela-docs`，不会清理其他应用或密钥卷。脚本与 Compose 文件仅在首次安装或部署配置变动时更新。

## 宝塔 Nginx

在宝塔网站列表选中 `velaui.dotnetgeek.club`，把根路径反代到 `http://127.0.0.1:5168`，保留原始 Host、启用 WebSocket、关闭代理缓存。使用[完整配置示例](../deploy/nginx-vela-docs.conf)时替换根反代，保留 HTTPS 证书和续期配置。检查通过后重载。Docker 仅监听回环地址，无需开放公网端口 5168。

确保 `/_framework/`、`/_content/`、`/start`、`/changelog` 和 `/blocks` 均经过反代。保留源站的压缩和缓存响应头，避免把动态 HTML、`/version.json` 或错误页缓存为发布资源。从安装目录执行 `bash deploy/check-docs.sh https://velaui.dotnetgeek.club` 检查资源、快速开始页面和模板入口。脚本还会按 `version.json` 中的组件库版本核对更新日志及两个 NuGet 包的链接。WebAssembly 模式还会检查运行时和客户端程序集。

## 交互模式与性能检查

默认模式为 Interactive WebAssembly。服务器先输出可阅读的页面，浏览器加载 .NET 运行时后接管交互。初次访问或发布新版本时，下载量和浏览器启动时间会影响首次可操作时间。正常运行时无需建立 `/_blazor` 长连接。离线源码导出、Markdown 导出和服务端配置保留在宿主项目，浏览器使用离线演示数据。

在已安装浏览器测试依赖的开发机上，用 Release 发布目录启动文档站。从仓库根目录运行以下命令。脚本记录首次可操作时间和点击到 DOM 更新的耗时，页面就绪后在测试浏览器内断网，检查开关、目录导航、VButton 自增与清空。它只验证已加载页面中的操作，刷新和语言切换仍需要服务器。

```bash
VELA_URL=http://127.0.0.1:5168 node tests/browser/transport.cjs
```

若页面能显示但持续提示加载，请检查开发者工具的网络面板。确认 `/_framework/` 下的 JS、WASM 和语言数据加载成功，响应内容没有被代理替换成 HTML。使用正常缓存再刷新一次，观察带指纹的资源是否复用。

### 备用 Server 模式与 Cloudflare

需保留服务端交互时，为文档站进程设置 `Vela__UseServerInteractivity=true` 并重启。容器部署需在 Compose 的 `docs.environment` 中传入该变量并重新创建容器。此时需要代理 `/_blazor`，点击回调会受网络往返时间影响。运行 `VELA_DOCS_MODE=Server VELA_URL=http://127.0.0.1:5168 node tests/browser/transport.cjs` 检查 WebSocket。将 `VELA_URL` 替换为实际域名即可检查反代。

正常情况下可看到 WebSocket 帧数大于零、`Long Polling false`。若握手返回 403 且响应含 `cf-mitigated: challenge`，可通过 Ray ID 在 [Cloudflare 安全事件](https://developers.cloudflare.com/waf/analytics/security-events/)中查找命中的规则，同时确认[网络设置中的 WebSockets](https://developers.cloudflare.com/network/websockets/) 已打开。

本站的自定义质询规则包含 HTTP 版本限制，WebSocket 握手使用 HTTP/1.1 时也会命中。只把原规则中的 `(not http.request.version in {"HTTP/2" "HTTP/3"})` 替换成下面这一组，保留其他独立条件、WAF 规则和限速。Cloudflare 的 [`and` 优先级高于 `or`](https://developers.cloudflare.com/ruleset-engine/rules-language/operators/)，直接在一连串 `or` 的末尾追加例外只会影响最后一项。请求头不能用于身份认证，应用仍须执行自身的授权检查。

```text
(
  (not http.request.version in {"HTTP/2" "HTTP/3"})
  and not (
    http.host eq "velaui.dotnetgeek.club"
    and http.request.uri.path eq "/_blazor"
    and http.request.method eq "GET"
    and lower(http.request.headers["upgrade"][0]) eq "websocket"
    and http.request.headers["origin"][0] eq "https://velaui.dotnetgeek.club"
  )
)
```

保存规则后刷新已打开的页面，或运行上面的脚本建立新连接。若仍有 403，检查新请求对应的安全事件，避免把例外扩大到整个域名。

## 失败处理与回滚

拉取失败时当前容器保持运行。新版本未通过启动或 HTTP 健康检查时，脚本会尝试恢复上一个健康版本，并返回非零状态。恢复成功后会跳过同一个失败版本，后续新镜像仍能自动更新。首次安装没有可回滚的版本。保留本机最近两个版本的镜像与 `state/` 目录。

以下命令均以 `deploy` 在 `~/vela-docs` 执行。

| 操作 | 命令 |
| --- | --- |
| 查看当前镜像和端口 | `cat state/current.env` |
| 查看服务日志 | `docker compose -p vela-docs --env-file state/current.env -f docker-compose.prod.yml logs --tail 60 docs` |
| 回滚并暂停被替换的版本 | `bash deploy/update-docs.sh --rollback` |
| 修复问题后手动重试同一版本 | `bash deploy/update-docs.sh --retry` |
