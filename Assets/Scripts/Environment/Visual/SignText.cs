using System;

public enum SignKind
{
    Clear,
    Jump,
    Strafe,
    ExitAhead,
}

// What the signage says, kept apart from painting it so the lying can be tested.
public static class SignText
{
    public static readonly SignKind[] All = (SignKind[])Enum.GetValues(typeof(SignKind));

    public static string Label(SignKind kind)
    {
        return kind switch
        {
            SignKind.Clear => "CLEAR AHEAD",
            SignKind.Jump => "JUMP AHEAD",
            // No direction, since the shifter can move it.
            SignKind.Strafe => "OBSTRUCTION AHEAD",
            SignKind.ExitAhead => "EXIT AHEAD",
            _ => string.Empty,
        };
    }

    // Mostly honest, or the lies mean nothing. A roll at or above lieChance is the truth.
    public static SignKind Choose(SignKind truth, float roll, float lieChance)
    {
        if (lieChance <= 0f || roll >= lieChance)
        {
            return truth;
        }

        // Always lands on a different kind, so a lie is never accidentally the truth.
        var span = Math.Max(0.0001f, lieChance);
        var offset = 1 + (int)(roll / span * (All.Length - 1));
        offset = Math.Clamp(offset, 1, All.Length - 1);

        return All[((int)truth + offset) % All.Length];
    }

    // A fixed corridor's roll for the sign at a position: the same every lap, whatever was laid
    // before it, a detour included.
    public static float FixedRoll(int placeSeed, int at)
    {
        unchecked
        {
            var h = (uint)(placeSeed * 73856093) ^ (uint)((at + 1) * 19349663) ^ 0x51A9u;
            h ^= h >> 13;
            h *= 0x85ebca6b;
            h ^= h >> 16;
            h *= 0xc2b2ae35;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }

    public static bool IsLie(SignKind truth, SignKind shown)
    {
        return truth != shown;
    }
}
