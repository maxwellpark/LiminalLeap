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

    // The last line of the story, in the building's voice.
    public const string Closing = "THE ONE BEHIND YOU WAS AN EARLIER VISIT";

    // The latest visits as filed, oldest first, under a count of the ones left out. Nothing
    // when the building has filed none.
    public static string[] Listing(SaveData save, int maxLines)
    {
        var notes = save.VisitNotes;
        if (notes == null || notes.Count == 0 || maxLines <= 0)
        {
            return new string[0];
        }

        var shown = Math.Min(notes.Count, maxLines);
        var hidden = save.Visits - shown;
        var lines = new System.Collections.Generic.List<string>();
        if (hidden > 0)
        {
            lines.Add($"AND {hidden} MORE");
        }

        for (var i = notes.Count - shown; i < notes.Count; i++)
        {
            // The oldest note kept is visit (Visits - Count + 1), however long the history.
            var visit = save.Visits - notes.Count + i + 1;
            lines.Add($"VISIT {visit}   {notes[i]}");
        }

        return lines.ToArray();
    }
}
