#!/usr/bin/env bash
# Build both packages once. Only promote the exact files consumed in this run.
set -euo pipefail
cd "$(dirname "$0")/.."
repo="$PWD"
# Canonicalize macOS temporary paths so MSBuild and the Razor generator see one project root.
work=$(cd "$(mktemp -d)" && pwd -P)
trap 'rm -rf "$work"' EXIT
export DOTNET_NOLOGO=1
version=$(dotnet msbuild src/Vela.Blazor/Vela.Blazor.csproj -getProperty:Version)
feed="$work/feed"
mkdir -p "$feed"
dotnet pack src/Vela.Blazor -c Release -warnaserror -p:ContinuousIntegrationBuild=true -o "$feed"
dotnet pack templates/Vela.Templates.csproj -c Release -warnaserror -o "$feed"
ui="Vela.Blazor.$version.nupkg"
templates="Vela.Blazor.Templates.$version.nupkg"
test -s "$feed/$ui"
test -s "$feed/$templates"
for package in "$ui" "$templates"; do
    unzip -p "$feed/$package" LICENSE | cmp - LICENSE
    unzip -p "$feed/$package" '*.nuspec' > "$work/package.nuspec"
    grep -Fq '<license type="expression">MIT</license>' "$work/package.nuspec"
    grep -Fq '<projectUrl>https://velaui.dotnetgeek.club/</projectUrl>' "$work/package.nuspec"
    grep -Fq "<releaseNotes>https://velaui.dotnetgeek.club/changelog#v$version</releaseNotes>" "$work/package.nuspec"
    grep -Fq 'url="https://github.com/pluto-arch/VelaUI"' "$work/package.nuspec"
done
unzip -p "$feed/$ui" README.md | cmp - src/Vela.Blazor/README.md
unzip -p "$feed/$templates" README.md | cmp - templates/README.md
if [[ -z "${VELA_SKILL_TOOL:-}" && -z "${VELA_INSPECT_TOOL:-}" ]]; then
    bash tests/skill-tools.sh "$work/tools"
    export VELA_SKILL_TOOL="$work/tools/dotnet-package-skills" VELA_INSPECT_TOOL="$work/tools/dotnet-inspect"
fi
test -x "$VELA_SKILL_TOOL" && test -x "$VELA_INSPECT_TOOL" || exit 1
for target in net10.0 net11.0; do
    VELA_PACKAGE="$feed/$ui" bash tests/package.sh "$target"
done

# Never install test templates into the developer's account or use a stale global Vela package.
export NUGET_PACKAGES="$work/packages"
cd "$work"
cat > NuGet.Config <<'CONFIG'
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="feed" />
    <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="Vela.Blazor" /></packageSource>
    <packageSource key="nuget"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
CONFIG

# Exercise the actual SDK and runtime for each template generation.
for major in 10 11; do
    target="net$major.0"
    mkdir -p "$work/$target"
    cd "$work/$target"
    export DOTNET_CLI_HOME="$work/cli-$target"
    printf '{"sdk":{"version":"%s.0.100","rollForward":"latestFeature"}}\n' "$major" > global.json
    dotnet --version
    dotnet new install "$feed/$templates"
    for mode in Server Auto WebAssembly Wasm; do
        name="Demo.$mode"
        options=(-n "$name" -o "$mode")
        # Preserve the existing default when the caller omits --framework.
        if [[ $target != net10.0 || $mode != Server ]]; then options+=(--framework "$target"); fi
        echo "Testing $mode on $target"
        case "$mode" in
            Server) dotnet new vela-admin "${options[@]}" ;;
            Wasm) dotnet new vela-admin-wasm "${options[@]}" ;;
            *) dotnet new vela-admin "${options[@]}" --interactivity "$mode" ;;
        esac
        project="$mode/$name.csproj"
        test -s "$project"
        direct="$project"
        cmp "$repo/LICENSE" "$mode/VELA-LICENSE.txt"
        test ! -d "$mode/src"
        if [[ "$mode" == Auto || "$mode" == WebAssembly ]]; then
            direct="$mode/Client/$name.Client.csproj"
            test -s "$direct"
            test -s "$mode/Client/Components/Routes.razor"
        else
            test ! -d "$mode/Client"
            test -s "$mode/Components/Routes.razor"
        fi
        if [[ "$mode" != Wasm ]]; then
            grep -Fq "RenderMode.Interactive$mode\"" "$mode/Components/App.razor"
            test -s "$mode/Properties/launchSettings.json"
        fi
        grep -Fq "dotnet-package-skills install --source ${direct#*/} --dry-run" "$mode/README.md"
        grep -Fq "$target" "$mode/README.md"
        dotnet restore "$project" --configfile "$work/NuGet.Config"
        grep -Fq "<TargetFramework>$target</TargetFramework>" "$project"
        grep -Fq "<TargetFramework>$target</TargetFramework>" "$direct"
        grep -Fq "lib/$target/Vela.Blazor.dll" "$(dirname "$direct")/obj/project.assets.json"
        "$VELA_SKILL_TOOL" install --source "$direct" --destination "$mode/.agents/skills" --dry-run > "$mode/skills.log"
        grep -Fq "vela-admin (Vela.Blazor $version)" "$mode/skills.log"
        dotnet publish "$project" -c Release -warnaserror --no-restore -o "$work/pub-$target-$mode"
        grep -Fq "\"Vela.Blazor/$version\"" "$mode/obj/project.assets.json"
        if [[ "${VELA_TEST_BROWSER:-0}" == 1 ]]; then
            if [[ "$mode" != Wasm ]]; then
                bash "$repo/tests/admin-browser.sh" "$mode" "$project"
            fi
            bash "$repo/tests/admin-browser.sh" "$mode" "$work/pub-$target-$mode"
        fi
    done
done
cmp "$feed/$ui" "$NUGET_PACKAGES/vela.blazor/$version/vela.blazor.$version.nupkg"
mkdir -p "$repo/artifacts/nuget"
cp "$feed/$ui" "$feed/$templates" "$repo/artifacts/nuget/"
echo "Verified Vela.Blazor and Vela.Blazor.Templates $version in artifacts/nuget"
