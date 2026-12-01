# Acceptance: max/fixed-laps-on

The fixed corridor on for players, on the owner's word (2026-12-01): every lap of a story place
is laid the same, with its map marks, plan line and detour fork. The anomalies still vary.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | `FixedLaps` is on by default | `Features.DefaultFor` | pass | by reading |
| 2 | A story run that doesn't ask for it lays every lap of the office alike | `pilot-office` (`?pilot` only): four laps, layouts `256999570` ×4, out of the office | pass | verified (browser, development build) |
| 3 | So does every place in the story | `pilot-story`: each place's layouts, cleared as it starts, all alike; office, school and house all got out of, no death | pass | verified (browser) |
| 4 | The release build plays as before otherwise | `check-web.sh --build`, stamped `a5c4fbf` (clean): all fourteen runs pass | pass | verified (browser, release build) |
| 5 | Fork and loop checks still hold with it on | `pilot-fixed`, `pilot-loop` pass | pass | verified |

## Unverified

- How it plays: nobody outside the project has run a fixed corridor. DIRECTION.md records the
  decision and how to undo it.
- The Unity suites (`StoryTests`, `LapTests`) haven't run with it on; they need the licence.
