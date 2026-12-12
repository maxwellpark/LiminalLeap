# Acceptance: max/shafts

A faint cone of lit air under each ceiling strip that holds a real light, so a lit pool has an edge you can see.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The shaft is 0 for an unlit strip, rises with the light's level, shows more in the dark, never passes 0.14, is halved under reduced flashing, and NaN or out of range inputs are harmless | `ShaftTests` (6) | 281 pass in all | verified (.NET) |
| 2 | A cone shows under each lit strip and follows its light | `pilot-lights` reads `data-shafts` (`showing:most:strongest`): at most 4 cones in every place, never fewer than the lights lit less one, strongest alpha 0.077 within 0.02 to 0.14 | pass in all three places | verified (browser, development build) |
| 3 | The cones look like lit air, not a solid shape | the `pilot-lights-school` capture: faint lighter edges on the walls under the nearest strip, clear at the floor | by eye, software-rendered | verified by capture, not on a GPU |
| 4 | The release build and every earlier run are unchanged | the release and pilot runs on the final tree (see the PR) | pass | verified (browser) |

## Review

- The cones' four materials and the shared mesh were never destroyed, so each trip back to the title leaked them; `OnDestroy` frees them.
- A scene's own reduced-flashing flag was ignored (only the player's option applied); `MoodLighting` now passes its combined value.
- The cone took the strip's axis-aligned bounds, so a piece yawed off a right angle would get an enlarged box; it now takes the strip's local size and its yaw.
- `pilot-lights` now fails if fewer cones than lights showed (it tolerated one fewer). It still cannot tell a cone drawn in the wrong place; that rests on the capture.
- The material draws both faces additively, so seen from outside the cone the peak is about twice 0.14. It is faint either way; the owner's look decides.

## Unverified

- The Unity suites (licence).
- How it looks on a GPU: whether 0.14 is faint enough not to read as a solid cone in the mirror, and whether the sides' flat edges show against the walls up close. `Shaft.MaxAlpha`, the frustum's spread and its depth are the owner's to tune.
- The fog tint: additive light in dense fog is faded by the fog colour (`UNITY_APPLY_FOG_COLOR` with black), which was read in the school capture only.
