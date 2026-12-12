// The two lines under a saved frame: where it was taken and whose visit it was.
public static class PhotoCaption
{
    public const int MaxLineLength = 40;

    // Past this the count reads "999+".
    private const int Shown = 999;

    public static string For(string placeName, int visits)
    {
        var where = string.IsNullOrWhiteSpace(placeName) ? "LIMINAL LEAP" : placeName.Trim().ToUpperInvariant();
        if (where.Length > MaxLineLength)
        {
            where = where.Substring(0, MaxLineLength);
        }

        return where + "\n" + VisitLog.Visitor + "  " + Filed(visits);
    }

    private static string Filed(int visits)
    {
        if (visits <= 0)
        {
            return "NO VISITS FILED";
        }

        return visits == 1 ? "1 VISIT FILED" : (visits > Shown ? Shown + "+" : visits.ToString()) + " VISITS FILED";
    }
}
