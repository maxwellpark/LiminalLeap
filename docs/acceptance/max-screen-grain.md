# Acceptance: max/screen-grain

A faint film grain over the screen, like a security camera's feed.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The grain shows, faintly, over the world and under the HUD | a capture 1.5 s into the story: an even fizz over the corridor; the canvas sorts at 85, under the HUD (90) and menus | pass | verified (browser capture) |
| 2 | It moves at film's rate, not every frame, and holds still with reduced flashing | `ScreenGrain.Update`: 24 offsets a second, none while `PlayerOptions.ReducedFlashing` | pass | by reading |
| 3 | The build still runs and fits | `scripts/check-web.sh --build`: thirteen runs; 11 MB of 25 MB | pass | verified |

## Unverified

- How it reads on a real screen at full size, and on a phone-sized embed.
