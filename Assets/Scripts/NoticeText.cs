using System.Text;

// What the notice on the wall says: the building reading its own log, in its own voice.
public static class NoticeText
{
    public const int MaxLines = 5;
    public const int MaxLineLength = 22;

    // Past this the count reads "999+", so the line keeps its length.
    private const int Shown = 999;

    public static string For(int visits, string placeId)
    {
        var text = new StringBuilder("NOTICE  ").Append(Where(placeId)).Append('\n');

        if (visits <= 0)
        {
            return text.Append("NO VISITS ON FILE.\nPLEASE SIGN IN.").ToString();
        }

        if (visits == 1)
        {
            return text.Append("1 VISIT ON FILE.\nPLEASE SIGN IN AGAIN.").ToString();
        }

        var count = visits > Shown ? Shown + "+" : visits.ToString();
        return text.Append(count).Append(" VISITS ON FILE.\nTHANK YOU FOR\nRETURNING.").ToString();
    }

    private static string Where(string placeId)
    {
        return placeId switch
        {
            "office" => "THE OFFICE",
            "school" => "THE SCHOOL",
            "house" => "THE HOUSE",
            _ => "THE BUILDING",
        };
    }
}
