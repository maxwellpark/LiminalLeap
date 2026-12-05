using NUnit.Framework;

public class VisitLogTests
{
    [Test]
    public void EachCauseHasItsOwnLine()
    {
        var hazard = IncidentNote.For(DeathCause.Hazard, 214f);
        var floor = IncidentNote.For(DeathCause.Floor, 214f);
        var pursuer = IncidentNote.For(DeathCause.Pursuer, 214f);

        Assert.AreEqual("STRUCK AT 214 M", hazard);
        Assert.AreEqual("LOST FOOTING AT 214 M", floor);
        Assert.AreEqual("REACHED AT 214 M", pursuer);
    }

    [Test]
    public void LeavingFilesALineToo()
    {
        Assert.AreEqual("LEFT AT 214 M", IncidentNote.Left(214f));
    }

    [Test]
    public void MetresAreRoundedNotCut()
    {
        Assert.AreEqual("STRUCK AT 214 M", IncidentNote.For(DeathCause.Hazard, 213.6f));
        Assert.AreEqual("STRUCK AT 213 M", IncidentNote.For(DeathCause.Hazard, 213.4f));
    }

    // DIRECTION.md keeps the story quiet: the building never says what happened to you.
    [Test]
    public void NoLineSaysDiedOrKilled()
    {
        foreach (DeathCause cause in System.Enum.GetValues(typeof(DeathCause)))
        {
            var line = IncidentNote.For(cause, 50f);
            StringAssert.DoesNotContain("DIE", line);
            StringAssert.DoesNotContain("KILL", line);
            StringAssert.DoesNotContain("DEAD", line);
        }
    }

    [Test]
    public void NoLineIsWiderThanTheSummary()
    {
        foreach (DeathCause cause in System.Enum.GetValues(typeof(DeathCause)))
        {
            foreach (var metres in new[] { 0f, 7f, 99999f, 1e9f, float.MaxValue, float.PositiveInfinity })
            {
                Assert.LessOrEqual(IncidentNote.For(cause, metres).Length, IncidentNote.MaxWidth, $"{cause} {metres}");
            }
        }

        Assert.LessOrEqual(IncidentNote.Left(float.MaxValue).Length, IncidentNote.MaxWidth);
    }

    [Test]
    public void ABadDistanceReadsAsZero()
    {
        Assert.AreEqual("STRUCK AT 0 M", IncidentNote.For(DeathCause.Hazard, -5f));
        Assert.AreEqual("STRUCK AT 0 M", IncidentNote.For(DeathCause.Hazard, float.NaN));
    }

    [Test]
    public void ALongDistanceCarriesNoSeparator()
    {
        Assert.AreEqual("STRUCK AT 12345 M", IncidentNote.For(DeathCause.Hazard, 12345f));
    }

    [Test]
    public void TheVisitorIsNumberedFrom0412()
    {
        Assert.AreEqual("VISITOR 0412", VisitLog.Visitor);
        Assert.AreEqual("VISITOR 0412  VISIT 3", VisitLog.Heading(3));
    }

    [Test]
    public void AFreshSaveHasNoVisits()
    {
        var s = SaveData.Fresh();
        Assert.AreEqual(0, s.Visits);
        Assert.AreEqual(0, s.VisitNotes.Count);
    }

    [Test]
    public void FilingAVisitCountsItAndKeepsItsLine()
    {
        var s = SaveData.Fresh();

        var first = VisitLog.File(s, IncidentNote.For(DeathCause.Pursuer, 90f));
        var second = VisitLog.File(s, IncidentNote.Left(310f));

        Assert.AreEqual(1, first);
        Assert.AreEqual(2, second);
        Assert.AreEqual(2, s.Visits);
        Assert.AreEqual("REACHED AT 90 M", s.VisitNotes[0]);
        Assert.AreEqual("LEFT AT 310 M", s.VisitNotes[1]);
    }

    // The count goes on past what is kept, so the heading stays right for a long history.
    [Test]
    public void OnlyTheLatestLinesAreKept()
    {
        var s = SaveData.Fresh();
        for (var i = 1; i <= VisitLog.NotesKept + 5; i++)
        {
            VisitLog.File(s, IncidentNote.Left(i));
        }

        Assert.AreEqual(VisitLog.NotesKept + 5, s.Visits);
        Assert.AreEqual(VisitLog.NotesKept, s.VisitNotes.Count);
        Assert.AreEqual("LEFT AT 6 M", s.VisitNotes[0], "the oldest five are dropped");
        Assert.AreEqual($"LEFT AT {VisitLog.NotesKept + 5} M", s.VisitNotes[s.VisitNotes.Count - 1]);
    }

    [Test]
    public void AnOldSaveReadsAsNoVisits()
    {
        var s = SaveData.Fresh();
        s.Version = 5;
        s.VisitNotes = null;

        Assert.IsTrue(s.Migrate());
        Assert.AreEqual(0, s.Visits);
        Assert.IsNotNull(s.VisitNotes);
        Assert.AreEqual(1, VisitLog.File(s, IncidentNote.Left(1f)));
    }

    [Test]
    public void FilingIntoASaveWithNoListMakesOne()
    {
        var s = SaveData.Fresh();
        s.VisitNotes = null;

        Assert.AreEqual(1, VisitLog.File(s, "LEFT AT 1 M"));
        Assert.AreEqual(1, s.VisitNotes.Count);
    }

    [Test]
    public void AVisitThatEndsInDeathFilesItsCauseAndAWayOutFilesLeaving()
    {
        var s = SaveData.Fresh();

        VisitLog.End(s, RunOutcome.Died, DeathCause.Floor, 40f);
        VisitLog.End(s, RunOutcome.Banked, DeathCause.Floor, 95f);

        Assert.AreEqual("LOST FOOTING AT 40 M", s.VisitNotes[0]);
        Assert.AreEqual("LEFT AT 95 M", s.VisitNotes[1], "a way out has no cause to file");
    }
}
