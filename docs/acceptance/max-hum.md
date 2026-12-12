# Acceptance: max/hum

A mains hum that follows the light: it drops and sags in pitch in a dropout, thins in the dark and rises through a calm breath.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The hum's volume and pitch fall in a dropout, thin without silencing in the dark, rise in a calm breath, and stay in range for any input | `HumModelTests` (6) | 253 pass in all | verified (.NET) |
| 2 | The hum is a loop of whole cycles, silent between runs, and covered by mute and pause | read in review: 2 s at 44.1 kHz holds 190, 380 and 570 cycles of 100, 200 and 300 Hz; it follows `PlayerTrackMovement.Running` | by reading | verified by review, not heard |
| 3 | A dropout is heard in the hum | `pilot-office`: `data-hum` is `<vlow>:<vhigh>:<plow>:<phigh>:<dropouts>`; at least one dropout began, the low volume is under 0.6 of the high and the pitch dips by 0.05 or more. A pass read `0.02:0.3:0.89:1.04:5` | pass | verified (browser, development build) |
| 4 | The release build is unchanged for players and every earlier run passes | the 18 release runs and the 21 pilot runs on the final tree (`pilot-office` read `0.02:0.3:0.89:1.04:9`) | pass | verified (browser) |

## Found on the way (and by review)

- The first `data-hum` kept the range for the last lap only, and a lap can pass with no dropout (about one
  in twelve seconds), so `pilot-office` failed on a lap that had none. The range now spans every lap,
  and the page is told how many dropouts began.
- Even over the whole run the real rate left a run with none (`0.2:0.3`, volume never dipped). The test pilot now rolls dropouts five times as often (`MoodLighting`, only under `Pilot.On`, which only a development build with `?pilot` has).
- The mark's numbers are formatted in the invariant culture, like the cues.

## Unverified

- The Unity suites (licence), and how it sounds. The 0.3 ceiling, the 100 Hz mix and its level against the
  wind and the pursuer's cues are a listen for the owner, with speakers and then headphones.
- Whether a 0.12 s dropout reads as a dip in the hum at a real frame rate. The lerp (14 per second)
  reaches about 84 per cent of the way in one frame at 60 fps.
- Players get one dropout in about twelve seconds, never during a calm breath or under reduced flashing, so
  the hum is steady for long stretches.
