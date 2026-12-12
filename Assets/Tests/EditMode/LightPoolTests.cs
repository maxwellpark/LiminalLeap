using System;
using System.Collections.Generic;
using NUnit.Framework;

public class LightPoolTests
{
    private static readonly float[] Strips = { 0f, 10f, 20f, 30f, 40f, 50f, 60f };

    [Test]
    public void NeverMoreThanThePoolHolds()
    {
        Assert.AreEqual(4, LightPool.Pick(Strips, 25f, 3, 1, 4).Length);
        Assert.AreEqual(2, LightPool.Pick(Strips, 25f, 5, 5, 2).Length);
        Assert.AreEqual(0, LightPool.Pick(Strips, 25f, 3, 1, 0).Length);
    }

    [Test]
    public void TheNearestAheadComeFirstThenTheNearestBehind()
    {
        var picked = LightPool.Pick(Strips, 25f, 3, 1, 4);

        CollectionAssert.AreEqual(new[] { 3, 4, 5, 2 }, picked);
    }

    [Test]
    public void AStripAtThePlayerIsAhead()
    {
        var picked = LightPool.Pick(Strips, 30f, 1, 1, 2);

        CollectionAssert.AreEqual(new[] { 3, 2 }, picked);
    }

    [Test]
    public void FewerStripsThanThePoolGivesFewerLights()
    {
        var picked = LightPool.Pick(new[] { 5f, 15f }, 10f, 3, 1, 4);

        CollectionAssert.AreEquivalent(new[] { 0, 1 }, picked);
    }

    [Test]
    public void ThePlayerPastEveryStripStillGetsTheLastOnesBehind()
    {
        var picked = LightPool.Pick(Strips, 100f, 3, 1, 4);

        CollectionAssert.AreEqual(new[] { 6, 5, 4, 3 }, picked, "the unused quota goes to the strips behind");
    }

    [Test]
    public void ThePlayerBeforeEveryStripGetsOnlyTheOnesAhead()
    {
        var picked = LightPool.Pick(Strips, -10f, 3, 1, 4);

        CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, picked);
    }

    [Test]
    public void TheSameInputIsTheSameAnswer()
    {
        CollectionAssert.AreEqual(LightPool.Pick(Strips, 33f, 3, 1, 4), LightPool.Pick(Strips, 33f, 3, 1, 4));
    }

    [Test]
    public void AnOutOfOrderListIsPickedByDistanceNotByPosition()
    {
        var shuffled = new[] { 40f, 0f, 20f, 10f, 30f };

        var picked = LightPool.Pick(shuffled, 15f, 2, 1, 3);

        CollectionAssert.AreEqual(new[] { 2, 4, 3 }, picked);
    }

    [Test]
    public void StripsAtTheSameDistanceKeepTheirOrder()
    {
        var picked = LightPool.Pick(new[] { 10f, 10f, 10f }, 0f, 2, 0, 2);

        CollectionAssert.AreEqual(new[] { 0, 1 }, picked);
    }

    [Test]
    public void BadInputGivesNoLights()
    {
        Assert.AreEqual(0, LightPool.Pick(null, 0f, 3, 1, 4).Length);
        Assert.AreEqual(0, LightPool.Pick(new float[0], 0f, 3, 1, 4).Length);
        CollectionAssert.AreEqual(new[] { 1 }, LightPool.Pick(new[] { float.NaN, 5f }, 0f, 3, 1, 4));
    }

    [Test]
    public void NegativeQuotasAreTreatedAsZero()
    {
        var picked = LightPool.Pick(Strips, 25f, -3, -1, 4);

        Assert.LessOrEqual(picked.Length, 4);
        CollectionAssert.AllItemsAreUnique(picked);
    }

    [Test]
    public void NoStripIsPickedTwice()
    {
        CollectionAssert.AllItemsAreUnique(LightPool.Pick(Strips, 25f, 5, 5, 6));
    }

    [Test]
    public void TheBufferOverloadMatchesTheSortedReferenceAndIsReused()
    {
        var random = new Random(7);
        var into = new List<int> { 99, 98 };
        for (var round = 0; round < 200; round++)
        {
            var z = new float[random.Next(0, 12)];
            for (var i = 0; i < z.Length; i++)
            {
                // Repeats and the odd NaN, which the ordering has to settle on the index.
                z[i] = random.Next(0, 6) == 0 ? float.NaN : random.Next(0, 8) * 5f;
            }

            var playerZ = random.Next(0, 9) * 5f;
            var ahead = random.Next(0, 5);
            var behind = random.Next(0, 5);
            var count = random.Next(0, 7);

            LightPool.Pick(z, playerZ, ahead, behind, count, into);

            CollectionAssert.AreEqual(Reference(z, playerZ, ahead, behind, count), into, $"round {round}");
        }
    }

    [Test]
    public void RepeatedHeightsAreTakenInIndexOrder()
    {
        var picked = LightPool.Pick(new[] { 10f, 10f, 10f, 5f }, 5f, 3, 0, 3);

        CollectionAssert.AreEqual(new[] { 3, 0, 1 }, picked);
    }

    // The first version, which sorted two lists: slow to run every tenth of a second, easy to trust.
    private static int[] Reference(float[] stripZ, float playerZ, int ahead, int behind, int count)
    {
        var front = new List<int>();
        var back = new List<int>();
        for (var i = 0; i < stripZ.Length; i++)
        {
            if (!float.IsNaN(stripZ[i]))
            {
                (stripZ[i] >= playerZ ? front : back).Add(i);
            }
        }

        front.Sort((a, b) => stripZ[a] != stripZ[b] ? stripZ[a].CompareTo(stripZ[b]) : a.CompareTo(b));
        back.Sort((a, b) => stripZ[a] != stripZ[b] ? stripZ[b].CompareTo(stripZ[a]) : a.CompareTo(b));

        if (count <= 0)
        {
            return new int[0];
        }

        var takeFront = Math.Min(Math.Max(ahead, 0), front.Count);
        var takeBack = Math.Min(Math.Max(behind, 0), back.Count);
        var spare = count - takeFront - takeBack;
        if (spare > 0)
        {
            var moreFront = Math.Min(spare, front.Count - takeFront);
            takeFront += moreFront;
            spare -= moreFront;
            takeBack += Math.Min(spare, back.Count - takeBack);
        }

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

        var picked = new List<int>();
        picked.AddRange(front.GetRange(0, takeFront));
        picked.AddRange(back.GetRange(0, takeBack));
        return picked.ToArray();
    }
}
