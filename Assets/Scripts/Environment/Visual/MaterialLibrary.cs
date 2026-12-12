using System.Collections.Generic;
using UnityEngine;

public enum Surface
{
    Track,
    Hazard,
    JumpBar,
    Pickup,
    Exit,
    Light,
    Carpet,
    Tile,
    Boards,
}

// Generated materials cached per surface. Built-in pipeline, so Standard shader.
public static class MaterialLibrary
{
    private const int Size = 256;

    private static readonly Dictionary<Surface, Material> Cache = new();

    public static Material Get(Surface surface)
    {
        if (Cache.TryGetValue(surface, out var existing) && existing != null)
        {
            return existing;
        }

        var material = Build(surface);
        Cache[surface] = material;
        return material;
    }

    // Linoleum is the baked track material, so only the others are built here.
    public static Material ForFloor(Floor floor)
    {
        var material = floor switch
        {
            Floor.Carpet => Get(Surface.Carpet),
            Floor.Tile => Get(Surface.Tile),
            Floor.Boards => Get(Surface.Boards),
            _ => Get(Surface.Track),
        };

        // The shared track material is the track's too, so only the floors of their own are waxed.
        if (floor != Floor.Linoleum && material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", Sheen.Smoothness(floor));
        }

        return material;
    }

    // For a generated texture: lit like the track, and white so it keeps its colours.
    public static Material FromTexture(string name, Texture2D texture, Vector2 tiling)
    {
        var material = new Material(Shader.Find("Standard")) { name = name, mainTexture = texture, color = Color.white };
        material.mainTextureScale = tiling;
        if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", 0.1f);
        }

        if (material.HasProperty("_Metallic"))
        {
            material.SetFloat("_Metallic", 0f);
        }

        return material;
    }

    public static bool IsFloor(Surface surface)
    {
        return surface is Surface.Carpet or Surface.Tile or Surface.Boards;
    }

    // Editor domain reloads leave stale destroyed materials behind.
    public static void Clear()
    {
        Cache.Clear();
    }

    private static Material Build(Surface surface)
    {
        switch (surface)
        {
            case Surface.Track:
            {
                var grime = ProceduralTextures.Noise(Size, 11, 6);
                var panels = ProceduralTextures.Grid(Size, 8, 0.06f);
                var mixed = ProceduralTextures.Remap(ProceduralTextures.Multiply(grime, panels, 0.7f), 0.22f, 0.62f);
                return Make("TrackSurface", mixed, new Color(0.75f, 0.74f, 0.70f), 0.15f);
            }

            case Surface.Hazard:
            {
                var grime = ProceduralTextures.Noise(Size, 29, 10);
                var stripes = ProceduralTextures.Grid(Size, 4, 0.35f);
                var mixed = ProceduralTextures.Remap(ProceduralTextures.Multiply(grime, stripes, 0.55f), 0.3f, 1f);
                return Make("HazardSurface", mixed, new Color(0.85f, 0.28f, 0.2f), 0.2f);
            }

            case Surface.JumpBar:
            {
                var grime = ProceduralTextures.Noise(Size, 47, 8);
                var stripes = ProceduralTextures.Grid(Size, 6, 0.4f);
                var mixed = ProceduralTextures.Remap(ProceduralTextures.Multiply(grime, stripes, 0.6f), 0.35f, 1f);
                return Make("JumpBarSurface", mixed, new Color(0.95f, 0.75f, 0.2f), 0.25f);
            }

            case Surface.Carpet:
            {
                // Fine and flat, an office's tired blue-grey.
                var pile = ProceduralTextures.Remap(ProceduralTextures.Noise(Size, 151, 48, 3), 0.5f, 0.8f);
                var wear = ProceduralTextures.Noise(Size, 157, 3);
                var mixed = ProceduralTextures.Multiply(pile, wear, 0.35f);
                return Make("CarpetSurface", mixed, new Color(0.42f, 0.47f, 0.55f), 0.02f);
            }

            case Surface.Tile:
            {
                // Small pale tiles, glossy enough to look wet.
                var grout = ProceduralTextures.Grid(Size, 16, 0.1f);
                var stain = ProceduralTextures.Noise(Size, 163, 5);
                var mixed = ProceduralTextures.Remap(ProceduralTextures.Multiply(grout, stain, 0.3f), 0.35f, 0.95f);
                return Make("TileSurface", mixed, new Color(0.72f, 0.88f, 0.9f), 0.85f);
            }

            case Surface.Boards:
            {
                // Planks down the length of the run, with grain.
                var seams = ProceduralTextures.Stripes(Size, 6, 0.05f);
                var grain = ProceduralTextures.Noise(Size, 173, 12);
                var mixed = ProceduralTextures.Remap(ProceduralTextures.Multiply(seams, grain, 0.5f), 0.25f, 0.8f);
                return Make("BoardsSurface", mixed, new Color(0.62f, 0.44f, 0.3f), 0.3f);
            }

            case Surface.Light:
            {
                // Emissive, so it reads as the light source.
                var even = ProceduralTextures.Remap(ProceduralTextures.Noise(Size, 131, 2), 0.85f, 1f);
                var lit = Make("LightSurface", even, new Color(0.93f, 0.95f, 1f), 0.2f);
                return Emissive(lit, new Color(0.8f, 0.85f, 0.95f));
            }

            case Surface.Exit:
            {
                // Exit sign green, emissive so it carries down a dim corridor.
                var glow = ProceduralTextures.Remap(ProceduralTextures.Noise(Size, 97, 3), 0.7f, 1f);
                var material = Make("ExitSurface", glow, new Color(0.35f, 0.95f, 0.5f), 0.35f);
                return Emissive(material, new Color(0.25f, 0.8f, 0.4f));
            }

            default:
            {
                var glow = ProceduralTextures.Remap(ProceduralTextures.Noise(Size, 71, 4), 0.6f, 1f);
                var material = Make("PickupSurface", glow, new Color(0.4f, 0.85f, 0.95f), 0.5f);
                return Emissive(material, new Color(0.2f, 0.6f, 0.75f));
            }
        }
    }

    // The GI flag too, or validation strips _EMISSION on save.
    private static Material Emissive(Material material, Color emission)
    {
        material.SetColor("_EmissionColor", emission);
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        material.EnableKeyword("_EMISSION");
        return material;
    }

    private static Material Make(string name, float[] greyscale, Color tint, float smoothness)
    {
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true)
        {
            name = name + "Tex",
            wrapMode = TextureWrapMode.Repeat,
        };

        var pixels = new Color32[greyscale.Length];
        for (var i = 0; i < greyscale.Length; i++)
        {
            var v = (byte)(Mathf.Clamp01(greyscale[i]) * 255f);
            pixels[i] = new Color32(v, v, v, 255);
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        var shader = Shader.Find("Standard");
        var material = new Material(shader) { name = name };
        material.mainTexture = texture;
        material.color = tint;

        if (material.HasProperty("_Glossiness"))
        {
            material.SetFloat("_Glossiness", smoothness);
        }

        if (material.HasProperty("_Metallic"))
        {
            material.SetFloat("_Metallic", 0f);
        }

        return material;
    }
}
