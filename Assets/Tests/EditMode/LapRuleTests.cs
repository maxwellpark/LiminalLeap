using NUnit.Framework;

public class LapRuleTests
{
    private static LapRule Rule(int required = 3, float chance = 0.5f, int seed = 7)
    {
        return new LapRule(seed, required, chance);
    }

    private static int FirstWrongLap(LapRule rule, int from)
    {
        for (var lap = from; lap < from + 200; lap++)
        {
            if (rule.HasAnomaly(lap))
            {
                return lap;
            }
        }

        Assert.Fail("no anomaly in 200 laps, so this proves nothing");
        return -1;
    }

    private static int FirstCleanLap(LapRule rule, int from)
    {
        for (var lap = from; lap < from + 200; lap++)
        {
            if (!rule.HasAnomaly(lap))
            {
                return lap;
            }
        }

        Assert.Fail("no clean lap in 200 laps, so this proves nothing");
        return -1;
    }

    // Walks the rule to a lap by calling every lap right.
    private static void PlayRightUntil(LapRule rule, int lap)
    {
        while (rule.Lap < lap)
        {
            var call = rule.Call(!rule.HasAnomaly(rule.Lap));
            if (call == LapCall.Leave)
            {
                Assert.Fail("left before reaching the lap under test");
            }
        }
    }

    [Test]
    public void TheFirstLapIsAlwaysClean()
    {
        for (var seed = 0; seed < 50; seed++)
        {
            Assert.IsFalse(new LapRule(seed, 3, 1f).HasAnomaly(0), "seed " + seed);
        }
    }

    [Test]
    public void TakingACleanExitCounts()
    {
        var rule = Rule();

        Assert.AreEqual(LapCall.Through, rule.Call(tookExit: true));
        Assert.AreEqual(1, rule.Streak);
        Assert.AreEqual(1, rule.Lap);
    }

    [Test]
    public void RunningPastACleanExitIsWrong()
    {
        var rule = Rule();

        Assert.AreEqual(LapCall.Wrong, rule.Call(tookExit: false));
        Assert.AreEqual(0, rule.Streak);
    }

    [Test]
    public void RunningPastAnAnomalyCounts()
    {
        var rule = Rule();
        PlayRightUntil(rule, FirstWrongLap(rule, 1));

        var before = rule.Streak;
        Assert.AreEqual(LapCall.Onward, rule.Call(tookExit: false));
        Assert.AreEqual(before + 1, rule.Streak);
    }

    [Test]
    public void TakingTheExitPastAnAnomalyLosesTheCount()
    {
        var rule = Rule(required: 50);
        PlayRightUntil(rule, FirstWrongLap(rule, 1));
        Assert.Greater(rule.Streak, 0, "needs a count to lose, or this proves nothing");

        Assert.AreEqual(LapCall.Wrong, rule.Call(tookExit: true));
        Assert.AreEqual(0, rule.Streak);
    }

    // Otherwise a wrong call could land you straight on another anomaly with no baseline.
    [Test]
    public void AWrongCallStartsAgainOnACleanLap()
    {
        var rule = Rule(chance: 1f);
        rule.Call(tookExit: false);

        Assert.AreEqual(rule.Lap, rule.CleanLap);
        Assert.IsFalse(rule.HasAnomaly(rule.Lap));
        Assert.IsTrue(rule.HasAnomaly(rule.Lap + 1), "with chance 1 only the clean lap should be clean");
    }

    [Test]
    public void EnoughRightCallsEndingOnATakeLeaves()
    {
        var rule = Rule(required: 2, chance: 0f);

        Assert.AreEqual(LapCall.Through, rule.Call(tookExit: true));
        Assert.AreEqual(LapCall.Leave, rule.Call(tookExit: true));
    }

    // Leaving is always a take: a count reached by running past waits for the next clean exit.
    [Test]
    public void ACountReachedByRunningPastWaitsForACleanExit()
    {
        LapRule rule = null;
        for (var seed = 0; seed < 200 && rule == null; seed++)
        {
            var candidate = new LapRule(seed, 2, 0.5f);
            if (candidate.HasAnomaly(1))
            {
                rule = candidate;
            }
        }

        Assert.IsNotNull(rule, "no seed with an anomaly on lap 1, so this proves nothing");

        Assert.AreEqual(LapCall.Through, rule.Call(tookExit: true));
        Assert.AreEqual(LapCall.Onward, rule.Call(tookExit: false));
        Assert.AreEqual(2, rule.Streak);

        while (rule.HasAnomaly(rule.Lap))
        {
            Assert.AreEqual(LapCall.Onward, rule.Call(tookExit: false));
        }

        Assert.AreEqual(LapCall.Leave, rule.Call(tookExit: true));
    }

    [Test]
    public void TheSameSeedPicksTheSameLaps()
    {
        var a = Rule(seed: 99);
        var b = Rule(seed: 99);

        for (var lap = 1; lap < 40; lap++)
        {
            Assert.AreEqual(a.KindFor(lap), b.KindFor(lap), "lap " + lap);
            Assert.AreEqual(a.StretchStart(lap, 50), b.StretchStart(lap, 50), "lap " + lap);
        }
    }

    // Mostly honest, or the clean exit is a lottery. Close to the chance over many laps.
    [Test]
    public void TheChanceHoldsOverManyLaps()
    {
        var rule = Rule(chance: 0.5f, seed: 3);
        var wrong = 0;
        for (var lap = 1; lap <= 2000; lap++)
        {
            wrong += rule.HasAnomaly(lap) ? 1 : 0;
        }

        Assert.That(wrong, Is.InRange(850, 1150));
    }

    [Test]
    public void EveryKindTurnsUp()
    {
        var rule = Rule(chance: 1f, seed: 11);
        var seen = new System.Collections.Generic.HashSet<AnomalyKind>();
        for (var lap = 1; lap < 400; lap++)
        {
            seen.Add(rule.KindFor(lap));
        }

        Assert.AreEqual(7, seen.Count, string.Join(",", seen));
        Assert.IsFalse(seen.Contains(AnomalyKind.None));
    }

    [Test]
    public void TheStretchStaysClearOfBothEnds()
    {
        var rule = Rule(chance: 1f);
        for (var lap = 1; lap < 300; lap++)
        {
            var start = rule.StretchStart(lap, 50);
            Assert.GreaterOrEqual(start, 50 / 4, "lap " + lap);
            Assert.LessOrEqual(start + LapRule.StretchPieces, 50 * 3 / 4, "lap " + lap);
        }
    }

    [Test]
    public void ACountAnomalyHasNoStretch()
    {
        var rule = Rule(chance: 1f, seed: 11);
        for (var lap = 1; lap < 200; lap++)
        {
            if (rule.KindFor(lap) != AnomalyKind.WrongCount)
            {
                continue;
            }

            for (var piece = 0; piece < 50; piece++)
            {
                Assert.IsFalse(rule.InStretch(lap, piece, 50));
            }

            return;
        }

        Assert.Fail("no wrong count in 200 laps, so this proves nothing");
    }

    [Test]
    public void TheCountIsHonestExceptOnAWrongCountLap()
    {
        var rule = Rule(chance: 1f, seed: 11);
        rule.Call(tookExit: true);
        var sawWrong = false;

        for (var lap = 1; lap < 200; lap++)
        {
            var wrong = rule.KindFor(lap) == AnomalyKind.WrongCount;
            sawWrong |= wrong;
            var expected = rule.Streak + (lap - rule.Lap);
            Assert.AreEqual(wrong ? expected + 2 : expected, rule.CountShown(lap), "lap " + lap);
        }

        Assert.IsTrue(sawWrong, "no wrong count lap, so this proves nothing");
        Assert.AreEqual(rule.Streak, rule.CountShown(rule.CleanLap), "the clean lap has to tell the truth");
    }

    // Laid ahead of the call, the next lap's number has to be right already, or it ticks in view.
    [Test]
    public void TheNextLapAlreadyShowsTheCountItWillHave()
    {
        var rule = Rule(required: 9, chance: 0f);
        var ahead = rule.CountShown(rule.Lap + 1);

        rule.Call(tookExit: true);
        Assert.AreEqual(ahead, rule.CountShown(rule.Lap), "the number changed once the call was made");
    }

    [Test]
    public void EveryCallIsKept()
    {
        var rule = Rule(required: 2, chance: 0f);
        rule.Call(tookExit: false);
        rule.Call(tookExit: true);
        rule.Call(tookExit: true);

        CollectionAssert.AreEqual(new[] { false, true, true }, rule.History);
    }

    // A stretch that leaked past its pieces would put the anomaly where the lap can't show it.
    [Test]
    public void AWrongLapIsWrongOnlyInsideItsStretch()
    {
        var rule = Rule(chance: 1f, seed: 11);
        for (var lap = 1; lap < 200; lap++)
        {
            var kind = rule.KindFor(lap);
            if (kind == AnomalyKind.WrongCount)
            {
                continue;
            }

            var start = rule.StretchStart(lap, 40);
            for (var piece = 0; piece < 40; piece++)
            {
                var inside = piece >= start && piece < start + LapRule.StretchPieces;
                Assert.AreEqual(inside, rule.InStretch(lap, piece, 40), $"lap {lap} piece {piece}");
            }

            return;
        }

        Assert.Fail("no scenery anomaly in 200 laps, so this proves nothing");
    }

    [Test]
    public void ACleanLapHasNoStretch()
    {
        var rule = Rule();
        for (var piece = 0; piece < 50; piece++)
        {
            Assert.IsFalse(rule.InStretch(0, piece, 50));
        }
    }

    [Test]
    public void TheGoalLineNamesTheTarget()
    {
        StringAssert.StartsWith("2 CORRECT IN A ROW", LapRule.GoalLine(2));
        StringAssert.StartsWith("4 CORRECT IN A ROW", LapRule.GoalLine(4));
        StringAssert.StartsWith("1 CORRECT", LapRule.GoalLine(1));
        StringAssert.StartsWith("1 CORRECT", LapRule.GoalLine(0));
    }

    [Test]
    public void TheGoalLineMatchesWhenARightExitLetsYouOut()
    {
        // The line says how many; Call agrees: that many right exits in a row gets you out.
        foreach (var required in new[] { 1, 2, 3, 4 })
        {
            var rule = Rule(required, 0f);
            var calls = 0;
            LapCall call;
            do
            {
                call = rule.Call(true);
                calls++;
            }
            while (call == LapCall.Through && calls < 10);

            // The number the floor gives, read back from the line itself.
            var line = LapRule.GoalLine(required);
            var said = int.Parse(line.Split(' ')[0]);

            Assert.AreEqual(LapCall.Leave, call, "required " + required);
            Assert.AreEqual(said, calls, line);
        }
    }

    private static LapRule Shared(float share, int seed = 7)
    {
        return new LapRule(seed, 3, 1f, share);
    }

    [Test]
    public void AnomalyViewsDefaultToAhead()
    {
        var rule = Rule(chance: 1f);
        for (var lap = 1; lap < 200; lap++)
        {
            Assert.AreEqual(AnomalyView.Ahead, rule.ViewFor(lap), "lap " + lap);
        }
    }

    [Test]
    public void ACleanLapHasNoBehindView()
    {
        var rule = new LapRule(7, 3, 0f, 1f);
        for (var lap = 0; lap < 100; lap++)
        {
            Assert.AreEqual(AnomalyView.Ahead, rule.ViewFor(lap), "lap " + lap);
        }

        Assert.AreEqual(AnomalyView.Ahead, Shared(1f).ViewFor(0), "the first lap is clean");
    }

    [Test]
    public void TheViewIsStablePerSeedAndLap()
    {
        for (var lap = 1; lap < 60; lap++)
        {
            Assert.AreEqual(Shared(0.5f).ViewFor(lap), Shared(0.5f).ViewFor(lap), "lap " + lap);
        }
    }

    [Test]
    public void AShareOfOneIsBehindForEveryAnomalyTheMirrorCanReadAndShareZeroNever()
    {
        var all = Shared(1f);
        var none = Shared(0f);
        for (var lap = 1; lap < 300; lap++)
        {
            var kind = all.KindFor(lap);
            var behind = LapRule.ReadsInMirror(kind);
            Assert.AreEqual(behind ? AnomalyView.Behind : AnomalyView.Ahead, all.ViewFor(lap), "lap " + lap + " " + kind);
            Assert.AreEqual(AnomalyView.Ahead, none.ViewFor(lap), "lap " + lap);
        }
    }

    [Test]
    public void TheCountIsPaintedAtTheLapsStartSoItIsNeverBehind()
    {
        var seen = 0;
        for (var seed = 0; seed < 40; seed++)
        {
            var rule = Shared(1f, seed);
            for (var lap = 1; lap < 40; lap++)
            {
                if (rule.KindFor(lap) == AnomalyKind.WrongCount)
                {
                    seen++;
                    Assert.AreEqual(AnomalyView.Ahead, rule.ViewFor(lap));
                }
            }
        }

        Assert.Greater(seen, 0, "no wrong count drawn, so this proves nothing");
    }

    [Test]
    public void TheSharesHoldOverManySeeds()
    {
        foreach (var share in new[] { 0.34f, 0.5f, 0.67f })
        {
            var behind = 0;
            var total = 0;
            for (var seed = 0; seed < 200; seed++)
            {
                var rule = Shared(share, seed);
                for (var lap = 1; lap < 30; lap++)
                {
                    if (!LapRule.ReadsInMirror(rule.KindFor(lap)))
                    {
                        continue;
                    }

                    total++;
                    if (rule.ViewFor(lap) == AnomalyView.Behind)
                    {
                        behind++;
                    }
                }
            }

            Assert.AreEqual(share, behind / (float)total, 0.04f, "share " + share);
        }
    }

    [Test]
    public void TheViewDoesNotChangeWhichKindOrLapIsWrong()
    {
        for (var lap = 0; lap < 100; lap++)
        {
            Assert.AreEqual(Shared(0f).KindFor(lap), Shared(1f).KindFor(lap), "lap " + lap);
            Assert.AreEqual(Shared(0f).HasAnomaly(lap), Shared(1f).HasAnomaly(lap), "lap " + lap);
        }
    }

    [Test]
    public void AForcedAnomalyIsInEveryLapAfterTheCleanOne()
    {
        var rule = new LapRule(7, 3, 0f);
        rule.Force(AnomalyKind.HangingPillars, AnomalyView.Behind, 12);

        Assert.IsFalse(rule.HasAnomaly(0), "the clean lap stays clean");
        for (var lap = 1; lap < 20; lap++)
        {
            Assert.IsTrue(rule.HasAnomaly(lap), "lap " + lap);
            Assert.AreEqual(AnomalyKind.HangingPillars, rule.KindFor(lap));
            Assert.AreEqual(AnomalyView.Behind, rule.ViewFor(lap));
            Assert.AreEqual(12, rule.StretchStart(lap, 30));
        }

        Assert.IsTrue(rule.InStretch(1, 12, 30));
        Assert.IsTrue(rule.InStretch(1, 15, 30));
        Assert.IsFalse(rule.InStretch(1, 16, 30));
    }

    [Test]
    public void ForcingNoAnomalyChangesNothing()
    {
        var plain = Rule(chance: 0.5f);
        var forced = Rule(chance: 0.5f);
        forced.Force(AnomalyKind.None, AnomalyView.Behind, 9);
        for (var lap = 0; lap < 60; lap++)
        {
            Assert.AreEqual(plain.KindFor(lap), forced.KindFor(lap), "lap " + lap);
            Assert.AreEqual(plain.StretchStart(lap, 30), forced.StretchStart(lap, 30), "lap " + lap);
        }
    }

    [Test]
    public void OnlyWhatTheMirrorCanReadShowsBehind()
    {
        Assert.IsTrue(LapRule.ReadsInMirror(AnomalyKind.WrongLight));
        Assert.IsTrue(LapRule.ReadsInMirror(AnomalyKind.WallDoor));
        Assert.IsTrue(LapRule.ReadsInMirror(AnomalyKind.WallNotice));
        Assert.IsTrue(LapRule.ReadsInMirror(AnomalyKind.DeadStrip), "a dark gap shows in the mirror's lit corridor");

        // The ceiling's parts sit above the mirror's frame, and the count is painted at the start.
        Assert.IsFalse(LapRule.ReadsInMirror(AnomalyKind.HangingPillars));
        Assert.IsFalse(LapRule.ReadsInMirror(AnomalyKind.LowLights));
        Assert.IsFalse(LapRule.ReadsInMirror(AnomalyKind.WrongCount));
        Assert.IsFalse(LapRule.ReadsInMirror(AnomalyKind.None));
    }

    [Test]
    public void TheNewWallAnomaliesAreDrawnAndHaveAStretch()
    {
        var seen = new System.Collections.Generic.HashSet<AnomalyKind>();
        for (var seed = 0; seed < 60; seed++)
        {
            var rule = new LapRule(seed, 3, 1f, 1f);
            for (var lap = 1; lap < 30; lap++)
            {
                seen.Add(rule.KindFor(lap));
            }
        }

        Assert.IsTrue(seen.Contains(AnomalyKind.WallDoor));
        Assert.IsTrue(seen.Contains(AnomalyKind.WallNotice));

        var forced = new LapRule(7, 3, 0f);
        forced.Force(AnomalyKind.WallDoor, AnomalyView.Behind, 12);
        Assert.IsTrue(forced.InStretch(1, 13, 30), "a wall door has a stretch, unlike the count");
    }

    [Test]
    public void ADeadStripHasAStretchAndIsDrawnAboutAsOftenAsTheRest()
    {
        var forced = new LapRule(7, 3, 0f);
        forced.Force(AnomalyKind.DeadStrip, AnomalyView.Behind, 12);
        Assert.IsTrue(forced.InStretch(1, 13, 30), "a dead strip has a stretch, unlike the count");
        Assert.AreEqual(AnomalyView.Behind, forced.ViewFor(1));

        var counts = new System.Collections.Generic.Dictionary<AnomalyKind, int>();
        for (var seed = 0; seed < 200; seed++)
        {
            var rule = new LapRule(seed, 3, 1f);
            for (var lap = 1; lap < 40; lap++)
            {
                var kind = rule.KindFor(lap);
                counts.TryGetValue(kind, out var soFar);
                counts[kind] = soFar + 1;
            }
        }

        // Each kind should get about a seventh of the draws.
        foreach (var pair in counts)
        {
            Assert.That(pair.Value, Is.InRange(950, 1280), pair.Key.ToString());
        }

        Assert.AreEqual(7, counts.Count);
    }

    [Test]
    public void AppendingTheDeadStripKeepsTheKindsNumbers()
    {
        // Marks and saves store the number, so the old kinds keep theirs.
        Assert.AreEqual(6, (int)AnomalyKind.WallNotice);
        Assert.AreEqual(7, (int)AnomalyKind.DeadStrip);
    }
}
