using System;
using System.Collections.Generic;

public enum AnomalyKind
{
    None,
    WrongLight,      // a stretch of strip lights the wrong colour
    HangingPillars,  // pillars that stop short of the floor
    LowLights,       // strip lights hung at head height
    WrongCount,      // the floor count skips, when only a fade can change it
    WallDoor,        // a door stands in a wall that was bare, in each piece of the stretch
    WallNotice,      // a notice is pinned to a wall that had nothing on it
    DeadStrip,       // every ceiling strip, and its light, is out for the stretch
}

// Where a stretch anomaly shows: in the view ahead as you come to it, or only in the mirror once
// you have passed it.
public enum AnomalyView
{
    Ahead,
    Behind,
}

public enum LapCall
{
    Onward,   // right to run past: the next lap carries on
    Through,  // right to leave, but not enough yet: back to the start, count kept
    Leave,    // right to leave, and enough: out of the place
    Wrong,    // the wrong call: back to the start, count lost
}

// Something wrong this lap: run past the exit. Nothing wrong: take it.
public sealed class LapRule
{
    public const int StretchPieces = 4;

    private static readonly AnomalyKind[] Kinds =
    {
        AnomalyKind.WrongLight,
        AnomalyKind.HangingPillars,
        AnomalyKind.LowLights,
        AnomalyKind.WrongCount,
        AnomalyKind.WallDoor,
        AnomalyKind.WallNotice,
        AnomalyKind.DeadStrip,
    };

    public int Seed { get; }
    public int Required { get; }
    public float Chance { get; }
    public float BehindShare { get; }  // of the stretch anomalies, those that only show behind you

    public int Lap { get; private set; }        // the lap the player is in
    public int CleanLap { get; private set; }   // first lap after a start or a wrong call
    public int Streak { get; private set; }     // right calls in a row

    private readonly List<bool> history = new();

    // A check's way to put one anomaly in every lap after the clean one, at a fixed place in it.
    private bool forced;
    private AnomalyKind forcedKind;
    private AnomalyView forcedView;
    private int forcedStart;

    // Every call made in the place, right or wrong, for the share line.
    public IReadOnlyList<bool> History => history;

    public LapRule(int seed, int required, float chance, float behindShare = 0f)
    {
        Seed = seed;
        Required = Math.Max(1, required);
        Chance = Math.Max(0f, Math.Min(1f, chance));
        BehindShare = Math.Max(0f, Math.Min(1f, behindShare));
    }

    // Every lap but the clean one carries this anomaly, its stretch starting at the given piece.
    // For a development build's test pilot; a player's rule never has it.
    public void Force(AnomalyKind kind, AnomalyView view, int stretchStart)
    {
        forced = kind != AnomalyKind.None;
        forcedKind = kind;
        forcedView = view;
        forcedStart = stretchStart;
    }

    // The first lap after a start is always clean, so there's a baseline to tell wrong from.
    public bool HasAnomaly(int lap)
    {
        return lap != CleanLap && (forced || Hash01(Seed, lap, 1) < Chance);
    }

    public AnomalyKind KindFor(int lap)
    {
        if (!HasAnomaly(lap))
        {
            return AnomalyKind.None;
        }

        return forced ? forcedKind : Kinds[(int)(Hash01(Seed, lap, 2) * Kinds.Length) % Kinds.Length];
    }

    // The mirror's frame sits low and the track behind it fades, so only what stands on a wall, glows
    // a colour that isn't the building's or leaves a dark gap in the lit corridor reads in it.
    public static bool ReadsInMirror(AnomalyKind kind)
    {
        return kind == AnomalyKind.WrongLight || kind == AnomalyKind.WallDoor || kind == AnomalyKind.WallNotice
            || kind == AnomalyKind.DeadStrip;
    }

    public AnomalyView ViewFor(int lap)
    {
        var kind = KindFor(lap);
        if (kind != AnomalyKind.None && forced)
        {
            return forcedView;
        }

        if (!ReadsInMirror(kind))
        {
            return AnomalyView.Ahead;
        }

        return Hash01(Seed, lap, 4) < BehindShare ? AnomalyView.Behind : AnomalyView.Ahead;
    }

    // Away from both ends, so it isn't in the lead-in and there's time to decide after it.
    public int StretchStart(int lap, int lapPieces)
    {
        if (forced)
        {
            return forcedStart;
        }

        var first = lapPieces / 4;
        var span = Math.Max(1, lapPieces / 2 - StretchPieces);
        return first + (int)(Hash01(Seed, lap, 3) * span) % span;
    }

    public bool InStretch(int lap, int pieceInLap, int lapPieces)
    {
        var kind = KindFor(lap);
        if (kind == AnomalyKind.None || kind == AnomalyKind.WrongCount)
        {
            return false;
        }

        var start = StretchStart(lap, lapPieces);
        return pieceInLap >= start && pieceInLap < start + StretchPieces;
    }

    // As if the calls before it are right, since a wrong one fades the track away anyway.
    public int CountShown(int lap)
    {
        var expected = Streak + Math.Max(0, lap - Lap);
        return KindFor(lap) == AnomalyKind.WrongCount ? expected + 2 : expected;
    }

    // Painted under the rules, so the count on the floor has something to count towards.
    public static string GoalLine(int required)
    {
        return required > 1 ? $"{required} CORRECT IN A ROW    EXIT PERMITTED" : "1 CORRECT    EXIT PERMITTED";
    }

    // Dying doesn't call, so the same lap comes round again with the same answer.
    public LapCall Call(bool tookExit)
    {
        var right = tookExit != HasAnomaly(Lap);
        history.Add(right);
        if (!right)
        {
            Streak = 0;
            Lap++;
            CleanLap = Lap;
            return LapCall.Wrong;
        }

        Streak++;
        if (tookExit && Streak >= Required)
        {
            return LapCall.Leave;
        }

        Lap++;
        return tookExit ? LapCall.Through : LapCall.Onward;
    }

    private static float Hash01(int seed, int lap, int salt)
    {
        unchecked
        {
            var h = (uint)(seed * 73856093) ^ (uint)(lap * 19349663) ^ (uint)(salt * 83492791);
            h ^= h >> 13;
            h *= 0x85ebca6b;
            h ^= h >> 16;
            h *= 0xc2b2ae35;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }
}
