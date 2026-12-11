using NUnit.Framework;

public class PlaceGradeTests
{
    private static readonly string[] Ids = { "office", "school", "house" };

    [Test]
    public void EachPlaceHasItsOwnGrade()
    {
        for (var i = 0; i < Ids.Length; i++)
        {
            for (var j = i + 1; j < Ids.Length; j++)
            {
                var a = PlaceGrade.For(Ids[i], false);
                var b = PlaceGrade.For(Ids[j], false);
                Assert.AreNotEqual((a.TintR, a.TintG, a.TintB), (b.TintR, b.TintG, b.TintB), Ids[i] + " and " + Ids[j]);
            }
        }
    }

    [Test]
    public void EveryValueStaysInsideItsRange()
    {
        foreach (var id in new[] { "office", "school", "house", "", null, "elsewhere" })
        {
            foreach (var reduced in new[] { false, true })
            {
                var grade = PlaceGrade.For(id, reduced);
                foreach (var tint in new[] { grade.TintR, grade.TintG, grade.TintB })
                {
                    Assert.That(tint, Is.InRange(PlaceGrade.TintMin, PlaceGrade.TintMax), id);
                }

                Assert.That(grade.Saturation, Is.InRange(PlaceGrade.SaturationMin, 1f), id);
                Assert.That(grade.Grain, Is.InRange(0f, PlaceGrade.GrainMax), id);
                Assert.That(grade.GrainFps, Is.InRange(0f, 30f), id);
                Assert.That(grade.Bloom, Is.InRange(0f, PlaceGrade.BloomMax), id);
                Assert.That(grade.BloomThreshold, Is.InRange(0.5f, 0.95f), id);
            }
        }
    }

    [Test]
    public void ReducedFlashingHoldsTheGrainStill()
    {
        foreach (var id in Ids)
        {
            var moving = PlaceGrade.For(id, false);
            var still = PlaceGrade.For(id, true);
            Assert.Greater(moving.GrainFps, 0f, id);
            Assert.AreEqual(0f, still.GrainFps, id);
            Assert.AreEqual(moving.Grain, still.Grain, "the grain is still there, only not moving: " + id);
        }
    }

    [Test]
    public void TheHouseIsWarmerThanTheSchool()
    {
        Assert.Greater(PlaceGrade.For("house", false).Warmth, PlaceGrade.For("school", false).Warmth);
        Assert.Less(PlaceGrade.For("school", false).Warmth, 0f, "the school is cold");
        Assert.Greater(PlaceGrade.For("house", false).Warmth, 0f, "the house is amber");
    }

    [Test]
    public void TheOfficeLeansGreen()
    {
        var office = PlaceGrade.For("office", false);
        Assert.Greater(office.TintG, office.TintR);
        Assert.Greater(office.TintG, office.TintB);
    }

    [Test]
    public void NoPlaceGetsTheNeutralGradeAndTheNamedOnesDont()
    {
        var neutral = PlaceGrade.For(null, false);
        Assert.AreEqual(1f, neutral.TintR);
        Assert.AreEqual(1f, neutral.TintG);
        Assert.AreEqual(1f, neutral.TintB);
        Assert.AreEqual(1f, neutral.Saturation);
        Assert.AreEqual(neutral.Grain, PlaceGrade.For("elsewhere", false).Grain);

        foreach (var id in Ids)
        {
            Assert.AreNotEqual(1f, PlaceGrade.For(id, false).Saturation, id);
        }
    }

    [Test]
    public void TheGrainDiffersByPlaceAndFitsTheScaleItIsDrawnOn()
    {
        // The screen's grain is baked at GrainMax and scaled down to the place's, so none may exceed it.
        foreach (var id in Ids)
        {
            Assert.LessOrEqual(PlaceGrade.For(id, false).Grain, PlaceGrade.GrainMax, id);
        }

        var grains = new System.Collections.Generic.HashSet<float>();
        foreach (var id in Ids)
        {
            grains.Add(PlaceGrade.For(id, false).Grain);
        }

        Assert.AreEqual(Ids.Length, grains.Count, "each place's grain is its own");
    }
}
