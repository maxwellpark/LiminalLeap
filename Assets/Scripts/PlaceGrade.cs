// The colour and grain a place is seen through, for the post pass and the screen's grain. Plain
// numbers, so it is tested outside Unity.
public readonly struct PlaceGrade
{
    public const float TintMin = 0.75f;
    public const float TintMax = 1.25f;
    public const float SaturationMin = 0.5f;
    public const float GrainMax = 0.12f;
    public const float BloomMax = 1f;
    private const float FilmFps = 24f;

    public readonly float TintR;
    public readonly float TintG;
    public readonly float TintB;
    public readonly float Saturation;     // 1 leaves the colour alone
    public readonly float Grain;
    public readonly float GrainFps;       // 0 holds the grain still
    public readonly float Bloom;
    public readonly float BloomThreshold; // brightness a part must pass to glow

    private PlaceGrade(float r, float g, float b, float saturation, float grain, float grainFps, float bloom, float threshold)
    {
        TintR = r;
        TintG = g;
        TintB = b;
        Saturation = saturation;
        Grain = grain;
        GrainFps = grainFps;
        Bloom = bloom;
        BloomThreshold = threshold;
    }

    // Red over blue: above 0 reads warm, below 0 cold.
    public float Warmth => TintR - TintB;

    // A place that isn't in the story, or none at all, is seen as it is.
    public static PlaceGrade For(string placeId, bool reducedFlashing)
    {
        var fps = reducedFlashing ? 0f : FilmFps;
        switch (placeId)
        {
            case "office":
                return new PlaceGrade(0.93f, 1f, 0.9f, 0.82f, 0.07f, fps, 0.45f, 0.8f);
            case "school":
                return new PlaceGrade(0.88f, 0.96f, 1.08f, 0.78f, 0.06f, fps, 0.55f, 0.78f);
            case "house":
                return new PlaceGrade(1.1f, 0.98f, 0.84f, 0.92f, 0.08f, fps, 0.5f, 0.8f);
            default:
                return new PlaceGrade(1f, 1f, 1f, 1f, 0.06f, fps, 0.3f, 0.8f);
        }
    }
}
