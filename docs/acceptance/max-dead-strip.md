# Acceptance: max/dead-strip

An anomaly the mirror reads: every ceiling strip, and the light under it, goes out for the stretch.
Behind you, the lit corridor has a dark gap in it.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | `DeadStrip` is drawn, with the kinds' numbers unchanged | `EveryKindTurnsUp` (7 kinds), `AppendingTheDeadStripKeepsTheKindsNumbers` (`WallNotice` 6, `DeadStrip` 7) | pass | verified (.NET) |
| 2 | Each kind is drawn about as often as the others | `ADeadStripHasAStretchAndIsDrawnAboutAsOftenAsTheRest`: 7800 laps, every kind between 950 and 1280 of about 1114 | pass | verified (.NET) |
| 3 | It has a four-piece stretch, and reads in the mirror | same test, `OnlyWhatTheMirrorCanReadShowsBehind` | pass | verified (.NET) |
| 4 | Nothing ahead carries it when it is a behind anomaly | `pilot-mirror DeadStrip`: no piece ahead wrong, none seen by the view ahead | pass | verified (browser, development build) |
| 5 | The mirror's view takes in the gap, and the clean lap has none | `pilot-mirror DeadStrip`: 5 strip boxes in the mirror's view at the stretch's end, 0 on lap 0. This counts boxes in the frustum, as for every kind, so it cannot say the gap is readable (it also passes for the low lights, which don't read); the capture is the evidence for that | pass | verified (browser); readable by eye, a playtest question |
| 6 | Shown ahead, the view ahead sees it | `pilot-ahead DeadStrip`: 5 | pass | verified (browser) |
| 7 | The rest still plays | the release build (11 MB) passes all fifteen runs, and the development build all twenty-one pilot runs | pass | verified (browser) |
| 8 | The lights under dead strips go out with them | `CeilingLights` picks only active strips, so a dead one's slot is released and fades | by reading | not run on its own |

## Captures

`Build/captures-pilot/pilot-mirror-DeadStrip-1-15.png` against `-0-15.png`: on lap 1 the mirror's
nearest strips are gone and the first lit one is further down the corridor. In a software render it is
a smaller change than the orange strips of `WrongLight`. Neither number can gate it: the frame difference
is 2.6 against a noise of 10, and the bright pixels in the mirror's frame are 3364 on lap 0 and 3113 on
lap 1 (the same piece on two clean laps differs by 3383 against 2323).

## Unverified

- Whether a player picks the gap out in the mirror. The strips sit at ceiling height, in the top of
  the mirror's frame, and the pool of real light behind the player is one light of four. If a
  playtest says it doesn't read, `ReadsInMirror(DeadStrip)` goes back to false (ahead only).

- The Unity suites (licence), and a look on a GPU, where the real lights make the gap darker than here.
- Whether the gap reads at running speed. Baseline varies strips 20% off each, so a single missing
  strip is normal; only the whole stretch is the anomaly, 8 in a row.
