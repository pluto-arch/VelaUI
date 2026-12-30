#!/usr/bin/env bash
set -euo pipefail

: "${DEPLOY_HOST:?Set DEPLOY_HOST}" "${DEPLOY_USER:?Set DEPLOY_USER}"
: "${DEPLOY_SSH_PRIVATE_KEY:?Set DEPLOY_SSH_PRIVATE_KEY}" "${DEPLOY_SSH_KNOWN_HOSTS:?Set DEPLOY_SSH_KNOWN_HOSTS}"
invalid() { echo "::error::Invalid $1" >&2; exit 1; }
[[ "$DEPLOY_HOST" =~ ^[a-zA-Z0-9][a-zA-Z0-9.-]*$ ]] || invalid DEPLOY_HOST
[[ "$DEPLOY_USER" =~ ^[a-zA-Z_][a-zA-Z0-9_.-]*$ ]] || invalid DEPLOY_USER
for port in "$DEPLOY_PORT" "$DOCS_PORT"; do
    [[ "$port" =~ ^[1-9][0-9]{0,4}$ ]] && (( port <= 65535 )) || invalid port
done
[[ "$DOCS_IMAGE" =~ ^[a-zA-Z0-9.:-]+/[a-z0-9._-]+/[a-z0-9._-]+@sha256:[0-9a-f]{64}$ ]] || invalid DOCS_IMAGE

umask 077
keys=$(mktemp -d)
trap 'rm -rf "$keys"' EXIT
printf '%s\n' "$DEPLOY_SSH_PRIVATE_KEY" | tr -d '\r' > "$keys/id"
printf '%s\n' "$DEPLOY_SSH_KNOWN_HOSTS" | tr -d '\r' > "$keys/known_hosts"
unset DEPLOY_SSH_PRIVATE_KEY DEPLOY_SSH_KNOWN_HOSTS
opts=(-i "$keys/id" -o "UserKnownHostsFile=$keys/known_hosts" -o StrictHostKeyChecking=yes
      -o BatchMode=yes -o IdentitiesOnly=yes -o ConnectTimeout=15 -o ServerAliveInterval=15)
target="$DEPLOY_USER@$DEPLOY_HOST"

# Keep the docs isolated even when other repositories use the same SSH user and DEPLOY_PATH.
ssh "${opts[@]}" -p "$DEPLOY_PORT" "$target" 'mkdir -p -m 700 "$HOME/vela-docs"'
scp "${opts[@]}" -P "$DEPLOY_PORT" docker-compose.prod.yml "$target:vela-docs/next.yml"
ssh "${opts[@]}" -p "$DEPLOY_PORT" "$target" \
    "cd \"\$HOME/vela-docs\" && bash -s -- '$DOCS_IMAGE' '$DOCS_PORT'" < deploy/update-docs.sh
