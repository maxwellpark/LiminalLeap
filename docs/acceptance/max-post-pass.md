# Acceptance: max/post-pass

A colour grade and a half-resolution bloom per place, drawn by one shader on every camera: the office a
sickly green, the school cold blue, the house amber, with the emissive strips glowing. G turns it off.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Each place has its own grade, every value in its range, the house warmer than the school | `PlaceGradeTests`: `EachPlaceHasItsOwnGrade`, `EveryValueStaysInsideItsRange`, `TheHouseIsWarmerThanTheSchool`, `TheOfficeLeansGreen`, `NoPlaceGetsTheNeutralGradeAndTheNamedOnesDont` | pass | verified (.NET) |
| 2 | Reduced flashing holds the grain still; each place's grain is its own and fits the scale it is drawn on | `ReducedFlashingHoldsTheGrainStill`, `TheGrainDiffersByPlaceAndFitsTheScaleItIsDrawnOn` | 232 pass | verified (.NET) |
| 3 | G is a named key, distinct from the rest, and the title says so | `ControlsTests`: `TheTitleSaysHowToTurnTheColourGradeOff`, `EveryKeyIsDistinct` | pass | verified (.NET) |
| 4 | The grade is on by default and G turns it off on the title, kept after a reload | `title-options`: `data-post` is `on` with `data-grade` `none:` on a fresh title, `off` after G (with no run started) and after a reload | pass | verified (browser) |
| 5 | Each place is graded its own way | `post`: with the grade on `data-grade` names the place, and the frame leans further its way than the same place with G pressed (office green 8.2 against 2.9, school blue 25.1 against 17.0, house amber 34.1 against 19.1; at least 3 asked) | pass | verified (browser) |
| 6 | The release build stays under its budget and every earlier run passes | release build 11 MB of 25 MB; `check-web.sh` and `check-pilot.sh` on the final tree | 15 release runs plus `post` for each place, and 21 pilot runs, all pass; 11 MB of 25 MB | verified (browser) |
| 7 | The grade comes out in the capture as intended | `Build/captures/post-<place>-on.png` against `-off.png`: green office, blue school, amber house, a soft glow round the strips | looked at by eye | verified by eye (software render) |

## Found on the way (and by review)

- The first run of `post` failed for the school at a lean of -0.1 against 18.3: the frame was the visit's
  death card, not the corridor. The run now takes its frames at two and a half seconds.
- The screen's grain was baked at 0.06 and scaled by a clamp, so the office and the house, at 0.07 and
  0.08, drew no stronger than the school. It is baked at the grade's maximum and scaled down.
- A string was built every frame to compare with the last mark, a material was kept per camera for
  good, and grain animated for a reduced-flashing player until the pass had run once. All fixed.

## Unverified

- The Unity suites (licence), a look on a GPU, and the cost of two full-screen passes and a half-size
  blur per frame on a weak machine. Without a GPU the build only proves it compiles and draws.
- Whether the strengths are right. Tint, saturation, bloom and threshold are numbers in `PlaceGrade`;
  the office and school are not far from one another in the captures.
- The options line on the title is longer now (the grade joins the flashing and the sound). It fits one
  line in the 960 px capture; other window sizes are unchecked.
- HDR cameras (the player prefab's is HDR) would feed the bloom values above one; the shader clamps
  the prefilter at 2, which a GPU look should confirm.
