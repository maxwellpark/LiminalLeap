# Acceptance: max/detour-forks

Map slice 2: with the fixed corridor on, each lap of a story place has one fork past every
anomaly stretch. One door goes on to the exit; the other lays the clear stretch before the fork
again, then offers the fork again, and counts for nothing.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The fork and its replay never overlap an anomaly stretch, for laps of 12 to 80 pieces, 300 seeds, 20 laps each | `DetourForkTests.TheForkAndItsReplayStayClearOfEveryAnomalyStretch` | pass | verified (.NET) |
| 2 | Each story place has a fork out of a breath, a piece before its exit, with at least two pieces to replay; none where every piece is a breath | `DetourForkTests` (2 more) | pass | verified (.NET) |
| 3 | Taking the way on, the pilot still gets out, and every lap is laid alike | `pilot-fixed`: forks 1, loops 0, layouts `256999570 256999570`, out of the office | pass | verified (browser, development build) |
| 4 | The looping door replays and offers the fork again, and the looped lap is laid as a clean one | `pilot-loop` (`?pilot&fixedlaps&loopdoor`): one loop, the fork passed again, layouts `256999570 256999570` with the later lap's fork taken onward; then out of the office | pass | verified (browser, development build) |
| 5 | That check can fail | A build with the detour counted in the lap: `pilot-loop` failed, "the looped lap's layout differs: 111789185 256999570" | pass | verified (mutation) |
| 6 | A fork is marked on the place's map and drawn as `○` | `MapMarkerTests.AForkIsMarkedWhereItStands`, `MapLineTests.AForkShowsWhereItStandsAndIsWorthALine`; `Build/captures-pilot/pilot-plan-summary.png` shows `○` two cells before the exit | pass | verified (.NET, capture) |
| 7 | The detour isn't marked again, has no anomaly, and doesn't move the lap on | `LayLap` returns early for replayed pieces and the second fork; `InFixedLap` is false on them; (4) and (5) | pass | by reading, and (4)-(5) |
| 8 | The arcade's loops are as before | For runs without the fixed corridor `laying.At` is the old `Ordinal`, the replay length and the tell's are `replayPieces`; reviewed by a second agent | pass | by reading |
| 9 | Nothing else changed | `pilot-office`, `pilot-story` pass; the release build (stamped 754c63b, clean, 11 MB) passes all fourteen runs; 164 .NET tests | pass | verified |

The pilot steers for the way on while a fork holds the track, or the looping door once in the
page's life with `loopdoor`, so the laps after it are a clean comparison.

## Unverified

- How the fork reads to a player: the looping side's pillars echo where its replay begins, as in
  the arcade, but nobody has played it. The flag stays off for players (Blocked on owner).
- Signs after a loop: the sign rolls are drawn per piece laid, so signs on later laps can differ
  from the first lap's. Laps are still laid alike; their signs may not be.
- Laps over about 250 pieces would replay less than the rule says (the track memory holds 32).
  The story's places are 30 to 50.
