using System;

// Where a fixed corridor's fork stands in its lap: past the last piece any lap's anomaly stretch
// can reach, so a looping door never replays an anomaly or hides one, and out of a breath, since
// the wall between the doors is a hazard.
public static class DetourFork
{
    // The first piece past every stretch LapRule.StretchStart can give for a lap this long.
    public static int ClearFrom(int lapPieces)
    {
        var span = Math.Max(1, lapPieces / 2 - LapRule.StretchPieces);
        return lapPieces / 4 + span - 1 + LapRule.StretchPieces;
    }

    // Nearest the middle of the clear run, leaving two pieces to replay and one before the exit;
    // -1 when every piece there is in a breath.
    public static int At(int lapPieces, Func<int, bool> calm)
    {
        var first = ClearFrom(lapPieces) + 2;
        var last = lapPieces - 2;
        var middle = (first + last) / 2;
        for (var off = 0; off <= last - first; off++)
        {
            foreach (var at in new[] { middle + off, middle - off })
            {
                if (at >= first && at <= last && !calm(at))
                {
                    return at;
                }
            }
        }

        return -1;
    }

    // The looping door lays again the clear pieces just run, back to the fork.
    public static int Replay(int lapPieces, int at)
    {
        return at < 0 ? 0 : at - ClearFrom(lapPieces);
    }
}
