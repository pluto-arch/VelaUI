#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

# Canonicalize macOS temporary paths so MSBuild and the Razor generator see one project root.
work=$(cd "$(mktemp -d)" && pwd -P)
trap 'rm -rf "$work"' EXIT
export DOTNET_CLI_HOME="$work/home" DOTNET_NOLOGO=1
dotnet build samples/Vela.Docs -c Release -warnaserror
dotnet samples/Vela.Docs/bin/Release/net10.0/Vela.Docs.dll --export-admin "$work/admin.zip"
unzip -q "$work/admin.zip" -d "$work/template"
cmp LICENSE "$work/template/LICENSE"
cd "$work/template"
dotnet build Vela.Admin.slnx -c Release -warnaserror
dotnet new install .
dotnet new vela-admin-source -n Northwind.Admin -o "$work/northwind"
cd "$work/northwind"
dotnet build Northwind.Admin.slnx -c Release -warnaserror
echo "Admin archive and renamed dotnet new project passed"
