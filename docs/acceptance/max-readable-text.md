# Acceptance: max/readable-text

From an audit: the title's small lines, the toasts and the HUD's best were hard to read or wrong.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The title's small lines reach 4.5:1 | WCAG contrast of the text against its row's background in `Build/captures/story-title.png` at 960 x 600: controls 1.89 to 4.99, the flashing line 1.95 to 4.79, the daily line 2.70 to 4.98, behind a dark band | pass | verified (browser capture) |
| 2 | Toasts read over the ceiling lights | the toast now has the house outline, at 0.45; a daily capture shows "Near miss x1.8" outlined where it crosses a light strip | pass | verified (browser capture), by eye |
| 3 | The HUD's best shows from the first frame, today's in a daily, as the summary | `BestLineTests` (nothing until a best, "TODAY 1,250" in a daily, "BEST 4,210" otherwise); `UIManager.RefreshBest` runs on Start and on each update | pass | verified (.NET); the HUD by reading |
| 4 | Every run still passes | `scripts/check-web.sh --build`: thirteen runs | pass | verified |

`scripts/acceptance.sh`: 144 tests pass.

## Unverified

- Small itch embeds (640 x 400): the UI scales to width from 1920, so captions fall to about
  8 px there. The page plan asks for 960 x 600 (docs/ITCH.md); smaller would need a layout pass.
- The HUD's best on screen: a fresh browser has no best to show.
