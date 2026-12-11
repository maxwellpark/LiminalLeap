using UnityEngine;

// Puts the post pass on every camera while the option is on, graded for the place being played.
public class PostPass : Singleton<PostPass>
{
    private const string ShaderName = "PostPass";

    private static Shader shader;
    private static bool looked;

    private float nextScan;
    private bool attached;
    private bool markedOn;
    private string markedPlace;

    // Read by each camera's effect.
    public static PlaceGrade Current { get; private set; } = PlaceGrade.For(null, false);

    public static bool Available
    {
        get
        {
            if (!looked)
            {
                looked = true;
                shader = Resources.Load<Shader>(ShaderName);
            }

            return shader != null && shader.isSupported;
        }
    }

    public static Material MakeMaterial()
    {
        return Available ? new Material(shader) { hideFlags = HideFlags.HideAndDontSave } : null;
    }

    private void Update()
    {
        var place = Places.ForRun();
        Current = PlaceGrade.For(place?.Id, PlayerOptions.ReducedFlashing);

        var on = PlayerOptions.Grade && Available;
        if (Time.unscaledTime >= nextScan && (on || attached))
        {
            nextScan = Time.unscaledTime + 0.5f;
            attached = Attach(on);
        }

        // The tint is the place's, so the id says it all; built only when either changes.
        var id = place?.Id ?? "none";
        if (markedPlace == null || on != markedOn || id != markedPlace)
        {
            markedOn = on;
            markedPlace = id;
            PageReady.Post(on ? "on" : "off", $"{id}:{Current.TintR:0.00}:{Current.TintG:0.00}:{Current.TintB:0.00}:{Current.Saturation:0.00}");
        }
    }

    // Cameras come and go with scenes, so look again now and then rather than hold them.
    // True while an effect is on, so a scan has something to switch off.
    private static bool Attach(bool on)
    {
        var any = false;
        foreach (var camera in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            var effect = camera.GetComponent<PostPassEffect>();
            if (effect == null && on)
            {
                effect = camera.gameObject.AddComponent<PostPassEffect>();
            }

            if (effect != null)
            {
                effect.enabled = on;
                any = true;
            }
        }

        return on && any;
    }
}
