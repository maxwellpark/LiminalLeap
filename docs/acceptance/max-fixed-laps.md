# Acceptance: max/fixed-laps

Map slice 1: a place's laps are one fixed corridor, behind a flag that's off.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | With the flag on, every lap of the office is laid the same, after a reset or rolling on | `scripts/check-pilot.sh --build`, run `pilot-fixed` (`?pilot&fixedlaps`): three laps laid, each hashed from its pieces' prefabs and ordinals, all `2156660323` | pass | verified (browser, development build) |
| 2 | The check catches laps laid differently | before the flag existed: "only 0 lap laid"; with the signs on the pieces' rng, the third lap (after a reset) differed: "the laps were laid differently" | fail as expected | verified (browser) |
| 3 | Every run is the same corridor too | the corridor's seed is an FNV hash of the place's id, not the run's seed | pass | by reading |
| 4 | Off, nothing changes | arcade and daily runs keep their rng, signs and ordinals; every release run passes | pass | verified (browser), by reading |
| 5 | The pilot still gets out of the office | `pilot-office`: out after 3 laps, 3 right | pass | verified (browser) |

## Unverified

- Two runs compared with each other in a browser; only laps within one run are.
- The school and the house: same code, longer laps.
- How it plays: the flag is off until a playtest says the fixed corridor is better.
