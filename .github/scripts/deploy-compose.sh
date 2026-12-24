#!/usr/bin/env bash
set -euo pipefail

directory=$1
release_sha=$2
archive=$3
health_url=$4
services=(apigateway hrk.auth hrk.game hrk.realtime hrk.language hrk.admin hrk.activity)

[[ -r "$directory/compose.yaml" && "$release_sha" =~ ^[0-9a-f]{40}$ ]]
if [[ -e "$directory/current" && ! -L "$directory/current" ]]; then
    echo "$directory/current must be a release symlink, not a directory" >&2
    exit 1
fi

mkdir -p "$directory/releases"
release=$(mktemp -d "$directory/releases/$release_sha.XXXXXXXX")
chmod 755 "$release"
tar --extract --gzip --no-same-owner --file "$archive" --directory "$release"
test -s "$release/frontend/index.html"
test -s "$release/images.yaml"
ln -s "$release" "$release/current-link"

compose() {
    local images=$1
    shift
    docker compose --project-directory "$directory" -f "$directory/compose.yaml" -f "$images" "$@"
}

previous="$directory/current/images.yaml"
compose "$release/images.yaml" config --quiet
compose "$release/images.yaml" pull "${services[@]}"
if compose "$release/images.yaml" up -d --no-build --no-deps --pull never "${services[@]}" \
    && curl --fail --silent --show-error --retry 18 --retry-all-errors --retry-delay 5 \
        --retry-max-time 100 --max-time 5 --output /dev/null "$health_url" \
    && mv -Tf "$release/current-link" "$directory/current"; then
    echo "Deployed $release_sha"
    exit 0
fi

echo 'Deployment did not pass readiness or could not promote the frontend.' >&2
if [[ -r "$previous" ]]; then
    echo 'Restoring the previous application images.' >&2
    compose "$previous" up -d --no-build --no-deps --pull never "${services[@]}"
else
    echo 'No previous release manifest exists on this server.' >&2
fi
exit 1
