#!/usr/bin/env bash
# The story played by the test pilot in a development build: laps, getting out of the office, and
# its share line. Usage: scripts/check-pilot.sh [--build]
set -euo pipefail

PROJECT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$PROJECT/Build/WebGL-dev"
CAPTURES="$PROJECT/Build/captures-pilot"

if [ "${1:-}" = "--build" ]; then
  "$PROJECT/scripts/build-web.sh" --dev
fi
[ -f "$OUT/index.html" ] || { echo "No development build at $OUT: run scripts/build-web.sh --dev, or pass --build."; exit 2; }
command -v node >/dev/null 2>&1 || { echo "Node isn't installed."; exit 2; }

NODE_PATH="${NODE_PATH:-$(npm root -g 2>/dev/null || true)}"
export NODE_PATH
mkdir -p "$CAPTURES"
node "$PROJECT/scripts/web-run.js" "$OUT" "$CAPTURES" --pilot
