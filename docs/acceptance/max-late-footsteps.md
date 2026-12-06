# Acceptance: max/late-footsteps

The pursuer's attack cues lean into the lane it attacks, late. The early warning stays centred,
since the lane isn't chosen yet and the mirror is the early read; the charge and imminent cues pan
to the lane, so sound is the late read and leaves less time to switch.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The warning is centred in every lane | `AttackPanTests.TheWarningIsCentredInEveryLane` | 210 pass | verified (.NET) |
| 2 | The charge and imminent cues take the lane's sign, centre is 0, left and right mirror | `TheLaterCuesLeanIntoTheLane`, `LeftAndRightAreMirrorImages` | pass | verified (.NET) |
| 3 | The width is the same for every cue after the warning, inside the stereo field | `TheWidthIsTheSameForEveryCueAfterTheWarning`, `ThePanStaysInsideTheStereoField` | pass | verified (.NET) |
| 4 | Nothing else pans (fire, resolve, cooldown, idle) | `NothingOutsideTheCuesPans` | pass | verified (.NET) |
| 5 | In the game the cues carry those pans, and a side lane is reached | `pilot-office`: one run read `Warning:Centre:0.0 Telegraph:Left:-0.9 Locked:Left:-0.9 Warning:Left:0.0 Warning:Centre:0.0 Warning:Centre:0.0 Telegraph:Right:0.9 Locked:Right:0.9` | pass | verified (browser, development build) |
| 6 | Nothing else in the story run changed | all six story runs, five mirror runs and five ahead runs pass | pass | verified (browser) |
| 7 | The release build still runs | the release build (11 MB) passes all fifteen browser runs on this tree | pass | verified (browser) |

## Unverified

- Whether it can be heard: the browser runs are muted, and `data-pan` marks the cue before the
  source plays it, so the mark proves what was asked of the source, not what a player hears.
- Whether the pan leaks too much, or sounds like the pursuer rather than the attack: a playtest.
- `panStereo` is per source, so a cue still sounding when the next starts takes the later one's pan;
  the cues are at least half a second apart (the telegraph lasts 0.9 s, the lock 0.5 s), and the procedural warning clip runs 1.1 s against a 1.0 s phase, so its last 0.1 s (a decayed sub-bass tail) takes the next cue's pan. An authored library's clips weren't checked.
- A mono output reads every cue as centre, by the engine, not by a setting here.
- The Unity suites, which need the licence.
