# Acceptance: max/mirror-anomalies

Anomalies only the mirror shows. A stretch anomaly is drawn with a view, ahead or behind; a behind
one changes the scenery only once the player has passed it, so the view ahead never carries it and
only the rear-view mirror shows it. Two new anomalies, a door and a notice on the walls, and a
longer memory of track behind the player so the mirror has something to show.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Each stretch anomaly has a stable view per seed and lap; a clean lap has none; the count is always ahead | `LapRuleTests`: `AnomalyViewsDefaultToAhead`, `ACleanLapHasNoBehindView`, `TheViewIsStablePerSeedAndLap`, `TheCountIsPaintedAtTheLapsStartSoItIsNeverBehind`, `TheViewDoesNotChangeWhichKindOrLapIsWrong` | 185 pass | verified (.NET) |
| 2 | A place's share of behind views holds (0.34, 0.5, 0.67) over many seeds, among the kinds the mirror can read | `TheSharesHoldOverManySeeds`, `AShareOfOneIsBehindForEveryAnomalyTheMirrorCanReadAndShareZeroNever`; a mutant that flips the comparison fails 3 tests | pass | verified (.NET) |
| 3 | Only what reads in the mirror gets a behind view: wrong-colour lights, the door, the notice | `OnlyWhatTheMirrorCanReadShowsBehind`; see the captures below for why | pass | verified (.NET, browser) |
| 4 | A behind anomaly never shows in the view ahead, and no piece ahead carries it | `pilot-mirror`: over the run no piece ahead was wrong, for all five kinds, forced behind (the view-ahead count is 0 too, but a passed piece is always behind that camera, so the piece count is the real check) | pass | verified (browser, development build) |
| 5 | The clean lap shows the mirror nothing wrong | `pilot-mirror`: lap 0 counts 0 wrong parts in the mirror | pass | verified (browser) |
| 6 | At the end of the stretch the mirror sees the anomaly | `pilot-mirror`: wrong parts in the mirror's view within fog range, WrongLight 5, HangingPillars 9 to 11, LowLights 5, WallDoor 5, WallNotice 5 (at least 3 asked) | pass | verified (browser) |
| 7 | The same anomalies shown ahead are seen ahead (so 6 isn't passing for want of anything to see) | `pilot-ahead`: 5, 11, 6, 5, 6 wrong parts in view ahead the piece before the stretch | pass | verified (browser) |
| 8 | Laps stay laid alike, and the story still plays through | the release build (11 MB) passes all fourteen browser runs, and all six earlier pilot runs pass on the development build: `pilot-office` layouts match, `pilot-fixed`, `pilot-wrong`, `pilot-loop`, `pilot-map-reload`, `pilot-story` (288 s, every call right, no death) | pass | verified (browser) |
| 9 | The test pilot's new options exist only in development builds | `Pilot.cs` branches and `Pilot.Passed` sit under `DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR`; `data-piece` is only ever set from there | pass | by reading, and the release `pilot-off` run |

## Captures

`Build/captures-pilot/pilot-mirror-<Kind>-1-15.png` is the mirror at the end of the stretch on lap 1,
`pilot-ahead-<Kind>.png` the view ahead the piece before it. Looked at by eye on this build:

- Wrong-colour lights read clearly in the mirror: a streak of orange strips down the corridor.
- The door and the notice read as pale rectangles on the walls, small at the distance the mirror
  shows them.
- The low lights and the hanging pillars don't read in the mirror, which is why they stay ahead-only.

## Found on the way (and by review)

- Track was recycled 6 m behind the player, so the mirror showed about one piece of corridor and then
  void, and nothing changed behind you could be read. It is now 40 m (`recycleBehind`), which makes
  the mirror show about four pieces of what you ran through, in every run, not only the story. A
  review found two things that cost: the generator's look-ahead counted those pieces too, so the
  corridor in front shrank from about seven pieces to about four, and the call for running past an
  exit waited for the piece to be recycled, 40 m late. Now only pieces ahead count toward the
  look-ahead (`pilot-mirror` asks for at least 6 laid ahead), and the call is made 6 m past the exit.
  The shifter in the house also skips hazards on track already passed, which the mirror now shows.
- Comparing two laps' frames by pixels couldn't gate this: the screenshot lands a piece apart from run
  to run, so the noise (3 to 12) swamped the anomaly. The check counts the wrong parts inside each
  camera's view in the game instead, and prints the frame difference only.

## Unverified

- The Unity suites, which need the licence. `LapRuleTests` run under .NET; the generator's
  PlayMode tests have not run with a behind view or a 40 m `recycleBehind`.
- Whether any of this reads at running speed, with a hazard ahead and a hand on the mirror key. The
  captures are still frames; the open question in docs/DIRECTION.md stands until a playtest.
- The door and the notice carry no copy, and are stand-ins from primitives.
- Allocation: the per-piece pass in the player does one cheap call in a release build
  (`Pilot.Passed` returns at once), and the door and notice parts are built as the piece is laid,
  not as it is passed; `AllocationTests` have not run.
- A behind anomaly appears about 5 m behind the player as they pass, so a player already holding
  the mirror sees the change happen rather than having to notice it. A first draw of the door's
  glowing material may also compile a shader variant on WebGL. Both are playtest questions.
- The run-past call timing and the look-ahead are covered by the browser runs only; their PlayMode
  tests haven't run.
