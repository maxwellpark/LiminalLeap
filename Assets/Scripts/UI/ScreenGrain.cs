using UnityEngine;
using UnityEngine.UI;

// Faint film grain over the whole screen, like a security camera's feed. Its strength and rate are
// the place's grade; it stays still with reduced flashing on, since a fizz moving every frame is
// flicker of its own.
public class ScreenGrain : Singleton<ScreenGrain>
{
    [SerializeField, Range(0f, 0.2f)] private float strength = 0.06f;
    [SerializeField] private int size = 128;
    [SerializeField] private float texelPixels = 2f;   // grain size on screen

    private RawImage sheet;
    private readonly System.Random rng = new(1700);
    private float nextAt;
    private int width;
    private int height;

    public override void Init()
    {
        // Over the world and the vignette, under the HUD and the menus.
        var canvas = RuntimeUi.CreateCanvas("GrainCanvas", 85);
        var go = new GameObject("Grain");
        go.transform.SetParent(canvas.transform, false);

        sheet = go.AddComponent<RawImage>();
        sheet.raycastTarget = false;
        sheet.texture = Noise();

        var rect = sheet.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Move();
    }

    private void Update()
    {
        if (sheet == null)
        {
            return;
        }

        // Still under reduced flashing, but resized with the window, or it stretches.
        if (Screen.width != width || Screen.height != height)
        {
            Move();
            return;
        }

        var grade = PostPass.Current;
        sheet.color = new Color(1f, 1f, 1f, Mathf.Clamp01(grade.Grain / Mathf.Max(0.001f, strength)));
        if (grade.GrainFps <= 0f || Time.unscaledTime < nextAt)
        {
            return;
        }

        nextAt = Time.unscaledTime + 1f / Mathf.Max(1f, grade.GrainFps);
        Move();
    }

    // A new offset each tick, at film's rate rather than every frame.
    private void Move()
    {
        width = Screen.width;
        height = Screen.height;
        var across = Screen.width / (size * texelPixels);
        var down = Screen.height / (size * texelPixels);
        sheet.uvRect = new Rect((float)rng.NextDouble(), (float)rng.NextDouble(), across, down);
    }

    private Texture2D Noise()
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Grain",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Point,
        };

        var pixels = new Color32[size * size];
        var alpha = (byte)(255f * strength);
        for (var i = 0; i < pixels.Length; i++)
        {
            var v = (byte)rng.Next(256);
            pixels[i] = new Color32(v, v, v, alpha);
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }
}
