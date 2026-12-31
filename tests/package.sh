#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
repo="$PWD"
target=${1:-net10.0}
case "$target" in net10.0|net11.0) ;; *) exit 2;; esac
# Canonicalize macOS temporary paths so MSBuild and the Razor generator see one project root.
work=$(cd "$(mktemp -d)" && pwd -P)
trap 'rm -rf "$work"' EXIT
echo "Consumer: $target"
version=$(dotnet msbuild src/Vela.Blazor/Vela.Blazor.csproj -getProperty:Version)
mkdir -p "$work/feed"
if [[ -n "${VELA_PACKAGE:-}" ]]; then
  cp "$VELA_PACKAGE" "$work/feed/"
else
  dotnet pack src/Vela.Blazor -c Release -o "$work/feed"
fi
cp tests/consumer/* "$work/"
mkdir "$work/Examples"
cat > "$work/Examples/_Imports.razor" <<'RAZOR'
@using Vela.Blazor
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Web
RAZOR
cd "$work"
export NUGET_PACKAGES="$work/packages"
cat > Consumer.csproj <<XML
<Project Sdk="Microsoft.NET.Sdk.Razor">
  <PropertyGroup>
    <TargetFramework>$target</TargetFramework>
    <OutputType>Exe</OutputType>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
    <PackageReference Include="Vela.Blazor" Version="[$version]" />
  </ItemGroup>
</Project>
XML
cat > NuGet.Config <<'XML'
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="feed"/>
    <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="Vela.Blazor" /></packageSource>
    <packageSource key="nuget"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML
dotnet restore --configfile NuGet.Config
root="$NUGET_PACKAGES/vela.blazor/$version"
test -s "$root/staticwebassets/vela.css"
cmp "$repo/src/Vela.Blazor/wwwroot/Vela.Blazor.lib.module.js" "$root"/staticwebassets/Vela.Blazor.*.lib.module.js
test -s "$root/staticwebassets/dialog.js"
test -s "$root/staticwebassets/tabs.js"
test -s "$root/staticwebassets/floating.js"
test -s "$root/staticwebassets/interactions.js"
python3 "$repo/tests/check-skills.py" "$root" "$target" "$version"
for example in "$root"/skills/vela-blazor/references/*.razor.txt; do
  name=${example##*/}
  cp "$example" "Examples/${name%.txt}"
done
dotnet build --no-restore -warnaserror
dotnet run --no-build

if [[ -n "${VELA_SKILL_TOOL:-}" || -n "${VELA_INSPECT_TOOL:-}" ]]; then
  : "${VELA_SKILL_TOOL:?Set the dotnet-package-skills path}"
  : "${VELA_INSPECT_TOOL:?Set the dotnet-inspect path}"
  "$VELA_INSPECT_TOOL" package "$work/feed/Vela.Blazor.$version.nupkg" -S Skills > package-skills.txt
  "$VELA_INSPECT_TOOL" project Consumer.csproj -S Skills > project-skills.txt
  "$VELA_SKILL_TOOL" list --source Consumer.csproj > skills.txt
  for dir in "$root"/skills/*; do
    name=${dir##*/}
    grep -Fq "skills/$name/SKILL.md" package-skills.txt
    grep -Fq "skills/$name/SKILL.md" project-skills.txt
    grep -Fq "$name (Vela.Blazor $version)" skills.txt
  done
  "$VELA_SKILL_TOOL" install --source Consumer.csproj --dry-run
  test ! -e .agents/skills
  "$VELA_SKILL_TOOL" install --source Consumer.csproj
  test -s .agents/skills/.dotnet-package-skills.json
  for dir in "$root"/skills/*; do
    diff -r "$dir" ".agents/skills/${dir##*/}"
  done
  dotnet build --no-restore -warnaserror
  echo "$target: discovered and installed all six skills without changing any reference files"
fi
