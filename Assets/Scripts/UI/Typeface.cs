using TMPro;
using UnityEngine;

// The signage face for every UI line and every sign in the world, as a building's wayfinding
// would use one. Falls back to TMP's default if the assets are missing.
public static class Typeface
{
    private static TMP_FontAsset ui;
    private static TMP_FontAsset sign;

    public static TMP_FontAsset Ui => ui ??= Resources.Load<TMP_FontAsset>("Fonts/Signage SDF") ?? TMP_Settings.defaultFontAsset;

    public static TMP_FontAsset Sign => sign ??= Resources.Load<TMP_FontAsset>("Fonts/Signage Bold SDF") ?? Ui;
}
