using System;

// How the lights' hum follows the light: it drops with a dropout, thins in the dark and rises through
// a calm breath, so the light has a second read.
public readonly struct HumModel
{
    public const float MaxVolume = 0.3f;
    public const float MinPitch = 0.7f;
    public const float MaxPitch = 1.15f;

    public readonly float Volume;
    public readonly float Pitch;

    private HumModel(float volume, float pitch)
    {
        Volume = volume;
        Pitch = pitch;
    }

    // Darkness, dropout (1 lit, lower out) and calm, each 0 to 1; anything else is clamped.
    public static HumModel For(float darkness, float dropout, float calm)
    {
        darkness = Clamp01(darkness);
        dropout = Clamp01(dropout);
        calm = Clamp01(calm);

        // Cubed, so a dropout that takes the light to under half takes most of the hum with it.
        var volume = 0.2f * Lerp(1f, 0.35f, darkness) * dropout * dropout * dropout * Lerp(1f, 1.5f, calm);
        var pitch = (0.8f + 0.2f * dropout) * Lerp(1f, 0.92f, darkness) * Lerp(1f, 1.04f, calm);

        return new HumModel(Math.Min(MaxVolume, volume), Math.Max(MinPitch, Math.Min(MaxPitch, pitch)));
    }

    private static float Lerp(float a, float b, float t)
    {
        return a + (b - a) * t;
    }

    private static float Clamp01(float v)
    {
        return v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
