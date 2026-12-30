#!/usr/bin/env bash
# Exercise the real updater without a registry, SSH credentials or a production daemon.
set -euo pipefail
cd "$(dirname "$0")/.."
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
mkdir "$work/deploy" "$work/bin" "$work/.docker"
cp deploy/update-docs.sh "$work/deploy/"
cp docker-compose.prod.yml "$work/"
cd "$work"
printf '%s\n' 'registry.example.com/team/vela-docs:latest' > image.txt
export PATH="$work/bin:$PATH"

cat >bin/docker <<'MOCK'
#!/usr/bin/env bash
set -eu
case "$1 $2" in
    'pull -q')
        [[ $DOCKER_CONFIG == "$PWD/.docker" ]]
        [[ $3 == registry.example.com/team/vela-docs:latest && ! -f offline ]]
        ;;
    'image inspect')
        printf 'another.example/team/vela-docs@sha256:%064d\n' 99
        printf 'registry.example.com/team/vela-docs@sha256:%064d\n' "$version"
        ;;
    'image tag')
        [[ $4 == registry.example.com/team/vela-docs:vela-local-* ]]
        echo "$3" > "${4##*:}"
        ;;
    'compose -p')
        [[ "$3" == vela-docs && "$4" == --env-file && "$7" == docker-compose.prod.yml ]]
        case "$8" in
            config) grep -Eq '^DOCS_IMAGE=registry.example.com/team/vela-docs@sha256:[0-9a-f]{64}$' "$5" ;;
            ps) if [[ -s running ]]; then echo docs-id; fi ;;
            up)
                [[ "$*" == *'--pull never --wait'* ]]
                cp "$5" running
                head -1 "$5" >> starts
                ! grep -q '003$' running
                ;;
            *) exit 1 ;;
        esac
        ;;
    *) exit 1 ;;
esac
MOCK
cat >bin/curl <<'MOCK'
#!/usr/bin/env bash
set -eu
[[ "$*" == *'http://127.0.0.1:5168/healthz' ]]
if [[ -s running ]] && ! grep -q '004$' running; then echo Healthy; fi
MOCK
chmod +x bin/*

update() { version=$1 bash deploy/update-docs.sh "${@:2}"; }
expect_failure() { if update "$@"; then echo 'Expected a failed update' >&2; exit 1; fi; }
check() {
    cmp running state/current.env
    grep -q "00$1$" state/current.env
    grep -q "00$1$" vela-local-current
    [[ $(wc -l < starts) -eq $2 ]]
}

update 1
update 1
check 1 1
touch offline
expect_failure 2
check 1 1
mv offline online
update 2
check 2 2
expect_failure 3
update 3
check 2 4
expect_failure 4
check 2 6
update 5
update 5 --rollback
update 5
check 2 8
update 5 --retry
check 5 9
: > running
update 5
check 5 10
(
    exec 8>state/update.lock
    flock -n 8
    update 6
)
check 5 10
echo 'Vela Docs pull, no-op, recovery, rejection, rollback and lock checks passed.'
