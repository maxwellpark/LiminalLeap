// What a piece of a fixed corridor shows the map once the player has run through it: the floor at
// the lap's start, a landmark where one stands, an anomaly where one was. Returns how many marks
// were new, so a run can tell what it uncovered.
public static class MapMarker
{
    public static int Passed(PlaceMap map, int at, Floor floor, int landmark, AnomalyKind anomaly, bool fork = false)
    {
        var added = 0;

        if (at == 0 && map.Mark(0, MapMarkKind.Floor, (int)floor))
        {
            added++;
        }

        if (landmark >= 0 && map.Mark(at, MapMarkKind.Landmark, landmark))
        {
            added++;
        }

        if (anomaly != AnomalyKind.None && map.Mark(at, MapMarkKind.Anomaly, (int)anomaly))
        {
            added++;
        }

        if (fork && map.Mark(at, MapMarkKind.Fork))
        {
            added++;
        }
        return added;
    }
}
