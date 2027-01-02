# Vela NuGet 打包与发布

[工作流](../.github/workflows/nuget.yml) 只接受手动触发。试打包时把 `publish_version` 留空，即可验证并下载两个包，无需 NuGet 凭据。推送分支或标签都不会运行这个工作流。文档站的镜像工作流仍监听 `v*` 标签。

## 两个同版包

| 包 | 用途 |
| --- | --- |
| `Vela.Blazor` | UI 组件库、静态资源、Coding Agent Skill 和示例 |
| `Vela.Blazor.Templates` | `dotnet new` 模板。生成的项目通过 `VelaPackages.props` 引用同版组件库 |

版本来自 [Directory.Build.props](../Directory.Build.props)。发布新版本时，同步更新仓库首页的[中文版](../README.md)和[英文版](../README.en.md)，以及[组件包说明](../src/Vela.Blazor/README.md)和[模板包说明](../templates/README.md)中的版本号与安装命令。NuGet.org 的包版本不能覆盖。

从 `0.1.0-preview.2` 开始，两包在 NuGet 元数据中声明 [MIT](../LICENSE)，随包提供许可全文、项目主页和 GitHub 源码地址。生成的后台项目包含 `VELA-LICENSE.txt`，分发时请保留。已发布的 `0.1.0-preview.1` 保留原有元数据。

## 更新日志

每次调整版本号时，在 [Library.Releases.cs](../samples/Vela.Docs/Library.Releases.cs) 顶部新增一条记录，保留历史版本。填写版本号、发布日期以及中英文标题，分别说明组件库和后台模板有哪些变化、已有项目是否需要迁移。如果某个包只跟随另一个包升级，写明这一点即可。

文档站从这份记录生成[更新日志](https://velaui.dotnetgeek.club/changelog)、版本索引和搜索结果。两份新包的 Release Notes 会自动链接到对应的版本锚点，例如 `/changelog#v0.1.0-preview.5`。已经发布的包不会回写。

运行 `bash tests/verify.sh` 检查最新版本、日期顺序、重复版本和双语说明。NuGet 工作流在上传前执行同一检查，打包测试还会核对两个包的 Release Notes 链接。发布后用同一次提交[构建文档镜像并更新站点](deploy-docs.md)，确保公开页面与 NuGet 版本一致。

## 本地打包和试用

在仓库根目录执行以下命令。请并存安装 .NET 10 和 .NET 11 SDK，使用 `dotnet --list-sdks` 确认。打包使用 .NET 11 SDK。验证脚本使用 Bash、Python 3.9+ 和 unzip，浏览器测试另需 Node.js 和 Chromium。

```bash
bash tests/verify.sh
bash tests/admin-template.sh
npm ci --prefix tests/browser
(cd tests/browser && npx playwright install chromium)
VELA_TEST_BROWSER=1 bash tests/nuget.sh
```

如已安装 Chrome，可设置 `CHROME_PATH` 指向可执行文件，跳过 Chromium 下载。浏览器测试使用回环端口 5258，可通过 `VELA_TEST_PORT` 调整。只运行 `bash tests/nuget.sh` 会执行打包、安装、组件消费、Skill 校验、两个 SDK 上共八种模板组合的 Release 发布验证，跳过浏览器交互。

脚本使用临时模板目录、NuGet 缓存和本地包源映射。只有验证通过的文件会复制到 `artifacts/nuget/`。包文件不会提交到 Git。手动试用时可在仓库根目录执行以下命令。

```bash
feed="$PWD/artifacts/nuget"
version=$(dotnet msbuild src/Vela.Blazor/Vela.Blazor.csproj -getProperty:Version)
dotnet new install "$feed/Vela.Blazor.Templates.$version.nupkg"
dotnet new vela-admin -n MyPortal --framework net11.0 --interactivity Auto -o artifacts/MyPortal
dotnet restore artifacts/MyPortal/MyPortal.csproj --source "$feed" --source https://api.nuget.org/v3/index.json
dotnet run --no-restore --project artifacts/MyPortal/MyPortal.csproj
```

手动安装后可用 `dotnet new uninstall Vela.Blazor.Templates` 卸载。测试尚未发布的版本时，请保留两个文件。若本机缓存中已有同一版本的旧包，试用时将 `NUGET_PACKAGES` 指向新的临时目录。

## Skill 验证

工作流只打包一次。以下检查使用准备上传的实际文件。任意一步失败时，构件不会进入发布作业。

1. `tests/verify.sh` 分别在 net10.0 和 net11.0 上运行组件测试，包括 .NET 11 新增的异步 EditContext 校验和虚拟行标识检查。
2. `tests/nuget.sh` 通过本地源映射和隔离的全局包目录还原消费项目。`tests/check-skills.py` 检查编译和运行期选中的 DLL、每个框架的 ASP.NET Core 依赖组、六个 Skill、相对链接和示例索引。消费项目从还原包中提取示例并作为 Razor 编译。
3. `tests/skill-tools.sh` 在临时目录安装固定版本的 [dotnet-inspect](https://www.nuget.org/packages/dotnet-inspect) 和 [dotnet-package-skills](https://www.nuget.org/packages/dotnet-package-skills)。检查包和项目发现结果，预览、安装、比对所有文件，安装后再次编译。测试不会向当前仓库写入技能。
4. 脚本分别切换到 .NET 10、11 SDK，检查每种模板的目标框架、版本、实际还原路径和生成的 README。Server、独立 WASM 扫描根项目，Auto 和托管 WASM 扫描 Client。GitHub Actions 在 Chromium 中验证八个发布结果，还会对六个带 Web 主机的项目执行 `dotnet run`，检查登录页样式、Blazor 脚本和交互。

单独调试 Skill 时可以重用已有工具。两个变量都应是绝对路径。

```bash
export VELA_INSPECT_TOOL="$(command -v dotnet-inspect)"
export VELA_SKILL_TOOL="$(command -v dotnet-package-skills)"
bash tests/package.sh net10.0
bash tests/package.sh net11.0
```

未设置工具变量时，单独执行 `tests/package.sh` 只做包内容和消费项目检查。完整的 `tests/nuget.sh` 会自行准备工具。更新示例时请同步维护 [索引](../src/Vela.Blazor/skills/vela-blazor/references/components.md) 和 [专项 Skill 的打包清单](../src/Vela.Blazor/Vela.Blazor.csproj)。客户端触发效果请按 [Agent 评测](agent-evaluation.md) 单独验证。

## 模板选择

两种短名称都接受 `--framework net10.0` 和 `--framework net11.0`，默认 net10.0。生成项目后请按项目根目录中的 README 安装 Skill，里面的文件名和 Client 路径已经替换为实际值。

| 命令 | 项目结构与数据 |
| --- | --- |
| `dotnet new vela-admin -n BackOffice` | 默认 Interactive Server，单 Web 项目 |
| `dotnet new vela-admin -n Portal --interactivity Auto` | 根目录为 Web 主机，Client 运行 UI。首次可通过 Server 交互，运行时缓存后再次访问可在浏览器交互 |
| `dotnet new vela-admin -n Hosted --interactivity WebAssembly` | 同一 Web 主机预渲染页面并提供授权端点，浏览器执行交互 |
| `dotnet new vela-admin-wasm -n Dashboard` | 独立 WebAssembly 单项目。发布后将 wwwroot 部署到静态服务，应用路由回退至 index.html |

全部从根项目启动。Web 模板在同一主机处理 Cookie 登录和工作区数据，没有额外的业务层、数据库项目或独立 API 项目。[浏览器交互模式](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0)需要独立的 Client 构建入口。独立 WASM 只在当前标签页中模拟登录和数据。所有模板都允许自行选择演示身份，接入生产前应替换身份提供方、数据存储并在服务端授权。

### 本地登录页缺少样式或无法交互

从 `0.1.0-preview.4` 开始，Web 模板会生成 `Properties/launchSettings.json`，为本地开发选择端口。使用 `dotnet run` 启动后，打开终端显示的地址。更新模板包不会修改已创建的项目。

如果 `admin.css` 正常，`_content/Vela.Blazor/vela.css` 和 `_framework/blazor.web.js` 返回 404 或 500，请先检查 Web 主机启动日志中的环境。用 `0.1.0-preview.3` 模板创建的 Web 项目缺少 `Properties/launchSettings.json`。在项目目录执行 `dotnet run -e ASPNETCORE_ENVIRONMENT=Development` 可临时启用开发静态资源。要让普通的 `dotnet run` 也生效，可在主机的 `Properties/launchSettings.json` 中添加以下启动配置，然后重启进程。如果已有启动配置，只需在所用的 Project 配置中合并环境变量。

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "environmentVariables": { "ASPNETCORE_ENVIRONMENT": "Development" }
    }
  }
}
```

本地启动配置只用于开发。生产环境部署 `dotnet publish -c Release` 输出的完整目录，保留其中的 `wwwroot`。将服务工作目录设为发布目录，或显式指定内容根目录，例如 `dotnet /srv/MyAdmin/MyAdmin.dll --contentRoot /srv/MyAdmin`。

仓库维护者可用 `dotnet run --project samples/Vela.Docs -- --export-admin Vela.Admin.zip` 在本地导出完整的 Server 源码。离线模板的短名称为 `vela-admin-source`。如以前通过 ZIP 安装过同名的 `vela-admin`，请用 `dotnet new uninstall` 查看安装目录，再用 `dotnet new uninstall <旧目录的绝对路径>` 移除旧注册。

## 公开发布前的配置清单

使用 [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) 和 [NuGet/login](https://github.com/NuGet/login) 交换短期凭据。只需配置一个 GitHub Secret。

1. 在 GitHub 仓库 Settings → Secrets and variables → Actions → New repository secret 添加 `NUGET_USER`。填 NuGet.org **个人登录账号的用户名**。组织作为包所有者时，在 NuGet 策略中选择组织，Secret 仍填有权限的个人账号用户名。不要填邮箱、密码或 API Key。
2. 登录 NuGet.org，打开账号菜单中的 Trusted Publishing，创建 GitHub 策略。选择有权发布这两个包的所有者，核对以下字段。

| 策略字段 | 值 |
| --- | --- |
| Repository owner | `pluto-arch` |
| Repository | `VelaUI` |
| Workflow file | `nuget.yml` |
| Environment | 留空 |

工作流只在发布作业申请 `id-token: write`，无需长期 `NUGET_API_KEY`、PAT、镜像仓库或服务器凭据。请限制仓库写权限并审核工作流修改，特别是具有 OIDC 权限的步骤。

如果后续使用 [GitHub 部署环境](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)，建议创建仅允许 `main` 部署的 `nuget` 环境并设置审核人。在 `publish` 作业添加 `environment: nuget`，把 `NUGET_USER` 移到该环境，并在 NuGet 策略中同步填写 `nuget`。

## GitHub Actions 操作

1. 打开 [Vela NuGet](https://github.com/pluto-arch/VelaUI/actions/workflows/nuget.yml) → Run workflow，选 `main`，留空 `publish_version`。下载 `vela-nuget-版本号` 构件并确认内容。
2. 确认包名可用或所有者有发布权，核对 README、示例、Skill、模板源码和授权条款。推送到 NuGet.org 后，包内容公开可见。
3. 准备正式发布时再次手动运行，在 `publish_version` 填入与项目完全相同的版本号，不带 v 前缀。非 main 分支或版本不符会失败。
4. 工作流重新构建并运行验证，发布作业只下载同一次运行中验证过的构件，依次上传 UI 包和模板包。若首包已成功而次包失败，核对已发布内容后可重试同一版本。`--skip-duplicate` 会跳过已存在的版本，不会更新其内容。
5. 等待 NuGet 索引可用后，再用 `dotnet new install Vela.Blazor.Templates@版本号` 在干净环境验证。预发布版本请写完整版本号。

## 自愿赞助

[GitHub Sponsors 按钮](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/displaying-a-sponsor-button-in-your-repository)与 NuGet 发布独立。维护者开通 GitHub Sponsors 并确认公开赞助页可以访问后，在默认分支创建 `.github/FUNDING.yml`，填入以下内容，再在仓库设置中开启 Sponsorships。

```yaml
github: [pluto-arch]
```

赞助不改变 MIT 许可，也不需要重新打包。若赞助账号有变，请在启用前核对收款主体。
