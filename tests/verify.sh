#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet build Vela.slnx -c Release -warnaserror
dotnet test tests/Vela.Tests -c Release --no-build
version=$(dotnet msbuild src/Vela.Blazor/Vela.Blazor.csproj -getProperty:Version)
readmes=(README.md README.en.md)
for guide in "${readmes[@]}" src/Vela.Blazor/README.md templates/README.md; do
    grep -Fq "dotnet-package-skills install --package Vela.Blazor@$version\`" "$guide" ||
        { echo "Update the Vela skill install command to $version in $guide" >&2; exit 1; }
done
for guide in "${readmes[@]}" src/Vela.Blazor/README.md; do
    grep -Fxq "dotnet add MyApp package Vela.Blazor --version $version" "$guide" ||
        { echo "Update Vela.Blazor to $version in $guide" >&2; exit 1; }
done
for guide in "${readmes[@]}" templates/README.md; do
    grep -Fxq "dotnet new install Vela.Blazor.Templates@$version" "$guide" ||
        { echo "Update Vela.Blazor.Templates to $version in $guide" >&2; exit 1; }
done

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
docs=samples/Vela.Docs/bin/Release/net10.0/Vela.Docs.dll
dotnet "$docs" --export-docs "$work/components"
dotnet "$docs" --export-blocks "$work/blocks"
diff -ru docs/components "$work/components"
diff -ru docs/blocks "$work/blocks"
# Each guide should have exactly one entry in the task-oriented index.
for file in "$work"/components/*.md; do basename "$file"; done | sort > "$work/guides.txt"
sed -nE 's/^\| \[[^]]+\]\(components\/(V[A-Za-z0-9]+\.md)\).*/\1/p' docs/component-index.md | sort > "$work/index.txt"
diff -u "$work/guides.txt" "$work/index.txt"
echo "Vela.Blazor $version · build, component tests, API docs and templates passed"
