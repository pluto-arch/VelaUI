#!/usr/bin/env bash
set -euo pipefail

base=${1:?Pass the origin of Vela Docs}
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
get() { curl --fail --silent --show-error --max-time 20 "$base/$1" -o "$work/$2"; }

get healthz health
grep -qx Healthy "$work/health"
get 'components?name=VButton' button
grep -q 'id="ButtonBasic"' "$work/button"
get _framework/blazor.web.js blazor
get _content/Vela.Blazor/vela.css css
grep -q '\.v-button' "$work/css"
get blocks/download/VelaAdmin admin.zip
unzip -Z1 "$work/admin.zip" > "$work/files"
grep -Fqx 'samples/Vela.Admin/Vela.Admin.csproj' "$work/files"
grep -Fqx '.template.config/template.json' "$work/files"
echo 'Vela Docs, Blazor assets, component styles and admin download passed.'
