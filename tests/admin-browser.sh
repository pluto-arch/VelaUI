#!/usr/bin/env bash
# Exercise both the local launch profile and the published app.
set -euo pipefail
mode=${1:?mode}
target=${2:?project file or publish directory}
test_file="$(cd "$(dirname "$0")" && pwd)/browser/admin.cjs"
export ADMIN_MODE="$mode" ADMIN_URL="http://127.0.0.1:${VELA_TEST_PORT:-5258}"
if [[ "$target" == *.csproj ]]; then
    cd "$(dirname "$target")"
    # Only the generated launch profile should enable development static assets.
    unset ASPNETCORE_ENVIRONMENT DOTNET_ENVIRONMENT
    dotnet run --project "$(basename "$target")" --no-build -c Release --urls "$ADMIN_URL" >server.log 2>&1 &
elif [[ "$mode" == Wasm ]]; then
    cd "$target"
    # Serve static assets as files and let Blazor handle deep links, including 404 routes.
    python3 -u - "${VELA_TEST_PORT:-5258}" >server.log 2>&1 <<'PY' &
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
import os, sys
os.chdir("wwwroot")
class StaticApp(SimpleHTTPRequestHandler):
    def do_GET(self):
        if "text/html" in self.headers.get("Accept", "") and not os.path.isfile(self.translate_path(self.path)):
            self.path = "/index.html"
        super().do_GET()
ThreadingHTTPServer(("127.0.0.1", int(sys.argv[1])), StaticApp).serve_forever()
PY
else
    cd "$target"
    dotnet "Demo.$mode.dll" --urls "$ADMIN_URL" >server.log 2>&1 &
fi
pid=$!
cleanup() {
    kill "$pid" 2>/dev/null || true
    wait "$pid" 2>/dev/null || true
}
trap cleanup EXIT
for attempt in {1..60}; do
    kill -0 "$pid" 2>/dev/null || { tail -30 server.log; exit 1; }
    if curl --silent --fail --max-time 2 "$ADMIN_URL/admin.css" >/dev/null; then
        node "$test_file"
        exit
    fi
    sleep .25
done
echo "$mode failed to start" >&2
exit 1
