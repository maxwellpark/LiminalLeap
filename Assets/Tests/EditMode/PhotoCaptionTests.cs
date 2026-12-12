using System.Linq;
using NUnit.Framework;

public class PhotoCaptionTests
{
    [Test]
    public void ItNamesThePlaceAndTheVisitor()
    {
        var lines = PhotoCaption.For("The office", 3).Split('\n');

        Assert.AreEqual("THE OFFICE", lines[0]);
        Assert.That(lines[1], Does.StartWith(VisitLog.Visitor));
        Assert.That(lines[1], Does.Contain("3 VISITS FILED"));
    }

    [Test]
    public void ItCountsOneAndNone()
    {
        Assert.That(PhotoCaption.For("The house", 1), Does.Contain("1 VISIT FILED"));
        Assert.That(PhotoCaption.For("The house", 0), Does.Contain("NO VISITS FILED"));
        Assert.That(PhotoCaption.For("The house", -2), Does.Contain("NO VISITS FILED"));
    }

    [Test]
    public void WithoutAPlaceItNamesTheGame()
    {
        Assert.That(PhotoCaption.For(null, 2), Does.StartWith("LIMINAL LEAP\n"));
        Assert.That(PhotoCaption.For("", 2), Does.StartWith("LIMINAL LEAP\n"));
    }

    [Test]
    public void ABigCountReadsAsAFloor()
    {
        Assert.That(PhotoCaption.For("The school", int.MaxValue), Does.Contain("999+ VISITS FILED"));
    }

    [Test]
    public void ItNeverSaysHowAVisitEnded()
    {
        foreach (var visits in new[] { 0, 1, 5, 400 })
        {
            var text = PhotoCaption.For("A house that's almost yours", visits).ToLowerInvariant();
            foreach (var word in new[] { "died", "dead", "death", "kill" })
            {
                StringAssert.DoesNotContain(word, text);
            }
        }
    }

    [Test]
    public void ItIsTwoShortLines()
    {
        foreach (var visits in new[] { 0, 1, 999, int.MaxValue })
        {
            var lines = PhotoCaption.For("A house that's almost yours", visits).Split('\n');

            Assert.AreEqual(2, lines.Length);
            Assert.IsTrue(lines.All(l => l.Length > 0 && l.Length <= PhotoCaption.MaxLineLength), string.Join("|", lines));
        }
    }
}
