# Acceptance: max/hud-polish

The HUD labelled like a building's panel, and the place card readable over the ceiling lights.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The HUD's readings carry captions | a daily capture: SPEED 16.9 M/S, DISTANCE 79.0 M, SCORE 131, ×2.78, each caption small and muted over its value | pass | verified (browser capture) |
| 2 | The story keeps no HUD | the captions hide with the readings when the HUD is off | pass | by reading |
| 3 | The place card sits on a dark plate that fades with it | a capture 1.2 s into the story; the plate is a child of the card's fading group | pass | verified (browser capture) |
| 4 | The build still runs and fits | `scripts/check-web.sh --build`: thirteen runs; 11 MB of 25 MB | pass | verified |
