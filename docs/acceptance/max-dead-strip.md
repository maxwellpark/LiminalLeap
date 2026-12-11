# Acceptance: max/dead-strip

An anomaly the mirror reads: every ceiling strip, and the light under it, goes out for the stretch.
Behind you, the lit corridor has a dark gap in it.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | `DeadStrip` is drawn, with the kinds' numbers unchanged | `EveryKindTurnsUp` (7 kinds), `AppendingTheDeadStripKeepsTheKindsNumbers` (`WallNotice` 6, `DeadStrip` 7) | pass | verified (.NET) |
| 2 | Each kind is drawn about as often as the others | `ADeadStripHasAStretchAndIsDrawnAboutAsOftenAsTheRest`: 7800 laps, every kind between 950 and 1280 of about 1114 | pass | verified (.NET) |
| 3 | It has a four-piece stretch, and reads in the mirror | same test, `OnlyWhatTheMirrorCanReadShowsBehind` | pass | verified (.NET) |
| 4 | Nothing ahead carries it when it is a behind anomaly | `pilot-mirror DeadStrip`: no piece ahead wrong, none seen by the view ahead | pass | verified (browser, development build) |
| 5 | The mirror sees the gap, and the clean lap shows it nothing | `pilot-mirror DeadStrip`: 5 strip boxes in the mirror's view at the stretch's end, 0 on lap 0 | pass | verified (browser) |
| 6 | Shown ahead, the view ahead sees it | `pilot-ahead DeadStrip`: 5 | pass | verified (browser) |
| 7 | The lights under dead strips go out with them | `CeilingLights` picks only active strips, so a dead one's slot is released and fades | by reading | not run on its own |

## Captures

`Build/captures-pilot/pilot-mirror-DeadStrip-1-15.png` against `-0-15.png`: on lap 1 the mirror's
nearest strips are gone and the first lit one is further down the corridor. In a software render it is
a smaller change than the orange strips of `WrongLight`; the frame difference is printed but cannot gate
it (2.6 against a noise of 10).

## Unverified

- The Unity suites (licence), and a look on a GPU, where the real lights make the gap darker than here.
- Whether the gap reads at running speed. Baseline varies strips 20% off each, so a single missing
  strip is normal; only the whole stretch is the anomaly, 8 in a row.
