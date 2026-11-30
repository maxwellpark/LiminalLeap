# Acceptance: max/test-pilot

A test pilot in development builds, so a browser check can play the story's laps and leave a
place without a Unity licence.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The pilot plays the office to its end | `scripts/check-pilot.sh --build`: in 2 laps, both called right, it got out, with no death on the way (`data-runs` stayed 1) | pass | verified (browser, development build) |
| 2 | The place's share line is right | copied from the summary's button: "Liminal Leap · the office", 🟩🟩🚪, "out after 2 laps · 2 right, 0 wrong" | pass | verified (browser) |
| 3 | The summary reads as it should | `Build/captures-pilot/pilot-office.png`: OUT OF THE OFFICE, 2 laps, 2 right, 0 wrong | pass | verified (browser capture) |
| 4 | A release build ignores the address | `web-run.js`'s `pilot-off`: `?pilot` on the release build leaves no `data-pilot` mark | pass | verified (browser) |
| 5 | Every release run still passes | `scripts/check-web.sh --build`: fourteen runs | pass | verified |
| 6 | Dev builds can't be published by mistake | `build-web.sh --dev` now writes `Build/WebGL-dev`, never `Build/WebGL` | pass | by reading |

## Unverified

- The school and the house with the pilot: they take 3 and 4 right calls, and each wrong lap
  starts over, so a run can take several minutes; only the office is checked.
