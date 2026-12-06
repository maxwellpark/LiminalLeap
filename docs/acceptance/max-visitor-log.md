# Acceptance: max/visitor-log

The building keeps a log of the story's visits. Each visit is numbered from visitor 0412, each end
files one line (what struck you, where you lost footing, what reached you, or that you left), a
story death stops on a card with it, and the house's ending lists the log and closes on the line
about the one behind you.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | One line per cause, metres rounded, never "died" or "killed", never wider than the summary | `VisitLogTests`: `EachCauseHasItsOwnLine`, `MetresAreRoundedNotCut`, `NoLineSaysDiedOrKilled`, `NoLineIsWiderThanTheSummary`, `ABadDistanceReadsAsZero` | 204 pass | verified (.NET) |
| 2 | Visits are counted and the latest twelve lines kept; an old save reads as no visits | `FilingAVisitCountsItAndKeepsItsLine`, `OnlyTheLatestLinesAreKept`, `AnOldSaveReadsAsNoVisits`, `FilingIntoASaveWithNoListMakesOne` | pass | verified (.NET) |
| 3 | A death files its cause and a way out files leaving | `AVisitThatEndsInDeathFilesItsCauseAndAWayOutFilesLeaving`; the call sites are read in `PlayerTrackMovement` | pass | verified (.NET), call sites by reading |
| 4 | Each place has its own heading in the building's voice | `PlacesTests.EveryPlaceHasItsOwnEndedHeading` | not run | Unity suite, unverified |
| 5 | A story visit ended untouched shows the card with the visitor, visit and a line; re-entering counts the next visit; a reload goes on from the save | release run `visit-note`: visit 1, visit 2, then 3 after a reload | pass | verified (browser) |
| 6 | The house's leave summary lists the log and ends on the earlier-visit line; the other places don't | `pilot-story`: `data-log` reads the three visits and the closing line, and is unset after the office and the school | pass | verified (browser, development build) |
| 7 | The listing caps at a few lines for a long history ("AND n MORE") | `ALongHistoryCapsAtAFewLinesAndSaysHowManyMore`, `ExactlyAsManyVisitsAsLinesSaysNothingMore`, `TheListingAndItsClosingFitTheSummary` | pass | verified (.NET) |
| 8 | The daily and free runs are unchanged, and the share lines keep their format | no change to `Show` beyond clearing the log row; `daily-copy`, `frame-copy` in the release suite | the release build (11 MB) passes all fifteen browser runs, `daily-copy` and `frame-copy` among them | verified (browser) |

## Captures

`Build/captures/visit-note-1.png` is the card on a first visit: "VISIT ENDED", "VISITOR 0412  VISIT 1",
"REACHED AT 152 M". `Build/captures-pilot/pilot-story-3.png` is the house's summary with the log's
three lines and the closing line under it. Looked at by eye: both fit and read.

## Unverified

- The Unity suites, which need the licence: the new `PlacesTests` and the existing PlayMode ones
  haven't run with a story death card that waits for Space.
- The PlayMode test `StoryTests.DyingInTheStoryFilesTheVisitThenGoesBackIn` replaces one that asserted
  a story death shows no card (a review found it would fail); it is typechecked, not run.
- The copy (headings, lines, 0412, the closing line) is a default the owner hasn't approved.
- Whether the card at a death reads and paces well in a play session: before this a story death
  fell straight through, now it waits. The blank line before the closing line was added after the
  last pilot run and was only typechecked.
- The log's row sits below the summary's stack, so a short window may crop it.
