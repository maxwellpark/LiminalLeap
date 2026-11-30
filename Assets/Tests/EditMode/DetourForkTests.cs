using NUnit.Framework;

public class DetourForkTests
{
    private const int Busy = 22;
    private const int Calm = 6;

    private static bool InBreath(int piece)
    {
        return CalmRhythm.IsCalm(piece, Busy, Calm);
    }

    [Test]
    public void TheForkAndItsReplayStayClearOfEveryAnomalyStretch()
    {
        for (var length = 12; length <= 80; length++)
        {
            var at = DetourFork.At(length, InBreath);
            if (at < 0)
            {
                continue;
            }

            var from = at - DetourFork.Replay(length, at);
            for (var seed = 0; seed < 300; seed++)
            {
                var laps = new LapRule(seed, 3, 1f);
                for (var lap = 0; lap < 20; lap++)
                {
                    var end = laps.StretchStart(lap, length) + LapRule.StretchPieces;
                    Assert.LessOrEqual(end, from, $"length {length}, seed {seed}, lap {lap}");
                }
            }
        }
    }

    [Test]
    public void EveryStoryPlaceHasAForkOutOfABreathBeforeItsExit()
    {
        foreach (var length in new[] { 30, 40, 50 })
        {
            var at = DetourFork.At(length, InBreath);
            Assert.GreaterOrEqual(at, 0, $"a lap of {length}");
            Assert.IsFalse(InBreath(at));
            Assert.Less(at, length - 1, "a piece between the fork and the exit");
            Assert.GreaterOrEqual(DetourFork.Replay(length, at), 2);
        }
    }

    [Test]
    public void NoRoomMeansNoFork()
    {
        Assert.AreEqual(-1, DetourFork.At(30, _ => true));
        Assert.AreEqual(0, DetourFork.Replay(30, -1));
    }
}
