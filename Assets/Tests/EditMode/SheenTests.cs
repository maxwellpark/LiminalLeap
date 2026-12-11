using NUnit.Framework;

public class SheenTests
{
    private const int Size = 32;
    private const int Up = 2;     // CubemapFace.PositiveY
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
        var pixels = Sheen.Face(Size, Up, 1f);
        var middle = pixels[(Size / 2) * Size + Size / 2];
        var edge = pixels[0];

        Assert.Greater(middle, edge + 0.3f, "a bright strip against the dim surround");
        Assert.AreEqual(Sheen.Base, edge, 0.0001f);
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
        var weak = Sheen.Face(Size, Up, 0.3f)[(Size / 2) * Size + Size / 2];
        var strong = Sheen.Face(Size, Up, 1f)[(Size / 2) * Size + Size / 2];

        Assert.Greater(strong, weak);
        foreach (var face in new[] { 0, 1, Up, Down, 4, 5 })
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
        CollectionAssert.AreEqual(Sheen.Face(Size, Up, 0.8f), Sheen.Face(Size, Up, 0.8f));
        Assert.AreEqual(Size * Size, Sheen.Face(Size, Up, 0.8f).Length);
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
}
