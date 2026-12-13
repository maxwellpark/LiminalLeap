// Starts the story and each place's daily headless; check-web.sh and store-images.sh run it.
// Usage: node scripts/web-run.js <build> <captures> [--size=WxH] [--only=<run>] [--pilot]; exits 0, 1 or 2.
const { execSync } = require("child_process");
const fs = require("fs");
const http = require("http");
const path = require("path");

// A global install isn't on Node's module path, so look there too.
function loadPlaywright() {
  try {
    return require("playwright");
  } catch (e) {
    const globalRoot = execSync("npm root -g", { encoding: "utf8" }).trim();
    return require(path.join(globalRoot, "playwright"));
  }
}

let chromium;
try {
  ({ chromium } = loadPlaywright());
} catch (e) {
  console.error("web-run: no Playwright: npm i -g playwright@1.63.0 && npx playwright@1.63.0 install chromium");
  process.exit(2);
}

const RUNS = ["story", "daily-office", "daily-school", "daily-house", "title-click", "no-webgl2", "itch-frame", "hidpi", "audio", "daily-copy", "frame-copy", "save-reload", "visit-note", "title-options", "photo", "post", "pilot-off", "pilot-office", "pilot-fixed", "pilot-wrong", "pilot-loop", "pilot-map-reload", "pilot-story", "pilot-mirror", "pilot-ahead", "pilot-lights", "pilot-dark"];

function usage(problem) {
  console.error(`web-run: ${problem}\n  usage: node scripts/web-run.js <build> <captures> [--size=WxH] [--only=<run>] [--pilot]`);
  process.exit(2);
}

const positional = [];
let size = [960, 600];
let only = null;
let pilot = false;
for (const arg of process.argv.slice(2)) {
  if (arg.startsWith("--size=")) {
    const m = /^(\d+)x(\d+)$/.exec(arg.slice(7));
    if (!m || +m[1] === 0 || +m[2] === 0) {
      usage(`bad size ${arg}`);
    }
    size = [+m[1], +m[2]];
  } else if (arg === "--pilot") {
    pilot = true;
  } else if (arg.startsWith("--only=")) {
    only = arg.slice(7);
    if (!RUNS.includes(only)) {
      usage(`no run called ${only}; there are ${RUNS.join(", ")}`);
    }
  } else if (arg.startsWith("--")) {
    usage(`unknown option ${arg}`);
  } else {
    positional.push(arg);
  }
}
// With --pilot only the pilot's own runs are played; any other would be a green with no run.
if (pilot && only && !["pilot-office", "pilot-fixed", "pilot-wrong", "pilot-loop", "pilot-map-reload", "pilot-story", "pilot-mirror", "pilot-ahead", "pilot-lights", "pilot-dark"].includes(only)) {
  usage(`${only} isn't a pilot run`);
}
const [root, out] = positional;
if (positional.length !== 2 || !fs.existsSync(path.join(root, "index.html"))) {
  usage("needs a build folder with index.html and a captures folder");
}
fs.mkdirSync(out, { recursive: true });

// Places.Story's order. A change there shows up as the wrong data-place, never a quiet pass.
const PLACES = ["office", "school", "house"];

// DailySeed.For, ported: the place a date's daily wears.
function dailyPlace(date) {
  const days = Math.round((Date.UTC(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate()) - Date.UTC(2020, 0, 1)) / 86400000);
  let h = Math.imul(days, 2654435761) >>> 0;
  h = (h ^ (h >>> 15)) >>> 0;
  h = Math.imul(h, 0x85ebca6b) >>> 0;
  h = (h ^ (h >>> 13)) >>> 0;
  return PLACES[(h & 0x7fffffff) % PLACES.length];
}

function dayFor(place) {
  for (let i = 0; i < 400; i++) {
    const d = new Date(Date.now() + i * 86400000);
    if (dailyPlace(d) === place) {
      return new Date(Date.UTC(d.getUTCFullYear(), d.getUTCMonth(), d.getUTCDate(), 12));
    }
  }
  throw new Error("no day in the next 400 wears " + place);
}

const TYPES = { ".html": "text/html", ".js": "text/javascript", ".wasm": "application/wasm", ".json": "application/json", ".css": "text/css", ".png": "image/png", ".ico": "image/x-icon" };

function serve(dir) {
  return new Promise((resolve) => {
    const base = path.resolve(dir);
    const server = http.createServer((req, res) => {
      // Stands in for itch's page: the game in an iframe from another origin, behind a button.
      const asked = new URL(req.url, "http://x");
      if (asked.pathname === "/__parent.html") {
        // Only ever the game on this server, and written so no value can close the script tag.
        const frame = asked.searchParams.get("frame") || "";
        if (!frame.startsWith(`http://127.0.0.1:${req.socket.localPort}/`)) {
          res.writeHead(400);
          res.end();
          return;
        }
        res.writeHead(200, { "Content-Type": "text/html" });
        res.end(`<!DOCTYPE html><html><body style="margin:0;height:4000px;background:#222">
<button id="launch" style="margin:40px;font-size:20px">Run game</button>
<div id="slot"></div>
<script>
document.querySelector("#launch").addEventListener("click", function () {
  var f = document.createElement("iframe");
  f.src = ${JSON.stringify(frame).replace(/</g, "\\u003c")};
  f.width = 960; f.height = 600;
  f.setAttribute("allow", "autoplay; fullscreen *; gamepad");
  f.setAttribute("allowfullscreen", "");
  f.style.border = "0";
  document.querySelector("#slot").appendChild(f);
  this.remove();
});
</script></body></html>`);
        return;
      }

      // No favicon is fine; a 404 for it would show as a console error and fail every run.
      if (req.url === "/favicon.ico") {
        res.writeHead(204);
        res.end();
        return;
      }

      let name;
      try {
        name = decodeURIComponent(req.url.split("?")[0]).replace(/^\/+/, "");
      } catch (e) {
        res.writeHead(400);
        res.end();
        return;
      }

      const file = path.resolve(base, name || "index.html");
      if (!file.startsWith(base + path.sep) || !fs.existsSync(file) || fs.statSync(file).isDirectory()) {
        res.writeHead(404);
        res.end();
        return;
      }
      res.writeHead(200, { "Content-Type": TYPES[path.extname(file)] || "application/octet-stream" });
      fs.createReadStream(file).pipe(res);
    });
    server.listen(0, "127.0.0.1", () => resolve(server));
  });
}

async function scenario(browser, url, name, { key, day, expect, click }) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const errors = [];
  page.on("console", (m) => {
    if (m.type() === "error") {
      errors.push(m.text().slice(0, 200));
    }
  });
  page.on("pageerror", (e) => errors.push(String(e).slice(0, 200)));

  // Shift the clock rather than freeze it: Unity's loader needs time to pass.
  if (day) {
    await page.addInitScript((target) => {
      const Real = Date;
      const offset = target - Real.now();
      class Shifted extends Real {
        constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
        static now() { return Real.now() + offset; }
      }
      globalThis.Date = Shifted;
    }, day.getTime());
  }

  const failures = [];
  try {
    await page.goto(url);
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.screenshot({ path: path.join(out, name + "-title.png") });
    if (!/^[0-9a-f]{7,}(-dirty)?(-dev)?$/.test(await page.evaluate(() => document.documentElement.getAttribute("data-build") || ""))) {
      failures.push("the page carries no build stamp");
    }
    if (await page.evaluate(() => document.documentElement.getAttribute("data-run")) !== "title") {
      failures.push("the title didn't mark the page");
    }

    // The click a player makes to focus the game in a page must not start a run.
    if (click) {
      await page.click("canvas");
      // A run takes a fade and a scene load to mark the page, so wait out a slow one.
      const started = await page
        .waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 5000 })
        .then(() => true, () => false);
      if (started) {
        failures.push("a click on the title started a run");
      }
    }
    await page.focus("canvas");
    await page.keyboard.press(key);
    await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
    const run = await page.evaluate(() => ({
      mode: document.documentElement.getAttribute("data-run"),
      place: document.documentElement.getAttribute("data-place"),
    }));
    if (run.mode !== expect.mode || run.place !== expect.place) {
      failures.push(`started ${run.mode} in ${run.place}, expected ${expect.mode} in ${expect.place}`);
    }
    await page.waitForTimeout(6000);
    // Laid track carries a shadow along each wall's foot: two a piece, over several pieces.
    const seams = Number(await page.evaluate(() => document.documentElement.getAttribute("data-seams")));
    if (!(seams >= 6)) {
      failures.push(`only ${seams} wall-foot shadows are showing`);
    }
    // The floors reflect the baked strip of light, not the default sky.
    const sheen = await page.evaluate(() => document.documentElement.getAttribute("data-sheen"));
    if (sheen !== "custom") {
      failures.push(`the floors reflect ${sheen}, not the baked ceiling`);
    }
    await page.screenshot({ path: path.join(out, name + "-run.png") });
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }

  failures.push(...errors.map((e) => "console: " + e));
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} ${name}${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A browser without WebGL 2 gets a sentence in place of the loading screen, not Unity's message.
async function noWebGL2(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const loaded = [];
  page.on("request", (r) => {
    if (r.url().includes("/Build/")) {
      loaded.push(r.url());
    }
  });
  await page.addInitScript(() => {
    const real = HTMLCanvasElement.prototype.getContext;
    HTMLCanvasElement.prototype.getContext = function (kind, ...rest) {
      return kind === "webgl2" ? null : real.call(this, kind, ...rest);
    };
  });
  try {
    await page.goto(url);
    await page.waitForTimeout(1500);
    await page.screenshot({ path: path.join(out, "no-webgl2.png") });
    const shown = await page.evaluate(() => ({
      error: getComputedStyle(document.querySelector("#error")).display !== "none",
      loading: getComputedStyle(document.querySelector("#loading")).display !== "none",
      text: document.querySelector("#error").textContent,
    }));
    if (!shown.error || !shown.text.startsWith("This browser can't run the game")) {
      failures.push("no sentence about WebGL 2: " + JSON.stringify(shown.text).slice(0, 120));
    }
    if (shown.loading) {
      failures.push("the loading screen is still up under the error");
    }
    if (loaded.length) {
      failures.push("Unity loaded anyway: " + loaded[0]);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} no-webgl2${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// As itch embeds it: the player clicks the page's launch button, never the game, then presses
// Space. The game must have the keys, and the page mustn't scroll from under it.
async function itchFrame(browser, parentUrl) {
  const context = await browser.newContext({ viewport: { width: size[0] + 100, height: size[1] + 200 } });
  const page = await context.newPage();
  const failures = [];
  const errors = [];
  page.on("console", (m) => {
    if (m.type() === "error") {
      errors.push(m.text().slice(0, 200));
    }
  });
  page.on("pageerror", (e) => errors.push(String(e).slice(0, 200)));
  try {
    await page.goto(parentUrl);
    await page.click("#launch");
    const frame = await (await page.waitForSelector("iframe")).contentFrame();
    await frame.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.keyboard.press("Space");
    const started = await frame
      .waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 15000 })
      .then(() => true, () => false);
    await page.waitForTimeout(500);
    await page.screenshot({ path: path.join(out, "itch-frame.png") });
    if (!started) {
      failures.push("Space after the launch button didn't reach the game");
    } else {
      const run = await frame.evaluate(() => document.documentElement.getAttribute("data-run"));
      if (run !== "story") {
        failures.push(`Space started ${run}, expected the story`);
      }
    }
    const scrolled = await page.evaluate(() => window.scrollY);
    if (scrolled !== 0) {
      failures.push(`the page scrolled ${scrolled}px under the game`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  failures.push(...errors.map((e) => "console: " + e));
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} itch-frame${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// On a screen at twice the pixels, the game renders at no more than 1.5 of its CSS size.
async function hiDpi(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: 2 });
  const page = await context.newPage();
  const failures = [];
  const errors = [];
  page.on("console", (m) => {
    if (m.type() === "error") {
      errors.push(m.text().slice(0, 200));
    }
  });
  page.on("pageerror", (e) => errors.push(String(e).slice(0, 200)));
  try {
    await page.goto(url);
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1000);
    const ratio = await page.evaluate(() => {
      const c = document.querySelector("#unity-canvas");
      return c.width / c.clientWidth;
    });
    // Exactly the cap: 2 means the cap was ignored, 1 that something else clamps it.
    if (!(ratio > 1.45 && ratio <= 1.51)) {
      failures.push(`the canvas renders at ${ratio.toFixed(2)}x its size on a 2x screen, not 1.5x`);
    }
    await page.screenshot({ path: path.join(out, "hidpi.png") });
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  failures.push(...errors.map((e) => "console: " + e));
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} hidpi${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// With audio held for a gesture, as browsers do: the title waits, and a click wakes the audio
// and plays the sting without starting a run. Headless Chromium runs audio regardless of its
// autoplay flags, so the page's AudioContext is made to hold out until a click or a key.
async function audioWaits(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  await page.addInitScript(() => {
    const Real = window.AudioContext;
    let woken = false;
    for (const kind of ["pointerdown", "keydown"]) {
      window.addEventListener(kind, () => { woken = true; }, true);
    }
    window.AudioContext = class extends Real {
      constructor(...a) {
        super(...a);
        super.suspend();
      }

      resume() {
        return woken ? super.resume() : Promise.reject(new DOMException("no gesture yet", "NotAllowedError"));
      }
    };
  });
  const failures = [];
  const attr = (name) => page.evaluate((n) => document.documentElement.getAttribute(n), name);
  try {
    await page.goto(url);
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    if (await attr("data-audio") !== "waiting" || await attr("data-sting") !== null) {
      failures.push(`before a gesture: audio ${await attr("data-audio")}, sting ${await attr("data-sting")}`);
    }
    await page.click("canvas");
    const sting = await page
      .waitForFunction(() => document.documentElement.getAttribute("data-sting") === "1", null, { timeout: 5000 })
      .then(() => true, () => false);
    if (!sting) {
      failures.push(`a click didn't play the sting; audio ${await attr("data-audio")}`);
    }
    if (await attr("data-runs") !== null) {
      failures.push("the click started a run");
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} audio${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// The daily's summary copies its share line from the Copy button, in the click itself. Left
// alone the run ends within seconds, so this waits for the summary, clicks, and reads the
// clipboard back.
async function dailyCopy(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, permissions: ["clipboard-read", "clipboard-write"] });
  const page = await context.newPage();
  const failures = [];
  const day = dayFor("office");
  await page.addInitScript((target) => {
    const Real = Date;
    const offset = target - Real.now();
    class Shifted extends Real {
      constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
      static now() { return Real.now() + offset; }
    }
    globalThis.Date = Shifted;
  }, day.getTime());
  try {
    await page.goto(url);
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Enter");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 60000 });
    await page.waitForTimeout(800);
    const [x, y, w, h] = (await page.evaluate(() => document.documentElement.getAttribute("data-copy-target"))).split(",").map(Number);
    const at = await page.evaluate(([cx, cy]) => {
      const c = document.querySelector("#unity-canvas");
      const r = c.getBoundingClientRect();
      return { x: r.left + cx * r.width / c.width, y: r.bottom - cy * r.height / c.height };
    }, [x + w / 2, y + h / 2]);
    await page.mouse.click(at.x, at.y);
    const copied = await page
      .waitForFunction(() => document.documentElement.getAttribute("data-copied") === "1", null, { timeout: 5000 })
      .then(() => true, () => false);
    await page.waitForTimeout(300); // a frame or two, for the button to say so
    await page.screenshot({ path: path.join(out, "daily-copy.png") });
    const text = await page.evaluate(() => navigator.clipboard.readText()).catch(() => "");
    if (!copied) {
      failures.push("the Copy button didn't copy");
    }
    if (!text.startsWith("Liminal Leap daily") || !text.includes("maxwellpark.itch.io/liminal-leap")) {
      failures.push("the clipboard holds " + JSON.stringify(text.slice(0, 80)));
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} daily-copy${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// The same copy inside itch's kind of frame, which grants no clipboard permission, so the async
// clipboard is refused and the textarea fallback has to do it.
async function frameCopy(browser, parentUrl) {
  const context = await browser.newContext({ viewport: { width: size[0] + 100, height: size[1] + 200 }, permissions: ["clipboard-read", "clipboard-write"] });
  const page = await context.newPage();
  const failures = [];
  const day = dayFor("office");
  await context.addInitScript((target) => {
    const Real = Date;
    const offset = target - Real.now();
    class Shifted extends Real {
      constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
      static now() { return Real.now() + offset; }
    }
    globalThis.Date = Shifted;

    // Which way the copy went: the async clipboard, or the textarea fallback.
    const mark = (how) => document.documentElement && document.documentElement.setAttribute("data-copy-path", how);
    const exec = Document.prototype.execCommand;
    Document.prototype.execCommand = function (name, ...rest) {
      const done = exec.call(this, name, ...rest);
      if (name === "copy" && done) { mark("fallback"); }
      return done;
    };
    if (navigator.clipboard) {
      const write = navigator.clipboard.writeText.bind(navigator.clipboard);
      navigator.clipboard.writeText = (t) => write(t).then((v) => { mark("async"); return v; });
    }
  }, day.getTime());
  try {
    await page.goto(parentUrl);
    await page.click("#launch");
    const element = await page.waitForSelector("iframe");
    const frame = await element.contentFrame();
    await frame.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.keyboard.press("Enter");
    await frame.waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 60000 });
    await page.waitForTimeout(800);
    const [x, y, w, h] = (await frame.evaluate(() => document.documentElement.getAttribute("data-copy-target"))).split(",").map(Number);
    const inFrame = await frame.evaluate(([cx, cy]) => {
      const c = document.querySelector("#unity-canvas");
      const r = c.getBoundingClientRect();
      return { x: r.left + cx * r.width / c.width, y: r.bottom - cy * r.height / c.height };
    }, [x + w / 2, y + h / 2]);
    const box = await element.boundingBox();
    await page.mouse.click(box.x + inFrame.x, box.y + inFrame.y);
    const copied = await frame
      .waitForFunction(() => document.documentElement.getAttribute("data-copied") === "1", null, { timeout: 5000 })
      .then(() => true, () => false);
    await page.waitForTimeout(300);
    await page.screenshot({ path: path.join(out, "frame-copy.png") });
    const text = await page.evaluate(() => navigator.clipboard.readText()).catch((e) => "(unreadable: " + e.message + ")");
    const how = await frame.evaluate(() => document.documentElement.getAttribute("data-copy-path"));
    if (!copied) {
      failures.push("the Copy button didn't copy inside the frame");
    } else if (how !== "fallback") {
      failures.push(`the copy went by ${how}, so the fallback wasn't what did it`);
    }
    if (!text.startsWith("Liminal Leap daily")) {
      failures.push("the clipboard holds " + JSON.stringify(text.slice(0, 80)));
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} frame-copy${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// The save lives in the browser's storage: a daily played to its end is still counted on the
// title after the page reloads.
async function saveReload(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const day = dayFor("office");
  await context.addInitScript((target) => {
    const Real = Date;
    const offset = target - Real.now();
    class Shifted extends Real {
      constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
      static now() { return Real.now() + offset; }
    }
    globalThis.Date = Shifted;
  }, day.getTime());
  const ready = () => page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
  const runs = () => page.evaluate(() => document.documentElement.getAttribute("data-daily-runs"));
  try {
    await page.goto(url);
    await ready();
    await page.waitForTimeout(1500);
    const before = await runs();
    if (before !== "0") {
      failures.push(`a fresh browser's title counts ${before} daily runs`);
    }
    await page.focus("canvas");
    await page.keyboard.press("Enter");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 60000 });
    await page.waitForTimeout(2000); // the storage write is asynchronous
    await page.reload();
    await ready();
    await page.waitForTimeout(1500);
    const after = await runs();
    if (!(Number(after) >= 1)) {
      failures.push(`after a daily and a reload the title counts ${after} daily runs`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} save-reload${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A story visit ends untouched; the card and the save carry the numbered log.
async function visitNote(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const ready = () => page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
  const visit = () => page.evaluate(() => document.documentElement.getAttribute("data-visit"));
  const note = () => page.evaluate(() => document.documentElement.getAttribute("data-note"));
  const waitVisit = (n) => page.waitForFunction((want) => document.documentElement.getAttribute("data-visit") === want, String(n), { timeout: 180000 });
  const LINE = /^(STRUCK|LOST FOOTING|REACHED) AT \d+ M$/;
  try {
    await page.goto(url);
    await ready();
    await page.waitForTimeout(1500);
    if ((await visit()) !== null) {
      failures.push(`a fresh browser's page already carries visit ${await visit()}`);
    }
    await page.focus("canvas");
    await page.keyboard.press("Space");
    await waitVisit(1);
    if (!LINE.test((await note()) || "")) {
      failures.push(`the first visit's line reads "${await note()}"`);
    }
    await page.waitForTimeout(2000); // the card fades in, and the storage write is asynchronous
    await page.screenshot({ path: path.join(out, "visit-note-1.png") });

    // Space on the card goes back in, and the next death is the next visit.
    await page.keyboard.press("Space");
    await waitVisit(2);
    if (!LINE.test((await note()) || "")) {
      failures.push(`the second visit's line reads "${await note()}"`);
    }
    await page.waitForTimeout(2500);
    await page.screenshot({ path: path.join(out, "visit-note-2.png") });

    // The count is in the save, so a reload goes on from it rather than back to 1.
    await page.reload();
    await ready();
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Space");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-visit") !== null, null, { timeout: 180000 });
    const after = await visit();
    if (after !== "3") {
      failures.push(`after a reload the next visit is ${after}, not 3`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} visit-note${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// F on the title turns the flashing down without starting a run, and it's kept for the next
// visit: the title tells a player to do exactly this before anything flickers.
async function titleOptions(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const attr = (name) => page.evaluate((n) => document.documentElement.getAttribute(n), name);
  const ready = () => page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
  try {
    await page.goto(url);
    await ready();
    await page.waitForTimeout(1500);
    if (await attr("data-reduced-flashing") !== "0") {
      failures.push(`a fresh browser's title shows reduced flashing ${await attr("data-reduced-flashing")}`);
    }
    await page.focus("canvas");
    await page.keyboard.press("f");
    await page.waitForTimeout(1500);
    if (await attr("data-run") !== "title" || await attr("data-runs") !== null) {
      failures.push(`F on the title started ${await attr("data-run")}`);
    }
    if (await attr("data-reduced-flashing") !== "1") {
      failures.push(`F on the title left reduced flashing ${await attr("data-reduced-flashing")}`);
    }
    if (await attr("data-post") !== "on" || !(await attr("data-grade") || "").startsWith("none:")) {
      failures.push(`a fresh title's colour grade reads ${await attr("data-post")} ${await attr("data-grade")}`);
    }
    await page.keyboard.press("g");
    await page.waitForTimeout(1500);
    if (await attr("data-run") !== "title" || await attr("data-runs") !== null) {
      failures.push(`G on the title started ${await attr("data-run")}`);
    }
    if (await attr("data-post") !== "off") {
      failures.push(`G on the title left the colour grade ${await attr("data-post")}`);
    }
    await page.screenshot({ path: path.join(out, "title-options.png") });
    await page.reload();
    await ready();
    await page.waitForTimeout(1500);
    if (await attr("data-reduced-flashing") !== "1") {
      failures.push(`after a reload reduced flashing is ${await attr("data-reduced-flashing")}`);
    }
    if (await attr("data-post") !== "off") {
      failures.push(`after a reload the colour grade is ${await attr("data-post")}`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} title-options${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// K saves the frame with a caption under it, on the title and in a run, and starts nothing.
async function photo(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, acceptDownloads: true });
  const page = await context.newPage();
  const failures = [];
  const attr = (name) => page.evaluate((n) => document.documentElement.getAttribute(n), name);
  const take = async (label) => {
    const canvas = await page.evaluate(() => { const c = document.querySelector("#unity-canvas"); return [c.width, c.height]; });
    const waiting = page.waitForEvent("download", { timeout: 20000 });
    await page.keyboard.press("k");
    // Before the download lands: the toast is up for about a second.
    await page.waitForTimeout(250);
    await page.screenshot({ path: path.join(out, `photo-${label}-toast.png`) });
    const download = await waiting;
    const file = await download.path();
    const bytes = fs.readFileSync(file);
    fs.writeFileSync(path.join(out, `photo-${label}.png`), bytes);
    const png = bytes.subarray(0, 8).toString("hex") === "89504e470d0a1a0a";
    const width = bytes.readUInt32BE(16);
    const height = bytes.readUInt32BE(20);
    console.log(`  ${label}: ${download.suggestedFilename()}, ${width}x${height} (canvas ${canvas.join("x")}), ${bytes.length} bytes, caption ${JSON.stringify(await attr("data-photo-caption"))}`);
    if (!png || !/\.png$/.test(download.suggestedFilename())) {
      failures.push(`${label}: not a PNG download (${download.suggestedFilename()})`);
    }
    if (width < canvas[0] || height <= canvas[1]) {
      failures.push(`${label}: ${width}x${height} is no taller than the canvas ${canvas.join("x")}`);
    }
    // The frame above the caption has to be a picture, and the caption has to be drawn.
    const look = await page.evaluate(async ([b64, frameHeight]) => {
      const img = new Image();
      img.src = "data:image/png;base64," + b64;
      await img.decode();
      const c = document.createElement("canvas");
      c.width = img.width;
      c.height = img.height;
      const x = c.getContext("2d");
      x.drawImage(img, 0, 0);
      const luma = (y0, y1) => {
        const d = x.getImageData(0, y0, img.width, y1 - y0).data;
        let sum = 0, sq = 0, n = 0, max = 0;
        for (let i = 0; i < d.length; i += 28) {
          const l = 0.2126 * d[i] + 0.7152 * d[i + 1] + 0.0722 * d[i + 2];
          sum += l; sq += l * l; n++; max = Math.max(max, l);
        }
        const mean = sum / n;
        return { spread: Math.sqrt(Math.max(0, sq / n - mean * mean)), max };
      };
      return { frame: luma(0, frameHeight), caption: luma(frameHeight, img.height) };
    }, [bytes.toString("base64"), canvas[1]]);
    if (look.frame.spread < 3) {
      failures.push(`${label}: the frame is flat (spread ${look.frame.spread.toFixed(1)})`);
    }
    if (look.caption.max < 120) {
      failures.push(`${label}: no caption drawn (brightest ${look.caption.max.toFixed(0)})`);
    }
    return await attr("data-photo-caption");
  };
  try {
    await page.goto(url);
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    const titleCaption = await take("title");
    if (await attr("data-run") !== "title" || await attr("data-runs") !== null) {
      failures.push(`K on the title started ${await attr("data-run")}`);
    }
    if (!(titleCaption || "").startsWith("LIMINAL LEAP/VISITOR ")) {
      failures.push(`the title's caption reads ${JSON.stringify(titleCaption)}`);
    }
    await page.keyboard.press("Enter");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
    await page.waitForTimeout(2500);
    const runCaption = await take("run");
    if (!/^[A-Z' ]+\/VISITOR \d+ {2}(NO VISITS|1 VISIT|\d+\+? VISITS) FILED$/.test(runCaption || "") || (runCaption || "").startsWith("LIMINAL LEAP")) {
      failures.push(`the run's caption reads ${JSON.stringify(runCaption)}`);
    }
    // Back on the title the place is no one's: the caption mustn't keep the run's.
    await page.keyboard.press("p");
    await page.waitForTimeout(500);
    await page.keyboard.press("t");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-run") === "title", null, { timeout: 30000 });
    await page.waitForTimeout(2000);
    const backCaption = await take("back");
    if (!(backCaption || "").startsWith("LIMINAL LEAP/VISITOR ")) {
      failures.push(`back on the title the caption reads ${JSON.stringify(backCaption)}`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} photo${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// The mean colour of a capture, to tell a graded frame from a plain one.
async function meanColour(context, png) {
  const page = await context.newPage();
  const value = await page.evaluate(async (b64) => {
    const bytes = Uint8Array.from(atob(b64), (c) => c.charCodeAt(0));
    const bmp = await createImageBitmap(new Blob([bytes], { type: "image/png" }));
    const c = document.createElement("canvas");
    c.width = bmp.width;
    c.height = bmp.height;
    const g = c.getContext("2d");
    g.drawImage(bmp, 0, 0);
    const d = g.getImageData(0, 0, c.width, c.height).data;
    const sum = [0, 0, 0];
    for (let i = 0; i < d.length; i += 16) {
      sum[0] += d[i];
      sum[1] += d[i + 1];
      sum[2] += d[i + 2];
    }
    const n = d.length / 16;
    return sum.map((v) => v / n);
  }, png.toString("base64"));
  await page.close();
  return value;
}

// Each place leans its own way with the grade on (office green, school blue, house amber), and G takes it away.
const LEAN = {
  office: (c) => c[1] - (c[0] + c[2]) / 2,
  school: (c) => c[2] - c[0],
  house: (c) => c[0] - c[2],
};
async function postRun(browser, url) {
  let allOk = true;
  for (const place of PLACES) {
    const failures = [];
    const lean = {};
    for (const grade of ["on", "off"]) {
      const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
      const page = await context.newPage();
      await context.addInitScript((target) => {
        const Real = Date;
        const offset = target - Real.now();
        class Shifted extends Real {
          constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
          static now() { return Real.now() + offset; }
        }
        globalThis.Date = Shifted;
      }, dayFor(place).getTime());
      try {
        await page.goto(url);
        await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
        await page.waitForTimeout(1500);
        await page.focus("canvas");
        if (grade === "off") {
          await page.keyboard.press("g");
          await page.waitForTimeout(500);
        }
        await page.keyboard.press("Enter");
        await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
        // Early: a release run with nobody at the keys ends in about five seconds, on a card.
        await page.waitForTimeout(2500);
        const post = await page.evaluate(() => document.documentElement.getAttribute("data-post"));
        const named = (await page.evaluate(() => document.documentElement.getAttribute("data-grade"))) || "";
        if (post !== grade) {
          failures.push(`with the grade ${grade} the page says ${post}`);
        }
        if (grade === "on" && !named.startsWith(place + ":")) {
          failures.push(`the grade reads ${named}, not ${place}'s`);
        }
        const png = await page.screenshot({ path: path.join(out, `post-${place}-${grade}.png`) });
        lean[grade] = LEAN[place](await meanColour(context, png));
      } catch (e) {
        failures.push(String(e.message || e).split("\n")[0]);
      }
      await context.close();
    }
    if (lean.on !== undefined && lean.off !== undefined) {
      console.log(`  ${place}: leans ${lean.on.toFixed(1)} graded, ${lean.off.toFixed(1)} plain`);
      if (lean.on - lean.off < 3) {
        failures.push(`the graded frame leans ${lean.on.toFixed(1)}, the plain one ${lean.off.toFixed(1)}`);
      }
    }
    console.log(`${failures.length ? "FAIL" : "ok  "} post ${place}${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
    allOk = allOk && failures.length === 0;
  }
  return allOk;
}

// A release build ignores the test pilot's address: nothing on the page says it's on.
async function pilotOff(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  try {
    await page.goto(url + "?pilot");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    if (await page.evaluate(() => document.documentElement.getAttribute("data-pilot")) !== null) {
      failures.push("a release build turned the test pilot on");
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-off${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A development build with the test pilot: the story is played until the office lets it out,
// through laps, and the place's share line is copied from the summary.
async function pilotOffice(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, permissions: ["clipboard-read", "clipboard-write"] });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  try {
    await page.goto(url + "?pilot");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Space");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
    if (await attr("data-pilot") !== "1") {
      failures.push("the test pilot isn't on; is this a development build?");
    }
    // Out of the office arms the summary's copy; laps on the way mark data-laps.
    const gotOut = await page
      .waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 420000, polling: 1000 })
      .then(() => true, () => false);
    await page.screenshot({ path: path.join(out, "pilot-office.png") });
    if (!gotOut) {
      failures.push(`never got out of the office: runs ${await attr("data-runs")}, laps ${await attr("data-laps")}`);
    } else {
      const [x, y, w, h] = (await attr("data-copy-target")).split(",").map(Number);
      const at = await page.evaluate(([cx, cy]) => {
        const c = document.querySelector("#unity-canvas");
        const r = c.getBoundingClientRect();
        return { x: r.left + cx * r.width / c.width, y: r.bottom - cy * r.height / c.height };
      }, [x + w / 2, y + h / 2]);
      await page.waitForTimeout(800);
      await page.mouse.click(at.x, at.y);
      await page.waitForTimeout(800);
      const text = await page.evaluate(() => navigator.clipboard.readText()).catch(() => "");
      if (!text.startsWith("Liminal Leap \u00B7 the office")) {
        failures.push("the place's line reads " + JSON.stringify(text.slice(0, 60)));
      }
      if (await attr("data-runs") !== "1") {
        failures.push(`the pilot died on the way: runs ${await attr("data-runs")}`);
      }
      console.log(`  laps ${await attr("data-laps")}, line: ${JSON.stringify(text.split("\n").slice(0, 3).join(" | "))}`);
      // The fixed corridor is on for players: every lap of the office laid alike.
      const layouts = (await attr("data-lap-layouts") || "").split(",").filter((s) => s);
      console.log(`  layouts ${layouts.join(" ")}`);
      if (layouts.length < 2 || new Set(layouts).size !== 1) {
        failures.push(`the office's laps weren't laid alike: ${layouts.join(" ")}`);
      }

      // The pursuer's early cue is centred and the later ones lean into the lane it attacks.
      const cues = (await attr("data-pans") || "").split("|").filter((s) => s).map((c) => c.split(":"));
      console.log(`  cues ${cues.map((c) => c.join(":")).join(" ")}`);
      const sign = { Left: -1, Centre: 0, Right: 1 };
      for (const [phase, lane, pan] of cues) {
        const want = phase === "Warning" ? 0 : sign[lane] * 0.9;
        if (Math.abs(Number(pan) - want) > 0.05) {
          failures.push(`the ${phase} cue for ${lane} panned ${pan}, not ${want}`);
        }
      }
      if (!cues.some(([phase]) => phase === "Telegraph")) {
        failures.push("the pursuer played no attack cue on the way out of the office");
      }
      if (!cues.some(([phase, lane]) => phase !== "Warning" && lane !== "Centre")) {
        failures.push("no attack cue leaned into a side lane");
      }

      // The hum falls and drops in pitch with a dropout, so its range over a lap is wide.
      const hum = (await attr("data-hum") || "").split(":").map(Number);
      console.log(`  hum ${hum.join(":")}`);
      if (hum.length !== 5 || hum.some((n) => Number.isNaN(n))) {
        failures.push(`the hum left no marks: ${JSON.stringify(await attr("data-hum"))}`);
      } else {
        const [vLow, vHigh, pLow, pHigh, dropouts] = hum;
        if (dropouts < 1) {
          failures.push("no dropout began on the way out of the office");
        } else if (!(vLow < 0.6 * vHigh)) {
          failures.push(`the hum never dipped: volume ${vLow} to ${vHigh}`);
        }
        if (dropouts >= 1 && !(pLow < pHigh - 0.05)) {
          failures.push(`the hum's pitch never dipped: ${pLow} to ${pHigh}`);
        }
      }
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-office${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// The ceiling strips' real lights: at most four lit, near the player, the set changing as they pass.
async function pilotLights(browser, url) {
  let allOk = true;
  for (const place of PLACES) {
    const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
    const page = await context.newPage();
    const failures = [];
    await context.addInitScript((target) => {
      const Real = Date;
      const offset = target - Real.now();
      class Shifted extends Real {
        constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
        static now() { return Real.now() + offset; }
      }
      globalThis.Date = Shifted;
    }, dayFor(place).getTime());
    try {
      await page.goto(url + "?pilot");
      await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
      await page.waitForTimeout(1500);
      await page.focus("canvas");
      await page.keyboard.press("Enter");
      await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
      await page.waitForTimeout(12000);
      await page.screenshot({ path: path.join(out, `pilot-lights-${place}.png`) });
      await page.waitForTimeout(12000);
      const seen = ((await page.evaluate(() => document.documentElement.getAttribute("data-lights-seen"))) || "").split("|").filter((m) => m);
      const marks = seen.map((m) => m.split(":").map(Number));
      const most = Math.max(0, ...marks.map((m) => m[0]));
      const farthest = Math.max(0, ...marks.map((m) => m[2]));
      console.log(`  ${place}: ${seen.length} marks, at most ${most} lit, the farthest ${farthest} m, last ${seen[seen.length - 1]}`);
      if (!seen.length) {
        failures.push("the page never marked the lights; is this a development build?");
      } else {
        if (most > 4) {
          failures.push(`${most} lights lit, more than the pool of four`);
        }
        if (most < 3) {
          failures.push(`at most ${most} lights lit, expected pools of at least three`);
        }
        if (farthest > 40) {
          failures.push(`a lit strip ${farthest} m from the player`);
        }
        if (new Set(seen).size < 4) {
          failures.push(`the lit set never changed as the player passed: ${seen.join(" ")}`);
        }

        // A cone under each lit strip: some showing, none brighter than the ceiling.
        const shafts = ((await page.evaluate(() => document.documentElement.getAttribute("data-shafts"))) || "").split(":").map(Number);
        console.log(`  ${place}: shafts now ${shafts[0]}, at most ${shafts[1]}, strongest alpha ${shafts[2]}`);
        if (shafts.length < 3 || shafts.some((v) => Number.isNaN(v))) {
          failures.push("the page never marked the light shafts");
        } else {
          if (shafts[1] < most) {
            failures.push(`${most} lights lit but at most ${shafts[1]} shafts showed`);
          }
          if (shafts[1] > 4) {
            failures.push(`${shafts[1]} shafts showed, more than the pool of four`);
          }
          if (!(shafts[2] > 0.02) || shafts[2] > 0.14 + 0.0005) {
            failures.push(`the strongest shaft's alpha was ${shafts[2]}, outside 0.02 to 0.14`);
          }
        }

        // Lit as these runs are, there is no dark to adapt to; `pilot-dark` has one.
        const exposure = Number(await page.evaluate(() => document.documentElement.getAttribute("data-exposure")) || 1);
        if (exposure > 1.05) {
          failures.push(`${place}'s picture was brightened to ${exposure} with no dark to adapt to`);
        }
      }
    } catch (e) {
      failures.push(String(e.message || e).split("\n")[0]);
    }
    await context.close();
    console.log(`${failures.length ? "FAIL" : "ok  "} pilot-lights ${place}${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
    allOk = allOk && failures.length === 0;
  }
  return allOk;
}

// The school with its lights stalled: the eyes adapt, so the picture brightens over a few seconds.
async function pilotDark(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  await context.addInitScript((target) => {
    const Real = Date;
    const offset = target - Real.now();
    class Shifted extends Real {
      constructor(...a) { if (a.length === 0) { super(Real.now() + offset); } else { super(...a); } }
      static now() { return Real.now() + offset; }
    }
    globalThis.Date = Shifted;
  }, dayFor("school").getTime());
  try {
    await page.goto(url + "?pilot&dark");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Enter");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
    await page.waitForTimeout(3000);
    await page.screenshot({ path: path.join(out, "pilot-dark-early.png") });
    const early = Number(await attr("data-exposure") || 1);
    await page.waitForTimeout(22000);
    await page.screenshot({ path: path.join(out, "pilot-dark-late.png") });
    const late = Number(await attr("data-exposure") || 1);
    console.log(`  exposure ${early} at 3 s, ${late} at 25 s`);
    if (!(late > 1.2)) {
      failures.push(`the picture was brightened only to ${late} in the dark`);
    }
    if (!(early < late)) {
      failures.push(`the eyes didn't adapt over time: ${early} then ${late}`);
    }
    // The number alone says nothing if the pass isn't drawing; the shader's effect is read off the captures.
    if ((await attr("data-post")) !== "on") {
      failures.push(`the post pass was ${await attr("data-post")}, so the exposure had nothing to act on`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-dark${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A mean absolute difference between two screenshots' luma inside the mirror's panel, on 10 px
// block averages so the film grain, new every frame, washes out.
async function frameDiff(context, a, b) {
  const page = await context.newPage();
  const value = await page.evaluate(async ([x, y]) => {
    const load = async (b64) => {
      const bytes = Uint8Array.from(atob(b64), (c) => c.charCodeAt(0));
      const bmp = await createImageBitmap(new Blob([bytes], { type: "image/png" }));
      const c = document.createElement("canvas");
      c.width = bmp.width;
      c.height = bmp.height;
      const g = c.getContext("2d");
      g.drawImage(bmp, 0, 0);
      return g.getImageData(0, 0, c.width, c.height);
    };
    const [pi, qi] = [await load(x), await load(y)];
    const [p, q, width, height] = [pi.data, qi.data, pi.width, pi.height];
    // The panel's inside, as fractions of the frame, with the bezel left out.
    const [x0, x1, y0, y1] = [Math.floor(width * 0.22), Math.floor(width * 0.78), Math.floor(height * 0.27), Math.floor(height * 0.75)];
    const luma = (d, i) => d[i] * 0.3 + d[i + 1] * 0.59 + d[i + 2] * 0.11;
    const step = 10;
    let sum = 0;
    let n = 0;
    for (let by = y0; by + step <= y1; by += step) {
      for (let bx = x0; bx + step <= x1; bx += step) {
        let sp = 0;
        let sq = 0;
        for (let yy = by; yy < by + step; yy++) {
          for (let xx = bx; xx < bx + step; xx++) {
            const i = (yy * width + xx) * 4;
            sp += luma(p, i);
            sq += luma(q, i);
          }
        }
        sum += Math.abs(sp - sq) / (step * step);
        n++;
      }
    }
    return sum / n;
  }, [a.toString("base64"), b.toString("base64")]);
  await page.close();
  return value;
}

// The stretch is fixed at the office's pieces 12 to 15 so lap 0 (clean) and lap 1 line up. A screenshot
// diff is too noisy to gate on, so the game counts wrong parts in each camera's view and the frame
// difference is only printed; the ceiling's kinds are checked too, to say how much of them the mirror sees.
// Behind views are only drawn for what reads in the mirror; the ceiling's kinds are checked here too,
// forced, to say how much of them it sees.
const MIRROR_KINDS = ["WrongLight", "HangingPillars", "LowLights", "WallDoor", "WallNotice", "DeadStrip"];
const MIRROR_MIN = { WallDoor: 3, WallNotice: 3, DeadStrip: 3 };
async function pilotMirror(browser, url) {
  let allOk = true;
  for (const kind of MIRROR_KINDS) {
    const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
    const page = await context.newPage();
    const failures = [];
    const grabs = {};
    let wrongAhead = 0;
    let seenAhead = 0;
    let seenBehindClean = 0;
    let seenBehind = 0;
    let fewestAhead = 99;
    try {
      await page.goto(`${url}?pilot&fixedlaps&lookback&anomaly=${kind}:Behind&stretch=12`);
      await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
      await page.waitForTimeout(1500);
      await page.focus("canvas");
      await page.keyboard.press("Space");
      await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
      const wanted = ["0:5", "0:15", "1:5", "1:15"];
      let last = "";
      const until = Date.now() + 240000;
      while (Object.keys(grabs).length < wanted.length && Date.now() < until) {
        const mark = (await page.evaluate(() => document.documentElement.getAttribute("data-piece"))) || "";
        if (mark && mark !== last) {
          last = mark;
          const [lap, at, anomaly, shows, ends, ahead, behindView, aheadView, laidAhead] = mark.split(":");
          wrongAhead = Math.max(wrongAhead, Number(ahead));
          // Mid-lap only: the last pieces before an exit have nothing laid past it.
          if ((Number(lap) > 0 || Number(at) > 2) && Number(at) <= 20) {
            fewestAhead = Math.min(fewestAhead, Number(laidAhead));
          }
          seenAhead = Math.max(seenAhead, Number(aheadView));
          if (lap === "0") {
            seenBehindClean = Math.max(seenBehindClean, Number(behindView));
          } else if (ends === "1") {
            seenBehind = Number(behindView);
          }
          const key = `${lap}:${at}`;
          if (wanted.includes(key) && !grabs[key]) {
            grabs[key] = await page.screenshot({ path: path.join(out, `pilot-mirror-${kind}-${key.replace(":", "-")}.png`) });
            if (key === "1:15") {
              if (anomaly !== kind || shows !== "Behind" || ends !== "1") {
                failures.push(`the stretch's last piece reads ${mark}`);
              }
            }
          }
        }
        await page.waitForTimeout(40);
      }
      if (Object.keys(grabs).length < wanted.length) {
        failures.push(`only reached ${Object.keys(grabs).join(" ") || "nothing"} of ${wanted.join(" ")}`);
      } else {
        const noise = await frameDiff(context, grabs["0:5"], grabs["1:5"]);
        const shown = await frameDiff(context, grabs["0:15"], grabs["1:15"]);
        // The frames differ by where the screenshot landed as much as by the anomaly, so the numbers
        // are only printed; the captures are for a person to look at.
        console.log(`  ${kind}: frames differ ${shown.toFixed(2)} (two laps' same piece before it: ${noise.toFixed(2)}); wrong parts the mirror sees ${seenBehind}, ahead ${seenAhead}, wrong pieces ahead ${wrongAhead}, fewest pieces laid ahead mid-lap ${fewestAhead}`);
        if (wrongAhead !== 0) {
          failures.push(`${wrongAhead} pieces ahead already carried it`);
        }
        if (seenAhead !== 0) {
          failures.push(`the view ahead saw ${seenAhead} wrong parts`);
        }
        // Track kept behind for the mirror mustn't eat the corridor laid in front: 8 are asked for.
        if (fewestAhead < 6) {
          failures.push(`only ${fewestAhead} pieces were laid ahead at the fewest`);
        }
        if (seenBehindClean !== 0) {
          failures.push(`the clean lap showed the mirror ${seenBehindClean} wrong parts`);
        }
        if (kind === "WallNotice") {
          // The words on the wall come from the visit log; a fresh save has filed none.
          const words = (await page.evaluate(() => document.documentElement.getAttribute("data-notice"))) || "";
          console.log(`  notice: ${JSON.stringify(words)}`);
          if (!/^NOTICE {2}THE [A-Z]+\/.*VISIT/.test(words)) {
            failures.push(`the notice reads ${JSON.stringify(words)}`);
          }
        }
        const least = MIRROR_MIN[kind] || 3;
        if (seenBehind < least) {
          failures.push(`the mirror saw ${seenBehind} wrong parts at the end of its stretch, fewer than ${least}`);
        }
      }
    } catch (e) {
      failures.push(String(e.message || e).split("\n")[0]);
    }
    await context.close();
    console.log(`${failures.length ? "FAIL" : "ok  "} pilot-mirror ${kind}${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
    allOk = allOk && failures.length === 0;
  }
  return allOk;
}

// The same anomalies shown ahead, so the mirror check isn't passing for want of anything to see.
async function pilotAhead(browser, url) {
  let allOk = true;
  for (const kind of MIRROR_KINDS) {
    const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
    const page = await context.newPage();
    const failures = [];
    let seen = -1;
    try {
      await page.goto(`${url}?pilot&fixedlaps&lookback&anomaly=${kind}:Ahead&stretch=12`);
      await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
      await page.waitForTimeout(1500);
      await page.focus("canvas");
      await page.keyboard.press("Space");
      await page.waitForFunction(() => document.documentElement.getAttribute("data-runs") !== null, null, { timeout: 60000 });
      let last = "";
      const until = Date.now() + 240000;
      while (seen < 0 && Date.now() < until) {
        const mark = (await page.evaluate(() => document.documentElement.getAttribute("data-piece"))) || "";
        if (mark && mark !== last) {
          last = mark;
          const [lap, at, , , , , , aheadView] = mark.split(":");
          if (lap === "1" && at === "11") {
            seen = Number(aheadView);
            await page.waitForTimeout(100);
            await page.screenshot({ path: path.join(out, `pilot-ahead-${kind}.png`) });
          }
        }
        await page.waitForTimeout(40);
      }
      if (seen < 0) {
        failures.push("never reached the piece before the stretch on lap 1");
      } else {
        console.log(`  ${kind}: wrong parts the view ahead sees ${seen}`);
        if (seen < 1) {
          failures.push("the view ahead saw none of an anomaly laid ahead");
        }
      }
    } catch (e) {
      failures.push(String(e.message || e).split("\n")[0]);
    }
    await context.close();
    console.log(`${failures.length ? "FAIL" : "ok  "} pilot-ahead ${kind}${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
    allOk = allOk && failures.length === 0;
  }
  return allOk;
}

// The fixed corridor flag under the pilot: every lap of the office is laid the same, whether it
// follows a reset or rolls on from the last.
async function pilotFixed(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  try {
    await page.goto(url + "?pilot&fixedlaps");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Space");
    // Starting over in the office, once this run has marked its map, shows the place's card with
    // what was marked.
    await page.waitForFunction(() => {
      const r = document.documentElement;
      return Number(r.getAttribute("data-map-marks")) >= 2 || r.getAttribute("data-copy-target") !== null;
    }, null, { timeout: 300000, polling: 250 }).catch(() => {});
    if ((await attr("data-copy-target")) === null) {
      await page.keyboard.down("r");
      await page.waitForTimeout(1200);
      await page.keyboard.up("r");
    }
    const card = await page
      .waitForFunction(() => document.documentElement.getAttribute("data-plan") === "card", null, { timeout: 15000 })
      .then(() => true, () => false);
    await page.waitForTimeout(800);
    await page.screenshot({ path: path.join(out, "pilot-plan-card.png") });
    if (!card) {
      failures.push(`the place card drew no plan after a start over: marks ${await attr("data-map-marks")}`);
    }
    // Three laps laid, or out of the office with what it laid.
    await page.waitForFunction(() => {
      const r = document.documentElement;
      return (r.getAttribute("data-lap-layouts") || "").split(",").filter((s) => s).length >= 3 || r.getAttribute("data-copy-target") !== null;
    }, null, { timeout: 420000, polling: 1000 }).catch(() => {});
    const layouts = (await attr("data-lap-layouts") || "").split(",").filter((s) => s);
    console.log(`  layouts ${layouts.join(" ")}, laps ${await attr("data-laps")}`);
    if (layouts.length < 2) {
      failures.push(`only ${layouts.length} lap laid`);
    } else if (new Set(layouts).size !== 1) {
      failures.push("the laps were laid differently");
    }
    // Passing a fixed lap's pieces marks the place's map: its floor at least, and landmarks.
    const marks = Number(await attr("data-map-marks"));
    console.log(`  map marks ${marks}`);
    if (!(marks >= 2)) {
      failures.push(`the map gained ${marks} marks on a fixed corridor`);
    }
    // Each lap has its fork, and the pilot takes the way on.
    const forks = Number(await attr("data-forks"));
    console.log(`  forks ${forks}, loops ${await attr("data-loops")}`);
    if (!(forks >= 1) || (await attr("data-loops")) !== "0") {
      failures.push(`forks ${forks}, loops ${await attr("data-loops")}: the way on wasn't taken`);
    }
    // And the summary, once out of the office.
    const summary = await page
      .waitForFunction(() => {
        const r = document.documentElement;
        return r.getAttribute("data-copy-target") !== null && r.getAttribute("data-plan") === "summary";
      }, null, { timeout: 300000, polling: 1000 })
      .then(() => true, () => false);
    await page.waitForTimeout(1200);
    await page.screenshot({ path: path.join(out, "pilot-plan-summary.png") });
    if (!summary) {
      failures.push(`the summary drew no plan: plan ${await attr("data-plan")}, runs ${await attr("data-runs")}`);
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-fixed${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A wrong call: the pilot runs past the office's first exit, which is clean, so the lap starts
// again with the count lost; it then plays on and gets out, and the line says one call was wrong.
async function pilotWrong(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, permissions: ["clipboard-read", "clipboard-write"] });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  try {
    await page.goto(url + "?pilot&wrongcall");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Space");
    const gotOut = await page
      .waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 420000, polling: 1000 })
      .then(() => true, () => false);
    await page.screenshot({ path: path.join(out, "pilot-wrong.png") });
    if (!gotOut) {
      failures.push(`never got out of the office after a wrong call: runs ${await attr("data-runs")}, laps ${await attr("data-laps")}`);
    } else {
      const [x, y, w, h] = (await attr("data-copy-target")).split(",").map(Number);
      const at = await page.evaluate(([cx, cy]) => {
        const c = document.querySelector("#unity-canvas");
        const r = c.getBoundingClientRect();
        return { x: r.left + cx * r.width / c.width, y: r.bottom - cy * r.height / c.height };
      }, [x + w / 2, y + h / 2]);
      await page.waitForTimeout(800);
      await page.mouse.click(at.x, at.y);
      await page.waitForTimeout(800);
      const text = await page.evaluate(() => navigator.clipboard.readText()).catch(() => "");
      const lines = text.split("\n");
      console.log(`  laps ${await attr("data-laps")}, line: ${JSON.stringify(lines.slice(0, 3).join(" | "))}`);
      if (!(lines[1] || "").startsWith("\u2B1B")) {
        failures.push("the strip doesn't open with a wrong call: " + JSON.stringify(lines[1] || ""));
      }
      if (!/ 1 wrong$/.test(lines[2] || "")) {
        failures.push("the line doesn't say one call was wrong: " + JSON.stringify(lines[2] || ""));
      }
      if (await attr("data-runs") !== "1") {
        failures.push(`the pilot died on the way: runs ${await attr("data-runs")}`);
      }
      // The wrong call sent the lap back to its start, which the page counts.
      if (!(Number(await attr("data-laps")) >= 1)) {
        failures.push(`the lap wasn't started again after the wrong call: laps ${await attr("data-laps")}`);
      }
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-wrong${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A fixed corridor's looping door, taken once: the detour lays the stretch before the fork again
// and offers the fork again, and counts for nothing, so the lap is still the lap.
async function pilotLoop(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  const until = (test, timeout) => page.waitForFunction(test, null, { timeout, polling: 250 }).then(() => true, () => false);
  try {
    await page.goto(url + "?pilot&fixedlaps&loopdoor");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Space");

    if (!(await until(() => document.documentElement.getAttribute("data-loops") === "1", 300000))) {
      failures.push(`never took the looping door: forks ${await attr("data-forks")}`);
    } else {
      const lapsAtLoop = await attr("data-laps");
      await page.waitForTimeout(1500);
      await page.screenshot({ path: path.join(out, "pilot-loop.png") });
      if (!(await until(() => Number(document.documentElement.getAttribute("data-forks")) >= 2, 120000))) {
        failures.push("the fork wasn't offered again after the detour");
      }
      console.log(`  laps ${lapsAtLoop} at the loop, ${await attr("data-laps")} back at the fork`);
      // The looped lap hashes as the clean laps after it, so the detour's pieces were left out.
      // The pilot loops once in the page's life, so a later lap's fork goes the way on.
      await until(() => {
        const r = document.documentElement;
        return (r.getAttribute("data-lap-layouts") || "").split(",").filter((s) => s).length >= 2 || r.getAttribute("data-copy-target") !== null;
      }, 300000);
      const layouts = (await attr("data-lap-layouts") || "").split(",").filter((s) => s);
      const lastLoops = await attr("data-loops");
      console.log(`  layouts ${layouts.join(" ")}, loops at the last fork ${lastLoops}`);
      if (layouts.length < 2 || new Set(layouts).size !== 1) {
        failures.push(`the looped lap's layout differs: ${layouts.join(" ")}`);
      }
      if (lastLoops !== "0") {
        failures.push("no clean lap to compare: the pilot looped again");
      }
      if (!(await until(() => document.documentElement.getAttribute("data-copy-target") !== null, 300000))) {
        failures.push(`never got out of the office after the detour: laps ${await attr("data-laps")}`);
      }
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-loop${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// A place's map is kept in the save: out of the office on its fixed corridor, a reload's title
// reads at least the marks the run left.
async function pilotMapReload(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] } });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  const ready = () => page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
  try {
    await page.goto(url + "?pilot");
    await ready();
    await page.waitForTimeout(1500);
    if ((await attr("data-saved-marks")) !== "0") {
      failures.push(`a fresh browser's save holds ${await attr("data-saved-marks")} map marks`);
    }
    await page.focus("canvas");
    await page.keyboard.press("Space");
    const left = await page
      .waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 300000, polling: 1000 })
      .then(() => true, () => false);
    if (!left) {
      failures.push("never got out of the office");
    } else {
      const marks = Number(await attr("data-map-marks"));
      await page.waitForTimeout(2000); // the storage write is asynchronous
      await page.reload();
      await ready();
      await page.waitForTimeout(1500);
      const saved = Number(await attr("data-saved-marks"));
      console.log(`  ${marks} marks in the run, ${saved} in the save after a reload`);
      if (!(marks >= 2) || !(saved >= marks)) {
        failures.push(`the run marked ${marks}, the reloaded save holds ${saved}`);
      }
    }
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-map-reload${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

// The whole story under the pilot: out of the office, the school and the house in turn, each
// place's line copied from its summary, with no death on the way, and back to the title.
const STORY = ["the office", "the school", "the house"];

async function pilotStory(browser, url) {
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, permissions: ["clipboard-read", "clipboard-write"] });
  const page = await context.newPage();
  const failures = [];
  const attr = (n) => page.evaluate((name) => document.documentElement.getAttribute(name), n);
  const started = Date.now();
  try {
    await page.goto(url + "?pilot");
    await page.waitForFunction(() => document.documentElement.getAttribute("data-ready") === "1", null, { timeout: 150000 });
    await page.waitForTimeout(1500);
    await page.focus("canvas");
    await page.keyboard.press("Space");

    for (let i = 0; i < STORY.length; i++) {
      const place = STORY[i];
      const left = await page
        .waitForFunction(() => document.documentElement.getAttribute("data-copy-target") !== null, null, { timeout: 300000, polling: 1000 })
        .then(() => true, () => false);
      if (!left) {
        failures.push(`never got out of ${place}: runs ${await attr("data-runs")}, laps ${await attr("data-laps")}`);
        break;
      }

      // One run per place: a death would have started another.
      if (await attr("data-runs") !== String(i + 1)) {
        failures.push(`died in ${place}: runs ${await attr("data-runs")}`);
      }

      // Each of the place's laps laid alike: the mark is cleared as each place starts.
      const own = (await attr("data-lap-layouts") || "").split(",").filter((s) => s);
      if (own.length < 2 || new Set(own).size !== 1) {
        failures.push(`${place}'s laps weren't laid alike: ${own.join(" ")}`);
      }

      // The house's summary lists the building's log and ends on the line about the one behind.
      if (i === STORY.length - 1) {
        const log = (await attr("data-log")) || "";
        const parts = log.split("|");
        console.log(`  ${place}'s log: ${JSON.stringify(log)}`);
        if (!/^VISIT 3   LEFT AT \d+ M$/.test(parts[parts.length - 2] || "") || parts[parts.length - 1] !== "THE ONE BEHIND YOU WAS AN EARLIER VISIT") {
          failures.push(`the house's summary lists ${JSON.stringify(log)}`);
        }
      } else if ((await attr("data-log")) !== null) {
        failures.push(`${place}'s summary listed the log`);
      }

      await page.waitForTimeout(800);
      await page.screenshot({ path: path.join(out, `pilot-story-${i + 1}.png`) });
      const [x, y, w, h] = (await attr("data-copy-target")).split(",").map(Number);
      const at = await page.evaluate(([cx, cy]) => {
        const c = document.querySelector("#unity-canvas");
        const r = c.getBoundingClientRect();
        return { x: r.left + cx * r.width / c.width, y: r.bottom - cy * r.height / c.height };
      }, [x + w / 2, y + h / 2]);
      await page.mouse.click(at.x, at.y);
      await page.waitForTimeout(800);
      const line = await page.evaluate(() => navigator.clipboard.readText()).catch(() => "");
      const lines = line.split("\n");
      console.log(`  ${place}: ${JSON.stringify(lines.slice(1, 3).join(" | "))}`);
      if (lines[0] !== "Liminal Leap \u00B7 " + place || !/ 0 wrong$/.test(lines[2] || "")) {
        failures.push(`${place}'s line reads ${JSON.stringify(line.slice(0, 80))}`);
      }

      // On to the next place, or from the last back to the title.
      await page.waitForTimeout(1200);
      await page.evaluate(() => document.documentElement.removeAttribute("data-lap-layouts"));
      await page.focus("canvas");
      await page.keyboard.press("Space");
      await page.waitForFunction(() => document.documentElement.getAttribute("data-copy-target") === null, null, { timeout: 20000 }).catch(() => {});
    }

    if (!failures.length) {
      await page.waitForFunction(() => document.documentElement.getAttribute("data-run") === "title", null, { timeout: 30000 })
        .catch(() => failures.push("the house didn't hand back to the title"));
    }
    console.log(`  ${Math.round((Date.now() - started) / 1000)} s in all`);
  } catch (e) {
    failures.push(String(e.message || e).split("\n")[0]);
  }
  await context.close();
  console.log(`${failures.length ? "FAIL" : "ok  "} pilot-story${failures.length ? "\n  " + failures.join("\n  ") : ""}`);
  return failures.length === 0;
}

(async () => {
  const server = await serve(path.resolve(root));
  const url = `http://127.0.0.1:${server.address().port}/index.html`;

  // A browser that won't start is setup, not a game that failed.
  let browser;
  try {
    browser = await chromium.launch({ args: ["--use-gl=angle", "--use-angle=swiftshader", "--enable-unsafe-swiftshader", "--mute-audio"] });
  } catch (e) {
    console.error("web-run: Chromium won't start: npx playwright@1.63.0 install chromium\n  " + String(e.message || e).split("\n")[0]);
    server.close();
    process.exit(2);
  }

  let ok = true;
  if (pilot) {
    const runs = { "pilot-office": pilotOffice, "pilot-fixed": pilotFixed, "pilot-wrong": pilotWrong, "pilot-loop": pilotLoop, "pilot-map-reload": pilotMapReload, "pilot-story": pilotStory, "pilot-mirror": pilotMirror, "pilot-ahead": pilotAhead, "pilot-lights": pilotLights, "pilot-dark": pilotDark };
    for (const name of Object.keys(runs)) {
      if (!only || only === name) {
        ok = (await runs[name](browser, url)) && ok;
      }
    }
    await browser.close();
    server.close();
    console.log(ok ? `web-run: the pilot got out, captures in ${out}` : "web-run: failed");
    process.exit(ok ? 0 : 1);
  }
  if (!only || only === "pilot-off") {
    ok = (await pilotOff(browser, url)) && ok;
  }
  if (!only || only === "post") {
    ok = (await postRun(browser, url)) && ok;
  }
  if (!only || only === "story") {
    ok = (await scenario(browser, url, "story", { key: "Space", expect: { mode: "story", place: "office" } })) && ok;
  }
  for (const place of PLACES) {
    if (!only || only === "daily-" + place) {
      const day = dayFor(place);
      ok = (await scenario(browser, url, "daily-" + place, { key: "Enter", day, expect: { mode: "daily", place } })) && ok;
    }
  }

  // localhost and 127.0.0.1 are different origins, as itch's page and its game host are.
  const port = server.address().port;
  const parent = `http://localhost:${port}/__parent.html?frame=` + encodeURIComponent(`http://127.0.0.1:${port}/index.html`);
  if (!only || only === "itch-frame") {
    ok = (await itchFrame(browser, parent)) && ok;
  }
  if (!only || only === "frame-copy") {
    ok = (await frameCopy(browser, parent)) && ok;
  }
  if (!only || only === "title-options") {
    ok = (await titleOptions(browser, url)) && ok;
  }
  if (!only || only === "photo") {
    ok = (await photo(browser, url)) && ok;
  }
  if (!only || only === "save-reload") {
    ok = (await saveReload(browser, url)) && ok;
  }
  if (!only || only === "visit-note") {
    ok = (await visitNote(browser, url)) && ok;
  }
  if (!only || only === "daily-copy") {
    ok = (await dailyCopy(browser, url)) && ok;
  }
  if (!only || only === "audio") {
    ok = (await audioWaits(browser, url)) && ok;
  }
  if (!only || only === "hidpi") {
    ok = (await hiDpi(browser, url)) && ok;
  }
  if (!only || only === "no-webgl2") {
    ok = (await noWebGL2(browser, url)) && ok;
  }
  if (!only || only === "title-click") {
    const day = dayFor("office");
    ok = (await scenario(browser, url, "title-click", { key: "Enter", day, click: true, expect: { mode: "daily", place: "office" } })) && ok;
  }

  await browser.close();
  server.close();
  console.log(ok ? `web-run: every run started, captures in ${out}` : "web-run: failed");
  process.exit(ok ? 0 : 1);
})();
