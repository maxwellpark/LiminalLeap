# Acceptance: max/map-line

Map slice 4: a place's summary and its card on arrival draw what runs there have marked of its
plan, as one line: a cell per piece, `▲` a landmark, `×` an anomaly run through, `■` the exit.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The line has a cell per piece and the exit; an anomaly beats a landmark at one position; marks past the lap and the floor draw nothing | `MapLineTests` (5) | pass | verified (.NET) |
| 2 | Nothing is drawn until a run has marked a landmark or an anomaly; a drawn line is the map in even cells | `MapLineTests.NothingIsShownUntilARunMarksSomething`, `AShownLineIsTheMapInEvenCells` | pass | verified (.NET) |
| 3 | Looking at a place's map doesn't add one to the save | `SaveDataTests.LookingAtAMapDoesNotMakeOne` | pass | verified (.NET) |
| 4 | The summary draws the plan in the row a place leaves empty | `Build/captures-pilot/pilot-plan-summary.png`: "YOU HAVE LEFT THE OFFICE" over the office's line, landmarks and exit; the page marks `data-plan="summary"` | pass | verified (browser capture) |
| 5 | The card on arrival draws it under the arrival line, and its plate grows to hold it | `Build/captures-pilot/pilot-plan-card.png`, after holding R in the office: "OFFICE AFTER HOURS", "Everyone went home hours ago.", the line, all on the plate; `data-plan="card"` | pass | verified (browser capture) |
| 6 | A first visit shows no line, so nothing changes for players while the fixed corridor is off | `MapLine.Shown` is empty for a missing or unmarked map; only fixed laps mark | pass | by reading, and (2) |
| 7 | Nothing else changed | `pilot-office`, `pilot-story` and `pilot-fixed` pass on this branch's development build; 159 .NET tests pass | pass | verified |

`web-run.js --pilot` now takes `--only=<pilot run>`, so one pilot run can be rerun against a build.

## Unverified

- The line at other screen sizes than 960×600: it is 31 to 51 cells of 0.62 em, inside the
  summary's 900 pixels and the card's 1400.
- Glyphs come from the fallback face (LiberationSans), which has them; the signage face has none.
