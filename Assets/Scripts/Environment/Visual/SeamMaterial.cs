using UnityEngine;

// The shadow along a wall's foot: one shared ramp texture and a material that draws its alpha as black.
public static class SeamMaterial
{
    public const float Height = 1.6f;
    private const int Pixels = 64;

    private static Material cached;
    private static bool looked;

    // Null where the shader isn't supported, which leaves the walls bare.
    public static Material Get()
    {
        if (cached != null)
        {
            return cached;
        }

        // Destroyed with a scene's assets: look again, but only once for a shader that isn't there.
        if (looked && ReferenceEquals(cached, null))
        {
            return null;
        }

        looked = true;
        var shader = Resources.Load<Shader>("Seam");
        if (shader == null || !shader.isSupported)
        {
            return null;
        }

        var ramp = Seam.Ramp(Pixels, 0.6f, 2.2f);
        var texture = new Texture2D(1, Pixels, TextureFormat.RGBA32, false)
        {
            name = "SeamRamp",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
        };

        var pixels = new Color32[Pixels];
        for (var i = 0; i < Pixels; i++)
        {
            pixels[i] = new Color32(0, 0, 0, (byte)(Mathf.Clamp01(ramp[i]) * 255f));
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        cached = new Material(shader) { name = "Seam", mainTexture = texture };
        return cached;
    }
}
