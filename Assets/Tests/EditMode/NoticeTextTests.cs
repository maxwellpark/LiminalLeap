using System;
using System.Linq;
using NUnit.Framework;

public class NoticeTextTests
{
    private static readonly string[] Places = { "office", "school", "house", null, "somewhere else" };

    [Test]
    public void ItNamesTheVisitsTheBuildingHasFiled()
    {
        Assert.That(NoticeText.For(7, "office"), Does.Contain("7 VISITS"));
        Assert.That(NoticeText.For(1, "office"), Does.Contain("1 VISIT ON FILE"));
    }

    [Test]
    public void WithNoVisitsTheBodyIsTheSameEverywhere()
    {
        var bodies = Places.Select(p => Body(NoticeText.For(0, p))).Distinct().ToArray();

        Assert.AreEqual(1, bodies.Length);
        Assert.That(bodies[0], Does.Contain("NO VISITS ON FILE"));
    }

    [Test]
    public void TheHeadingNamesThePlace()
    {
        Assert.That(NoticeText.For(3, "school"), Does.StartWith("NOTICE  THE SCHOOL"));
        Assert.That(NoticeText.For(3, "house"), Does.StartWith("NOTICE  THE HOUSE"));
        Assert.That(NoticeText.For(3, null), Does.StartWith("NOTICE  THE BUILDING"));
    }

    [Test]
    public void ItNeverSaysHowAVisitEnded()
    {
        foreach (var visits in new[] { 0, 1, 2, 12, 400, int.MaxValue })
        {
            foreach (var place in Places)
            {
                var text = NoticeText.For(visits, place).ToLowerInvariant();
                foreach (var word in new[] { "died", "dead", "death", "killed", "kill" })
                {
                    StringAssert.DoesNotContain(word, text);
                }
            }
        }
    }

    [Test]
    public void ItFitsTheSheetForAnyCount()
    {
        foreach (var visits in new[] { -5, 0, 1, 2, 9, 10, 999, 1000, 123456, int.MaxValue })
        {
            foreach (var place in Places)
            {
                var lines = NoticeText.For(visits, place).Split('\n');

                Assert.LessOrEqual(lines.Length, NoticeText.MaxLines, $"{visits} {place}");
                Assert.IsTrue(lines.All(l => l.Length > 0 && l.Length <= NoticeText.MaxLineLength), $"{visits} {place}: {string.Join("|", lines)}");
            }
        }
    }

    [Test]
    public void ABigCountReadsAsAFloorNotAnOverflow()
    {
        Assert.That(NoticeText.For(int.MaxValue, "office"), Does.Contain("999+ VISITS"));
        Assert.That(NoticeText.For(-5, "office"), Does.Contain("NO VISITS ON FILE"));
    }

    [Test]
    public void ItIsTheSameEveryTime()
    {
        Assert.AreEqual(NoticeText.For(4, "house"), NoticeText.For(4, "house"));
    }

    [Test]
    public void ItIsUpperCaseLikeTheRestOfTheSignage()
    {
        var text = NoticeText.For(4, "house");

        Assert.AreEqual(text.ToUpperInvariant(), text);
    }

    private static string Body(string text)
    {
        return string.Join("\n", text.Split('\n').Skip(1));
    }
}
