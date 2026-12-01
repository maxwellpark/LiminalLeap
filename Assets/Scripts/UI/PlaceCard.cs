using TMPro;
using UnityEngine;

// The place's name and a line as you arrive. Unscaled, so it still plays out over a pause.
public class PlaceCard : Singleton<PlaceCard>
{
    [SerializeField] private float fadeIn = 0.6f;
    [SerializeField] private float hold = 2.6f;
    [SerializeField] private float fadeOut = 1.2f;

    // From the bottom of the card's 200 pixels: under two rows, or under three with the plan.
    private const float PlateBottom = 50f;
    private const float PlateBottomWithPlan = 10f;

    private CanvasGroup group;
    private TextMeshProUGUI heading;
    private TextMeshProUGUI arrival;
    private TextMeshProUGUI plan;
    private RectTransform plate;
    private float shownAt = -999f;

    public override void Init()
    {
        Build();
    }

    public void Show(Place place)
    {
        if (place == null || heading == null)
        {
            return;
        }

        heading.text = place.Name.ToUpperInvariant();
        arrival.text = place.Arrival;

        // What earlier runs marked of the place's plan, once there is any; the plate grows to hold it.
        // Only in the story: a daily lays its own corridor in the same place's look.
        plan.text = RunMode.Story ? MapLine.Shown(SaveStore.Data.FindMap(place.Id), place.Length) : string.Empty;
        plate.offsetMin = new Vector2(0f, plan.text.Length > 0 ? PlateBottomWithPlan : PlateBottom);
        if (plan.text.Length > 0)
        {
            PageReady.PlanShown(1);
        }
        shownAt = Time.unscaledTime;
    }

    private void Update()
    {
        if (group == null)
        {
            return;
        }

        var t = Time.unscaledTime - shownAt;
        group.alpha = t < fadeIn
            ? Mathf.Clamp01(t / fadeIn)
            : Mathf.Clamp01(1f - (t - fadeIn - hold) / fadeOut);
    }

    private void Build()
    {
        // Above the toasts, under the fade and the summary.
        var canvas = RuntimeUi.CreateCanvas("PlaceCardCanvas", 105);

        var holder = new GameObject("PlaceCard");
        holder.transform.SetParent(canvas.transform, false);
        group = holder.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        var rect = holder.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.62f);
        rect.anchorMax = new Vector2(0.5f, 0.62f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1400f, 200f);

        // A dark plate behind it, as it's shown where the ceiling lights are; fades with the card.
        plate = RuntimeUi.CreateFullScreenImage(holder.transform, "Plate", new Color(0f, 0f, 0f, 0.78f)).rectTransform;
        // The column hangs from the top, two lines deep, so the plate stops below them.
        plate.offsetMin = new Vector2(0f, PlateBottom);
        plate.offsetMax = new Vector2(0f, 16f);

        var column = new RuntimeUi.Column(
            holder.transform, new Vector2(0.5f, 1f), TextAlignmentOptions.Center, 0f, 0f, 1400f, 10f);

        heading = column.Add("Heading", RuntimeUi.Headline, RuntimeUi.Ink, 0.22f, 10f);
        arrival = column.Add("Arrival", RuntimeUi.Body, RuntimeUi.Muted);
        plan = column.Add("Plan", RuntimeUi.Caption, RuntimeUi.Muted, 0f, 0f);
        plan.richText = true;
    }
}
