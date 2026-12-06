// The warning is centred because the lane isn't chosen yet; the later cues pan to it.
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
