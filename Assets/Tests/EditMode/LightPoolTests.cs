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
}
