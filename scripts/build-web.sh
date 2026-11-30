#!/usr/bin/env bash
# WebGL build, held to the art budget. Usage: scripts/build-web.sh [--dev]
# WEB_BUDGET_MB overrides the 25 MB limit for one run.
set -euo pipefail

PROJECT="$(cd "$(dirname "$0")/.." && pwd)"
# shellcheck source-path=SCRIPTDIR source=unity-path.sh
. "$PROJECT/scripts/unity-path.sh"
OUT="$PROJECT/Build/WebGL"
LOG="$PROJECT/Build/build-web.log"

[ -x "$UNITY" ] || { echo "No Unity at $UNITY. Set UNITY=<path>."; exit 1; }

# Unity refuses to open a project a second time, and the failure is easy to misread.
if unity_has_project_open "$PROJECT"; then
  echo "Close the Unity editor first, it holds the project lock."
  exit 1
fi

DEV=""
[ "${1:-}" = "--dev" ] && DEV="-dev"
# Its own folder, so a dev build (which carries the test pilot) is never the one published.
[ -n "$DEV" ] && OUT="$PROJECT/Build/WebGL-dev"

mkdir -p "$PROJECT/Build"

# What's being built, read before generation touches the tree, so a push and a playtest report
# can name the commit. A dev build or uncommitted changes say so.
STAMP="$(git -C "$PROJECT" rev-parse --short HEAD)"
# Untracked files count: a new script or asset is built whether committed or not.
[ -z "$(git -C "$PROJECT" status --porcelain -- Assets Packages ProjectSettings)" ] || STAMP="$STAMP-dirty"
[ -n "$DEV" ] && STAMP="$STAMP-dev"

# The generator rewrites Build Settings to list only what it made, and a dev build writes its
# exception setting into the player settings; put both tracked files back however the build ends.
KEPT="$(mktemp -d)"
cp "$PROJECT/ProjectSettings/EditorBuildSettings.asset" "$PROJECT/ProjectSettings/ProjectSettings.asset" "$KEPT/"
trap 'cp "$KEPT/EditorBuildSettings.asset" "$KEPT/ProjectSettings.asset" "$PROJECT/ProjectSettings/"; rm -rf "$KEPT"' EXIT

# The generated scenes aren't committed, and the build lists them. One, since the title always
# loads the first (TitleScreen's pickRandom is off); check.sh --full still makes three to test.
echo "Generating scenes (log: $PROJECT/Build/scenes.log)"
rm -rf "$PROJECT/Assets/Scenes/Generated"
"${UNITY_RUN[@]}" -batchmode -quit -projectPath "$PROJECT" \
  -executeMethod TestSceneGenerator.GenerateFromCommandLine -seed 1700 -count 1 \
  -logFile "$PROJECT/Build/scenes.log" -accept-apiupdate \
  || { echo "Scene generation failed, see Build/scenes.log"; exit 1; }
# Unity can log a failed generation and still exit 0, so count the scenes it reports.
SCENES=$(grep -c '^GENERATED ' "$PROJECT/Build/scenes.log" || true)
[ "$SCENES" -eq 1 ] || { echo "Generated $SCENES of 1 scene, see Build/scenes.log"; exit 1; }

echo "Building WebGL to $OUT (log: $LOG)"

"${UNITY_RUN[@]}" -batchmode -quit -projectPath "$PROJECT" \
  -executeMethod WebBuild.BuildFromCommandLine \
  -out "$OUT" $DEV \
  -logFile "$LOG" -accept-apiupdate

grep -E "BUILD (OK|FAILED|START)" "$LOG" || true

[ -f "$OUT/index.html" ] || { echo "No index.html in $OUT, see $LOG"; exit 1; }
sed -e "s|<html lang=\"en\">|<html lang=\"en\" data-build=\"$STAMP\">|" "$OUT/index.html" > "$OUT/index.html.next"
mv "$OUT/index.html.next" "$OUT/index.html"
grep -q "data-build=\"$STAMP\"" "$OUT/index.html" || { echo "Couldn't stamp $OUT/index.html"; exit 1; }
echo "Stamped $STAMP"

# Measures the shipped folder; dev builds carry debug data, so only release is held to it.
BUDGET_MB="${WEB_BUDGET_MB:-25}"
SIZE_KB=$(du -sk "$OUT" | cut -f1)
if [ -z "$DEV" ] && [ "$SIZE_KB" -gt $((BUDGET_MB * 1024)) ]; then
  echo "Over budget: $((SIZE_KB / 1024)) MB, and the limit is $BUDGET_MB MB (docs/ART.md). The largest assets:"
  sed -n '/^Used Assets and files/,/^$/p' "$LOG" | head -12
  exit 1
fi
echo "Size: $((SIZE_KB / 1024)) MB of $BUDGET_MB MB"
echo "Done. Open $OUT/index.html through a web server, not file://"
