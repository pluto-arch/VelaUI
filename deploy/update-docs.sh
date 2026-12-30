#!/usr/bin/env bash
# Run as the same Linux user that logged into TCR. Never needs an SSH key.
set -euo pipefail
umask 077
cd "$(dirname "$0")/.."
export PATH="$PATH:/usr/local/bin:/usr/bin:/bin"
if [[ -d .docker ]]; then
    export DOCKER_CONFIG="$PWD/.docker"
fi

fail() { echo "Vela Docs: $*" >&2; exit 1; }
mode=${1:-update}
case "$mode" in
    update|--retry|--rollback) ;;
    *) fail "Usage: bash deploy/update-docs.sh [--retry|--rollback]" ;;
esac

mkdir -p state
exec 9>state/update.lock
flock -n -E 75 9 || {
    if [[ $? == 75 ]]; then echo 'Vela Docs: another update is running.'; exit 0; fi
    fail 'Cannot lock state/update.lock'
}

# Shell variables take precedence over Compose's --env-file.
unset DOCS_IMAGE DOCS_PORT
compose() {
    local file=$1
    shift
    docker compose -p vela-docs --env-file "$file" -f docker-compose.prod.yml "$@"
}

healthy() {
    local port
    port=$(sed -n 's/^DOCS_PORT=//p' "$1")
    [[ $(curl -fsS --max-time 10 "http://127.0.0.1:$port/healthz") == Healthy ]]
}

activate() {
    compose "$1" up -d --no-build --pull never --wait --wait-timeout 90 docs && healthy "$1"
}

# Keep the last two digests addressable locally when a later pull moves the latest tag.
keep_local() {
    local source
    source=$(sed -n 's/^DOCS_IMAGE=//p' "$1")
    docker image tag "$source" "${source%@*}:vela-local-$2"
}

current=state/current.env
previous=state/previous.env
candidate=state/candidate.env
rejected=state/rejected.env

if [[ $mode == --rollback ]]; then
    [[ -s $current && -s $previous ]] || fail 'No previous healthy version.'
    cp "$previous" "$candidate"
else
    [[ -s image.txt ]] || fail 'Write the registry/namespace/repository:tag to image.txt first.'
    target=$(<image.txt)
    [[ $target =~ ^[a-zA-Z0-9.-]+(:[0-9]+)?/[a-z0-9._-]+/[a-z0-9._-]+:[a-zA-Z0-9._-]+$ ]] ||
        fail 'Invalid image.txt. Expected registry/namespace/repository:tag.'
    port=${VELA_DOCS_PORT:-5168}
    [[ $port =~ ^[1-9][0-9]{0,4}$ ]] && (( port <= 65535 )) || fail 'Invalid VELA_DOCS_PORT.'
    timeout 180 docker pull -q "$target" >/dev/null || fail 'TCR pull failed. Existing container untouched.'

    # Use the digest for this repository even if the same image has other local tags.
    repo=${target%:*}
    digests=$(docker image inspect "$target" --format '{{range .RepoDigests}}{{println .}}{{end}}')
    image=
    while IFS= read -r ref; do
        if [[ ${ref%@*} == "$repo" && ${ref##*@} =~ ^sha256:[a-f0-9]{64}$ ]]; then
            image=$ref
            break
        fi
    done <<< "$digests"
    [[ -n $image ]] || fail 'No matching TCR image digest. Existing container untouched.'
    printf 'DOCS_IMAGE=%s\nDOCS_PORT=%s\n' "$image" "$port" > "$candidate"

    if [[ $mode != --retry ]] && cmp -s "$candidate" "$rejected"; then
        echo "Vela Docs: skipping rejected $image. Use --retry to try it again."
        if [[ -s $current ]] && ! healthy "$current"; then activate "$current"; fi
        exit 0
    fi
    if cmp -s "$candidate" "$current" && [[ -n $(compose "$current" ps -q docs) ]] && healthy "$current"; then
        echo "Vela Docs: already healthy at $image."
        exit 0
    fi
fi

compose "$candidate" config -q
if activate "$candidate"; then
    if [[ -s $current ]] && ! cmp -s "$current" "$candidate"; then
        keep_local "$current" previous
        cp "$current" state/previous.tmp
        mv state/previous.tmp "$previous"
    fi
    keep_local "$candidate" current
    mv "$candidate" "$current"
    if [[ $mode == --rollback ]]; then
        # Do not let the next scheduled run undo a manual rollback.
        cp "$previous" "$rejected"
    elif cmp -s "$current" "$rejected"; then
        : > "$rejected"
    fi
    echo "Vela Docs: healthy. $(head -1 "$current")"
    exit 0
fi

if [[ -s $current ]] && ! cmp -s "$current" "$candidate"; then
    echo 'Vela Docs: health check failed. Restoring the last healthy version.' >&2
    activate "$current" || fail 'Rollback failed. Inspect the docs container immediately.'
    mv "$candidate" "$rejected"
    fail 'Previous version restored. The failed release is paused.'
fi
fail 'Startup failed. No other healthy version is available.'
