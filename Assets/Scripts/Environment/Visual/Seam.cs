using System;

// The darkening where a wall meets the floor, as the alpha of a strip laid up the wall. Plain
// numbers, so it is tested outside Unity.
public static class Seam
{
    public const float MaxStrength = 0.9f;
    private const float MinFalloff = 0.5f;
    private const float MaxFalloff = 6f;

    // Index 0 is the corner, the last pixel the far edge. Strength is the corner's alpha; a higher
    // falloff drops away faster.
    public static float[] Ramp(int size, float strength, float falloff)
    {
        size = Math.Max(2, size);
        strength = Math.Max(0f, Math.Min(MaxStrength, strength));
        falloff = Math.Max(MinFalloff, Math.Min(MaxFalloff, falloff));

        var ramp = new float[size];
        for (var i = 0; i < size; i++)
        {
            var away = 1f - i / (float)(size - 1);
            ramp[i] = strength * (float)Math.Pow(away, falloff);
        }

        return ramp;
    }
}
