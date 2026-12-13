# Log

## 2026-11-24

Backlog session started at 83cb4be, working GOAL.md's one unmet line that can be built here: loops.
Unity compiles here without a licence and editor methods run, but tests are refused without
one (exit 198). They aren't run through an editor method instead, since that would get round
Unity's licence check; Unity runs here are compile checks only.

- Loops, the rule (a6b748e): forks due every 24 pieces after the first 20, the looping door
  picked from the run's seed, and a ring buffer of recent pieces. 43 pure tests pass under .NET.
  Default 2026-11-24 [needs-review]: forks in the arcade runs only, every 24 pieces, replaying the
  last 10. Why: the story's exits are already calls, and a fork inside a lap would fight the
  exit rule. To change: the numbers are serialised on the generator; story forks need a design.
- Loops, in the generator (db92197): forks in the arcade runs behind the `Loops` flag, spawning
  held at the fork until the player passes the wall, the looping door replaying the remembered
  stretch. A review found a replay could put a hazard in a breath and drift on repeat loops;
  fixed before the commit. Compiled in Unity; LoopTests not run.

End of session. Landed: the review items (daily look only, the event strip, the Copy button and
preview, the story card, the max-kit licence exception) and loops. Half done: nothing; every
change is committed. Defaults taken: loops in the arcade only, with their numbers
(docs/DIRECTION.md). Blocked on the owner: the Unity licence and 1Password setup, the shared
tools choice, the itch page, players, and pushing this branch. Next: run the suites once there's
a licence, then tick the loops line; or a design for forks in the story.

## 2026-11-24, later

- Review fixes pushed to #93: story runs kept out of the arcade's records, copy on a touch
  lifting, and the smaller findings. #93 isn't merged: neither it nor #91 has run in Unity.
- The page marks itself ready once the title is up, so `web-check --ready-marker` can tell a
  booted build from a stuck loading bar. Checked by compile and the jslib in Node; a real
  web build needs the licence.
- Audit pass by a review agent over the session's work, four lenses. No soft-lock found.
  Landed in ba64c0a: due exits now beat a breath (the house's laps had stretched to 56),
  lap state clears when a run mode is chosen, story laps no longer replace the arcade ghost,
  the floor count shows what a lap will be if the calls before it are right so it never
  changes in view, and a lap test waits for the generator's rule. 44 pure tests pass.

End of session. Ready is empty again: every unmet goal line waits on the owner (the Unity
licence and 1Password, the itch page, players), and so do merging #91 and #93 and pushing
3bcd2ab and ba64c0a. Next: run every suite once there's a licence, then tick lines.

## 2026-11-25 and 26

- Merged #94 to #107: anomalies on the exit rule, loops and the shareable result (#94); the
  distance that lies; surfaces (four floors); the SpawnNext split; the door tell; pinned and
  then removed workflows (Actions is off); the map's design and its record in the save; the
  automation Unity ID in the setup guide; the art pass's groundwork; a smaller web build; and
  generated textures for all three places.
- Closed from the last entry: #91 merged under #94, #93 was replaced by #94, and 3bcd2ab and
  ba64c0a are on master.
- WebGL builds run here without an activated licence; max-kit allows that for development
  checks. Every build since has been loaded in headless Chromium: the title, a run, and each
  place's daily with the page's clock shifted to that place's day.
- Found by checking in a browser: the pursuer's capsule class was stripped from WebGL builds
  (fixed with link.xml); the build needed its scenes generated first; walls left a wedge open
  at bends (a review caught that the first fix was half the size needed).
- Textures came from Stable Diffusion 1.5 on a CPU here, finished by `tools/art/tiles.py`;
  sources are in `Assets/Art/Sources.md`.

End of session. Defaults taken: the floors' feel, the distance readout, the door tell,
the map record's shape, every place's look (all in docs/DIRECTION.md). Blocked on the owner:
the Unity licence and 1Password, the itch page, players, the office's props (GPU). Next: the
Ready list above.

## 2026-11-26, the long session

- Merged #112 to #125, each built, checked in a browser, reviewed by a fresh agent and merged
  when green: stand-in props; footsteps per floor, at a pace that
  rises with speed; the lighting check per place (the speed vignette no longer blacks out the
  floor ahead); the title naming every key and warning of flashing; a click on the title only
  focusing the game; the page marking the title, runs and laps apart; the place's target on the
  floor; a plain load screen and failed-load message; the browser check playing the game in a
  cross-origin iframe as itch does; a 1.5 cap on the canvas pixel ratio; one generated scene for
  the web build; the title sting waiting for the browser's audio; the pursuer's lane scan no longer dropping
  hazards past 32 colliders.
- The browser check now has nine runs: the story, each place's daily, `itch-frame`, `hidpi`,
  `no-webgl2`, `title-click` and `audio`. Each new one was shown failing on the build before its
  fix. The .NET suite grew to 136 tests; Controls, VignetteTexture and the footstep cadence run
  there now.
- Two audit passes refilled Ready. Their leftovers: the pursuer's lane scan (Ready), a story
  death that says nothing (Blocked: quiet story or not), the splash screen and how itch serves
  `.gz` (Blocked).
- Traps found: a reviewer agent switched branches while a build ran, which put a commit on the
  wrong branch (fixed locally before any push; reviewers are now told not to); renumbering a
  list by first match also renumbered the map list (fixed; renumber within Ready only); the
  scene generator rewrites the tracked Build Settings (build-web.sh now puts them back).

Later the same day:

- Merged #127 to #131: the daily's Copy button checked in a browser, and inside an itch-like
  frame where only the textarea fallback copies; the save checked to survive a reload; F and M
  on the title, after an audit found its "P then F" advice started the flickering story instead;
  and the save kept safe (an unreadable or newer save isn't written over, the daily list is
  capped at 60 days, the daily's key and seed come from one instant).
- The browser check has thirteen runs; the .NET suite 141 tests.
- A third audit's leftover is a question for the owner: does the daily turn over at UTC
  midnight for everyone, or at local midnight (Blocked on owner).

End of session. Ready is empty: what's left needs the Unity licence (the Map slices, the
pursuer's lane scan from live hazards, every Unity suite) or the owner (the itch page, players,
the splash screen, the daily's midnight, the office's generated props). Defaults taken this
session are in docs/DIRECTION.md, each marked needs-review.

## 2026-11-30

- max-kit 0.29: cloud sessions now commit as the owner, unsigned. The owner chose to merge from
  the cloud rather than re-sign at home first, so #133 to #143 merged unsigned after a review-merge
  run: every PR on one scratch branch, all 146 tests, fourteen release browser runs and both pilot
  runs green, fresh reviews of the unreviewed seven, and their mechanical findings fixed on each
  branch first (untracked files in the build stamp, the last lowercase copy, the lap number's box,
  the grain on resize, the place card's plate). Merging the stamp into the pilot's branch dropped
  the pilot's player settings restore; #139 put it back, shown by a clean tree after a dev build.
  Commits from before 0.29 carry Claude as committer; removing that is a master rewrite at home.
- A fourth audit found: calls told apart only by hue, a silent end to the story, no build stamp
  (a push could be labelled with the wrong commit), title lines under 2:1, toasts in the lights,
  a blank or mismatched HUD best, and stale controls in ITCH.md. All fixed in #134 to #136, each
  built and checked in a browser; the title's contrast now measures 4.8 to 5.0.
- A test pilot in development builds (#138) plays the story in a browser: it got out of the office
  in 2 and then 4 laps, with the place's share line copied. That opens the Map slices to browser
  checks before the licence arrives.
- The owner's UI theme pass (#140 to #143): Barlow Condensed and building-notice copy, painted
  floor-sign boxes, film grain, a labelled HUD and a plated place card.
- Ready stays empty: the rest needs the Unity licence or the owner.


## 2026-11-30 to 2026-12-01

The map's slices, then the fixed corridor on, all checked in a browser without the licence.

- Map marks (#146), the plan line on the card and summary (#147), detour forks (#148). A review
  found the pilot looped every lap, so the loop check compared two looped laps; fixed, and a
  build that counted the detour failed it.
- The fixed corridor on for players, on the owner's word (#149); every place's laps checked
  alike by the pilot.
- Signs rolled by position (#150). A mutant rolling them per run passed until the roll was
  counted in the lap hash, as lies are rare; it fails now.
- A place's map survives a reload (#151).

End of batch. Landed: #146 to #151, open and stacked on #144 and #145, none merged (no merge
ask). Half done: nothing. Blocked on the owner: the licence, itch, players, the shared tools,
the daily rollover, the story death reason, the splash screen, `.gz` serving, re-signing at home.
Next: Ready is empty; spec the next items.

## 2026-12-05

Owner asked for the game's USP and story to be improved; specified three items (docs/DIRECTION.md,
BACKLOG.md Ready) and built the first, anomalies only the mirror shows, on `max/mirror-anomalies`.

- The pure rule (181 tests then): a view per stretch anomaly, ahead or behind, by place share.
- The generator: a behind anomaly's `MakeWrong` waits until the player has passed the piece, so the
  view ahead never carries it and the lap's layout hash is unchanged. The pilot gained `lookback`,
  `anomaly=Kind:View` and `stretch=N`, and the page a development-only `data-piece` mark with how many
  wrong parts the mirror and the view ahead can see.
- Found: the mirror showed about one piece behind you, since track was recycled 6 m past; so a
  stretch changed behind you was gone before it could be read. Now 40 m. Found: of the ceiling's
  anomalies only the wrong-colour lights read in the mirror, so only they and the new wall ones get a
  behind view.
- Two new anomalies, a wall door and a wall notice, on both walls past the pillars. A pixel diff of
  two laps' frames was too noisy to gate on (screenshots land a piece apart), so `pilot-mirror`
  counts the wrong parts inside each camera's view in the game and prints the frame difference only.
  The captures are for a person to look at; the notice and door read, but small.
- Not run: the Unity suites (no licence), a playtest. The release suite (14 of 14) did run on the final tree.
- Merged: #154 (the specs) then #155 (the build), master 6be6d31. The platform added a "Generated by"
  footer to the PR bodies. Next: the visitor log on `max/visitor-log`.

## 2026-12-06

The second of the three: the visitor log, on `max/visitor-log`, after #154 and #155 merged.

- The cause and the pure log: `DeathCause` rides in the death event (the three call sites tell hazard, floor and
  pursuer apart); `IncidentNote` and `VisitLog` are pure, with the count and the last twelve notes
  in the save (version 6; an old save reads as no visits).
- The story's death card (a death used to fall straight through), place headings, and the
  `data-visit` and `data-note` marks; the release run `visit-note` lets a visit end untouched, then
  checks the count after re-entering and after a reload.
- The house's summary: it lists the last three visits under "AND n MORE" and ends on the line
  about the one behind you, in a row under the stack; `pilot-story` reads it from `data-log`.
- Not run: the Unity suites (no licence), a playtest. The copy is defaults, the owner's to change.

The third: late footsteps, on `max/late-footsteps`, after #156 and #157 merged (#157 carried review
fixes that missed #156).

- The pan is pure (`AttackPan`, in the rules project with the attack config's enums); `AudioManager.PlayCue`
  plays the pursuer's three cues through their own source, and `data-pan` and `data-pans` mark them.
- `pilot-office` reads the cues on the way out: warnings at 0, charge and imminent at +-0.9 with the
  lane's sign. One run read eight cues, left and right both.
- Nothing is Ready now; the queue needs a playtest of the three defaults before the next refill.

## 2026-12-11

Owner asked for a review of features and the look, then to refill Ready and carry on. Seven items are
specified (BACKLOG.md Ready, merged after checking authorship: one-line subjects, no trailers). The first, real lights, is on `max/light-pool`.

- `LightPool.Pick` is pure: the nearest strips ahead, then behind, never more than the pool, the unused
  quota going to the other side.
- `CeilingLights` keeps four point lights, no shadows, under the picked strips. A light fades out
  before its slot is given to another strip, so nothing pops; the light front, the dropouts and the
  calm lift dim them with the key, and a wrong-colour strip lights in its wrong colour.
- `pilot-lights` reads the lit set in each place from `data-lights` (development builds under the pilot).
  The captures show a brighter pool and a streak on the floor, but subtle in a software render.
- Not run: the Unity suites (no licence), a look on a GPU, any frame-time measure.

## 2026-12-11 (later)

Real lights merged. Next in line, a strip that is out.

- `AnomalyKind.DeadStrip` is appended after `WallNotice`, so marks keep their numbers; it switches the
  piece's strips off for the stretch, and the lights follow because `CeilingLights` only picks active
  strips. It reads in the mirror. `pilot-mirror` and `pilot-ahead` count the strips' boxes, since an
  off strip has no renderer.
- Adding a kind changes every seed's draw (the pick is a modulo of the count), so a daily or a pinned
  seed shows different anomalies than before. Nothing in the repo pins a kind to a seed.
- The mirror's frame count can't say the gap is readable (it counts the low lights too); the capture
  shows the nearest strips missing, which is a playtest question.
- Not run: the Unity suites, a look on a GPU.

## 2026-12-11 (post pass)

A strip that is out merged. Next, the post pass.

- `PlaceGrade` is pure: each place's tint, saturation, grain, bloom and threshold, the grain still under
  reduced flashing. One shader on every camera blooms what is brighter than the threshold at half
  resolution, then grades; the mirror's camera takes the grade without the bloom, since its picture is
  small. The screen's grain now follows the grade, so the three places differ in grain as well.
- G turns the grade off on the title and the pause screen. `data-post` and `data-grade` mark it.
  The `post` run plays each place with it on and off and compares how far the frame leans.
- The first version of the run failed on a death card, not on the grade: a release run with nobody
  at the keys ends in about five seconds. It takes its frames at two and a half.
- Review found the grain was clamped to the baked 0.06 (so the office and house grain never showed),
  a string built every frame, a material kept per camera, and reduced flashing ignored until the pass
  had run. All fixed; the suites ran again on the final tree.
- Not run: the Unity suites, a look on a GPU, any frame-time measure. The bloom and the grade cost
  two full-screen passes and a half-size blur per frame, which a software render can't price.

## 2026-12-12

The post pass merged. Next, seams and a sheen.

- The item said to bake the seam into the procedural textures. The walls tile a 2 m texture over 9.5 m,
  so that would put a dark band every 2 m up the wall; the seam is a strip of shadow laid up each wall's
  foot instead, with a pure ramp for its alpha (`Seam`) and a small shader.
- The floors are waxed (`Sheen.Smoothness`) and reflect one baked cubemap. The first version put the
  strip of light on the ceiling face; review pointed out that a floor in view reflects the end faces at
  a low angle, so the strip is a wedge there, narrowing to the horizon. It is faint in a software
  render and unverified by eye.
- `data-seams` counts the shadows showing and `data-sheen` marks the reflection; every scenario run
  checks both.
- The photo item's key was P, which is pause. It is K now.
- Not run: the Unity suites, a look on a GPU, frame time.

## The hum (2026-12-12)

Seams and the sheen merged. Next, the hum.

- A pure `HumModel.For(darkness, dropout, calm)` gives the volume and pitch; the hum is a procedural loop
  (100 Hz, its overtones and a thread of noise) that `AudioManager` follows with a quick lerp, so a 0.12 s
  dropout is heard. It is silent between runs.
- `data-hum` is the lowest and highest volume and pitch the hum held over every lap (each counted from
  three seconds in) and how many dropouts had begun. `pilot-office` fails if none began, and otherwise
  checks the low volume is under 0.6 of the high and the pitch dips by at least 0.05.
- The first version failed in the pilot: a dropout comes about one in twelve seconds, and a lap or two
  can pass without one. The test pilot now rolls them five times as often, which only the check sees.
  A pass read `0.02:0.3:0.89:1.04:5` (volume, pitch, five dropouts).
- Not run: the Unity suites, a listen on real speakers, any mix level against the wind and the music.

## The notices (2026-12-12)

The hum merged. Next, notices that know your visits.

- `NoticeText.For(visits, place)` is a heading naming the place and a body: "NO VISITS ON FILE" for none,
  "1 VISIT ON FILE" for one, a count up to 999 and "999+" after for more. It never says how a visit ended.
  The sheet is 2.2 m wide, so the lines are at most 22 characters and five lines.
- The words are TextMeshPro text on each sheet, in the signage face and dark ink, switched on and off with
  the sheet, and written when the anomaly is set (a visit could have been filed since the piece was laid).
  `data-notice` carries the lines joined by slashes; `pilot-mirror WallNotice` reads one from a fresh save.
- Review found the mirror panel flips its picture; the notice has a forward-only copy of its words and a
  mirror-only copy flipped on x, like the floor signs.
- At the distance the mirror sees them the words are a few pixels wide, so the capture can't show them
  read. Whether they read at all is for the owner to see up close on a GPU.
- Not run: the Unity suites, any look on a GPU.

## The photo (2026-12-12)

The notices merged. Last Ready item: a photo of where you were.

- K reads the screen at the end of the frame (so the UI and the post pass are in it), encodes a PNG and
  hands the bytes to the page, which draws a caption bar under it and downloads the result. The caption
  is a pure `PhotoCaption` (the place's name, the visitor and the visits filed; never how one ended).
- The title ignores K for starting, so the key can be tried there; the title's controls line names it.
- The `photo` run presses K on the title and in a daily and checks the file is a PNG at least the canvas
  wide and taller than it, that the frame above the bar isn't flat, that the bar has text, and the caption.
- Not run: the Unity suites, a real download in a real browser's save dialog, a phone (no K).

## The audit (2026-12-12)

An audit pass over the day's seven PRs (lenses: hot paths, robustness, a first session, hygiene) found no
hard bug.

- Fixed: the light pick sorted two lists and built a result array every tenth of a second. It now picks
  the few strips by repeated selection into a list the caller keeps; a test compares it against the
  sorted version on 200 random corridors, and a one-off measure under .NET read 0 B a call (the array
  version, kept for the tests, 112 B).
- Fixed: nothing said a photo was taken, so K now shows "PHOTO SAVED" (seen on the title and in a run in
  the `photo` run's captures; cleared before each capture and not shown while paused, where its clock stops). The itch controls table lacked K
  and G, AGENTS.md lacked the `photo` run, and the backlog's intro still said the strips lit nothing.
- Left as Ideas: a shader warm-up for the first point lights, the forced pixel light count, the post
  pass's camera rescan, the photo's synchronous encode and its title caption after a run.
- The platform still adds its "Generated by" footer to every PR body on save (tried and re-added), so
  the seven PRs carry it; the owner's list already says to edit them at home.
- Not run: the Unity suites, so the per-frame allocation baseline (577 B, from before the lights) is
  unchanged and out of date.

## Eyes adapt (2026-12-12)

Ready refilled on the owner's word ("2") from the Ideas the post pass unblocked; this is the first of two.

- A pure `EyeAdaptation` (target grows with darkness up to 1.6, rises at 0.35 a second, falls at 1.2;
  under reduced flashing it reaches 40 per cent as far at half the speed). `PostPass` steps it each frame
  from the light front's darkness while a run is going and passes it to the shader as `_Exposure`, a
  multiplier in the grade. `data-exposure` marks the highest it reached, under the pilot only.
- The first `pilot-dark` read 1 everywhere: the daily keeps the arcade's flags, so a daily has no light
  front at all (only the story's school has one). The `&dark` address now turns the feature on by
  override, and stalls the front, so a school daily is in the dark within seconds. It read 1.48 at 3 s and
  1.6 at 25 s, and the capture shows the corridor's floor and walls readable in the dark.
- `pilot-lights` also asserts the exposure stays at 1 where there is no dark (the office, the house).

## Light shafts (2026-12-12)

The eyes merged (#168). Last Ready item: a faint cone of lit air under each strip that holds a light.

- A pure `Shaft.Alpha(level, darkness, reduced)`, a small additive `Shaft` shader and one shared frustum mesh;
  `CeilingLights` gives each of its four slots a cone sized to the strip's bounds, shown while its light
  is and following its level and dropouts. Coloured by the light, so a wrong strip's cone is wrong too.
- `data-shafts` is `showing:most:strongest alpha`, pilot only. The three `pilot-lights` runs read at most 4
  cones and a strongest alpha of 0.077, and fail if fewer cones than lights showed or the alpha left 0.02
  to 0.14. The school capture shows the faint cone edges on the walls under the nearest strip.
- Ready is empty now. Floor fog and a brighter far fog stay in Ideas (each needs the camera depth texture).

## Photo on the title (2026-12-13)

Ready was empty after the shafts, so the audit leftovers were taken in order of cheapness. The title's
photo caption kept the last run's place (the run mode outlives the scene): `PhotoCapture` now leaves the
place out on the title scene, and the `photo` run goes back to the title (P, T) and reads it.
Left in Ideas: the shader warm-up, the forced pixel light count, the post pass's camera rescan and the
photo's synchronous encode; each needs a real GPU to price or touches the per-frame path.
