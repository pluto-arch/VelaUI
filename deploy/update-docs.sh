#!/usr/bin/env bash
# Executed over SSH in the deployment user's ~/vela-docs directory.
set -euo pipefail
umask 077
image=${1:?Missing image}
port=${2:?Missing host port}
printf 'DOCS_IMAGE=%s\nDOCS_PORT=%s\n' "$image" "$port" > next.env

compose() {
    local version=$1
    shift
    docker compose -p vela-docs --env-file "$version.env" -f "$version.yml" "$@"
}

command -v curl >/dev/null
compose next config -q
compose next pull docs
if compose next up -d --pull never --wait --wait-timeout 90 &&
   [[ $(curl -fsS --max-time 10 "http://127.0.0.1:$port/healthz") == Healthy ]]; then
    if [[ -f current.env && -f current.yml ]]; then
        cp current.env previous.env
        cp current.yml previous.yml
    fi
    mv next.env current.env
    mv next.yml current.yml
    echo 'Vela Docs is healthy.'
else
    echo '::error::Vela Docs failed its startup check.'
    if [[ -f current.env && -f current.yml ]]; then
        echo 'Restoring the last healthy release.'
        compose current up -d --pull never --wait --wait-timeout 90
    fi
    exit 1
fi
