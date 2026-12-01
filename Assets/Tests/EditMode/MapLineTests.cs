using System.Text.RegularExpressions;
using NUnit.Framework;

public class MapLineTests
{
    // The glyphs alone, tags stripped.
    private static string Cells(string line)
    {
        return Regex.Replace(line, "<[^>]+>", string.Empty);
    }

    [Test]
    public void AnEmptyMapIsBlankUpToTheExit()
    {
        var cells = Cells(MapLine.Render(new PlaceMap { Id = "office" }, 30));
        Assert.AreEqual(31, cells.Length);
        Assert.AreEqual(new string(MapLine.Unknown, 30) + MapLine.Exit, cells);
    }

    [Test]
    public void ALandmarkShowsWhereItStands()
    {
        var map = new PlaceMap { Id = "office" };
        map.Mark(3, MapMarkKind.Landmark, 1);
        Assert.AreEqual(MapLine.Landmark, Cells(MapLine.Render(map, 30))[3]);
    }

    [Test]
    public void AnAnomalySeenBeatsTheLandmarkThere()
    {
        var map = new PlaceMap { Id = "school" };
        map.Mark(5, MapMarkKind.Landmark, 0);
        map.Mark(5, MapMarkKind.Anomaly, (int)AnomalyKind.LowLights);
        Assert.AreEqual(MapLine.Anomaly, Cells(MapLine.Render(map, 40))[5]);
    }

    [Test]
    public void MarksPastTheLapAndTheFloorDrawNothing()
    {
        var map = new PlaceMap { Id = "house" };
        map.Mark(0, MapMarkKind.Floor, (int)Floor.Boards);
        map.Mark(80, MapMarkKind.Landmark, 2);
        Assert.AreEqual(new string(MapLine.Unknown, 50) + MapLine.Exit, Cells(MapLine.Render(map, 50)));
    }

    [Test]
    public void AFloorAloneIsNotWorthALine()
    {
        var map = new PlaceMap { Id = "house" };
        map.Mark(0, MapMarkKind.Floor, (int)Floor.Boards);
        Assert.IsFalse(MapLine.HasAnything(map));
        map.Mark(4, MapMarkKind.Landmark, 1);
        Assert.IsTrue(MapLine.HasAnything(map));
    }

    [Test]
    public void NothingIsShownUntilARunMarksSomething()
    {
        Assert.AreEqual(string.Empty, MapLine.Shown(null, 30));
        Assert.AreEqual(string.Empty, MapLine.Shown(new PlaceMap { Id = "office" }, 30));
    }

    [Test]
    public void AShownLineIsTheMapInEvenCells()
    {
        var map = new PlaceMap { Id = "office" };
        map.Mark(4, MapMarkKind.Landmark, 1);
        var shown = MapLine.Shown(map, 30);
        StringAssert.StartsWith("<mspace=", shown);
        Assert.AreEqual(Cells(MapLine.Render(map, 30)), Cells(shown));
    }

    [Test]
    public void AForkShowsWhereItStandsAndIsWorthALine()
    {
        var map = new PlaceMap { Id = "office" };
        map.Mark(28, MapMarkKind.Fork);
        Assert.IsTrue(MapLine.HasAnything(map));
        Assert.AreEqual(MapLine.Fork, Cells(MapLine.Render(map, 30))[28]);
    }
}
