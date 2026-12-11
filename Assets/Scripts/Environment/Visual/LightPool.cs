using System;
using System.Collections.Generic;

// Which ceiling strips get one of the few real lights: the nearest ahead of the player and the
// last few behind, never more than the pool holds.
public static class LightPool
{
    // Indices into stripZ, nearest ahead first and then nearest behind. A strip at playerZ is ahead.
    public static int[] Pick(IReadOnlyList<float> stripZ, float playerZ, int ahead, int behind, int count)
    {
        if (stripZ == null || stripZ.Count == 0 || count <= 0)
        {
            return Array.Empty<int>();
        }

        var front = new List<int>();
        var back = new List<int>();
        for (var i = 0; i < stripZ.Count; i++)
        {
            if (float.IsNaN(stripZ[i]))
            {
                continue;
            }

            (stripZ[i] >= playerZ ? front : back).Add(i);
        }

        // Stable on the index, so the same input is always the same answer.
        front.Sort((a, b) => stripZ[a] != stripZ[b] ? stripZ[a].CompareTo(stripZ[b]) : a.CompareTo(b));
        back.Sort((a, b) => stripZ[a] != stripZ[b] ? stripZ[b].CompareTo(stripZ[a]) : a.CompareTo(b));

        var takeFront = Math.Min(Math.Max(ahead, 0), front.Count);
        var takeBack = Math.Min(Math.Max(behind, 0), back.Count);

        // Quotas the corridor can't fill go to the other side, so the pool is never left short.
        var spare = count - takeFront - takeBack;
        if (spare > 0)
        {
            var moreFront = Math.Min(spare, front.Count - takeFront);
            takeFront += moreFront;
            spare -= moreFront;
            takeBack += Math.Min(spare, back.Count - takeBack);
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

        var picked = new int[takeFront + takeBack];
        for (var i = 0; i < takeFront; i++)
        {
            picked[i] = front[i];
        }

        for (var i = 0; i < takeBack; i++)
        {
            picked[takeFront + i] = back[i];
        }

        return picked;
    }
}
