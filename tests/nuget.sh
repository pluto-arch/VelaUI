#!/usr/bin/env bash
# Build both packages once. Only promote the exact files consumed in this run.
set -euo pipefail
cd "$(dirname "$0")/.."
repo="$PWD"
work=$(mktemp -d)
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
    grep -Fq 'url="https://github.com/pluto-arch/VelaUI"' "$work/package.nuspec"
done
unzip -p "$feed/$ui" README.md | cmp - src/Vela.Blazor/README.md
unzip -p "$feed/$templates" README.md | cmp - templates/README.md
VELA_PACKAGE="$feed/$ui" bash tests/package.sh

# Never install test templates into the developer's account or use a stale global Vela package.
export DOTNET_CLI_HOME="$work/cli" NUGET_PACKAGES="$work/packages"
cd "$work"
dotnet new install "$feed/$templates"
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

for mode in Server Auto WebAssembly Wasm; do
    name="Demo.$mode"
    case "$mode" in
        Server) dotnet new vela-admin -n "$name" -o "$mode" ;;
        Wasm) dotnet new vela-admin-wasm -n "$name" -o "$mode" ;;
        *) dotnet new vela-admin -n "$name" -o "$mode" --interactivity "$mode" ;;
    esac
    project="$mode/$name.csproj"
    test -s "$project"
    cmp "$repo/LICENSE" "$mode/VELA-LICENSE.txt"
    test ! -d "$mode/src"
    if [[ "$mode" == Auto || "$mode" == WebAssembly ]]; then
        test -s "$mode/Client/$name.Client.csproj"
        test -s "$mode/Client/Components/Routes.razor"
    else
        test ! -d "$mode/Client"
        test -s "$mode/Components/Routes.razor"
    fi
    if [[ "$mode" != Wasm ]]; then
        grep -Fq "RenderMode.Interactive$mode\"" "$mode/Components/App.razor"
    fi
    dotnet restore "$project" --configfile "$work/NuGet.Config"
    dotnet publish "$project" -c Release -warnaserror --no-restore -o "$work/pub-$mode"
    grep -Fq "\"Vela.Blazor/$version\"" "$mode/obj/project.assets.json"
    if [[ "${VELA_TEST_BROWSER:-0}" == 1 ]]; then
        bash "$repo/tests/admin-browser.sh" "$mode" "$work/pub-$mode"
    fi
done
cmp "$feed/$ui" "$NUGET_PACKAGES/vela.blazor/$version/vela.blazor.$version.nupkg"
mkdir -p "$repo/artifacts/nuget"
cp "$feed/$ui" "$feed/$templates" "$repo/artifacts/nuget/"
echo "Verified Vela.Blazor and Vela.Blazor.Templates $version in artifacts/nuget"
