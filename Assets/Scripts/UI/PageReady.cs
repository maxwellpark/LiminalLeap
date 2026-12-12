#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

// Tells the page the game is up and which run started, for web-check and scripts/web-run.js.
public static class PageReady
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void PageReadyMark();
    [DllImport("__Internal")] private static extern void PageRunMark(string mode, string place);
    [DllImport("__Internal")] private static extern void PageTitleMark(int dailyRuns, int savedMarks);
    [DllImport("__Internal")] private static extern void PageLapMark();
    [DllImport("__Internal")] private static extern void PagePilotMark();
    [DllImport("__Internal")] private static extern void PagePieceMark(string piece);
    [DllImport("__Internal")] private static extern void PageLapLayoutMark(int hash);
    [DllImport("__Internal")] private static extern void PageMapMarksMark(int count);
    [DllImport("__Internal")] private static extern void PageForksMark(int forks, int loops);
    [DllImport("__Internal")] private static extern void PagePlanMark(int where);
    [DllImport("__Internal")] private static extern void PageVisitMark(int visits, string note);
    [DllImport("__Internal")] private static extern void PageLogMark(string lines);
    [DllImport("__Internal")] private static extern void PagePanMark(string cue);
    [DllImport("__Internal")] private static extern void PageLightsMark(string lights);
    [DllImport("__Internal")] private static extern void PageOptionsMark(int reduced, int muted);
    [DllImport("__Internal")] private static extern void PagePostMark(string state, string grade);
    [DllImport("__Internal")] private static extern void PageSeamsMark(int shown);
    [DllImport("__Internal")] private static extern void PageNoticeMark(string text);
    [DllImport("__Internal")] private static extern void PageExposureMark(string exposure);
    [DllImport("__Internal")] private static extern void PageShaftsMark(string shafts);
    [DllImport("__Internal")] private static extern void PagePhotoSave(byte[] png, int length, string caption);
    [DllImport("__Internal")] private static extern void PageSheenMark(string state);
    [DllImport("__Internal")] private static extern void PageHumMark(string hum);
    [DllImport("__Internal")] private static extern int PageAudioRunning();
    [DllImport("__Internal")] private static extern void PageMarkSting();
#endif

    public static bool Marked { get; private set; }

    public static void Mark()
    {
        if (Marked)
        {
            return;
        }

        Marked = true;
#if UNITY_WEBGL && !UNITY_EDITOR
        PageReadyMark();
#endif
    }

    // At the start of every run, and again after each death, restart or way out of a place:
    // "story", "daily" or "free", and the place's id or "none". A lap isn't a run.
    public static void Run(string mode, string place)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageRunMark(mode, place);
#endif
    }

    // On the title, so a check can tell a run that ended there from one still going, and with
    // today's daily runs and the places' map marks as the save has them, so a check can see the
    // save survive a reload.
    public static void Title(int dailyRuns, int savedMarks)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageTitleMark(dailyRuns, savedMarks);
#endif
    }

    // Whether a sound played now is heard from its start. Always, outside a browser.
    public static bool AudioRunning
    {
        get
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PageAudioRunning() != 0;
#else
            return true;
#endif
        }
    }

    public static void StingPlayed()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageMarkSting();
#endif
    }

    // The player's options as the title shows them, so a check can see them set and kept.
    public static void Options(bool reducedFlashing, bool muted)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageOptionsMark(reducedFlashing ? 1 : 0, muted ? 1 : 0);
#endif
    }

    // Whether the post pass is drawing ("on" or "off") and the grade it draws with: the place's id
    // and its tint and saturation. Marked when either changes.
    public static void Post(string state, string grade)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PagePostMark(state, grade);
#endif
    }

    // The hum's lowest and highest volume and pitch, "<vlow>:<vhigh>:<plow>:<phigh>:<dropouts begun>". Development builds only.
    public static void Hum(string hum)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageHumMark(hum);
#endif
    }

    // The reflection the floors share: "custom" once the baked cubemap is what they reflect.
    public static void Sheen(string state)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageSheenMark(state);
#endif
    }

    // Hands the browser a frame to put a caption under and download.
    public static void Photo(byte[] png, string caption)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PagePhotoSave(png, png.Length, caption);
#endif
    }

    // The most the picture has been brightened as the eyes adapted. Development builds only.
    public static void Exposure(string exposure)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageExposureMark(exposure);
#endif
    }

    // The light shafts showing now, the most at once and the strongest alpha. Development builds only.
    public static void Shafts(string shafts)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageShaftsMark(shafts);
#endif
    }

    // The words on the wall notice, its lines joined by a slash.
    public static void Notice(string text)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageNoticeMark(text);
#endif
    }

    // The wall-foot shadows showing on the laid track.
    public static void Seams(int shown)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageSeamsMark(shown);
#endif
    }

    // Only ever called in a development build; see Pilot.
    public static void PilotOn()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PagePilotMark();
#endif
    }

    // The piece just passed and what the cameras see of its anomaly. Only called in a development build.
    public static void Piece(string piece)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PagePieceMark(piece);
#endif
    }

    // How many marks the place's map holds, as a run adds them.
    public static void MapMarks(int count)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageMapMarksMark(count);
#endif
    }

    // Where a place's plan was last drawn: 1 the place card, 2 the summary.
    public static void PlanShown(int where)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PagePlanMark(where);
#endif
    }

    // The visit the story's card has just shown and the building's line on it.
    public static void Visit(int visits, string note)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageVisitMark(visits, note);
#endif
    }

    // What the story's last summary lists of the building's log, lines joined by a bar.
    public static void Log(string lines)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageLogMark(lines);
#endif
    }

    // The attack cue just played: its phase, the lane it leans into and its pan.
    public static void Pan(string cue)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PagePanMark(cue);
#endif
    }

    // How many ceiling lights are lit and the nearest and farthest, in metres. Development builds only.
    public static void Lights(string lights)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageLightsMark(lights);
#endif
    }

    // Forks passed in the run, and how many of them were taken by the looping door.
    public static void Forks(int forks, int loops)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageForksMark(forks, loops);
#endif
    }

    // Each lap's pieces as laid, hashed, so a check can see two laps match.
    public static void LapLayout(int hash)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageLapLayoutMark(hash);
#endif
    }

    // Each lap of a place, back at its start after a call at an exit.
    public static void Lap()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PageLapMark();
#endif
    }
}
