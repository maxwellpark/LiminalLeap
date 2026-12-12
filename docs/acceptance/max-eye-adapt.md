# Acceptance: max/eye-adapt

In the dark of the light front the picture brightens over a few seconds, as if your eyes had adjusted, and settles back quickly in the light.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The exposure stays inside 1 to 1.6, rises toward a target that grows with darkness, rises slower than it falls, holds still at darkness 0, and under reduced flashing reaches less and moves slower; NaN and a zero or negative step are harmless | `EyeAdaptationTests` (6) | 275 pass in all | verified (.NET) |
| 2 | The picture is brightened by the exposure through the post pass | `PostPassEffect` sets `_Exposure`, `PostPass.shader`'s `Grade` multiplies by it; the `pilot-dark` capture shows floor and walls readable after 25 s in the dark | by reading and capture | verified (browser, development build) |
| 3 | The eyes adapt over time in the dark | `pilot-dark`: a school daily at `?pilot&dark` (front stalled); `data-exposure` read 1.48 at 3 s and 1.6 at 25 s, and the run fails unless the late value is above 1.2 and above the early one | pass | verified (browser, development build) |
| 4 | Nothing is brightened where there is no dark | `pilot-lights` fails if `data-exposure` is above 1.05 in any place | pass | verified (browser, development build) |
| 5 | The release build is unchanged for players apart from the grade's exposure, and every earlier run passes | the release runs and the pilot runs on the final tree (see the PR) | pass | verified (browser) |

## Found on the way

- The first `pilot-dark` read 1 everywhere. The daily keeps the arcade's flags, so it has no light front at all; only the story's school does. The `&dark` address now turns the feature on by override (`Pilot.cs`) as well as stalling the front.
- `pilot-lights` alone could not show the rise: the front moves at 14 m/s and the pilot rarely outruns it, so the dark never arrives. Hence the separate stalled run.

## Unverified

- The Unity suites (licence).
- How it looks on a GPU and a real screen: whether 1.6 times reads as eyes adjusting or as the dark simply turning grey, and whether the 0.35 a second rise is slow enough not to read as a fade. Both numbers are the owner's to tune (`EyeAdaptation`).
- The pilot's front is stalled, so a real player outrunning the 14 m/s front gets a gentler dark than the run checks.
