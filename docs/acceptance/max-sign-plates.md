# Acceptance: max/sign-plates

Floor signs as a building marks its floor lines: each in a painted box, fitted to its text.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Every floor sign has a box fitted to its text | captures 0.6 to 3.2 s into the story: SPACE / JUMP, E / EXIT, JUMP AHEAD and the lap's 0 each in a thin painted box | pass | verified (browser captures) |
| 2 | A box follows its sign's text and layer | `SignBox` refits when the text changes and copies the sign's layer, so a mirror-only sign's box is mirror-only too | pass | by reading |
| 3 | The floor's control lines match the title | STEER, JUMP, LOOK BEHIND, EXIT, START OVER | pass | by reading |
| 4 | The build still runs | `scripts/check-web.sh --build`: thirteen runs | pass | verified |

## Unverified

- A lying sign's box in the mirror; the check doesn't raise the mirror.
