# Acceptance: max/signage-type

The UI and the world's signs in a wayfinding face, and the copy in the building's voice, as the
owner chose (DIRECTION.md, 2026-11-30).

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | Every UI line and floor sign is set in Barlow Condensed | `Typeface` feeds `RuntimeUi.CreateText` and `WorldSign.Floor`; the title, run and summary captures show the face | pass | verified (browser captures) |
| 2 | Glyphs the face lacks still render | its font assets fall back to TMP's default; the summary's squares show in `daily-copy.png` | pass | verified (browser capture) |
| 3 | The copy reads as building notices | title: PLEASE KEEP MOVING, NOTICE: THE LIGHTS FLICKER, PRESS ANY KEY TO ENTER, TODAY'S ROUTE; run: NEAR MISS ×1.8; summary: VISIT ENDED, LOST, TODAY'S RECORD, PRESS SPACE TO RE-ENTER; floor: IF ANYTHING IS WRONG / KEEP MOVING, 2 CORRECT IN A ROW / EXIT PERMITTED | pass | verified (captures), floor lines by reading |
| 4 | Tests follow the new wording | `ControlsTests`, `LapRuleTests`, `ShareLineTests`: 146 pass | pass | verified (.NET) |
| 5 | Share lines keep their format | `ShareLine.For` and `ForPlace` unchanged | pass | by reading |
| 6 | The build still runs and fits | `scripts/check-web.sh --build`: thirteen runs; 11 MB of 25 MB | pass | verified |

The font files are under the SIL Open Font License 1.1 (`Assets/Fonts/BarlowCondensed-OFL.txt`).

## Unverified

- The floor lines in a run at speed: the condensed face is narrower, so the longer lines should
  still fit the 8 m floor, but no capture shows a lap sign.
