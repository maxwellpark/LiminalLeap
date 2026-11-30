using NUnit.Framework;

public class MapMarkerTests
{
    [Test]
    public void TheFloorIsMarkedAtTheLapsStartOnly()
    {
        var map = new PlaceMap { Id = "office" };
        Assert.AreEqual(1, MapMarker.Passed(map, 0, Floor.Carpet, -1, AnomalyKind.None));
        Assert.AreEqual(0, MapMarker.Passed(map, 5, Floor.Carpet, -1, AnomalyKind.None));
        Assert.IsTrue(map.Has(0, MapMarkKind.Floor, (int)Floor.Carpet));
        Assert.AreEqual(1, map.Count(MapMarkKind.Floor));
    }

    [Test]
    public void ALandmarkIsMarkedWhereItStands()
    {
        var map = new PlaceMap { Id = "office" };
        Assert.AreEqual(1, MapMarker.Passed(map, 7, Floor.Carpet, 2, AnomalyKind.None));
        Assert.IsTrue(map.Has(7, MapMarkKind.Landmark, 2));
        Assert.AreEqual(0, MapMarker.Passed(map, 8, Floor.Carpet, -1, AnomalyKind.None), "no landmark, nothing to mark");
    }

    [Test]
    public void AnAnomalyIsMarkedWhereItWasRunThrough()
    {
        var map = new PlaceMap { Id = "school" };
        Assert.AreEqual(1, MapMarker.Passed(map, 12, Floor.Linoleum, -1, AnomalyKind.LowLights));
        Assert.IsTrue(map.Has(12, MapMarkKind.Anomaly, (int)AnomalyKind.LowLights));
    }

    [Test]
    public void TheSameLapAgainAddsNothing()
    {
        // A fixed corridor lays the same lap every time, so a second lap uncovers only what's new.
        var map = new PlaceMap { Id = "house" };
        for (var lap = 0; lap < 2; lap++)
        {
            var added = 0;
            added += MapMarker.Passed(map, 0, Floor.Boards, -1, AnomalyKind.None);
            added += MapMarker.Passed(map, 3, Floor.Boards, 1, AnomalyKind.None);
            Assert.AreEqual(lap == 0 ? 2 : 0, added, "lap " + lap);
        }

        Assert.AreEqual(2, map.Marks.Count);
    }

    [Test]
    public void ANewAnomalyOnALaterLapIsStillNew()
    {
        var map = new PlaceMap { Id = "house" };
        MapMarker.Passed(map, 9, Floor.Boards, -1, AnomalyKind.WrongLight);
        Assert.AreEqual(1, MapMarker.Passed(map, 9, Floor.Boards, -1, AnomalyKind.HangingPillars));
    }

    [Test]
    public void AForkIsMarkedWhereItStands()
    {
        var map = new PlaceMap { Id = "office" };
        Assert.AreEqual(1, MapMarker.Passed(map, 28, Floor.Carpet, -1, AnomalyKind.None, fork: true));
        Assert.IsTrue(map.Has(28, MapMarkKind.Fork));
        Assert.AreEqual(0, MapMarker.Passed(map, 28, Floor.Carpet, -1, AnomalyKind.None, fork: true), "once");
    }
}
