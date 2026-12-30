# 发布 Vela 文档站

站点使用 `https://velaui.dotnetgeek.club/`。只部署 `samples/Vela.Docs`。后台模板随文档站提供 ZIP 下载，不启动独立后台服务。

## 一次性配置

1. 在腾讯云 TCR 准备独立的私有镜像仓库 `vela-docs`。构建账号需要推送权限，服务器的部署用户需要能拉取它。用该用户在服务器执行 `docker login <TCR域名>` 并按提示输入凭据。已登录且有拉取权限时可以跳过。
2. 服务器需要 Bash、curl、Docker 和支持 `up --wait --wait-timeout` 的 Compose 插件。默认构建 Linux x86-64 镜像。确认部署用户能运行 Docker、写入自己的主目录，并确认本机回环端口 5168 空闲。
3. 在 [VelaUI 的 Actions 设置](https://github.com/pluto-arch/VelaUI/settings/secrets/actions) 或 `production` 环境配置下表。SSH 使用部署用户的公钥授权。通过可信渠道核对服务器主机公钥指纹，非标准端口使用 `[host]:port` 格式。

| 位置 | 名称 | 值 |
| --- | --- | --- |
| Variables | `TCR_REGISTRY`、`TCR_NAMESPACE` | TCR 登录域名（无协议和路径）与命名空间 |
| Variables | `TCR_DOCS_REPOSITORY` | 可选，默认 `vela-docs`，只填仓库名 |
| Secrets | `TCR_USERNAME`、`TCR_PASSWORD` | TCR 推送账号与凭据 |
| Variables | `DEPLOY_HOST`、`DEPLOY_USER`、`DEPLOY_PORT` | SSH 主机、部署用户、端口（默认 22） |
| Secrets | `DEPLOY_SSH_PRIVATE_KEY`、`DEPLOY_SSH_KNOWN_HOSTS` | 部署私钥和已核验的 known_hosts 记录 |
| Variables | `DOCS_PORT` | 可选，默认 5168。更改时同步修改反代上游 |
| Variables | `ENABLE_DEPLOY` | 设为 `true` 后才执行 SSH 部署，否则只推送镜像 |

每次部署只操作 `~/vela-docs` 和 Compose 项目 `vela-docs`，忽略其他应用的 `DEPLOY_PATH`。密钥环保存在独立的 Docker 卷。容器只映射到宿主机 `127.0.0.1:5168`，无需给此端口开放公网访问。

## 宝塔 Nginx

在宝塔网站列表选中 `velaui.dotnetgeek.club`，将这个独立站点的根路径反代到 `http://127.0.0.1:5168`，保留原始 Host，启用 WebSocket，关闭代理缓存。使用[完整 location 示例](../deploy/nginx-vela-docs.conf)时替换原有的根反代，避免重复添加。保留域名、HTTPS 证书和证书续期配置。检查 Nginx 配置通过后重载。

所有路径都应进入文档站，包括 `/_blazor`、`/_framework/`、`/_content/` 和下载链接。若有 CDN，避免缓存动态页面及 SignalR 连接，确保 HTTPS 回源且允许 WebSocket。应用只在 Compose 中启用宿主机网关转发识别。参见 [Blazor Server 部署说明](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/server/) 和 [Nginx WebSocket 配置](https://nginx.org/en/docs/http/websocket.html)。

## 发布与验收

推送新的 `v*` 版本标签，或在 [Actions](https://github.com/pluto-arch/VelaUI/actions/workflows/build-push-deploy.yml) 选择 main 手动运行。普通分支提交不发布。工作流运行组件测试，在 CI 启动生产镜像并检查文档、资源和 ZIP，随后推送 `sha-<12位提交号>`、`latest` 和所选版本标签。服务器按镜像摘要更新。

首次部署完成后，在服务器检查 `curl -fsS http://127.0.0.1:5168/healthz` 应返回 `Healthy`。在仓库根目录验证公网入口。

```bash
bash deploy/check-docs.sh https://velaui.dotnetgeek.club
```

在浏览器打开组件页，确认示例按钮能响应，开发者工具的网络面板中 `/_blazor` WebSocket 握手返回 101。单实例更新会断开进行中的 Blazor 会话，必要时刷新页面。

## 回滚

新镜像拉取失败时保留当前容器。新容器未通过启动检查时，脚本会用本机缓存尝试恢复上次成功版本，并将工作流标为失败。首次部署没有可恢复的版本。服务器上的 `current.env` 和 `current.yml` 记录最近成功版本，`previous.*` 记录前一版本。需要手动恢复前一版本时，在仓库根目录将以下脚本交给已配置好 SSH 的部署用户执行。

```bash
ssh <部署用户>@<主机> 'cd ~/vela-docs && cp previous.yml next.yml && . ./previous.env && bash -s -- "$DOCS_IMAGE" "$DOCS_PORT"' < deploy/update-docs.sh
```

使用非标准 SSH 端口时增加 `-p` 参数。回滚前保留上一个镜像和密钥卷，不要执行 `docker compose down -v`。
