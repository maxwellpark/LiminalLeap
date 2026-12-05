# Backlog

The queue for GOAL.md. Ready is worked top down; each item names the Done when line it moves.

## Ready

Story and USP work, specified 2026-12-05 on the owner's word ("1 2 and 3"), top down. Each moves the
Outcome in GOAL.md (the only warning is in your mirror, and the exit rule decides) rather than a Done
when line; none needs the licence, and each is checked in a browser build plus pure tests under .NET.
Why these: the four anomalies are all visible ahead, so the exit rule and the mirror run as two games
side by side; the story's cold notices are flavour with nothing behind them; and sound is a missing
second read (DIRECTION.md, USPs 5 and 6).

1. **Anomalies only the mirror shows.** Some anomalies change after you pass them, so you only see
   them by looking back, which costs the view ahead.
   1. *The pure rule.* `LapRule` draws a view for each stretch anomaly (ahead or behind) beside its
      kind, from the same seed, with a place's share of behind views on `Place` (office 0.34,
      school 0.5, house 0.67: the mirror matters more as the story goes on). `WrongCount` stays
      ahead, since it is painted at the lap's start.
      - Check, test first, under .NET: the view is stable per seed and lap, an anomaly-free lap has
        none, the shares hold over many seeds, and `LapRule`'s existing tests still pass.
      - Touches: `LapRule`, `Places`, `LapRuleTests`.
   2. *The generator.* A behind anomaly's `MakeWrong` is applied when the player passes the piece
      (the signal the map's marker already reads), not when it is laid, so the view ahead never shows
      it. The lap's layout hash is taken at laying, so fixed laps still match. A recycled piece is
      made right again.
      - Check: in a development build `data-anomaly` carries `<kind>:<ahead|behind>` for the lap.
        New pilot run `pilot-mirror` (`?pilot&fixedlaps&lookback`): the pilot holds the mirror up
        for the stretch's trailing three pieces. A capture of the view ahead at the stretch's start
        is within noise of the same capture on a clean lap, and the mirror capture at its end
        differs from the clean lap's by more than a threshold measured once and written into
        `web-run.js`. Pilot's earlier runs, `data-lap-layouts` and the wrong-call run are unchanged.
      - Touches: `ProceduralTrackGenerator`, `TrackScenery`, `Pilot.cs`, `PageReady`,
        `scripts/web-run.js`, `docs/acceptance/`.
   3. *Two new authored anomalies, behind only.* A door standing in a wall that was bare when you ran
      past it, and a notice taped to the wall that wasn't there (copy in the building's voice).
      Stand-ins from primitives, like the props.
      - Check: pure tests for the kinds and views; `pilot-mirror` runs over each new kind through a
        pilot address that forces one (`?anomaly=<kind>`, development only), and the mirror capture
        differs as above.
      - Touches: `LapRule`, `TrackScenery`, the capture's thresholds.
   - Default for the set: [needs-review] 8 kinds (the four, three of them with a behind view, and the
     two new ones).
2. **The building keeps a visitor log (story).** Each visit is numbered, each ending files a one-line
   incident note, and the notices change voice place by place.
   1. *Why you died, and the log's data.* `KillPlayer` takes a cause (a hazard, the floor's edge, the
      pursuer: its two call sites tell them apart), carried in the run-ended event. A pure `VisitLog` keeps the visit count in the save (a
      save version up, old saves read as 0 visits) and `IncidentNote.For(cause, metres, place)`
      writes the line: "STRUCK AT 214 M", "LOST FOOTING AT 214 M", "REACHED AT 214 M"
      (never "died" or "killed": DIRECTION.md keeps the story quiet).
      - Check, test first, under .NET: numbering from 412 (so you are visitor 0412, as if 411 came
        before), a round trip through the save, one line per cause, metres rounded, no line over
        the summary's width.
      - Touches: `PlayerTrackMovement`, `Events`, `SaveData`, a new `VisitLog` and `IncidentNote`.
   2. *Show it.* The story's run summary shows "VISITOR 0412  VISIT 3" and the incident line, and
      each place has its own heading in the building's voice (office "VISIT ENDED", school "MARKED
      ABSENT", house "YOU LEFT THE LIGHT ON"), on `Place`. The daily and free runs are unchanged.
      - Check: new release-suite run `visit-note`: start the story, touch nothing, and the summary's
        text carries a visitor line and an incident line; re-enter with Space and `data-visit`
        counts up; after a reload it carries on from the save. `data-visit` is new.
      - Touches: `RunSummary`, `Places`, `PageReady`, `web-run.js`.
   3. *The log as the ending.* The house's leave summary lists the visits as the building filed
      them, and ends on a line that says the one behind you was an earlier visit, in the same cold
      voice. It adds nothing to the share line, which keeps its format.
      - Check: `pilot-story` ends on the house's summary carrying the log; a pure test that the
        listing caps at a few lines for a long history ("AND 11 MORE").
      - Touches: `RunSummary`, `VisitLog`, `pilot-story`.
   - The notices' copy is the owner's to approve (Blocked on owner), so the strings stay in one
     place, `Places`, and the checks read them from there.
3. **Late footsteps as a second mirror.** The pursuer leans into its attack lane, and that lean is
   what the mirror shows, so a pan from its position would give the lane away and make the mirror
   redundant. So the sound is the late read: the early cue stays centred, and the later ones pan to
   the lane, leaving less time to switch.
   1. *The pure pan.* `AttackPan.For(phase, lane)` gives centred for the warning, and left, centre
      or right (full width, +-0.9) for the charge and imminent cues; a mono option reads as centre.
      - Check, test first, under .NET: the warning is 0 in every lane, the later cues' sign
        follows the lane, centre is 0, and the width is the same for every phase after the warning.
      - Touches: a new `AttackPan`, tests.
   2. *Wire it.* `AudioManager` plays the attack cues through a source whose `panStereo` comes from
      `AttackPan`, and records the last cue's phase and pan in `data-pan` (`<phase>:<lane>:<pan>`).
      - Check: the pilot's run to its first exit (nothing kills it, so attacks fire and pass) reads
        a `data-pan` with a later phase whose pan sign matches its lane, and the warning's is
        0; a muted page keeps the mark. New pilot assertion in `pilot-office`.
      - Touches: `AudioManager`, `Pursuer` (the cue sites), `PageReady`, `web-run.js`.
   - Default: [needs-review] the early cue is the only centred one, and the pan is full width.
     Whether it still leaks too much is a playtest question; the knob is `AttackPan`.

Needing the owner or the licence:

- The hidden door and second way out, once its content is designed (owner).
- The Unity suites, once the licence is set up.

Art pass, the office first (decided 2026-11-25), each its own PR:

1. The office's 3 to 5 props, generated and committed by following `docs/ART.md`. On the
   owner's machine, since image-to-3D needs a GPU. Its textures are done, as are the school's
   and the house's.
2. The props as map landmarks, once the map is marked during runs (done; they mark as landmarks now).

## Blocked on owner

- The visitor log's copy (Ready 2): the place headings ("VISIT ENDED", "MARKED ABSENT", "YOU LEFT THE
  LIGHT ON"), the incident lines, the starting visitor number (0412) and the house's closing line
  about the one behind you. Written as defaults so the build isn't held up, all in `Places` and
  `IncidentNote`; the writing is yours to change.
- Unity licence on a cloud machine: the automation Unity ID, the LiminalLeap 1Password vault
  and service account, `OP_SERVICE_ACCOUNT_TOKEN` in the environment, and the 1Password
  sign-in address (docs/SETUP.md). Blocks every Unity suite, so "Every Unity suite passes" and
  "Each story place can be got out of".
- Shared tools: switch `publish-itch.sh` and `deploy-itch.sh` to shipwright's `itch-push`, and
  choose (a) extend unity-packages' `unity-verify` for Linux or (b) a recorded exception for
  `check.sh`'s test runner. `publish-itch.sh` likely misses butler's login on macOS meanwhile.
- The itch page (#74), its account steps and the first push. Blocks "A WebGL build is on itch".
- Outside players for a story place. Blocks "At least 5 people outside the project".
- `scripts/deploy-itch.sh` pushes to whatever the itch page is, public or not; shipwright's
  `itch-push` refuses a public page unless asked. Part of the shared tools choice above, and the
  page must stay restricted until it's made.
- Commits made in cloud sessions before max-kit 0.29 have `Claude <noreply@anthropic.com>` as
  committer, so GitHub shows "Max, Claude" on them; many are on master. Removing that is a
  master rewrite (max-kit's authorship-cleanup skill, at home), which needs the owner's yes.
- Cloud commits since 0.29 are authored and committed as Max, unsigned, and #133 to #151 were
  merged unsigned on the owner's word (2026-12-01); re-sign them at home (authorship-cleanup's
  "Re-sign cloud commits at home").
- The platform adds a "Generated by Claude Code" footer to every PR body it saves, and saving
  the body again puts it back, so the merged PRs carry it; edit them at home if it matters.
- A blocked-terms file for this repo: max-kit's shared hooks refuse pushes without one, so each
  push from here so far has been made with the hooks taken off, on an explicit ask.

- A story death says nothing about why (the summary is silent, the hint toast shows once a
  session), but DIRECTION.md keeps the story quiet. Say what killed you, or keep it quiet?

- Unity's splash screen: its logo is 2.7 MB, about a quarter of the uncompressed build, and
  delays every boot; Unity 6 lets a Personal licence turn it off. Off, or keep it?
- How itch serves `.gz` files: with a gzip header the wasm compiles while it downloads; the
  build's decompression fallback unzips it in script instead. Worth one measured push.

- The daily turns over at UTC midnight, which is a US player's afternoon, and their share line
  then shows tomorrow's date. UTC for everyone (one daily worldwide), or local midnight?

## Ideas

- Small itch embeds: the UI scales to width from 1920, so at 640 x 400 captions are about 8 px.
  Only matters if the page is ever smaller than the planned 960 x 600.
- An attack at a fork's wall makes the player switch doorways before the wall: hard, not unfair,
  as with any middle-lane hazard. A playtest question if it reads as a cheap death.

- The pursuer's lane scan from live hazards instead of physics queries each frame: cheaper, but
  it changes a safety path only the PlayMode suites can check, so it waits for the licence.

- A place's best counts only the last lap's score, since each lap resets it. Hidden in the
  story today; matters if place bests are ever shown.
- Vertical and split pursuer attacks (#67), an attack director (#68), distorted telegraphs
  (#69), attacks per place (#70).
- Statics out of the run state (#22), the new Input System (#7).

## Done

- 2026-12-04: a pilot run makes a wrong call in the office and still gets out, so the wrong-call
  path is checked in a browser too (`max/wrong-call`).
- 2026-12-01: #144 to #151 reviewed and merged in order (master 3a5341c): the map's marks, line
  and forks, the fixed corridor on for players, its signs and the reload check. Review fixes on
  the way: the arrival card drew a story map over a daily, a one-line `if` without braces, and
  `--pilot --only=<non-pilot run>` passed without running anything.
- 2026-12-01: the title reports the saved map marks, and a pilot run sees a reload keep them
  (`max/map-reload`).
- 2026-12-01: a fixed corridor's signs are rolled by position, so every lap's signs match, a
  detour or not, and the lap layout check counts them (`max/fixed-signs`).
- 2026-12-01: the fixed corridor is on for players; the pilot checks every story place's laps
  are laid alike (`max/fixed-laps-on`).
- 2026-11-30: with the fixed corridor on, each lap of a story place has a fork past every anomaly;
  its looping door replays the stretch before it without counting (`max/detour-forks`).
- 2026-11-30: a place's summary and its card on arrival draw what runs there have marked of its
  plan, one cell per piece (`max/map-line`).
- 2026-11-30: running a fixed corridor's lap marks the place's map: its floor, landmarks and the
  anomalies run through (`max/map-marks`).
- 2026-11-30: the test pilot plays the whole story in a browser: out of the office, the school
  and the house, every call right, no death, each place's line copied (`max/pilot-story`).
- 2026-11-30, merged: the cloud authorship note (#133); calls told
  apart without colour and the end of the story said (#134); a build stamp and a publish gate
  for a clean release of HEAD, with ITCH.md's controls fixed (#135); readable title lines,
  toasts out of the ceiling lights and the HUD's best from the first frame (#136).
- 2026-11-30, merged: a test pilot in development builds (`scripts/check-pilot.sh`), so a
  browser check plays the story's laps and gets out of the office without a licence (#138). It
  makes the Map slices checkable in a browser.
- 2026-11-30, merged: map slice 1, a place's laps as one fixed corridor behind a flag, off
  (#139); the UI theme pass the owner chose, a wayfinding face and building-notice copy (#140),
  painted floor-sign boxes (#141), film grain (#142), and a labelled HUD with a plated place
  card (#143).
- 2026-11-26: the save and the daily: an unreadable save is kept aside, not written over; a save
  from a newer version isn't downgraded or written; reading a day's record no longer creates one,
  and only the latest 60 days are kept; the daily's key and seed come from one reading of the
  clock (`max/save-robust`).
- 2026-11-26: F and M work on the title, so the flashing can be turned down before any run, as the
  title says; they no longer start the story (`max/title-options`).
- 2026-11-26: the save is checked to survive a reload in a browser: the title marks today's daily
  runs, and `web-run.js`'s `save-reload` run plays a daily and reloads (`max/save-reload`).
- 2026-11-26: the share copy is checked inside a frame that grants no clipboard permission, where
  the textarea fallback does it (`max/frame-copy`).
- 2026-11-26: the daily's Copy button is checked in a browser: the page marks its target and the
  copy, and `web-run.js`'s `daily-copy` run reads the clipboard back (`max/daily-copy`).
- 2026-11-26: the pursuer's lane scan grows its overlap buffer when a query fills it, so a crowded
  stretch can't drop a hazard and leave a blocked lane looking open (`max/pursuer-overlaps`).
- 2026-11-26: the title sting plays once the browser's audio runs (the first click), and the
  start sound waits up to 0.6 s for the audio the starting key wakes (`max/title-audio`).
- 2026-11-26: the web build generates one scene, the one the title loads; the attack prompt takes
  its key from Controls. Onboarding's proximity hint stays: it's the hint for runs with pursuer
  attacks off, a supported flag (`max/one-scene`).
- 2026-11-26: the canvas renders at no more than 1.5 times its CSS size on a high-DPI screen
  (`max/pixel-ratio`).
- 2026-11-26: `web-run.js` plays the game as itch embeds it: a cross-origin iframe behind a
  launch button, Space with no focus call of its own, and the page mustn't scroll (`max/itch-frame`).
- 2026-11-26: the tab and loading screen say "Liminal Leap"; a failed load, or a browser
  without WebGL 2, shows a plain sentence in place of the loading screen (`max/load-screen`).
- 2026-11-26: a clean lap paints the target under the rules ("2 RIGHT IN A ROW    GET OUT")
  (`max/goal-line`).
- 2026-11-26: the page marks the title, each run and each lap apart (`data-run="title"`,
  `data-runs`, `data-laps`); stale lines in DIRECTION.md fixed (`max/page-marks`).
- 2026-11-26: a click on the title only focuses the game; `web-run.js` checks it with a
  `title-click` run (`max/title-click`).
- 2026-11-26: the title names every run key (hold R, SHIFT or Q) and warns the lights flicker,
  with P then F to turn it down; right Shift looks back too (`max/title-controls`).
- 2026-11-26: footstep pace rises from a jog at the start speed to a sprint at full speed
  (`max/footstep-pace`).
- 2026-11-26: the floor ahead reads at speed in every place (the speed vignette clears below the
  centre); the story's office is no darker than its daily over time (`max/place-lighting`).
- 2026-11-26: footsteps on the running bob's low points, pitched and sized by the floor,
  capped at a sprint's cadence (`max/footsteps`).
- 2026-11-26: stand-in props, four per place, built from primitives by
  `Assets/Scripts/Editor/PropPrefabs.cs` into `Resources/Art/Places/*/Props` (`max/stand-in-props`).
- 2026-11-26: the playtest kit, `docs/PLAYTEST.md`: what to send, what to watch for, the
  questions afterwards, and what counts for GOAL's line: a place's pasted share line
  (`max/playtest-kit`).
- 2026-11-26: the itch page kit, `docs/ITCH.md`: settings, tags, description, controls checked
  against the code, and what the owner answers; `scripts/store-images.sh` makes the cover and
  screenshots from a build (`max/itch-kit`).
- 2026-11-26: browser checks: `scripts/check-web.sh` boots the build with shipwright's
  `web-check`, then starts the story and each place's daily and checks the page reports the run
  it asked for (`data-run`, `data-place`) with no console error (`max/web-checks`).
- 2026-11-25: the school's and the house's textures, and linoleum and boards everywhere, made
  the office's way (`max/school-house-textures`).
- 2026-11-25: walls, ceiling and side floor reach 1.1 m past a turning piece's end, across
  the wedge a 7 degree turn opens at the walls (`max/wall-turns`).
- 2026-11-25: the office's carpet, wall and ceiling textures, generated on a CPU with Stable
  Diffusion 1.5 (sources in `Assets/Art/Sources.md`) and finished by
  `tools/art/tiles.py`. Textures repeat every 2 m, and a place with walls gets floor out to
  them (`max/office-textures`).
- 2026-11-25: the art pass's groundwork (`max/art-pass`): `docs/ART.md`; generated floors,
  walls, a ceiling and props load by path and fall back to the procedural look; the web build
  fails past 25 MB. Checked in a browser with placeholder art in the office, then removed.
- 2026-11-25: the GitHub workflows are gone, since Actions is off and they never ran; #92's
  deploy workflow closed unmerged, as `scripts/deploy-itch.sh` deploys from a machine. The web
  build now generates its scenes first, which it needed: `scripts/build-web.sh` built a 10 MB
  WebGL build here (`max/no-actions`).
- 2026-11-25: the map's record (`PlaceMap`), one per place in the save, which moves to v5. The
  save code and its tests now run outside Unity too (`max/place-maps`).
- 2026-11-25: the looping door's tell: on the fork piece, the pillars on the looping side stand
  as they did where that door's replay begins (`max/door-tell`). Its LoopTests check is written
  but not run.
- 2026-11-25: `build-mac.sh` takes Unity's path from `scripts/unity-path.sh` and refuses only
  while this project is open, as the web build does. Not run: it needs a Mac.
- 2026-11-25: `SpawnNext` split into choosing, taking, readying, placing and remembering a
  piece (complexity 31 down to 8 at most), as a pure refactor checked by review rather than the
  Unity suites, which still can't run here.
- 2026-11-25: #95 and #96 merged, after a review that fixed an exit shifting the replayed
  distances, the fork wall taking its piece's floor, and the floors being baked as assets.
- 2026-11-25: surfaces (#56): linoleum, carpet, wet tile and floorboards, each with its own
  look, grip, bob and landing sound. Arcade runs change floor every 8 to 14 pieces from the
  run's seed; each story place keeps one (`max/surfaces`). FloorTests and the LoopTests floor
  check are written but not run.
- 2026-11-25: the distance that lies (#54): through a looping door the HUD's distance drops
  back to what it read at the start of the replayed stretch and stays that far behind; the score,
  summary and share line keep the true distance (`max/distance-that-lies`). Its LoopTests are
  written but not run.
- 2026-11-25: the acceptance projects are tracked; Unity's `*.csproj` rule had kept them out, so
  `scripts/acceptance.sh` failed from a fresh clone.
- 2026-11-25: #94 merged, with #91 under it.
- 2026-11-24: audit pass (first-session player, robustness, hot paths, tests). Landed in
  ba64c0a: laps kept their length through breaths, laps start afresh each run, story laps out
  of the arcade ghost, the floor count held still, a lap test's missing frame. Not landed: a
  place's best only sees its last lap's score, which the story never shows (Ideas).
- 2026-11-24: the page marks itself ready (`data-ready="1"`) once the title is up, for
  `web-check --ready-marker` on a WebGL build.
- 2026-11-24: forks in the arcade track, one door laying the track already run again (db92197).
  Its PlayMode tests (LoopTests) are written but not run, so the goal line stays open.
- 2026-11-24: the loop rule and a memory of the track already laid (a6b748e).
- 2026-11-24: anomalies on the exit rule, the share line with its button and story card, the
  daily taking a place's look only (#93).
