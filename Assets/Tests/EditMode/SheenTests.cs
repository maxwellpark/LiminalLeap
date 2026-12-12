using NUnit.Framework;

public class SheenTests
{
    private const int Size = 32;
    private const int Down = 3;   // CubemapFace.NegativeY

    [Test]
    public void NoSheenLeavesEveryFaceAPlainGrey()
    {
        for (var face = 0; face < 6; face++)
        {
            var pixels = Sheen.Face(Size, face, 0f);
            foreach (var p in pixels)
            {
                Assert.AreEqual(Sheen.Base, p, 0.0001f, "face " + face);
            }
        }
    }

    [Test]
    public void TheCeilingFaceCarriesAStripOfLightDownItsMiddle()
    {
        var pixels = Sheen.Face(Size, Sheen.Up, 1f);
        var middle = pixels[(Size / 2) * Size + Size / 2];
        var edge = pixels[0];

        Assert.Greater(middle, edge + 0.3f, "a bright strip against the dim surround");
        Assert.AreEqual(Sheen.Base, edge, 0.0001f);
    }

    [Test]
    public void TheEndFacesCarryAWedgeOfLightThatNarrowsToTheHorizon()
    {
        foreach (var face in new[] { Sheen.Ahead, Sheen.Behind })
        {
            var pixels = Sheen.Face(Size, face, 1f);
            var high = (int)(Size * 0.95f);
            var low = (int)(Size * 0.7f);

            Assert.Greater(pixels[high * Size + Size / 2], Sheen.Base + 0.3f, "bright up the middle: " + face);
            Assert.AreEqual(Sheen.Base, pixels[high * Size], 0.0001f, "and dim at the side: " + face);
            Assert.Greater(Lit(pixels, high), Lit(pixels, low), "wider far above the horizon than near it: " + face);
            Assert.Greater(Lit(pixels, low), 0, "still a strip near the horizon: " + face);
            Assert.AreEqual(Sheen.Base, pixels[(Size / 2) * Size + Size / 2], 0.05f, "gone at the horizon: " + face);
        }
    }

    [Test]
    public void TheWedgeIsTheSameAboveAndBelowTheHorizon()
    {
        var pixels = Sheen.Face(Size, Sheen.Ahead, 1f);

        for (var y = 0; y < Size; y++)
        {
            for (var x = 0; x < Size; x++)
            {
                Assert.AreEqual(pixels[y * Size + x], pixels[(Size - 1 - y) * Size + x], 0.0001f);
            }
        }
    }

    [Test]
    public void TheSideFacesStayPlain()
    {
        foreach (var face in new[] { 0, 1 })
        {
            foreach (var p in Sheen.Face(Size, face, 1f))
            {
                Assert.AreEqual(Sheen.Base, p, 0.0001f, "face " + face);
            }
        }
    }

    [Test]
    public void TheFloorsOwnFaceStaysDark()
    {
        foreach (var p in Sheen.Face(Size, Down, 1f))
        {
            Assert.AreEqual(Sheen.Base, p, 0.0001f);
        }
    }

    [Test]
    public void TheStripGrowsWithTheStrengthAndNothingLeavesTheRange()
    {
        var weak = Sheen.Face(Size, Sheen.Up, 0.3f)[(Size / 2) * Size + Size / 2];
        var strong = Sheen.Face(Size, Sheen.Up, 1f)[(Size / 2) * Size + Size / 2];

        Assert.Greater(strong, weak);
        foreach (var face in new[] { 0, 1, Sheen.Up, Down, Sheen.Ahead, Sheen.Behind })
        {
            foreach (var p in Sheen.Face(Size, face, 9f))
            {
                Assert.That(p, Is.InRange(0f, 1f));
            }
        }
    }

    [Test]
    public void ItIsTheSameEveryTime()
    {
        CollectionAssert.AreEqual(Sheen.Face(Size, Sheen.Up, 0.8f), Sheen.Face(Size, Sheen.Up, 0.8f));
        Assert.AreEqual(Size * Size, Sheen.Face(Size, Sheen.Up, 0.8f).Length);
    }

    [Test]
    public void FloorsShineInTheOrderTheyAreWaxed()
    {
        Assert.Less(Sheen.Smoothness(Floor.Carpet), Sheen.Smoothness(Floor.Boards));
        Assert.Less(Sheen.Smoothness(Floor.Boards), Sheen.Smoothness(Floor.Linoleum));
        Assert.Less(Sheen.Smoothness(Floor.Linoleum), Sheen.Smoothness(Floor.Tile));
        foreach (Floor floor in System.Enum.GetValues(typeof(Floor)))
        {
            Assert.That(Sheen.Smoothness(floor), Is.InRange(0f, 0.9f), floor.ToString());
        }
    }

    // How many pixels of a row are lit.
    private static int Lit(float[] pixels, int row)
    {
        var count = 0;
        for (var x = 0; x < Size; x++)
        {
            count += pixels[row * Size + x] > Sheen.Base + 0.2f ? 1 : 0;
        }

        return count;
    }
}

