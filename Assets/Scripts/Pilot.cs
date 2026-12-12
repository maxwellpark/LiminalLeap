using UnityEngine;

// A test pilot for development builds: with "pilot" in the page's address nothing kills the
// player and each exit is called right, so a browser check can play laps and leave a place.
// "wrongcall" makes the first call wrong, and "loopdoor" takes a fork's looping door once.
// "lookback" holds the mirror up all run, since nothing here hurts it; "anomaly=Kind:Ahead|Behind"
// and "stretch=N" put that one anomaly in every lap after the clean one.
// Release builds compile it out, so the shipped game has no such door.
public static class Pilot
{
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
    private static int on = -1;
    private static bool loopDoor;
    private static bool looped;
    private static bool wrongCall;
    private static bool lookBack;
    private static bool dark;
    private const float FogRange = 30f;   // metres; the office's fog is still thin there
    private static bool forced;
    private static AnomalyKind forcedKind;
    private static AnomalyView forcedView;
    private static int forcedStart;
#endif

    public static bool On
    {
        get
        {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
            if (on < 0)
            {
                // In the query only, so a path or a page name with the word in it can't.
                var url = Application.absoluteURL;
                var query = url.IndexOf('?');
                on = query >= 0 && url.Substring(query).Contains("pilot") ? 1 : 0;

                // A flag to try under the pilot, before it's on for players.
                if (on == 1 && url.Substring(query).Contains("fixedlaps"))
                {
                    Features.Override(Feature.FixedLaps, true);
                }
                // Through a fixed corridor's looping door once, to check the detour isn't counted.
                loopDoor = on == 1 && url.Substring(query).Contains("loopdoor");
                // Runs past the first exit, which is a wrong call on the opening clean lap.
                wrongCall = on == 1 && url.Substring(query).Contains("wrongcall");
                lookBack = on == 1 && url.Substring(query).Contains("lookback");
                // The lights stop advancing, so the player is soon in the dark.
                dark = on == 1 && url.Substring(query).Contains("&dark");
                if (dark)
                {
                    // A daily keeps the arcade's flags, so the front has to be asked for.
                    Features.Override(Feature.LightAsResource, true);
                }
                if (on == 1)
                {
                    ReadForced(url.Substring(query));
                }
                if (on == 1)
                {
                    PageReady.PilotOn();
                }
            }

            return on == 1;
#else
            return false;
#endif
        }
    }

#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
    private static void ReadForced(string query)
    {
        foreach (var part in query.TrimStart('?').Split('&'))
        {
            var pair = part.Split('=');
            if (pair.Length != 2)
            {
                continue;
            }

            if (pair[0] == "anomaly")
            {
                var named = pair[1].Split(':');
                forced = System.Enum.TryParse(named[0], true, out forcedKind) && forcedKind != AnomalyKind.None;
                forcedView = named.Length > 1 && named[1].ToLowerInvariant() == "behind" ? AnomalyView.Behind : AnomalyView.Ahead;
            }
            else if (pair[0] == "stretch" && int.TryParse(pair[1], out var start))
            {
                forcedStart = start;
            }
        }
    }
#endif

    // With an anomaly forced, the pilot holds the same lane on every lap, so two laps' frames at one
    // piece differ by the anomaly and not by where the camera stood.
    public static bool Forcing
    {
        get
        {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
            return On && forced;
#else
            return false;
#endif
        }
    }

    // Puts the address's anomaly into a rule, when it names one.
    public static void Force(LapRule rule)
    {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
        if (On && forced && rule != null)
        {
            rule.Force(forcedKind, forcedView, forcedStart);
        }
#endif
    }

    public static bool Dark
    {
        get
        {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
            return On && dark;
#else
            return false;
#endif
        }
    }

    public static bool Looking
    {
        get
        {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
            return On && lookBack;
#else
            return false;
#endif
        }
    }

    // Tells the page which piece the player just left, for the checks that read the lap's layout.
    public static void Passed(TrackPiece piece)
    {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
        if (On && piece.InLap >= 0)
        {
            var track = ProceduralTrackGenerator.Current;
            var mirror = RearView.Instance != null ? RearView.Instance.MirrorCamera : null;
            var seenBehind = track != null ? track.WrongInView(mirror, FogRange) : 0;
            var seenAhead = track != null ? track.WrongInView(Camera.main, FogRange, true) : 0;
            PageReady.Piece($"{piece.Lap}:{piece.InLap}:{piece.Anomaly}:{piece.Shows}:{(piece.EndsStretch ? 1 : 0)}:{(track != null ? track.WrongAhead() : 0)}:{seenBehind}:{seenAhead}:{(track != null ? track.PiecesAhead() : 0)}");
        }
#endif
    }

    // The door to steer for at a fork: on, or the looping one the first time when asked to.
    // Once in the page's life, not once a lap, so the laps after it are a clean comparison.
    public static int Door(int loopingDoor, int loopsTaken)
    {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
        if (loopDoor && (!looped || loopsTaken > 0))
        {
            looped |= loopsTaken > 0;
            return loopsTaken > 0 ? OtherDoor(loopingDoor) : loopingDoor;
        }
#endif
        return OtherDoor(loopingDoor);
    }

    private static int OtherDoor(int door)
    {
        return door == LoopRule.LeftDoor ? LoopRule.RightDoor : LoopRule.LeftDoor;
    }

    // Right where a player who reads the lap right would be: at the exit when nothing's wrong.
    public static bool TakesExit(LapRule laps)
    {
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
        if (laps != null && wrongCall && laps.History.Count == 0)
        {
            return false;
        }
#endif
        return laps != null && !laps.HasAnomaly(laps.Lap);
    }
}

// The keyboard, but steering for the exit and taking it on a clean lap.
public class PilotInput : IInputSource
{
    private readonly IInputSource keys;

    public PilotInput(IInputSource keys)
    {
        this.keys = keys;
    }

    private static bool Clean => Pilot.TakesExit(StoryLaps.Current);

    // For the chosen door while a fork holds the track; exits sit on the right of the track.
    public float Horizontal
    {
        get
        {
            var track = ProceduralTrackGenerator.Current;
            if (track != null && track.HoldingAtFork)
            {
                return Pilot.Door(track.LoopDoorAhead, track.LoopsTaken) == LoopRule.LeftDoor ? -1f : 1f;
            }

            return Clean || Pilot.Forcing ? 1f : keys.Horizontal;
        }
    }
    public bool JumpPressed => keys.JumpPressed;
    public bool JumpReleased => keys.JumpReleased;
    public bool RestartPressed => keys.RestartPressed;
    public bool RestartHeld => keys.RestartHeld;
    public bool LookingBack => keys.LookingBack || Pilot.Looking;
    public bool BankPressed => Clean || keys.BankPressed;
    public Vector2 Pointer => keys.Pointer;
    public bool PointerPressed => keys.PointerPressed;
}
