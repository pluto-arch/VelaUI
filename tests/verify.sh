#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet build Vela.slnx -c Release -warnaserror
dotnet test tests/Vela.Tests -c Release --no-build
version=$(dotnet msbuild src/Vela.Blazor/Vela.Blazor.csproj -getProperty:Version)
if ! grep -Fq -- "Vela.Blazor --version $version --no-restore" README.md ||
   ! grep -Fq -- "本地预览版 \`$version\`" README.md; then
    echo "README.md should reference Vela.Blazor $version" >&2
    exit 1
fi

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
docs=samples/Vela.Docs/bin/Release/net10.0/Vela.Docs.dll
dotnet "$docs" --export-docs "$work/components"
dotnet "$docs" --export-blocks "$work/blocks"
diff -ru docs/components "$work/components"
diff -ru docs/blocks "$work/blocks"
echo "Vela.Blazor $version · build, component tests, API docs and templates passed"
