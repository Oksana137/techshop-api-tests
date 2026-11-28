#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
source_url=https://github.com/Oksana137/final-project.git
source_revision=648a9a5a9ba7f0fb810f9e31dfd47bbf4a8e077c

for tool in git node npm dotnet curl initdb pg_ctl createdb; do
    if ! command -v "$tool" >/dev/null; then
        printf 'Missing prerequisite on PATH: %s\n' "$tool" >&2
        exit 1
    fi
done

run_dir="$(mktemp -d /tmp/techshop-tests.XXXXXX)"
backend_pid=
postgres_started=false

cleanup() {
    if [[ -n "$backend_pid" ]]; then
        kill "$backend_pid" 2>/dev/null || true
        wait "$backend_pid" 2>/dev/null || true
    fi
    if "$postgres_started"; then
        pg_ctl -D "$run_dir/postgres" -m fast -w stop >/dev/null || return
    fi
    rm -rf -- "$run_dir"
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

git init --quiet "$run_dir/source"
git -C "$run_dir/source" fetch --quiet --depth=1 "$source_url" "$source_revision"
git -C "$run_dir/source" checkout --quiet --detach FETCH_HEAD
backend_dir="$run_dir/source/backend"
npm --prefix "$backend_dir" ci --no-audit --no-fund

mkdir "$run_dir/socket"
initdb -D "$run_dir/postgres" -U postgres -A trust --no-locale -E UTF8 >/dev/null
pg_ctl -D "$run_dir/postgres" -l "$run_dir/postgres.log" \
    -o "-h '' -k '$run_dir/socket' -p 5432" -w start >/dev/null
postgres_started=true
createdb -h "$run_dir/socket" -p 5432 -U postgres techshop

socket_uri="$(node -p 'encodeURIComponent(process.argv[1])' "$run_dir/socket")"
export PG_URI="postgresql://postgres@localhost/techshop?host=$socket_uri&port=5432"
export JWT_SECRET="$(node -p 'require("node:crypto").randomBytes(32).toString("hex")')"
export FRONTEND_URI=http://localhost:5173
export PORT="$(node -e '
    const server = require("node:net").createServer();
    server.listen(0, "127.0.0.1", () => {
        console.log(server.address().port);
        server.close();
    });
')"
export TECHSHOP_API_URL="http://127.0.0.1:$PORT"

if ! npm --prefix "$backend_dir" run seed >"$run_dir/seed.log" 2>&1; then
    cat "$run_dir/seed.log" >&2
    exit 1
fi
printf 'Demo catalog is ready.\n'
(
    cd "$backend_dir"
    exec node -r dotenv/config index.js
) >"$run_dir/backend.log" 2>&1 &
backend_pid=$!

for attempt in {1..30}; do
    if ! kill -0 "$backend_pid" 2>/dev/null; then
        cat "$run_dir/backend.log" >&2
        exit 1
    fi
    if curl --fail --silent --max-time 2 "$TECHSHOP_API_URL/categories" >/dev/null; then
        cd "$repo_root"
        dotnet test --configuration Release "$@"
        exit
    fi
    sleep 1
done

cat "$run_dir/backend.log" >&2
printf 'TechShop did not respond at %s/categories.\n' "$TECHSHOP_API_URL" >&2
exit 1
