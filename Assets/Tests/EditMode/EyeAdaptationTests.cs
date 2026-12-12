using NUnit.Framework;

public class EyeAdaptationTests
{
    private static float Settle(float exposure, float darkness, bool reduced, float seconds)
    {
        for (var t = 0f; t < seconds; t += 0.05f)
        {
            exposure = EyeAdaptation.Step(exposure, darkness, 0.05f, reduced);
        }

        return exposure;
    }

    [Test]
    public void ItStaysPutInTheLight()
    {
        Assert.AreEqual(1f, Settle(1f, 0f, false, 20f), 0.0001f);
    }

    [Test]
    public void TheDarkerItGetsTheMoreItBrightens()
    {
        var dim = Settle(1f, 0.3f, false, 30f);
        var dark = Settle(1f, 1f, false, 30f);

        Assert.Greater(dim, 1.05f);
        Assert.Greater(dark, dim);
        Assert.AreEqual(EyeAdaptation.MaxExposure, dark, 0.0001f);
    }

    [Test]
    public void ItBrightensSlowlyAndSettlesBackQuickly()
    {
        var after = Settle(1f, 1f, false, 1f);
        var back = Settle(EyeAdaptation.MaxExposure, 0f, false, 1f);

        Assert.AreEqual(1.35f, after, 0.0001f, "0.35 a second up");
        Assert.AreEqual(1f, back, 0.0001f, "back to normal inside a second");
        Assert.AreEqual(1.3f, EyeAdaptation.Step(EyeAdaptation.MaxExposure, 0f, 0.25f, false), 0.0001f, "1.2 a second down");
    }

    [Test]
    public void ItNeverLeavesItsRange()
    {
        var exposure = 1f;
        foreach (var darkness in new[] { -4f, 0f, 0.5f, 1f, 9f, float.NaN })
        {
            foreach (var dt in new[] { 0.001f, 0.05f, 0.5f, 30f })
            {
                exposure = EyeAdaptation.Step(exposure, darkness, dt, false);

                Assert.GreaterOrEqual(exposure, 1f, $"{darkness} {dt}");
                Assert.LessOrEqual(exposure, EyeAdaptation.MaxExposure, $"{darkness} {dt}");
            }
        }
    }

    [Test]
    public void ReducedFlashingReachesLessAndMovesSlower()
    {
        Assert.AreEqual(1.24f, Settle(1f, 1f, true, 30f), 0.0001f, "40 per cent of the reach");
        Assert.AreEqual(1.175f, EyeAdaptation.Step(1f, 1f, 1f, true), 0.0001f, "half the speed");
    }

    [Test]
    public void NoTimeMovesNothing()
    {
        Assert.AreEqual(1.3f, EyeAdaptation.Step(1.3f, 1f, 0f, false));
        Assert.AreEqual(1.3f, EyeAdaptation.Step(1.3f, 1f, -1f, false));
        Assert.AreEqual(1.3f, EyeAdaptation.Step(1.3f, 1f, float.NaN, false));
        Assert.AreEqual(1f, EyeAdaptation.Step(float.NaN, 0f, 0.1f, false));
        Assert.AreEqual(EyeAdaptation.MaxExposure, EyeAdaptation.Step(1f, 1f, float.PositiveInfinity, false));
    }
}
