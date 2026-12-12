using UnityEngine;

// The one reflection every glossy surface shares, so the floor streaks where the strips run.
// Mipmapped, so a rougher floor blurs it.
public static class FloorSheen
{
    private const int Size = 32;

    private static Cubemap cube;

    public static void Install()
    {
        if (cube == null)
        {
            cube = new Cubemap(Size, TextureFormat.RGBA32, true) { name = "FloorSheen" };
            for (var face = 0; face < 6; face++)
            {
                var grey = Sheen.Face(Size, face, 1f);
                var pixels = new Color[grey.Length];
                for (var i = 0; i < grey.Length; i++)
                {
                    pixels[i] = new Color(grey[i], grey[i], grey[i], 1f);
                }

                cube.SetPixels(pixels, (CubemapFace)face);
            }

            cube.Apply();
        }

        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflectionTexture = cube;
        RenderSettings.reflectionIntensity = 1f;
        PageReady.Sheen(RenderSettings.customReflectionTexture == cube ? "custom" : "default");
    }
}
