// One source for the keys, so the title screen can't teach a stale set.
public static class Controls
{
    public const string Steer = "A D";
    public const string Jump = "SPACE";
    public const string LookBack = "SHIFT";
    public const string LookBackAlso = "Q";
    public const string Leave = "E";
    public const string Restart = "R";
    public const string Pause = "P";
    public const string Daily = "ENTER";
    public const string ReducedFlashing = "F";
    public const string ToTitle = "T";
    public const string Mute = "M";
    public const string Grade = "G";
    public const string Photo = "K";

    public static string Summary =>
        $"{Steer}  STEER     {Jump}  JUMP     {LookBack} OR {LookBackAlso}  LOOK BEHIND     "
        + $"{Leave}  EXIT     HOLD {Restart}  START OVER     {Pause}  PAUSE     {Photo}  PHOTO";

    // Before any run, since the lights flicker and drop out from the start; the title takes the
    // same keys as the pause screen, so the flashing can be turned down before it starts.
    public static string Flashing(bool reduced, bool muted, bool grade = true) =>
        $"NOTICE: THE LIGHTS FLICKER     {ReducedFlashing}  REDUCED FLASHING  {(reduced ? "ON" : "OFF")}     "
        + $"{Mute}  SOUND  {(muted ? "OFF" : "ON")}     {Grade}  COLOUR GRADE  {(grade ? "ON" : "OFF")}";

    // Floor signage takes them one per stripe, in the order you meet them.
    public static readonly string[] FloorLines =
    {
        $"{Steer}    STEER",
        $"{Jump}    JUMP",
        $"{LookBack}    LOOK BEHIND",
        $"{Leave}    EXIT",
        $"HOLD {Restart}    START OVER",
    };
}
