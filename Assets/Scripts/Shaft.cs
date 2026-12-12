using System;

// How strongly the lit air under a ceiling strip shows. Faint on purpose: it only has to give the pool an edge.
public static class Shaft
{
    public const float MaxAlpha = 0.14f;

    // The air shows more in the dark, where there is less else to see; half as much under reduced flashing.
    private const float LitShare = 0.55f;

    // Level is the strip's light, 0 out to 1 full (a dropout lowers it), darkness the player's, 0 to 1.
    public static float Alpha(float level, float darkness, bool reduced)
    {
        if (float.IsNaN(level))
        {
            return 0f;
        }

        var l = Math.Min(Math.Max(level, 0f), 1f);
        var d = float.IsNaN(darkness) ? 0f : Math.Min(Math.Max(darkness, 0f), 1f);
        return MaxAlpha * l * (LitShare + (1f - LitShare) * d) * (reduced ? 0.5f : 1f);
    }
}
