using System;

// How far the picture is brightened as the eyes get used to the dark: slowly up, quickly back.
public static class EyeAdaptation
{
    public const float MaxExposure = 1.6f;
    public const float RiseSpeed = 0.35f;
    public const float FallSpeed = 1.2f;

    // Under reduced flashing: less of a swing, and no sudden one.
    private const float ReducedReach = 0.4f;
    private const float ReducedSpeed = 0.5f;

    public static float Target(float darkness, bool reduced)
    {
        var d = float.IsNaN(darkness) ? 0f : Math.Min(Math.Max(darkness, 0f), 1f);
        return 1f + (MaxExposure - 1f) * d * (reduced ? ReducedReach : 1f);
    }

    public static float Step(float exposure, float darkness, float dt, bool reduced)
    {
        exposure = float.IsNaN(exposure) ? 1f : Math.Min(Math.Max(exposure, 1f), MaxExposure);
        if (!(dt > 0f))
        {
            return exposure;
        }

        var target = Target(darkness, reduced);
        var speed = reduced ? ReducedSpeed : 1f;
        return exposure < target
            ? Math.Min(target, exposure + RiseSpeed * speed * dt)
            : Math.Max(target, exposure - FallSpeed * speed * dt);
    }
}
