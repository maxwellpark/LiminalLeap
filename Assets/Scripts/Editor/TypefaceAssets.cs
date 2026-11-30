using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Builds the signage typeface's TextMesh Pro assets from the fonts in Assets/Fonts. Saved into the
// project, so their material references the SDF shader and the build ships it.
public static class TypefaceAssets
{
    private const string Folder = "Assets/Resources/Fonts";

    [MenuItem("Liminal Leap/Generate Signage Fonts")]
    public static void Generate()
    {
        Make("Assets/Fonts/BarlowCondensed-Medium.ttf", "Signage SDF");
        Make("Assets/Fonts/BarlowCondensed-SemiBold.ttf", "Signage Bold SDF");
        AssetDatabase.SaveAssets();
        Debug.Log("FONTS GENERATED");
    }

    public static void GenerateFromCommandLine()
    {
        Generate();
    }

    private static void Make(string source, string name)
    {
        var font = AssetDatabase.LoadAssetAtPath<Font>(source);
        if (font == null)
        {
            throw new FileNotFoundException("No font at " + source);
        }

        Directory.CreateDirectory(Folder);
        var path = Folder + "/" + name + ".asset";
        AssetDatabase.DeleteAsset(path);

        // Dynamic, so a glyph the game first shows at runtime still renders, from the font data.
        var asset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        asset.name = name;

        var shader = Shader.Find("TextMeshPro/Distance Field");
        asset.material.shader = shader;
        asset.material.name = name + " Material";
        asset.atlasTexture.name = name + " Atlas";

        // Anything the face lacks, such as the summary's squares, falls back to the default.
        asset.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };

        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.AddObjectToAsset(asset.material, asset);
        AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        asset.TryAddCharacters(" !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~·");
        EditorUtility.SetDirty(asset);
    }
}
