# Acceptance: max/notices

The wall notice carries words that know your visits.

| # | Claim | Evidence | Result | Status |
|---|---|---|---|---|
| 1 | The notice names the visits on file, says a fixed line for none, names the place, and caps a big count at 999+ | `NoticeTextTests`: `ItNamesTheVisitsTheBuildingHasFiled`, `WithNoVisitsTheBodyIsTheSameEverywhere`, `TheHeadingNamesThePlace`, `ABigCountReadsAsAFloorNotAnOverflow` | 261 pass in all | verified (.NET) |
| 2 | It never says how a visit ended | `ItNeverSaysHowAVisitEnded`, over every count and place | pass | verified (.NET) |
| 3 | It fits the sheet: at most five lines of 22 characters, for any count | `ItFitsTheSheetForAnyCount` (negative, zero, 1000, `int.MaxValue`) | pass | verified (.NET) |
| 4 | The wall notice shows the words and marks them | `pilot-mirror WallNotice`: `data-notice` read `NOTICE  THE OFFICE/NO VISITS ON FILE./PLEASE SIGN IN.` from a fresh save | pass | verified (browser, development build) |
| 5 | Every earlier run passes and the release build stays in budget | the 18 release runs and the 21 pilot runs on the final tree | see the PR | verified (browser) |

## Found on the way

- The notice is a cube scaled 0.06 by 1.6 by 2.2, so the text is a sibling of it (a child would take its
  scale), set a centimetre off its face, turned to face the corridor on each wall, and switched with it.
- Review found the mirror panel flips its picture, so words readable in the world read backwards in the
  mirror, and a notice can show ahead too. Each sheet now has a forward-only copy and a mirror-only copy
  pre-flipped on x, as the floor signs have. The browser can't tell the two apart from the string, so
  which way the words read is for a look up close.

## Unverified

- The Unity suites (licence), and whether the words can be read. At the distance the mirror sees a notice
  (`Build/captures-pilot/pilot-mirror-WallNotice-1-15.png`) it is a few pixels wide; the words, their size
  (auto-sized to fit 2 m) and the ink on the sheet need a look up close on a GPU.
- The copy: the heading, "PLEASE SIGN IN" and "THANK YOU FOR RETURNING" are defaults for the owner to change
  (`NoticeText`, listed under Blocked on owner).
