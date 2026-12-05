using System;
using System.Globalization;

// Why a visit ended, for the building's note on it.
public enum DeathCause
{
    Hazard,
    Floor,
    Pursuer,
}

// One line per visit, in the building's voice: it never says what happened to you.
public static class IncidentNote
{
    // The summary's detail row is about this wide.
    public const int MaxWidth = 32;

    // Nothing beyond a long corridor, so a runaway distance can't push the line off the summary.
    private const float MaxMetres = 99999f;

    public static string For(DeathCause cause, float metres)
    {
        var verb = cause switch
        {
            DeathCause.Floor => "LOST FOOTING",
            DeathCause.Pursuer => "REACHED",
            _ => "STRUCK",
        };

        return Line(verb, metres);
    }

    public static string Left(float metres)
    {
        return Line("LEFT", metres);
    }

    private static string Line(string verb, float metres)
    {
        var shown = float.IsNaN(metres) ? 0f : Math.Min(Math.Max(metres, 0f), MaxMetres);
        return $"{verb} AT {Math.Round(shown).ToString("0", CultureInfo.InvariantCulture)} M";
    }
}

public static class VisitLog
{
    // As if 411 came before you.
    public const string Visitor = "VISITOR 0412";

    // Enough for a listing; the count goes on past it.
    public const int NotesKept = 12;

    public static string Heading(int visit)
    {
        return $"{Visitor}  VISIT {visit}";
    }

    // However the visit ended: a death has its cause, a way out reads as leaving.
    public static int End(SaveData save, RunOutcome outcome, DeathCause cause, float metres)
    {
        return File(save, outcome == RunOutcome.Died ? IncidentNote.For(cause, metres) : IncidentNote.Left(metres));
    }

    // Returns the visit's number.
    public static int File(SaveData save, string note)
    {
        save.VisitNotes ??= new System.Collections.Generic.List<string>();
        save.Visits++;
        save.VisitNotes.Add(note);

        if (save.VisitNotes.Count > NotesKept)
        {
            save.VisitNotes.RemoveRange(0, save.VisitNotes.Count - NotesKept);
        }

        return save.Visits;
    }
}
