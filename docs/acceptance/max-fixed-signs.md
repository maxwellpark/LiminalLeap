# Acceptance: max/fixed-signs

In a fixed corridor the lying signs now come out the same every lap, a detour or not: a sign's
roll is the place's and the piece's position alone, and the lap's layout hash counts each sign
and its roll, so the browser checks that compare laps compare their signs too.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | A fixed roll is the place's and the position's alone, and spreads over its range | `SignTextTests` (2 new; the 7 older ones now run under .NET too) | pass | verified (.NET) |
| 2 | Every lap of each story place is laid alike, signs included | `pilot-office` (`3500522491` ×2), `pilot-fixed` (×3), `pilot-story` (each place) | pass | verified (browser, development build) |
| 3 | A detour doesn't change a later sign | `pilot-loop`: the looped lap and the clean one hash alike (`3500522491`) | pass | verified (browser) |
| 4 | The check can fail | A build rolling signs by the run's count instead: `pilot-office` failed, "4188608969 4188608969 1094385141". An earlier hash of the sign alone, without its roll, let the same mutant pass, as lies are rare; the roll is now counted | pass | verified (mutation) |
| 5 | Arcade runs draw the same rolls in the same order | `Announce` moved ahead of `LayLap`, which draws nothing; the release build at `7a482d7` passed all fourteen runs (the change since only adds the roll to the hash) | pass | verified (browser), by reading |

Reviewed by a second agent. Its two low findings don't hold: `MakeWrong` moves only lights and
pillars, which aren't hazards, so a sign's truth is unchanged; a lap's first six pieces are flat
lead-in, longer than the three-piece sign lead, so no lap paints a sign there that the first
lap couldn't.

## Unverified

- Sign rolls differ from before in a fixed corridor, so which signs lie in each place changed.
  Nobody has played either.
