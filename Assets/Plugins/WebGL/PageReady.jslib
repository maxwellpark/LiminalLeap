// The page's sign that the game booted, which a check can wait on instead of a loading bar.
mergeInto(LibraryManager.library, {
  PageReadyMark: function () {
    document.documentElement.setAttribute("data-ready", "1");
  },

  // Counted too, so a check can wait for the next run rather than read the last one's.
  PageRunMark: function (mode, place) {
    var root = document.documentElement;
    root.setAttribute("data-run", UTF8ToString(mode));
    root.setAttribute("data-place", UTF8ToString(place));
    root.setAttribute("data-runs", String((parseInt(root.getAttribute("data-runs") || "0", 10)) + 1));
    root.setAttribute("data-laps", "0");
  },

  // Not counted as a run: data-runs stays as it was.
  PageTitleMark: function (dailyRuns, savedMarks) {
    var root = document.documentElement;
    root.setAttribute("data-run", "title");
    root.setAttribute("data-place", "none");
    root.setAttribute("data-daily-runs", String(dailyRuns));
    root.setAttribute("data-saved-marks", String(savedMarks));
  },

  // Unity's web audio waits for a gesture in this frame; a sound queued before that starts as
  // far in as the time already gone, so a short one is never heard.
  PageAudioRunning__deps: ["$WEBAudio"],
  PageAudioRunning: function () {
    var running = WEBAudio.audioContext !== null && WEBAudio.audioContext.state === "running";
    var mark = running ? "running" : "waiting";
    var root = document.documentElement;
    if (root.getAttribute("data-audio") !== mark) {
      root.setAttribute("data-audio", mark);
    }
    return running ? 1 : 0;
  },

  PageMarkSting: function () {
    document.documentElement.setAttribute("data-sting", "1");
  },

  PageOptionsMark: function (reduced, muted) {
    var root = document.documentElement;
    root.setAttribute("data-reduced-flashing", String(reduced));
    root.setAttribute("data-muted", String(muted));
  },

  PageHumMark: function (hum) {
    var root = document.documentElement;
    var text = UTF8ToString(hum);
    root.setAttribute("data-hum", text);
  },

  PageSheenMark: function (state) {
    document.documentElement.setAttribute("data-sheen", UTF8ToString(state));
  },

  // The frame comes up as PNG bytes; the page draws a caption bar under it and downloads the result.
  PagePhotoSave: function (data, length, caption) {
    var root = document.documentElement;
    var lines = UTF8ToString(caption).split("\n");
    var url = URL.createObjectURL(new Blob([HEAPU8.slice(data, data + length)], { type: "image/png" }));
    var img = new Image();
    img.onload = function () {
      var bar = Math.max(56, Math.round(img.height * 0.12));
      var canvas = document.createElement("canvas");
      canvas.width = img.width;
      canvas.height = img.height + bar;
      var ctx = canvas.getContext("2d");
      ctx.fillStyle = "#0b0c0d";
      ctx.fillRect(0, 0, canvas.width, canvas.height);
      ctx.drawImage(img, 0, 0);
      var pad = Math.round(bar * 0.3);
      var size = Math.round(bar * 0.26);
      ctx.fillStyle = "#d8dacf";
      ctx.textBaseline = "middle";
      ctx.font = "600 " + size + "px sans-serif";
      ctx.fillText(lines[0] || "", pad, img.height + bar * 0.34, canvas.width - pad * 2);
      ctx.fillStyle = "#8c9088";
      ctx.font = Math.round(size * 0.8) + "px sans-serif";
      ctx.fillText(lines[1] || "", pad, img.height + bar * 0.7, canvas.width - pad * 2);
      canvas.toBlob(function (blob) {
        if (!blob) {
          root.setAttribute("data-photo", "failed");
          return;
        }

        var link = document.createElement("a");
        link.href = URL.createObjectURL(blob);
        link.download = "liminal-leap.png";
        document.body.appendChild(link);
        link.click();
        link.remove();
        root.setAttribute("data-photo", canvas.width + "x" + canvas.height);
        root.setAttribute("data-photo-caption", lines.join("/"));
        setTimeout(function () { URL.revokeObjectURL(link.href); }, 10000);
      }, "image/png");
      URL.revokeObjectURL(url);
    };
    img.onerror = function () {
      root.setAttribute("data-photo", "failed");
      URL.revokeObjectURL(url);
    };
    img.src = url;
  },

  PageExposureMark: function (exposure) {
    document.documentElement.setAttribute("data-exposure", UTF8ToString(exposure));
  },

  PageShaftsMark: function (shafts) {
    document.documentElement.setAttribute("data-shafts", UTF8ToString(shafts));
  },

  PageNoticeMark: function (text) {
    document.documentElement.setAttribute("data-notice", UTF8ToString(text));
  },

  PageSeamsMark: function (shown) {
    document.documentElement.setAttribute("data-seams", String(shown));
  },

  PagePostMark: function (state, grade) {
    var root = document.documentElement;
    root.setAttribute("data-post", UTF8ToString(state));
    root.setAttribute("data-grade", UTF8ToString(grade));
  },

  // The piece the player just passed, in a development build only (see Pilot).
  PagePieceMark: function (piece) {
    document.documentElement.setAttribute("data-piece", UTF8ToString(piece));
  },

  PagePilotMark: function () {
    document.documentElement.setAttribute("data-pilot", "1");
  },

  // Each lap's layout as it's laid, newest last, so a check can compare laps.
  PageLapLayoutMark: function (hash) {
    var root = document.documentElement;
    var seen = (root.getAttribute("data-lap-layouts") || "").split(",").filter(function (s) { return s; });
    seen.push(String(hash >>> 0));
    root.setAttribute("data-lap-layouts", seen.slice(-12).join(","));
  },

  PageMapMarksMark: function (count) {
    document.documentElement.setAttribute("data-map-marks", String(count));
  },

  PagePlanMark: function (where) {
    document.documentElement.setAttribute("data-plan", where === 1 ? "card" : "summary");
  },

  // The visit the story's card shows and the building's line on it.
  PageVisitMark: function (visits, note) {
    var root = document.documentElement;
    root.setAttribute("data-visit", String(visits));
    root.setAttribute("data-note", UTF8ToString(note));
  },

  PageLogMark: function (lines) {
    document.documentElement.setAttribute("data-log", UTF8ToString(lines));
  },

  // Latest cue plus the last twelve, so a check sees a whole attack.
  PagePanMark: function (cue) {
    var root = document.documentElement;
    var text = UTF8ToString(cue);
    var seen = (root.getAttribute("data-pans") || "").split("|").filter(function (s) { return s; });
    seen.push(text);
    root.setAttribute("data-pan", text);
    root.setAttribute("data-pans", seen.slice(-12).join("|"));
  },

  PageLightsMark: function (lights) {
    var root = document.documentElement;
    var text = UTF8ToString(lights);
    var seen = (root.getAttribute("data-lights-seen") || "").split("|").filter(function (s) { return s; });
    seen.push(text);
    root.setAttribute("data-lights", text);
    root.setAttribute("data-lights-seen", seen.slice(-40).join("|"));
  },

  PageForksMark: function (forks, loops) {
    document.documentElement.setAttribute("data-forks", String(forks));
    document.documentElement.setAttribute("data-loops", String(loops));
  },

  PageLapMark: function () {
    var root = document.documentElement;
    root.setAttribute("data-laps", String((parseInt(root.getAttribute("data-laps") || "0", 10)) + 1));
  },
});
