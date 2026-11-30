using TMPro;
using UnityEngine;
using EventType = Events.EventType;

public class UIManager : Singleton<UIManager>
{
    protected override EventType[] EventTypes => new[] { EventType.DataUpdated, };
    private GameManager gameManager;

    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text multiplierText;

    // Score ticks up every frame, so pop on milestones rather than on every change.
    [SerializeField] private float scorePopEvery = 250f;
    [SerializeField] private float multiplierPopStep = 0.15f;

    private UiPop scorePop;
    private UiPop multiplierPop;
    private UiPop highScorePop;
    private readonly System.Collections.Generic.List<TextMeshProUGUI> hudLabels = new();
    private float nextScorePop;
    private float lastMultiplier = 1f;

    private void Start()
    {
        gameManager = GameManager.GetInstance();

        // Prefab ships these unassigned, so anything but MovementTestScene builds its own.
        if (distanceText == null || speedText == null || highScoreText == null
            || scoreText == null || multiplierText == null)
        {
            BuildHud();
        }

        RefreshBest();
        nextScorePop = scorePopEvery;

        // No score, speed or multiplier in the story.
        HudVisible = Presentation.Arcade;
        if (!HudVisible)
        {
            distanceText.gameObject.SetActive(false);
            speedText.gameObject.SetActive(false);
            foreach (var label in hudLabels)
            {
                label.gameObject.SetActive(false);
            }

            scoreText.gameObject.SetActive(false);
            multiplierText.gameObject.SetActive(false);
            highScoreText.gameObject.SetActive(false);
        }
    }

    public bool HudVisible { get; private set; } = true;

    private void Update()
    {
        if (!HudVisible || distanceText == null || speedText == null)
        {
            return;
        }

        // SetText with args avoids allocating every frame.
        distanceText.SetText("{0:1} M", PlayerTrackMovement.Readout.Shown(PlayerTrackMovement.DistanceCovered));
        speedText.SetText("{0:1} M/S", PlayerTrackMovement.CurrentSpeed);

        if (scoreText != null)
        {
            scoreText.SetText("{0:0}", PlayerTrackMovement.Score);
            TrackScoreMilestones();
        }

        if (multiplierText != null)
        {
            multiplierText.SetText("\u00D7{0:2}", PlayerTrackMovement.Multiplier);
            TrackMultiplierJumps();
        }
    }

    private void TrackScoreMilestones()
    {
        var score = PlayerTrackMovement.Score;

        if (score < nextScorePop - scorePopEvery)
        {
            nextScorePop = scorePopEvery; // the run reset under us
            return;
        }

        if (score >= nextScorePop)
        {
            nextScorePop += scorePopEvery;
            scorePop?.Punch();
        }
    }

    private void TrackMultiplierJumps()
    {
        var multiplier = PlayerTrackMovement.Multiplier;

        // Only the discrete near-miss jumps, not the smooth climb with speed.
        if (multiplier > lastMultiplier + multiplierPopStep)
        {
            multiplierPop?.Punch();
        }

        lastMultiplier = multiplier;
    }

    protected override void OnDataUpdated()
    {
        if (HudVisible && RefreshBest())
        {
            highScorePop?.Punch();
        }
    }

    // From the first frame, not only after a death, and today's best in a daily, as the summary.
    private bool RefreshBest()
    {
        if (highScoreText == null || gameManager == null)
        {
            return false;
        }

        var today = RunMode.Daily ? SaveStore.Data.PeekDaily(RunMode.Day)?.BestScore ?? 0f : 0f;
        var line = BestLine.Text(RunMode.Daily, gameManager.HighScore, today);
        highScoreText.gameObject.SetActive(HudVisible && line.Length > 0);
        highScoreText.SetText(line);
        return line.Length > 0;
    }

    private void BuildHud()
    {
        var canvas = RuntimeUi.CreateCanvas("HudCanvas", 90);

        // Labelled like a building's panel: a small caption over each reading.
        var left = new RuntimeUi.Column(canvas.transform, new Vector2(0f, 1f), TextAlignmentOptions.TopLeft, 40f, -36f, 520f, 2f);
        hudLabels.Add(left.Add("SpeedLabel", RuntimeUi.Caption, RuntimeUi.Muted, 0.18f, 8f));
        hudLabels[^1].text = "SPEED";
        speedText ??= left.Add("Speed", RuntimeUi.Headline, RuntimeUi.Ink);
        left.Space(10f);
        hudLabels.Add(left.Add("DistanceLabel", RuntimeUi.Caption, RuntimeUi.Muted, 0.18f, 8f));
        hudLabels[^1].text = "DISTANCE";
        distanceText ??= left.Add("Distance", RuntimeUi.Body, RuntimeUi.Ink);

        var right = new RuntimeUi.Column(canvas.transform, new Vector2(1f, 1f), TextAlignmentOptions.TopRight, -40f, -36f, 520f, 2f);
        hudLabels.Add(right.Add("ScoreLabel", RuntimeUi.Caption, RuntimeUi.Muted, 0.18f, 8f));
        hudLabels[^1].text = "SCORE";
        scoreText ??= right.Add("Score", RuntimeUi.Display, RuntimeUi.Ink, 0.24f, 2f);
        multiplierText ??= right.Add("Multiplier", RuntimeUi.Headline, RuntimeUi.Accent);
        highScoreText ??= right.Add("HighScore", RuntimeUi.Caption, RuntimeUi.Muted);

        scorePop = RuntimeUi.AddPop((TextMeshProUGUI)scoreText);
        multiplierPop = RuntimeUi.AddPop((TextMeshProUGUI)multiplierText);
        highScorePop = RuntimeUi.AddPop((TextMeshProUGUI)highScoreText);
    }
}
