# Acceptance: max/map-reload

A place's map is kept in the save: the title reports the saved map marks (`data-saved-marks`),
and a pilot run checks a reload keeps what a run marked.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Marks are counted across every place's map, and an old save without maps counts none | `SaveDataTests.MarksAreCountedAcrossEveryMap` | pass | verified (.NET) |
| 2 | A fresh browser's title reports no marks | `pilot-map-reload`: `data-saved-marks="0"` before the run | pass | verified (browser, development build) |
| 3 | Out of the office, a reload's title reads what the run marked | `pilot-map-reload`: "16 marks in the run, 16 in the save after a reload" | pass | verified (browser) |
| 4 | The save is written when the run ends, not when the summary is dismissed | `GameManager` saves on the run's end event; (3) reloads with the summary still up | pass | verified, by reading |
| 5 | Nothing else changed | every other pilot run passes on the same build | pass | verified |

A second agent's review expected (3) to fail, as a story run's progress is saved after the
summary; the run's own end event saves first, which is what holds the marks.

## Unverified

- A save from before maps existed, reloaded: covered by the .NET test's null maps, not a browser.
