namespace Iom.Core;

public record OreRate(int Floor, double Screens, double Share, double PortalShare, double PortalChance,
    double Multiplier, double Base, double WithDrone, bool? OneShot)
{
    public double Rate(bool drone) => drone ? WithDrone : Base;
}

public record OreResult(IReadOnlyList<OreRate> Floors, IReadOnlyList<OreRate> BaseRanking,
    IReadOnlyList<OreRate> DroneRanking, bool UseDrone, double ReferenceRate, double DroneReferenceRate)
{
    public IReadOnlyList<OreRate> Ranking => UseDrone ? DroneRanking : BaseRanking;
    public double Reference => UseDrone ? DroneReferenceRate : ReferenceRate;
}

public sealed class OreCalculator(FarmingProfile profile)
{
    private double Multi(string key) => profile.Value(key, 1);
    private static double Expected(double chance, double multiplier) => 1 - chance + chance * multiplier;

    // Best Ore V20 and V65:V71. The exported multiplier includes upgrades.
    private double NormalPortal()
    {
        if (profile.Imported)
            return profile.Has("is_drone_void_equipped_and_fueled") && !profile.Enabled("is_drone_void_equipped_and_fueled")
                ? 1 : Multi("void_portal_multi");

        if (!profile.Enabled("is_drone_void_equipped_and_fueled")) return 1;
        var normal = 3 + profile.Value("void_fuel_grade");
        if (profile.World < 4) return normal;
        if (profile.Enabled("is_drone_minotaur_equipped") && profile.Enabled("is_drone_minotaur_equipped_and_fueled"))
            normal *= 1 + 0.0025 * (1 + profile.Value("minotaur_fuel_grade"));

        return normal * (1 + 0.005 * profile.Value("manual_coal"))
                      * (1 + 0.001 * profile.Value("manual_upgrade"))
                      * (1 + 0.02 * profile.Value("manual_omni"))
                      * (1 + 0.004 * profile.Value("manual_contract"))
                      * (1 + 0.005 * profile.Value("manual_exchange"))
                      * (1 + 0.0075 * profile.Value("manual_hydra"));
    }

    // Equivalent to the sum of mutually exclusive normal through galactic outcomes.
    private double PortalYield()
    {
        var galactic = Expected(profile.Chance("galactic_void_portal_chance", 4), Multi("galactic_void_portal_multi"));
        var rainbow = Expected(profile.Chance("rainbow_void_portal_chance", 3), Multi("rainbow_void_portal_multi") * galactic);
        var golden = Expected(profile.Chance("golden_void_portal_chance", 3), Multi("golden_void_portal_multi") * rainbow);
        return NormalPortal() * Multi("void_portal_base_multi") * golden;
    }

    private double Income(FloorEffects effects)
    {
        var gold = effects.Golden ?? profile.Chance("golden_floor_chance");
        var prism = effects.Prismatic == 0
            ? profile.Chance("prismatic_floor_chance", 4)
            : Math.Clamp(profile.Value("prismatic_floor_chance") / 100 + effects.Prismatic, 0, 1);
        var prismatic = Expected(prism, Multi("prismatic_floor_multi"));
        var galactic = Expected(profile.Chance("galactic_floor_chance", 3), Multi("galactic_floor_multi") * prismatic);
        var rainbow = Expected(profile.Chance("rainbow_floor_chance", 2), Multi("rainbow_floor_multi") * effects.Rainbow * galactic);
        var rainbowOre = Expected(profile.Chance("rainbow_ore_chance", 4), Multi("rainbow_ore_multi"));
        var ore = Expected(profile.Chance("golden_ore_chance", 3),
            Multi("golden_ore_multi") * effects.GoldenOre * Math.Max(1, rainbowOre));
        return ore * Multi("ore_income_multi") * Expected(gold, Multi("golden_floor_multi")) * rainbow;
    }

    // Best Ore Y64:Z71. Missing crafting inputs cannot distinguish the two bombs.
    public string? RecommendedBomb(Ore ore)
    {
        if (!profile.Imported || Stats.ExportFields.Any(field =>
                field.Group == "Crafting" && !profile.Has(field.Key))) return null;

        var cost = ore.Cost * Multi("bar_craft_cost_multi");
        var free = profile.Chance("free_craft_chance");
        if (cost == 0 || free == 1) return null;

        var crafts = Expected(profile.Chance("double_craft_chance"), 2)
                     * Expected(profile.Chance("triple_craft_chance"), 3) / (1 - free);
        foreach (var factor in new[] { 5, 10, 20, 100 })
            crafts *= Expected(profile.Chance($"craft_{factor}x_chance"), factor);

        var gold = profile.Chance("golden_ore_chance");
        var improved = gold + (1 - gold) * profile.Chance("bomb_of_plenty_make_gold_chance");
        var value = Multi("golden_ore_multi") * Expected(profile.Chance("rainbow_ore_chance"), Multi("rainbow_ore_multi"));
        var plenty = Multi("bomb_of_plenty_multi");
        var transmuter = Multi("bomb_transmuter_multi");
        var apply = profile.Chance("bomb_trans_apply_bop_chance");
        var bars = plenty * crafts / cost;
        var plentyScore = bars * Expected(improved, value);
        var transmuterScore = (1 - apply) * (bars + Expected(gold, value) * transmuter)
                              + apply * (plentyScore + Expected(improved, value) * plenty * transmuter);
        if (!double.IsFinite(plentyScore) || !double.IsFinite(transmuterScore)) return null;
        return transmuterScore > plentyScore ? "Transmuter Bomb" : "Bomb of Plenty";
    }
    public OreResult Calculate(int oreId, bool includeWorldFour = false)
    {
        if (oreId < 1 || oreId > GameData.Ores.Count || GameData.Ores[oreId - 1].World > profile.World)
            throw new ArgumentOutOfRangeException(nameof(oreId));

        var nodes = profile.Value("ores_per_screen", 10);
        var raw = profile.Imported || profile.World >= 2 && profile.Enabled("is_drone_void_equipped")
            ? profile.Value("void_portal_chance") / 100 : 0;
        var portal = raw == 0 ? 0 : PortalYield();
        var rows = new List<OreRate>();
        foreach (var floor in GameData.Floors)
        {
            if (floor.World > profile.World || floor.World == 4 && oreId <= 66 && !includeWorldFour) continue;
            var effects = FloorEffects.For(floor);
            var chance = Math.Min(1, raw * effects.Portal);
            var share = (floor.Primary == oreId ? floor.Share : 0) + (floor.Secondary == oreId ? floor.OtherShare : 0);
            var portalShare = (floor.Primary >= oreId ? floor.Share / floor.Primary : 0)
                              + (floor.Secondary >= oreId ? floor.OtherShare / floor.Secondary : 0);
            var multiplier = Income(effects);
            var screens = profile.ScreensPerHour(floor);
            var total = nodes * multiplier * screens;
            var direct = total * share;
            var drone = total * ((1 - chance) * share + chance * portal * portalShare);
            if (!double.IsFinite(direct) || !double.IsFinite(drone)) throw new OverflowException();
            rows.Add(new OreRate(floor.Id, screens, share, portalShare, chance, multiplier, direct, drone, profile.OneShot(floor)));
        }

        OreRate[] Rank(bool drone) => rows.Where(r => r.Rate(drone) > 0)
            .OrderByDescending(r => r.Rate(drone)).ThenBy(r => r.Floor).ToArray();

        var normal = Rank(false);
        var forced = Rank(true);
        var off = normal.FirstOrDefault()?.Base ?? 0;
        var on = forced.FirstOrDefault()?.WithDrone ?? 0;
        var useDrone = raw > 0 ? on > off
            : on > 0 && (profile.Imported ? profile.Enabled("drones_suit_owned_array[7]") : profile.World >= 2);
        var reference = nodes * profile.BaseScreensPerHour * Income(new FloorEffects(null, 1, 1, 0, 1, 1));
        var droneReference = reference * Expected(Math.Min(1, raw), portal / oreId);
        if (!double.IsFinite(reference) || !double.IsFinite(droneReference)) throw new OverflowException();
        return new OreResult(rows, normal, forced, useDrone, reference, droneReference);
    }
}
