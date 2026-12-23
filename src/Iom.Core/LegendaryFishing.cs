namespace Iom.Core;

public record Tribute(int Gems, string[] Rewards, (string Name, double Amount)[] Resources);

public record LegendaryFish(string Name, int GildCost, Tribute First, Tribute Second, string[] Bonuses);

public record LegendaryProgress(int Index, LegendaryFish Fish, int Stage, int Card)
{
    public string Dock => Fishing.Names[Index];
    public bool Caught => Stage >= 1;
    public int Tributes => Math.Max(Stage - 1, 0);
    public bool Gilded => Card >= 2;
    public bool Complete => Tributes == 2 && Gilded;
    public int Total => Fish.First.Gems + Fish.Second.Gems + Fish.GildCost;
    public int Remaining => (Tributes < 1 ? Fish.First.Gems : 0) + (Tributes < 2 ? Fish.Second.Gems : 0)
        + (Gilded ? 0 : Fish.GildCost);

    public bool Matches(string dock, string status, string query)
    {
        if (dock != "" && dock != Dock) return false;
        var search = query.Trim().Replace("Gobbous", "Gibbous", StringComparison.OrdinalIgnoreCase)
            .Replace("Solarys", "Solaris", StringComparison.OrdinalIgnoreCase);
        if (!Fish.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
            && !Dock.Contains(search, StringComparison.OrdinalIgnoreCase)) return false;
        return status switch
        {
            "Uncaught" => !Caught,
            "Caught" => Caught,
            "Tributes left" => Tributes < 2,
            "Needs gilding" => !Gilded,
            "Complete" => Complete,
            _ => true
        };
    }
}

public class LegendaryFishing
{
    public LegendaryProgress[] Entries { get; }
    public int Caught => Entries.Count(x => x.Caught);
    public int Tributes => Entries.Sum(x => x.Tributes);
    public int Gilded => Entries.Count(x => x.Gilded);
    public int Remaining => Entries.Sum(x => x.Remaining);
    public int Completed => Caught + Tributes + Gilded;
    public int Goals => Entries.Length * 4;
    public int Missing { get; }

    public LegendaryFishing(IReadOnlyDictionary<string, string> stats)
    {
        var missing = 0;
        int Level(string type, int index)
        {
            if (stats.TryGetValue($"fishing_legendary_{type}_levels_array[{index}]", out var value))
                return (int)double.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
            missing++;
            return 0;
        }

        Entries = LegendaryData.Fish.Select((fish, i) =>
            new LegendaryProgress(i, fish, Level("tribute", i), Level("card", i))).ToArray();
        Missing = missing;
    }
}
