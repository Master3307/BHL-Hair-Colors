/// <summary>
/// Reads test versions from before the library, which hid a small number in a save as extra zeros in front of
/// an existing one: "0003" is still 3 for the game.
/// </summary>
public static class OldSave
{
    /// <summary>Counts the extra zeros, 0 if there are none or the save is shorter than expected. Groups are split by "~", numbers by "|".</summary>
    public static int Mark(string save, int group, int index)
    {
        var groups = save.Split('~');
        if (groups.Length <= group) return 0;
        var numbers = groups[group].Split('|');
        if (numbers.Length <= index) return 0;

        // The last digit always belongs to the number itself, so a plain "0" has no mark.
        var mark = 0;
        while (mark < numbers[index].Length - 1 && numbers[index][mark] == '0') mark++;
        return mark;
    }
}
