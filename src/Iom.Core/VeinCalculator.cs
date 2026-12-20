namespace Iom.Core;

public record VeinRate(int Floor, bool InZone, double Screens, double NodeFraction,
    double PortalChance, double Base, double WithDrone)
{
    public double Rate(bool drone) => drone ? WithDrone : Base;
}

public record VeinGroup(double Rate, int[] Floors)
{
    public string Label => Floors.Length == 1 ? Floors[0].ToString()
        : Floors[^1] - Floors[0] + 1 == Floors.Length ? $"{Floors[0]}–{Floors[^1]}"
        : string.Join(", ", Floors);
}

public record VeinResult(IReadOnlyList<VeinRate> Floors, IReadOnlyList<VeinGroup> BaseRanking,
    IReadOnlyList<VeinGroup> DroneRanking, bool UseDrone, double Reference, double DroneReference,
    double Spawn, double Income, string? Unavailable)
{
    public IReadOnlyList<VeinGroup> Ranking => UseDrone ? DroneRanking : BaseRanking;
}

public sealed class VeinCalculator(FarmingProfile profile)
{
    public static int World(Vein vein) => GameData.Floors[vein.Start - 1].World;

    public string? Restriction(int veinId)
    {
        if (veinId < 1 || veinId > GameData.Veins.Count)
            throw new ArgumentOutOfRangeException(nameof(veinId));

        var vein = GameData.Veins[veinId - 1];
        if (World(vein) > profile.World)
            return $"Unlock World {World(vein)} to farm {vein.Name}. Your profile reaches World {profile.World}.";
        if (profile.Has("vein_researched_array") && veinId > profile.Value("vein_researched_array"))
            return $"Research {vein.Name} first. Update the research count or import fresh stats.";
        return null;
    }

    private double Spawn(int id, Vein vein, double morph)
    {
        var nodes = profile.Value("ores_per_screen", 10);
        var research = id <= profile.Value("vein_2x_spawn_array") ? 2 : 1;
        var natural = Math.Min(nodes, profile.Value("vein_spawn_rate_multi", 1) * research / vein.Rarity);
        return morph * nodes + (1 - morph) * natural;
    }

    // Best Veins V62. Veinmorpher changes the golden branch before gleaming applies.
    private double Income(double makeGolden)
    {
        var gold = profile.Chance("golden_vein_chance");
        var rainbow = profile.Chance("rainbow_vein_chance");
        var gleam = profile.Chance("gleaming_vein_chance");
        var goldenValue = profile.Value("golden_vein_multi", 1);
        var rainbowValue = profile.Value("rainbow_vein_multi", 1);
        var normal = 1 - gold + gold * goldenValue * (1 - rainbow + rainbow * rainbowValue);
        var forced = goldenValue * (1 + gold * rainbow * (rainbowValue - 1));
        return profile.Value("vein_income_multi", 1) * (makeGolden * forced + (1 - makeGolden) * normal)
               * (1 - gleam + gleam * profile.Value("gleaming_vein_multi", 1));
    }

    private static double NodeFraction(Vein vein, Floor floor)
    {
        double Fraction(int ore) => Math.Max(0, Math.Min(ore, vein.LastOre) - vein.FirstOre + 1) / (double)ore;
        return floor.Share * Fraction(floor.Primary) + floor.OtherShare * Fraction(floor.Secondary);
    }

    // AA23 compares adjacent rates, then sorts the floors within each tied group.
    public static IReadOnlyList<VeinGroup> Rank(IEnumerable<VeinRate> rows, bool drone)
    {
        var groups = new List<VeinGroup>();
        var ids = new List<int>();
        double previous = 0, highest = 0;
        foreach (var row in rows.Where(r => r.Rate(drone) > 0).OrderByDescending(r => r.Rate(drone)))
        {
            var rate = row.Rate(drone);
            if (previous - rate > 1e-9 * previous)
            {
                groups.Add(new VeinGroup(highest, ids.Order().ToArray()));
                ids.Clear();
            }
            if (ids.Count == 0) highest = rate;
            ids.Add(row.Floor);
            previous = rate;
        }
        if (ids.Count > 0) groups.Add(new VeinGroup(highest, ids.Order().ToArray()));
        return groups;
    }

    public VeinResult Calculate(int veinId, bool includeWorldFour = false, double? morph = null, double? makeGolden = null)
    {
        if (Restriction(veinId) is string reason)
            return new VeinResult([], [], [], false, 0, 0, 0, 0, reason);

        var vein = GameData.Veins[veinId - 1];
        var spawn = Spawn(veinId, vein, morph ?? profile.Chance("manual_vein_morph"));
        var income = Income(makeGolden ?? profile.Chance("manual_vein_gold"));
        var portal = new VoidPortal(profile);
        var raw = portal.RawChance;
        var multiplier = portal.Multiplier;
        var reference = spawn * profile.BaseScreensPerHour * income;
        var droneReference = reference * (1 - Math.Min(1, raw) + Math.Min(1, raw) * multiplier);
        if (!double.IsFinite(reference) || !double.IsFinite(droneReference)) throw new OverflowException();

        var rows = new List<VeinRate>();
        foreach (var floor in GameData.Floors)
        {
            if (floor.World > profile.World || floor.World == 4 && World(vein) < 4 && !includeWorldFour) continue;
            var inZone = floor.Id >= vein.Start && floor.Id <= vein.End;
            var share = spawn == 0 ? 0 : NodeFraction(vein, floor);
            var chance = Math.Min(1, raw * FloorEffects.For(floor).Portal);
            var screens = profile.ScreensPerHour(floor);
            var total = spawn * screens * income;
            var direct = inZone ? total : 0;
            var drone = (1 - chance) * direct + chance * share * multiplier * total;
            if (!double.IsFinite(direct) || !double.IsFinite(drone)) throw new OverflowException();
            rows.Add(new VeinRate(floor.Id, inZone, screens, share, chance, direct, drone));
        }

        var normal = Rank(rows, false);
        var forced = Rank(rows, true);
        var useDrone = portal.Recommend(normal.FirstOrDefault()?.Rate ?? 0, forced.FirstOrDefault()?.Rate ?? 0);
        return new VeinResult(rows, normal, forced, useDrone, reference, droneReference, spawn, income,
            normal.Count == 0 && forced.Count == 0 ? "No positive yield. Check ores per screen, spawn and income multipliers." : null);
    }
}
