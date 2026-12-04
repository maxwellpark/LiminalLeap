using UnityEngine;

// A test pilot for development builds: with "pilot" in the page's address nothing kills the
// player and each exit is called right, so a browser check can play laps and leave a place.
// "wrongcall" makes the first call wrong, and "loopdoor" takes a fork's looping door once.
// Release builds compile it out, so the shipped game has no such door.
public static class Pilot
{
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
    private static int on = -1;
    private static bool loopDoor;
    private static bool looped;
    private static bool wrongCall;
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

            return Clean ? 1f : keys.Horizontal;
        }
    }
    public bool JumpPressed => keys.JumpPressed;
    public bool JumpReleased => keys.JumpReleased;
    public bool RestartPressed => keys.RestartPressed;
    public bool RestartHeld => keys.RestartHeld;
    public bool LookingBack => keys.LookingBack;
    public bool BankPressed => Clean || keys.BankPressed;
    public Vector2 Pointer => keys.Pointer;
    public bool PointerPressed => keys.PointerPressed;
}
