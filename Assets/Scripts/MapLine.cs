using System.Text;

// A place's lap as one line of its floor plan, for the summary and the title card: one cell per
// piece, blank where nothing is known yet, the exit at the end. Rich text, in the fallback face's
// shapes, since the signage face has none.
public static class MapLine
{
    public const char Unknown = '·';
    public const char Landmark = '▲';
    public const char Anomaly = '×';
    public const char Fork = '○';
    public const char Exit = '■';

    public const string UnknownColour = "#4A505A";
    public const string LandmarkColour = "#C9CED6";
    public const string AnomalyColour = "#E5534B";
    public const string ForkColour = "#E8C547";
    public const string ExitColour = "#6FB7C9";

    // Length is the lap's pieces before its exit, as Place.Length.
    public static string Render(PlaceMap map, int length)
    {
        var line = new StringBuilder();
        for (var at = 0; at <= length; at++)
        {
            var (glyph, colour) = Cell(map, at, length);
            line.Append("<color=").Append(colour).Append('>').Append(glyph).Append("</color>");
        }

        return line.ToString();
    }

    // The line as shown, in even cells so the plan reads as one, or nothing before a run has marked
    // anything.
    public static string Shown(PlaceMap map, int length)
    {
        return HasAnything(map) ? "<mspace=0.62em>" + Render(map, length) + "</mspace>" : string.Empty;
    }

    // Nothing worth drawing until a run has marked something.
    public static bool HasAnything(PlaceMap map)
    {
        return map != null && (map.Count(MapMarkKind.Landmark) > 0 || map.Count(MapMarkKind.Anomaly) > 0
            || map.Count(MapMarkKind.Fork) > 0);
    }

    // An anomaly seen there says more than a fork, and a fork more than the landmark there.
    private static (char, string) Cell(PlaceMap map, int at, int length)
    {
        if (at == length)
        {
            return (Exit, ExitColour);
        }

        if (map != null)
        {
            for (var i = 0; i < map.Marks.Count; i++)
            {
                if (map.Marks[i].At == at && map.Marks[i].Kind == MapMarkKind.Anomaly)
                {
                    return (Anomaly, AnomalyColour);
                }
            }

            for (var i = 0; i < map.Marks.Count; i++)
            {
                if (map.Marks[i].At == at && map.Marks[i].Kind == MapMarkKind.Fork)
                {
                    return (Fork, ForkColour);
                }
            }

            for (var i = 0; i < map.Marks.Count; i++)
            {
                if (map.Marks[i].At == at && map.Marks[i].Kind == MapMarkKind.Landmark)
                {
                    return (Landmark, LandmarkColour);
                }
            }
        }

        return (Unknown, UnknownColour);
    }
}
