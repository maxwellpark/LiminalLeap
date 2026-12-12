# Acceptance: max/seams

A shadow up each wall's foot, and waxed floors that reflect one baked strip of ceiling light.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The seam is darkest at the corner, fades to nothing, is the same every time, and is nothing at strength 0 | `SeamTests` (6) | pass | verified (.NET) |
| 2 | A floor's reflection is a plain grey at strength 0, carries a wedge of light on the end faces narrowing to the horizon, and keeps the floor's own face dark | `SheenTests`: `NoSheenLeavesEveryFaceAPlainGrey`, `TheEndFacesCarryAWedgeOfLightThatNarrowsToTheHorizon`, `TheWedgeIsTheSameAboveAndBelowTheHorizon`, `TheFloorsOwnFaceStaysDark`, `TheSideFacesStayPlain` | 247 pass in all | verified (.NET) |
| 3 | Floors shine in the order carpet, boards, linoleum, tile, each in range | `FloorsShineInTheOrderTheyAreWaxed` | pass | verified (.NET) |
| 4 | Every story and daily run lays at least six wall-foot shadows | `story`, `daily-office`, `daily-school`, `daily-house`: `data-seams` at least 6 | pass | verified (browser) |
| 5 | The floors reflect the baked ceiling, not the default sky | the same runs: `data-sheen` is `custom`. This reads back what was set, so it proves the cubemap was installed, not how it looks | pass | verified (browser), look unverified |
| 6 | The release build stays under its budget and every earlier run passes | release build 11 MB of 25 MB with all 18 runs passing (`post` for each place included), and all 21 pilot runs on the development build | pass | verified (browser) |
| 7 | The shadow reads as a contact shadow | `Build/captures/daily-<place>-run.png`: the wall's foot darkens into the floor where it was a bright line | looked at by eye | verified by eye (software render) |

## Found on the way (and by review)

- The item asked for the seam to be baked into the procedural textures. The walls tile a 2 m texture, so
  that puts a dark band every 2 m up the wall; the seam is a strip along each wall's foot.
- The first sheen put the strip of light on the ceiling face of the cubemap. A floor pixel in view
  reflects the end faces at 5 to 30 degrees, where that face is never sampled; the strip is now a wedge on
  the end faces, the same above and below the horizon so no face orientation matters.
- The cubemap had no mips, so a rougher floor would not blur it; it has them now. The tile floor's
  fallback material never took its smoothness; it does now. A destroyed seam material came back null
  for good; it is looked for again.

## Unverified

- The Unity suites (licence), a look on a GPU and frame time (two quads a piece, one cubemap).
- Whether the floor streak shows at all. In a software render it is faint (see `daily-office-run.png`),
  and the cubemap is world-aligned, so on a turn the strip runs along world Z, not the corridor.
- The strengths: seam 0.6 over 1.6 m, smoothness per floor, the wedge's brightness. All are numbers in
  `Seam`, `SeamMaterial` and `Sheen`; the floors read a little darker with the sheen on.
