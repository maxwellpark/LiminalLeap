using UnityEngine;

// A test pilot for development builds: with "pilot" in the page's address nothing kills the
// player and each exit is called right, so a browser check can play laps and leave a place.
// Release builds compile it out, so the shipped game has no such door.
public static class Pilot
{
#if DEVELOPMENT_BUILD && UNITY_WEBGL && !UNITY_EDITOR
    private static int on = -1;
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

    // Right where a player who reads the lap right would be: at the exit when nothing's wrong.
    public static bool TakesExit(LapRule laps)
    {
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

    // Exits sit on the right of the track.
    public float Horizontal => Clean ? 1f : keys.Horizontal;
    public bool JumpPressed => keys.JumpPressed;
    public bool JumpReleased => keys.JumpReleased;
    public bool RestartPressed => keys.RestartPressed;
    public bool RestartHeld => keys.RestartHeld;
    public bool LookingBack => keys.LookingBack;
    public bool BankPressed => Clean || keys.BankPressed;
    public Vector2 Pointer => keys.Pointer;
    public bool PointerPressed => keys.PointerPressed;
}
