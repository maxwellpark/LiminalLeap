using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Pause, back to title, and the player options.
public class PauseMenu : Singleton<PauseMenu>
{
    private const string TitleScene = "TitleScreen";

    private CanvasGroup group;
    private TextMeshProUGUI keys;
    private TextMeshProUGUI options;

    public static bool Paused { get; private set; }

    public override void Init()
    {
        Build();
        Show(false);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        // Leaving the scene paused would leave the next one frozen.
        if (Paused)
        {
            Resume();
        }
    }

    private void Update()
    {
        // P is the one to teach: fullscreen browsers eat Esc.
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (Paused)
            {
                Resume();
            }
            else if (PlayerTrackMovement.Running)
            {
                Pause();
            }

            return;
        }

        if (!Paused)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            ToTitle();
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            PlayerOptions.ReducedFlashing = !PlayerOptions.ReducedFlashing;
            Refresh();
        }
        else if (Input.GetKeyDown(KeyCode.M))
        {
            PlayerOptions.Muted = !PlayerOptions.Muted;
            Refresh();
        }
        else if (Input.GetKeyDown(KeyCode.G))
        {
            PlayerOptions.Grade = !PlayerOptions.Grade;
            Refresh();
        }
    }

#if !UNITY_EDITOR
    // Not in the editor, where clicking away would pause tests.
    private void OnApplicationFocus(bool focused)
    {
        if (!focused && PlayerTrackMovement.Running)
        {
            Pause();
        }
    }
#endif

    public void Pause()
    {
        Paused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Refresh();
        Show(true);
    }

    public void Resume()
    {
        Paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Show(false);
    }

    private void ToTitle()
    {
        Resume();
        LoadTitle();
    }

    public static void LoadTitle()
    {
        if (Application.CanStreamedLevelBeLoaded(TitleScene))
        {
            SceneManager.LoadScene(TitleScene);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    private void Refresh()
    {
        if (options == null)
        {
            return;
        }

        keys.text = $"{Controls.Pause}  RESUME     {Controls.ToTitle}  TITLE";
        options.text = $"{Controls.ReducedFlashing}  REDUCED FLASHING  {(PlayerOptions.ReducedFlashing ? "ON" : "OFF")}     "
            + $"{Controls.Mute}  SOUND  {(PlayerOptions.Muted ? "OFF" : "ON")}     "
            + $"{Controls.Grade}  COLOUR GRADE  {(PlayerOptions.Grade ? "ON" : "OFF")}";
    }

    private void Show(bool visible)
    {
        if (group != null)
        {
            group.alpha = visible ? 1f : 0f;
        }
    }

    private void Build()
    {
        // Below the summary at 220.
        var canvas = RuntimeUi.CreateCanvas("PauseCanvas", 210);

        var holder = new GameObject("PauseMenu");
        holder.transform.SetParent(canvas.transform, false);
        group = holder.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        var rect = holder.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        RuntimeUi.CreateFullScreenImage(holder.transform, "Dim", new Color(0f, 0f, 0f, 0.6f));

        var column = new RuntimeUi.Column(
            holder.transform, new Vector2(0.5f, 0.5f), TextAlignmentOptions.Center, 0f, 90f, 1400f, 14f);

        column.Add("Headline", RuntimeUi.Headline, RuntimeUi.Ink, 0.22f, 12f).text = "PAUSED";
        column.Space(30f);

        keys = column.Add("Keys", RuntimeUi.Caption, RuntimeUi.Accent, 0.15f, 8f);
        options = column.Add("Options", RuntimeUi.Caption, RuntimeUi.Muted, 0.15f, 8f);
    }
}
