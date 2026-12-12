#!/usr/bin/env bash
set -euo pipefail
base="${BASE_URL:-http://localhost:5080}"
key="smoke-$(date +%s)-$$"
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
post() { curl -sS -o "$2" -w '%{http_code}' -H "Idempotency-Key: $key" -H 'Content-Type: application/json' -d "$1" "$base/payments"; }
test "$(post '{"amount":10,"currency":"USD"}' "$tmp/first")" = 201
test "$(post '{"amount":10,"currency":"USD"}' "$tmp/replay")" = 200
cmp "$tmp/first" "$tmp/replay"
test "$(post '{"amount":11,"currency":"USD"}' "$tmp/conflict")" = 409
test "$(post '{"amount":-1,"currency":"USD"}' "$tmp/invalid")" = 400
echo "Payment smoke checks passed"
