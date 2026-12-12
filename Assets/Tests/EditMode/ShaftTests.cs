using NUnit.Framework;

public class ShaftTests
{
    [Test]
    public void AnUnlitStripHasNoShaft()
    {
        Assert.AreEqual(0f, Shaft.Alpha(0f, 0f, false));
        Assert.AreEqual(0f, Shaft.Alpha(0f, 1f, false));
        Assert.AreEqual(0f, Shaft.Alpha(-3f, 0.5f, false));
    }

    [Test]
    public void ItRisesWithTheLightsLevel()
    {
        Assert.Greater(Shaft.Alpha(0.5f, 0.3f, false), Shaft.Alpha(0.25f, 0.3f, false));
        Assert.Greater(Shaft.Alpha(1f, 0.3f, false), Shaft.Alpha(0.5f, 0.3f, false));
    }

    [Test]
    public void TheAirShowsMoreInTheDark()
    {
        Assert.Greater(Shaft.Alpha(1f, 1f, false), Shaft.Alpha(1f, 0f, false));
        Assert.Greater(Shaft.Alpha(1f, 0f, false), 0f, "visible even in the light");
    }

    [Test]
    public void ItNeverPassesTheCeiling()
    {
        foreach (var level in new[] { -1f, 0f, 0.3f, 1f, 5f, float.PositiveInfinity })
        {
            foreach (var darkness in new[] { -1f, 0f, 0.5f, 1f, 7f })
            {
                Assert.LessOrEqual(Shaft.Alpha(level, darkness, false), Shaft.MaxAlpha, $"{level} {darkness}");
                Assert.GreaterOrEqual(Shaft.Alpha(level, darkness, false), 0f, $"{level} {darkness}");
            }
        }

        Assert.AreEqual(Shaft.MaxAlpha, Shaft.Alpha(1f, 1f, false), 0.0001f);
    }

    [Test]
    public void ReducedFlashingHalvesIt()
    {
        Assert.AreEqual(Shaft.Alpha(0.8f, 0.4f, false) * 0.5f, Shaft.Alpha(0.8f, 0.4f, true), 0.0001f);
    }

    [Test]
    public void NotANumberIsNoShaft()
    {
        Assert.AreEqual(0f, Shaft.Alpha(float.NaN, 0.5f, false));
        Assert.AreEqual(Shaft.Alpha(1f, 0f, false), Shaft.Alpha(1f, float.NaN, false), 0.0001f);
    }
}
