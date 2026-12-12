# Acceptance: max/photo

K saves the frame as it is, with a caption under it, as a PNG.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The caption names the place (or the game), the visitor and the visits filed, caps a big count, and never says how a visit ended | `PhotoCaptionTests` (6) | 267 pass in all | verified (.NET) |
| 2 | The title names the key | `ControlsTests.TheTitleNamesEveryKeyARunUses` (`K  PHOTO`) | pass | verified (.NET) |
| 3 | K on the title downloads a PNG and starts nothing | `photo` run: a `.png` with the PNG signature, 960 by 672 for a 960 by 600 canvas, `data-runs` still unset | pass | verified (browser) |
| 4 | K in a run downloads the frame with its caption | `photo` run: the frame above the bar isn't flat, the bar has text, the caption reads `<PLACE>/VISITOR 0412  NO VISITS FILED` | pass | verified (browser) |
| 5 | The frame is the one on screen, HUD and grade included | `Build/captures/photo-run.png`, the downloaded file itself, looked at by eye | looked at | verified by eye (software render) |
| 6 | The daily's share line is unchanged and every earlier run passes | the 19 release runs and 21 pilot runs on the final tree | pass | verified (browser) |

## Found on the way

- A canvas can't be read back after the frame is drawn, so the game reads the screen at the end of its own
  frame, encodes the PNG and hands the bytes to the page, which draws the caption bar and downloads it.
- The title started the story on any key, so it now leaves K to the photo.

## Unverified

- The Unity suites (licence), a download in a real browser's own save flow, a phone (there is no K), and the
  release build's size with PNG encoding (the build is 12 MB of the 25 MB budget).
- A photo at a very large window (a 4K canvas is a 25 MB texture and a synchronous encode), a download from
  Safari or an itch frame without `allow-downloads` (the page marks `data-photo` once it has asked for the
  download, not once it has landed), and a title photo after a run and back, which keeps that run's place
  in its caption.
- The caption bar's look: a plain bar and a system font, not the signage face, which the page doesn't have.
