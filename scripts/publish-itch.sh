#!/usr/bin/env bash
# Push the WebGL build to itch.io. Usage: scripts/publish-itch.sh [user/game:channel]
set -euo pipefail

PROJECT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$PROJECT/Build/WebGL"
TARGET="${1:-${ITCH_TARGET:-maxwellpark/liminal-leap:html5}}"

[ -d "$OUT" ] || { echo "No build at $OUT. Run scripts/build-web.sh first."; exit 1; }
[ -f "$OUT/index.html" ] || { echo "$OUT has no index.html, build looks incomplete."; exit 1; }

# Only a release build of the commit checked out, with nothing uncommitted, so the version on
# itch is the commit a playtest report names.
STAMP="$(sed -n 's/.*data-build="\([^"]*\)".*/\1/p' "$OUT/index.html" | head -1)"
HEAD_SHORT="$(git -C "$PROJECT" rev-parse --short HEAD)"
case "$STAMP" in
  "") echo "The build carries no stamp; rebuild with scripts/build-web.sh."; exit 1 ;;
  *-dev) echo "That's a dev build ($STAMP); build a release with scripts/build-web.sh."; exit 1 ;;
  *-dirty) echo "That build had uncommitted changes ($STAMP); commit, then rebuild."; exit 1 ;;
  "$HEAD_SHORT") ;;
  *) echo "The build is of $STAMP but $HEAD_SHORT is checked out; rebuild, or check out $STAMP."; exit 1 ;;
esac

if ! command -v butler >/dev/null 2>&1; then
  cat <<'EOF'
butler is not installed, or is not on PATH.

Do NOT use `brew install butler`. That cask is Butler by Many Tricks, a macOS
launcher app with no relation to itch.io. itch's butler is not in Homebrew.

  scripts/install-butler.sh    # official itch CDN -> ~/.local/bin
  butler login                 # opens a browser, stores credentials

Unattended, scripts/deploy-itch.sh sets BUTLER_API_KEY from 1Password instead.
EOF
  exit 1
fi

# butler reads BUTLER_API_KEY when set, otherwise the credentials from butler login.
if [ -z "${BUTLER_API_KEY:-}" ] && [ ! -f "$HOME/.config/itch/butler_creds" ]; then
  echo "Not logged in. Run 'butler login' or set BUTLER_API_KEY."
  exit 1
fi

VERSION="$STAMP"
echo "Pushing $OUT -> $TARGET (version $VERSION)"

butler push "$OUT" "$TARGET" --userversion "$VERSION"
butler status "$TARGET"
