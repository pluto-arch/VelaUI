#!/usr/bin/env bash
set -euo pipefail

base=${1:?Pass the origin of Vela Docs}
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
get() {
    echo "Checking /$1"
    curl --fail --silent --show-error --max-time 20 "${base%/}/$1" -o "$work/$2"
}

get healthz health
grep -qx Healthy "$work/health"
get 'components?name=VButton' button
grep -q 'id="ButtonBasic"' "$work/button"
# Use the precise asset routes emitted by the published static asset manifest.
blazor=$(grep -Eo 'src="_framework/blazor\.web(\.[a-zA-Z0-9_-]+)?\.js"' "$work/button" | cut -d '"' -f2)
css=$(grep -Eo 'href="_content/Vela\.Blazor/vela(\.[a-zA-Z0-9_-]+)?\.css"' "$work/button" | cut -d '"' -f2)
get "$blazor" blazor
grep -q 'Blazor' "$work/blazor"
if grep -Fq '"type":"webassembly"' "$work/button"; then
    runtime=$(grep -Eo 'href="_framework/dotnet(\.[a-zA-Z0-9_-]+)?\.js"' "$work/button" | cut -d '"' -f2)
    get "$runtime" runtime
    client=$(grep -Eo 'Vela\.Docs\.Client\.[a-zA-Z0-9_-]+\.wasm' "$work/runtime" | sort -u)
    get "_framework/$client" client
    # A proxy may serve an HTML fallback with status 200 for an unknown asset.
    [[ $(od -An -tx1 -N4 "$work/client" | tr -d ' ') == 0061736d ]]
fi
get "$css" css
grep -q '\.v-button' "$work/css"
get start start
grep -Fq 'id="install"' "$work/start"
grep -Fq 'id="templates"' "$work/start"
grep -Fq 'https://www.nuget.org/packages/Vela.Blazor.Templates' "$work/start"
get changelog changelog
get version.json version
version=$(sed -nE 's/.*"libraryVersion":[[:space:]]*"([^"]+)".*/\1/p' "$work/version")
test -n "$version"
grep -Fq "id=\"v$version\"" "$work/changelog"
for package in Vela.Blazor Vela.Blazor.Templates; do
    grep -Fq "href=\"https://www.nuget.org/packages/$package/$version\"" "$work/changelog"
done
get agents agents
grep -Fq 'dotnet-package-skills' "$work/agents"
grep -Fq 'vela-navigation' "$work/agents"
get blocks blocks
grep -Fq 'href="start#templates"' "$work/blocks"
echo "Vela Docs, Blazor assets, component styles, getting started guide and changelog for $version passed."
