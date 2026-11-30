using System.Globalization;

// The HUD's best, the same number the summary shows: today's in a daily, the all-time one otherwise.
public static class BestLine
{
    public static string Text(bool daily, float allTime, float today)
    {
        var best = daily ? today : allTime;
        if (best <= 0f)
        {
            return string.Empty;
        }

        return (daily ? "TODAY " : "BEST ") + best.ToString("N0", CultureInfo.InvariantCulture);
    }
}
