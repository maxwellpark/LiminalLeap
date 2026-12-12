using NUnit.Framework;

public class SeamTests
{
    [Test]
    public void TheSeamIsDarkestWhereTheSurfacesMeetAndFadesToNothing()
    {
        var ramp = Seam.Ramp(64, 0.6f, 2f);

        Assert.AreEqual(64, ramp.Length);
        Assert.AreEqual(0.6f, ramp[0], 0.0001f, "the corner takes the full strength");
        Assert.AreEqual(0f, ramp[63], 0.0001f, "and it is gone by the far edge");
        for (var i = 1; i < ramp.Length; i++)
        {
            Assert.LessOrEqual(ramp[i], ramp[i - 1], "never darker further from the corner: " + i);
        }
    }

    [Test]
    public void TheCornerIsFarDarkerThanTheMiddleOfTheBand()
    {
        var ramp = Seam.Ramp(64, 0.6f, 2f);

        Assert.Greater(ramp[2], ramp[32] * 3f, "near the corner, well past the middle's");
        Assert.Less(ramp[32], 0.2f, "the middle of the band is nearly clear");
    }

    [Test]
    public void ItIsTheSameEveryTime()
    {
        CollectionAssert.AreEqual(Seam.Ramp(32, 0.5f, 1.5f), Seam.Ramp(32, 0.5f, 1.5f));
    }

    [Test]
    public void NoStrengthLeavesEveryPixelAlone()
    {
        foreach (var alpha in Seam.Ramp(16, 0f, 2f))
        {
            Assert.AreEqual(0f, alpha);
        }
    }

    [Test]
    public void StrengthAndFalloffAreClampedAndARampHasTwoPixelsAtLeast()
    {
        foreach (var alpha in Seam.Ramp(16, 5f, -3f))
        {
            Assert.That(alpha, Is.InRange(0f, Seam.MaxStrength));
        }

        Assert.AreEqual(2, Seam.Ramp(0, 0.5f, 2f).Length, "a ramp has at least two pixels");
    }

    [Test]
    public void ASofterFalloffReachesFurtherUpTheWall()
    {
        var tight = Seam.Ramp(64, 0.6f, 4f);
        var loose = Seam.Ramp(64, 0.6f, 1f);

        Assert.Greater(loose[20], tight[20]);
    }
}
