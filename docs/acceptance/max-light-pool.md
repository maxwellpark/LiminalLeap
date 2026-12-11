# Acceptance: max/light-pool

Four real point lights stand under the nearest ceiling strips, so the floor has pools of light with
dark gaps between fixtures. Until now the strips only glowed.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Never more than the pool holds, nearest ahead first, then nearest behind | `LightPoolTests`: `NeverMoreThanThePoolHolds`, `TheNearestAheadComeFirstThenTheNearestBehind`, `AStripAtThePlayerIsAhead` | 222 pass | verified (.NET) |
| 2 | Short corridors, a player past or before every strip, and unused quotas still fill the pool | `FewerStripsThanThePoolGivesFewerLights`, `ThePlayerPastEveryStripStillGetsTheLastOnesBehind`, `ThePlayerBeforeEveryStripGetsOnlyTheOnesAhead` | pass | verified (.NET) |
| 3 | Deterministic, stable on ties, and by distance not list position | `TheSameInputIsTheSameAnswer`, `StripsAtTheSameDistanceKeepTheirOrder`, `AnOutOfOrderListIsPickedByDistanceNotByPosition` | pass | verified (.NET) |
| 4 | Bad input gives no lights, not an exception | `BadInputGivesNoLights`, `NegativeQuotasAreTreatedAsZero`, `NoStripIsPickedTwice` | pass | verified (.NET) |
| 5 | In the game, in each place: at most four lit, all within 40 m, and the set changes as the player passes | `pilot-lights`: office at most 4, farthest 19 m; school 4, 24 m; house 4, 24 m | pass | verified (browser, development build) |
| 6 | Nothing else changed | the release build (11 MB) passes all fifteen browser runs, and all nineteen pilot runs pass on the final tree | pass | verified (browser) |

## Captures

`Build/captures-pilot/pilot-lights-<place>.png` is each place twelve seconds into a daily under the
pilot. Looked at by eye: the floor has a brighter patch and a specular streak where a light lands, in
place of an even fill. It is subtle in a software render, so it needs a look on a GPU.

## Found on the way

- `pilot-mirror LowLights` failed once with one wrong part in the view ahead, then passed on a rerun.
  A piece counts as passed at its end and the camera trails the player, so a strip lowered on the
  piece just left can graze the camera's edge for a frame. The forward count now leaves passed pieces
  out (`WrongInView(camera, range, skipPassed)`), as the piece count already did for pieces ahead.
  The release suite ran before that last change, which only adds a default-off parameter and a
  development-only call.

## Unverified

- How it looks on a real GPU, and whether four lights at range 13 and intensity 1.6 is the right
  amount: both are serialised on `CeilingLights`, the owner's to tune.
- Frame time. Four forward-rendered point lights cost more in the browser; nothing here measures it.
  The pool and `QualitySettings.pixelLightCount` are the knobs.
- A light pops in 0.1 s steps when the picked set changes; it fades at 8 per second, which was not
  tuned by eye.
- The wrong-colour strip's light is checked by reading, not by a capture.
- The Unity suites, which need the licence.
