using NUnit.Framework;

public class HumModelTests
{
    [Test]
    public void ADropoutPullsTheHumDownInVolumeAndPitch()
    {
        var lit = HumModel.For(0f, 1f, 0f);
        var dropped = HumModel.For(0f, 0.45f, 0f);

        Assert.Less(dropped.Volume, lit.Volume * 0.5f);
        Assert.Less(dropped.Pitch, lit.Pitch - 0.05f);
    }

    [Test]
    public void TheDarkThinsIt()
    {
        var lit = HumModel.For(0f, 1f, 0f);
        var dark = HumModel.For(1f, 1f, 0f);

        Assert.Less(dark.Volume, lit.Volume);
        Assert.Greater(dark.Volume, 0f, "thin, not gone");
        Assert.Less(dark.Pitch, lit.Pitch);
    }

    [Test]
    public void ACalmBreathRaisesIt()
    {
        var plain = HumModel.For(0f, 1f, 0f);
        var calm = HumModel.For(0f, 1f, 1f);

        Assert.Greater(calm.Volume, plain.Volume);
        Assert.Greater(calm.Pitch, plain.Pitch);
    }

    [Test]
    public void EverythingStaysInsideItsRangeWhateverIsAsked()
    {
        foreach (var darkness in new[] { -3f, 0f, 0.5f, 1f, 9f })
        {
            foreach (var dropout in new[] { -3f, 0f, 0.45f, 1f, 9f })
            {
                foreach (var calm in new[] { -3f, 0f, 0.5f, 1f, 9f })
                {
                    var hum = HumModel.For(darkness, dropout, calm);
                    Assert.That(hum.Volume, Is.InRange(0f, HumModel.MaxVolume), $"{darkness} {dropout} {calm}");
                    Assert.That(hum.Pitch, Is.InRange(HumModel.MinPitch, HumModel.MaxPitch), $"{darkness} {dropout} {calm}");
                }
            }
        }
    }

    [Test]
    public void AFullyLitCalmHumIsTheLoudestItGets()
    {
        Assert.AreEqual(HumModel.MaxVolume, HumModel.For(0f, 1f, 1f).Volume, 0.0001f);
    }

    [Test]
    public void ItFallsAsTheDropoutDeepens()
    {
        var last = float.MaxValue;
        for (var dropout = 1f; dropout >= 0f; dropout -= 0.1f)
        {
            var volume = HumModel.For(0f, dropout, 0f).Volume;
            Assert.LessOrEqual(volume, last + 0.0001f);
            last = volume;
        }
    }
}
