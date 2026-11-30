using NUnit.Framework;

public class BestLineTests
{
    [Test]
    public void NothingToShowUntilThereIsABest()
    {
        Assert.IsEmpty(BestLine.Text(false, 0f, 0f));
        Assert.IsEmpty(BestLine.Text(true, 5000f, 0f));
    }

    [Test]
    public void ADailyShowsTodaysBestAsTheSummaryDoes()
    {
        Assert.AreEqual("TODAY 1,250", BestLine.Text(true, 9000f, 1250f));
    }

    [Test]
    public void OtherRunsShowTheAllTimeBestWithThousands()
    {
        Assert.AreEqual("BEST 4,210", BestLine.Text(false, 4210f, 300f));
    }
}
