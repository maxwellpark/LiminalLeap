// Where an attack cue sits in the stereo field. The early warning is centred, since the lane isn't
// chosen yet; the later cues lean into it, which is what the mirror shows, so the sound is the
// late read rather than the early one.
public static class AttackPan
{
    // Full width, but short of the ear, so it still reads as a place in the corridor.
    public const float Width = 0.9f;

    public static float For(AttackPhase phase, AttackLane lane)
    {
        if (phase != AttackPhase.Telegraph && phase != AttackPhase.Locked)
        {
            return 0f;
        }

        return lane switch
        {
            AttackLane.Left => -Width,
            AttackLane.Right => Width,
            _ => 0f,
        };
    }
}
