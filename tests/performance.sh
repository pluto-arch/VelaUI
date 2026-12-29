#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
dotnet publish tests/Standalone -c Release -o "$work/publish" >&2
dotnet build tests/Performance -c Release -warnaserror >&2
dotnet run --project tests/Performance -c Release --no-build -- "$work/publish/wwwroot/_framework"
