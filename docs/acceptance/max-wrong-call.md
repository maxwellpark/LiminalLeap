# Acceptance: max/wrong-call

A browser run for the wrong-call path: the pilot runs past the office's first exit, which is
clean, so the call is wrong, the lap starts again with the count lost, and the pilot then plays
on and gets out.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Running past a clean exit is a wrong call, and a wrong call starts the lap again with the count lost | `LapRuleTests.RunningPastACleanExitIsWrong`, `AWrongCallStartsAgainOnACleanLap` | pass | verified (.NET, already there) |
| 2 | In the browser, the pilot told to (`?pilot&wrongcall`) makes that call on its first lap, once | `pilot-wrong`: the copied strip opens with ⬛ and reads "out after 3 laps · 2 right, 1 wrong" | pass | verified (browser, development build) |
| 3 | The lap is started again, and the run survives | `pilot-wrong` needs `data-laps` of at least 1 and `data-runs` of 1, and got out of the office (laps 2 on this run) | pass | verified (browser) |
| 4 | The option exists only in development builds | `Pilot.TakesExit`'s branch and the query parsing sit under `DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR`; release `pilot-off` | pass | by reading, and (5) |
| 5 | Nothing else changed | all five other pilot runs pass on the same build (`pilot-office`, `pilot-fixed`, `pilot-loop`, `pilot-map-reload`, `pilot-story`); the release build (stamped 7f1c2fe, clean, 11 MB) passes all fourteen runs | pass | verified |

## Unverified

- A wrong call on a lap with an anomaly (taking the exit when something is wrong). That is the
  same rule from the other side and is only covered under .NET.
