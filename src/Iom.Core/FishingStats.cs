namespace Iom.Core;

internal static class FishingStats
{
    private static readonly string[] Enhancements =
    [
        "Fish multiplier", "Drone ×1", "Rod multiplier", "Tick speed", "Drone multiplier", "Token multiplier",
        "Double tick", "Tiny notice", "Shiny multiplier", "Drone ×3", "Tier 2 dock ticks", "Triple tick",
        "Super shiny multiplier", "Tier 2 dock power", "Poly card multiplier"
    ];

    private static readonly int[] Limits = [255, 25, 20, 20, 25, 20, 20, 20, 20, 20, 10, 20, 20, 20, 20];

    internal static IEnumerable<Stat> Export()
    {
        for (var i = 0; i < FishingData.Names.Length; i++)
            yield return new("fishing_upgrades_array", $"{FishingData.Names[i]} (max {FishingData.Prices[i].Length})",
                "Fishing", StatKind.Count, i);
        for (var i = 0; i < Enhancements.Length; i++)
            yield return new("fishing_enhance_array", $"{Enhancements[i]} (max {Limits[i]})",
                "Fishing enhancements", StatKind.Count, i);
        for (var i = 0; i < Fishing.Names.Length; i++)
        {
            var name = Fishing.Names[i];
            for (var j = 0; j < 4; j++)
                yield return new("fishing_regular_card_array", $"{name} · {FishCards.Names[i * 4 + j]}", "Fishing cards",
                    StatKind.Count, i * 4 + j);
            yield return new("fishing_legendary_card_levels_array", $"{name} · Legendary", "Fishing cards",
                StatKind.Count, i);
            yield return new("fishing_legendary_tribute_levels_array", $"{name} · Tribute", "Fishing cards",
                StatKind.Count, i);
        }

        foreach (var name in new[] { "rod_power", "drone_power", "drone_multiplier", "drone_capacity", "income_multi",
                     "tier2_dock_multi", "tick_reduction_seconds", "double_tick_chance", "triple_tick_chance",
                     "5x_tick_chance", "shiny_chance", "shiny_multi", "super_shiny_chance", "super_shiny_multi" })
        {
            var kind = name.EndsWith("_chance") ? StatKind.Percent :
                name == "drone_capacity" ? StatKind.Count : StatKind.Number;
            yield return new("fishing_" + name, char.ToUpperInvariant(name[0]) + name[1..].Replace('_', ' '),
                "Fishing totals", kind);
        }
    }

    internal static string? Validate(Stat field, double value)
    {
        var max = field.Key switch
        {
            "fishing_bar" => 50,
            "fishing_relic" => 21,
            "fishing_workshop" => 52,
            "fishing_nibbles" => 25,
            "fishing_quest" => 11,
            "fishing_cetus" => 32,
            "fishing_star" => 15,
            "fishing_astra" => 1100,
            "fishing_poseidon" => 20,
            "fishing_tethys" => 860,
            "fishing_ares" => 5000,
            "fishing_angler" => 10000,
            "fishing_pet" => 100,
            "fishing_infernal" => 10000,
            "fishing_rod_card" => 4,
            "fishing_friends" => 3,
            "fishing_pace" => 3,
            "fishing_school" => 3,
            "fishing_gate" => 3,
            "fishing_upgrades_array" => FishingData.Prices[field.Index!.Value].Length,
            "fishing_enhance_array" => Limits[field.Index!.Value],
            "fishing_regular_card_array" or "fishing_legendary_card_levels_array" => 4,
            "fishing_legendary_tribute_levels_array" or "fishing_motley" => 3,
            "fishing_tick_factor" => 3,
            "fishing_poly_factor" => 1.15,
            "fishing_tick_reduction_seconds" => 59,
            _ => field.Kind == StatKind.Percent ? 100 : 1e15
        };
        if (value > max) return $"Enter at most {max}.";
        if (field.Key == "fishing_tick_factor" && value is not (1 or 3)) return "Enter 1 or 3.";
        if (field.Key == "fishing_poly_factor" && value is not (1 or 1.15)) return "Enter 1 or 1.15.";
        if (field.Kind == StatKind.Number && field.Key != "fishing_tick_reduction_seconds" && value < 1)
            return "Enter at least 1.";
        return null;
    }
}
