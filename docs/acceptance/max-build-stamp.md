# Acceptance: max/build-stamp

A build names the commit it was built from, and only a clean release build of the checked-out
commit goes to itch.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The built page carries its commit | `build-web.sh` stamps `<html data-build="<sha>">`, read before generation touches the tree; `web-run.js` fails a page without one | pass | verified (build, browser) |
| 2 | The check catches an unstamped page | `web-run.js --only=story` on the build before: "the page carries no build stamp" | fail as expected | verified (browser) |
| 3 | Only a clean release of HEAD is published, under its stamp | the gate in `publish-itch.sh`, run alone against fake pages: no stamp, `-dev`, `-dirty` and another commit are refused with a reason; HEAD's stamp passes. The script itself wasn't run, since it pushes | pass | verified (gate only) |
| 4 | ITCH.md's controls match the game | either Shift, F and M on the title, and a click only focusing | pass | by reading |

## Unverified

- A real push: the gate runs before butler, which isn't installed here and needs the owner's key.
