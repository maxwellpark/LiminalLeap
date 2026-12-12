using System;

// What a waxed floor reflects, one cubemap face each, and how glossy each floor is. Plain numbers,
// so it is tested outside Unity.
public static class Sheen
{
    public const float Base = 0.1f;
    public const int Up = 2;     // CubemapFace.PositiveY
    public const int Ahead = 4;  // CubemapFace.PositiveZ
    public const int Behind = 5; // CubemapFace.NegativeZ

    // Greyscale for one cubemap face (Unity's order: +X, -X, +Y, -Y, +Z, -Z). A floor pixel in view
    // reflects the end faces at a low angle, where a ceiling strip tapers to the horizon, so they carry
    // that wedge, the same above and below it so no face orientation matters. Strength 0 leaves every
    // face the same grey.
    public static float[] Face(int size, int face, float strength)
    {
        size = Math.Max(2, size);
        strength = Math.Max(0f, Math.Min(1f, strength));

        var pixels = new float[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var u = Math.Abs((x + 0.5f) / size - 0.5f);
                var v = Math.Abs((y + 0.5f) / size - 0.5f);
                var value = Base;
                if (face == Up)
                {
                    value += strength * 0.8f * Edge(u, 0.1f, 0.06f) * Edge(v, 0.4f, 0.1f);
                }
                else if (face == Ahead || face == Behind)
                {
                    // Out at the top edge, in to a point at the horizon, and faint where it nears it.
                    var wedge = Edge(u, 0.2f * v, 0.03f);
                    var fade = Math.Min(1f, v / 0.15f);
                    value += strength * 0.8f * wedge * fade;
                }

                pixels[y * size + x] = Math.Max(0f, Math.Min(1f, value));
            }
        }

        return pixels;
    }

    // Carpet drinks the light.
    public static float Smoothness(Floor floor)
    {
        return floor switch
        {
            Floor.Carpet => 0.05f,
            Floor.Boards => 0.4f,
            Floor.Tile => 0.7f,
            _ => 0.55f,
        };
    }

    // 1 inside the half-width, falling to 0 over the soft edge past it.
    private static float Edge(float distance, float half, float soft)
    {
        return Math.Max(0f, Math.Min(1f, (half + soft - distance) / soft));
    }
}
