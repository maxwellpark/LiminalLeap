# Acceptance: max/map-marks

Map slice 3: running a fixed corridor's lap marks the place's map (`PlaceMap`, in the save).

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | A passed piece marks the floor at the lap's start, a landmark where one stands, an anomaly where it was run through | `MapMarkerTests`: the floor only at position 0; a landmark at its position; an anomaly at its position | pass | verified (.NET) |
| 2 | The same lap again adds nothing; a new anomaly on a later lap still does | `MapMarkerTests.TheSameLapAgainAddsNothing`, `ANewAnomalyOnALaterLapIsStillNew` | pass | verified (.NET) |
| 3 | A fixed corridor's run marks the map | `scripts/check-pilot.sh --build`, `pilot-fixed`: `data-map-marks` reached 10 in the office | pass | verified (browser, development build) |
| 4 | Off the fixed corridor nothing is marked | `PlayerTrackMovement.MarkMap` needs the story and `TrackPiece.InFixedLap`; the flag is off for players | pass | by reading |
| 5 | Marks are saved with the run, not per piece | `MarkMap` changes the in-memory save; the run's end saves it, as the save-reload run shows for dailies | pass | by reading |
| 6 | Nothing else changed | `pilot-office`, `pilot-story` (all three places out) and all fourteen release runs pass | pass | verified |

The build that showed this also held the next slice's renderer, unused; its stamp read `-dirty`
because two metas were untracked, which the build stamp is meant to catch.

## Unverified

- The marks after a reload: the title doesn't show a story place's map yet (the next slice).
