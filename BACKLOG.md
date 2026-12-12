# Backlog

The queue for GOAL.md. Ready is worked top down; each item names the Done when line it moves.

## Ready

Atmosphere and the story's through-line, specified 2026-12-11 on the owner's word ("refill ready", after
a review of the look and features). Each moves the Outcome in GOAL.md (a place that looks and sounds
like somewhere you shouldn't be, where the only warning is in your mirror) rather than a Done when
line; none needs the licence, and each is checked by pure tests under .NET plus a browser run. The
light is the pitch's strongest lever (DIRECTION.md, USP 4): the ceiling strips now light the floor and
the look has a post pass, both done. The built-in pipeline stays (see Decisions).
Captures are software-rendered, so each look item also asks the owner to look on a GPU.

Refilled 2026-12-12 on the owner's word ("2"), from the Ideas the post pass unblocked. Floor fog and a
brighter far fog are left in Ideas: each needs the camera's depth texture, an extra depth pass the
size and frame budget hasn't been priced for.

1. **Eyes adapt to the dark (look).** Leaving the lit zone, the picture is first as dark as the light
   makes it, then brightens over a few seconds as if your eyes had adjusted; coming back into light it
   overshoots and settles quickly. It makes the dark something you get used to, which is worse.
   - Check, test first, under .NET: a pure `EyeAdaptation.Step(exposure, darkness, dt, reduced)` stays
     inside 1 to `MaxExposure`, rises toward a target that grows with darkness, rises slower than it
     falls, holds still at darkness 0, and under reduced flashing reaches less and moves slower. Then
     `data-exposure` (the highest exposure so far) is above 1.15 after a school run in `pilot-lights`
     and the `post` run's frames still lean as before.
   - Touches: a new `EyeAdaptation`, `PostPass`, `PostPassEffect`, `PostPass.shader`, `PageReady`,
     `web-run.js`.
   - Default: [needs-review] the dark target is 1.6 times, up at 0.35 a second and down at 1.2.
2. **Light shafts under the strips (look).** A faint cone of lit air under each strip that holds a real
   light, fading with the light's level, so the lit pools have an edge you can see.
   - Check, test first, under .NET: a pure `Shaft.Alpha(level, darkness, reduced)` is 0 for an unlit
     strip, rises with level, never passes `MaxAlpha`, and is lower under reduced flashing; then
     `data-shafts` counts the cones showing and a scenario run fails if it is 0 while lights are lit.
   - Touches: a new `Shaft`, `CeilingLights`, a small shader, `PageReady`, `web-run.js`.

Needing the owner or the licence:

- The hidden door and second way out, once its content is designed (owner).
- The Unity suites, once the licence is set up.

Art pass, the office first (decided 2026-11-25), each its own PR:

1. The office's 3 to 5 props, generated and committed by following `docs/ART.md`. On the
   owner's machine, since image-to-3D needs a GPU. Its textures are done, as are the school's
   and the house's.
2. The props as map landmarks, once the map is marked during runs (done; they mark as landmarks now).

## Blocked on owner

- The notice copy (built, in Done): its heading and the lines about the visits ("NO VISITS ON FILE", "PLEASE SIGN IN", "THANK YOU FOR RETURNING"), written as defaults in `NoticeText`.
- The visitor log's copy (built, in Done): the place headings ("VISIT ENDED", "MARKED ABSENT", "YOU LEFT THE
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

- From the 2026-12-12 audit: the first point lights may compile a forward-add variant of Standard mid-run
  on WebGL (a shader warm-up, a `ShaderVariantCollection`, would settle it; no hitch seen in a software
  render); `CeilingLights` forces `pixelLightCount` to 5 on every quality tier, which a low-end player
  pays for; `PostPass` rescans cameras twice a second all session and a camera made after a scan is
  ungraded for up to half a second; the photo's PNG encode is synchronous, so a 4K canvas would hitch
  (downscale or pause around it); a title photo after a run keeps that run's place in its caption.
  None is seen to matter yet, and the first two need a real GPU to price.
- Small itch embeds: the UI scales to width from 1920, so at 640 x 400 captions are about 8 px.
  Only matters if the page is ever smaller than the planned 960 x 600.
- An attack at a fork's wall makes the player switch doorways before the wall: hard, not unfair,
  as with any middle-lane hazard. A playtest question if it reads as a cheap death.

- The pursuer's lane scan from live hazards instead of physics queries each frame: cheaper, but
  it changes a safety path only the PlayMode suites can check, so it waits for the licence.

- A place's best counts only the last lap's score, since each lap resets it. Hidden in the
  story today; matters if place bests are ever shown.
- Fog that is brighter at the far end than the near (the built-in fog has one colour, so it takes a
  backdrop quad or a post pass), light shafts under the strips, eye adaptation when you leave the
  lit zone, a fog denser at the floor. Each waits on the post pass (Done, 2026-12-11).
- A move to a scriptable render pipeline for its volumes and baked GI: a large change for the size
  budget, so only if the built-in pass proves too limited.
- Vertical and split pursuer attacks (#67), an attack director (#68), distorted telegraphs
  (#69), attacks per place (#70).
- Statics out of the run state (#22), the new Input System (#7).

## Done

- 2026-12-12: audit of the day's work (`max/audit-fixes`): the light pick no longer allocates (a buffer
  overload that selects the few strips wanted instead of sorting two lists; 0 B a call, from about 0.5 KB),
  a toast says "PHOTO SAVED", and the itch controls table, AGENTS.md and the backlog's intro were brought
  up to date. The rest of the audit is under Ideas.
- 2026-12-12: a photo of where you were (`max/photo`): K saves the frame as it is, the post pass included,
  with a caption bar under it (the place, the visitor and the visits filed, from a pure `PhotoCaption`),
  as a PNG the browser downloads. On the title it starts nothing. The `photo` run presses K on the
  title and in a run and reads the PNG back.
- 2026-12-12: notices that know your visits (`max/notices`): the wall notice carries words now, from a pure
  `NoticeText.For(visits, place)` in the building's voice (the place, then a count of the visits on file
  or a fixed line for none, never how one ended). `data-notice` marks the text drawn and `pilot-mirror
  WallNotice` reads it.
- 2026-12-12: the lights hum (`max/hum`): a pure `HumModel` (volume and pitch from darkness, dropout and
  calm) drives a looping mains hum, which sags and drops in pitch with a dropout, thins in the dark and
  rises through a calm breath. `data-hum` marks the range it has covered under the pilot, and
  `pilot-office` checks a lap's dropout shows in it.
- 2026-12-12: seams and a sheen (`max/seams`): a pure `Seam.Ramp` and a small shader lay a shadow up each wall's
  foot, and a pure `Sheen` bakes one reflection (a wedge of ceiling light on the cubemap's end faces, where
  a floor in view reflects it) with a smoothness per floor. `data-seams` and `data-sheen` are checked in
  every scenario run. The seam was respecified from "baked into the textures": the walls tile a 2 m
  texture, so a baked seam would repeat every 2 m up the wall.
- 2026-12-11: a post pass with a grade per place (`max/post-pass`): a pure `PlaceGrade` (tint, saturation,
  grain, bloom per place; the grain still under reduced flashing), and one shader on every camera that
  blooms what is brighter than a threshold at half resolution and grades the frame: the office a sickly
  green, the school cold blue, the house amber. G turns it off on the title and the pause screen; the
  screen's grain takes its strength and rate from the grade. `post` reads `data-post` and `data-grade`
  and checks each place's frame leans its own way further than the same place with it off.
- 2026-12-11: a strip that is out (`max/dead-strip`): `AnomalyKind.DeadStrip` (appended, so marks keep their
  numbers) switches every ceiling strip, and so its light, off for a stretch, and reads in the mirror as
  a dark gap in the lit corridor. `pilot-mirror` and `pilot-ahead` cover it with the strips' boxes
  counted, since an off strip has no renderer to count.
- 2026-12-11: real lights under the ceiling strips (`max/light-pool`): a pure `LightPool.Pick` chooses the
  strips, and four point lights follow them, fading in and out, dimmed by the light front, the dropouts
  and the calm lift, and tinted by a wrong-colour strip. `pilot-lights` reads `data-lights` in each
  place: at most four lit, all near the player, the set changing as it passes.
- 2026-12-06: late footsteps as a second mirror (`max/late-footsteps`): the pursuer's warning cue stays
  centred and its charge and imminent cues pan to the attack lane (+-0.9), through a source of
  their own; `data-pan` and `data-pans` mark the cues. `pilot-office` reads the cues on the way out of
  the office.
- 2026-12-06: the building keeps a visitor log (`max/visitor-log`): a death is filed with its cause (a
  hazard, the floor's edge or the pursuer) and a way out as leaving, each a numbered visit from
  0412 kept in the save (version 6); a story death stops on a card with the place's heading, the
  visit and the incident line; the house's leave summary lists the log and ends on the one behind
  you. Browser runs `visit-note` and `pilot-story`; 204 pure tests.
- 2026-12-05: anomalies only the mirror shows (`max/mirror-anomalies`): a stretch anomaly gets an ahead
  or a behind view, drawn per place; a behind one changes the scenery only once the player has passed
  it; track now stays behind the player for 40 m, since the mirror used to show about one piece and
  then void; two new wall anomalies (a door, a notice) on both walls; behind views only for what
  reads in the mirror (wrong-colour lights, the door, the notice). Browser runs `pilot-mirror` and
  `pilot-ahead`; 185 pure tests. Merged as #154 (specs) and #155 (master 6be6d31).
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
