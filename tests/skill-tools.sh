#!/usr/bin/env bash
# Keep the two preview/inspection tools out of the developer's global tool list.
set -euo pipefail
bin=${1:?Pass a temporary tool directory}
mkdir -p "$bin"
dotnet tool install dotnet-package-skills --tool-path "$bin" --version 0.1.0-beta.26530.1 --allow-roll-forward
dotnet tool install dotnet-inspect --tool-path "$bin" --version 0.28.0 --allow-roll-forward
