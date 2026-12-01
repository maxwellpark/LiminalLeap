# Acceptance: max/pilot-story

The test pilot plays the whole story in a browser, a development build.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Every story place can be got out of, start to end | `web-run.js --pilot`, run `pilot-story`: the office in 3 laps, the school in 8, the house in 4, in 447 s | pass | verified (browser, development build) |
| 2 | Every call right, and no death on the way | each place's line ends "N right, 0 wrong"; `data-runs` is 1, 2, 3 at the three summaries, one run per place | pass | verified (browser) |
| 3 | Each place's share line is its own | copied from each summary: "Liminal Leap · the office", "· the school", "· the house" | pass | verified (browser) |
| 4 | The last place says the story is over, then hands back to the title | `Build/captures-pilot/pilot-story-3.png`: "LAST PLACE VISITED · THE STORY STARTS AGAIN IN THE OFFICE"; the page then marks `data-run="title"` | pass | verified (browser capture) |

## Unverified

- The Unity suites GOAL.md names for this line (`StoryTests`, `LapTests`): they need the licence.
- A player's run: the pilot can't die and always calls right, so this shows the places can be
  finished, not how hard they are.
