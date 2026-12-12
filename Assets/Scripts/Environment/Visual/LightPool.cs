using System;
using System.Collections.Generic;

// Which ceiling strips get one of the few real lights: the nearest ahead and the last behind.
public static class LightPool
{
    // Indices into stripZ, nearest ahead first and then nearest behind. A strip at playerZ is ahead.
    public static int[] Pick(IReadOnlyList<float> stripZ, float playerZ, int ahead, int behind, int count)
    {
        var picked = new List<int>();
        Pick(stripZ, playerZ, ahead, behind, count, picked);
        return picked.ToArray();
    }

    // The same into a list the caller keeps, since this runs ten times a second in a run.
    public static void Pick(IReadOnlyList<float> stripZ, float playerZ, int ahead, int behind, int count, List<int> into)
    {
        into.Clear();
        if (stripZ == null || stripZ.Count == 0 || count <= 0)
        {
            return;
        }

        var frontCount = 0;
        var backCount = 0;
        for (var i = 0; i < stripZ.Count; i++)
        {
            if (float.IsNaN(stripZ[i]))
            {
                continue;
            }

            if (stripZ[i] >= playerZ)
            {
                frontCount++;
            }
            else
            {
                backCount++;
            }
        }

        var takeFront = Math.Min(Math.Max(ahead, 0), frontCount);
        var takeBack = Math.Min(Math.Max(behind, 0), backCount);

        // Quotas the corridor can't fill go to the other side, so the pool is never left short.
        var spare = count - takeFront - takeBack;
        if (spare > 0)
        {
            var moreFront = Math.Min(spare, frontCount - takeFront);
            takeFront += moreFront;
            spare -= moreFront;
            takeBack += Math.Min(spare, backCount - takeBack);
        }

        // Over the pool: the strips behind go first, then the farthest ahead.
        while (takeFront + takeBack > count)
        {
            if (takeBack > 0)
            {
                takeBack--;
            }
            else
            {
                takeFront--;
            }
        }

        Take(stripZ, playerZ, true, takeFront, into);
        Take(stripZ, playerZ, false, takeBack, into);
    }

    // The next one in order each time, from the last taken: a few strips of many, so no sort.
    // Ahead is lowest height first, behind highest first, and the index settles a tie.
    private static void Take(IReadOnlyList<float> stripZ, float playerZ, bool ahead, int take, List<int> into)
    {
        var last = -1;
        for (var n = 0; n < take; n++)
        {
            var best = -1;
            for (var i = 0; i < stripZ.Count; i++)
            {
                var z = stripZ[i];
                if (float.IsNaN(z) || (z >= playerZ) != ahead || (last >= 0 && !Before(stripZ, last, i, ahead)))
                {
                    continue;
                }

                if (best < 0 || Before(stripZ, i, best, ahead))
                {
                    best = i;
                }
            }

            into.Add(best);
            last = best;
        }
    }

    private static bool Before(IReadOnlyList<float> stripZ, int a, int b, bool ahead)
    {
        if (stripZ[a] == stripZ[b])
        {
            return a < b;
        }

        return ahead ? stripZ[a] < stripZ[b] : stripZ[a] > stripZ[b];
    }
}
