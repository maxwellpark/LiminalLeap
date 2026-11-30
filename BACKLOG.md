# Backlog

The queue for GOAL.md. Ready is worked top down; each item names the Done when line it moves.

## Ready

Buildable now and checked in a browser build, top down (specified 2026-11-30). The test pilot
(`scripts/check-pilot.sh`) plays laps and leaves places in a development build, so the map's
slices are checkable without the licence.

1. **The pilot plays the whole story.** `pilot-story`: from the title through the office, the
   school and the house, taking each place's summary with Space, until the house's summary says
   the story starts again in the office.
   - Moves: "Each story place can be got out of" (browser evidence alongside the Unity tests the
     line names, which still need the licence).
   - Check: each place's share line copied from its summary starts "Liminal Leap · <place>" and
     ends "out after N laps · R right, 0 wrong"; the house's summary carries the story-over line;
     `data-runs` never passes 1 within a place (no deaths); under 10 minutes in all.
   - Touches: `scripts/web-run.js` only, unless the summary's Space path needs a page mark.
2. **Mark the map during a run (map slice 3).** With the fixed corridor on, each lap records into
   the place's `PlaceMap`: the floor at the lap's start, each landmark prop by its position in
   the lap, and each anomaly the player runs through. Off the fixed corridor nothing is marked,
   since positions there mean nothing next lap.
   - Moves: the map (#61); no GOAL line directly.
   - Check, test first: a pure `MapMarker` under .NET turns a lap's laid pieces (position, prop,
     anomaly, passed or not) into marks, and records an anomaly only once passed. In the browser,
     `pilot-fixed` also reads a `data-map-marks` count that grows after the first lap and holds
     after a reload (the save).
   - Touches: `ProceduralTrackGenerator` (hand each laid piece's facts to the marker), `PlaceArt`
     (report the prop a piece stood), `PlaceMap`, a page mark.
3. **Draw the map between runs (map slice 4).** The place's summary and its title card show the
   lap as one line of the floor plan: a mark per known position (landmark, anomaly seen, a fork
   once slice 2 exists), with unknown stretches blank.
   - Check, test first: a pure `MapLine.Render(map, length)` under .NET gives rich text, with tests
     for an empty map, a full one and overlapping marks at one position. A pilot capture of the
     office's summary shows the line.
   - Touches: `RunSummary.ShowPlace`, `PlaceCard`, a new pure `MapLine`.
4. **Detour forks in a place's lap (map slice 2), behind the fixed corridor's flag.** One fork per
   lap at a fixed position outside every possible anomaly stretch; one door goes on to the exit,
   the other replays the last stretch and doesn't count toward the lap (the arcade's
   `LoopRule`/`TrackMemory` loop, kept out of the call).
   - Check: the pilot takes the onward door on clean laps and still gets out; a second pilot run
     told to take the looping door (`?pilot&fixedlaps&loopdoor`) sees `data-laps` unchanged
     across the loop and its lap hash unchanged after it; the fork's position never overlaps
     `LapRule.StretchStart` for any lap (a .NET test over many seeds).
   - Touches: `ProceduralTrackGenerator` (lay the fork in fixed mode), `Pilot` (which door),
     `LapRule` or a pure helper for the safe position.

Then, needing the owner or the licence:

- Turn the fixed corridor on for players (a playtest, or the owner's word; see Blocked on owner).
- The hidden door and second way out, once its content is designed (owner).
- The Unity suites, once the licence is set up.

Art pass, the office first (decided 2026-11-25), each its own PR:

1. The office's 3 to 5 props, generated and committed by following `docs/ART.md`. On the
   owner's machine, since image-to-3D needs a GPU. Its textures are done, as are the school's
   and the house's.
2. The props as map landmarks, once the map is marked during runs (Ready 2).

## Blocked on owner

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
- Cloud branches since 0.29 are committed as Max, unsigned, and wait as open PRs to be re-signed
  at home before they merge (authorship-cleanup's "Re-sign cloud commits at home").
- A blocked-terms file for this repo: max-kit's shared hooks refuse pushes without one, so each
  push from here so far has been made with the hooks taken off, on an explicit ask.

- A story death says nothing about why (the summary is silent, the hint toast shows once a
  session), but DIRECTION.md keeps the story quiet. Say what killed you, or keep it quiet?

- Unity's splash screen: its logo is 2.7 MB, about a quarter of the uncompressed build, and
  delays every boot; Unity 6 lets a Personal licence turn it off. Off, or keep it?
- How itch serves `.gz` files: with a gzip header the wasm compiles while it downloads; the
  build's decompression fallback unzips it in script instead. Worth one measured push.

- The fixed corridor (`Feature.FixedLaps`) is built and checked but off: every lap of a place the
  same pieces, as in Exit 8. Turn it on for players now, or after a playtest?
- The daily turns over at UTC midnight, which is a US player's afternoon, and their share line
  then shows tomorrow's date. UTC for everyone (one daily worldwide), or local midnight?

## Ideas

- Small itch embeds: the UI scales to width from 1920, so at 640 x 400 captions are about 8 px.
  Only matters if the page is ever smaller than the planned 960 x 600.
- An attack at a fork's wall makes the player switch doorways before the wall: hard, not unfair,
  as with any middle-lane hazard. A playtest question if it reads as a cheap death.

- A browser run that plays a story lap: left alone the player dies in seconds, so it needs a
  pilot, and a pilot in the shipped game is a cheat path; a dev build only, if ever.
- The pursuer's lane scan from live hazards instead of physics queries each frame: cheaper, but
  it changes a safety path only the PlayMode suites can check, so it waits for the licence.

- A place's best counts only the last lap's score, since each lap resets it. Hidden in the
  story today; matters if place bests are ever shown.
- Forks in the story places, which need a design that fits the exit rule.
- Vertical and split pursuer attacks (#67), an attack director (#68), distorted telegraphs
  (#69), attacks per place (#70).
- Statics out of the run state (#22), the new Input System (#7).

## Done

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
