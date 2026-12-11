using System;

// What a waxed floor reflects: a dim room with a strip of light down the ceiling, one face of a
// cubemap each, and how glossy each floor is. Plain numbers, so it is tested outside Unity.
public static class Sheen
{
    public const float Base = 0.1f;
    private const int Up = 2;   // CubemapFace.PositiveY

    // Greyscale, size by size, for one cubemap face (Unity's order: +X, -X, +Y, -Y, +Z, -Z). Only the
    // face above the floor carries the strip; strength 0 leaves every face the same grey.
    public static float[] Face(int size, int face, float strength)
    {
        size = Math.Max(2, size);
        strength = Math.Max(0f, Math.Min(1f, strength));

        var pixels = new float[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var value = Base;
                if (face == Up)
                {
                    // Narrow across the corridor, long down it, softened at its ends.
                    var u = Math.Abs((x + 0.5f) / size - 0.5f);
                    var v = Math.Abs((y + 0.5f) / size - 0.5f);
                    var across = Edge(u, 0.1f, 0.06f);
                    var along = Edge(v, 0.4f, 0.1f);
                    value += strength * 0.8f * across * along;
                }

                pixels[y * size + x] = Math.Max(0f, Math.Min(1f, value));
            }
        }

        return pixels;
    }

    // How glossy each floor is; carpet drinks the light.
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
