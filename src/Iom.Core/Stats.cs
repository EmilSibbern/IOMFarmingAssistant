using System.Globalization;

namespace Iom.Core;

public enum StatKind
{
    Number, Count, Flag, Percent, Multiplier, Version
}

public record Stat(string Key, string Label, string Group, StatKind Kind, int? Index = null)
{
    public string Id => Index is null ? Key : $"{Key}[{Index}]";
    public string Unit => Kind switch
    {
        StatKind.Multiplier => "×",
        StatKind.Percent => "%",
        _ => ""
    };

    public string? Validate(string text)
    {
        if (Kind == StatKind.Version)
            return text.Length is > 0 and <= 32 && text.All(c => char.IsAsciiLetterOrDigit(c) || ".-_ +".Contains(c))
                ? null : "Enter a game version.";

        if (Kind == StatKind.Flag)
            return text is "0" or "1" ? null : "Choose Yes or No.";

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            || !double.IsFinite(value) || value < 0)
            return "Enter a nonnegative number using a decimal point.";

        if (Kind == StatKind.Count && value != Math.Truncate(value))
            return "Enter a whole number.";

        if (Group.StartsWith("Fishing", StringComparison.Ordinal)) return FishingStats.Validate(this, value);

        return Key switch
        {
            "worlds_unlocked" when value is < 1 or > 4 => "Choose a world from 1 to 4.",
            "current_floor" when value is < 1 or > 132 => "Enter a floor from 1 to 132.",
            "vein_researched_array" or "vein_2x_spawn_array" when value > 21 => "Enter 0 to 21.",
            "manual_w4_reduction" when value is < 20 or > 80 => "Enter 20 to 80 percent.",
            "manual_vein_morph" or "manual_vein_gold" when value > 100 => "Enter 0 to 100 percent.",
            "game_speed_multi" when value == 0 => "Speed must be greater than zero.",
            _ => null
        };
    }
}

public static class Stats
{
    public static readonly Stat[] ExportFields =
    [
        .. FishingStats.Export(),
        new("void_portal_chance", "Normal Void Portal Chance", "Portals", StatKind.Percent),
        new("void_portal_base_multi", "Void Portal Base multiplier", "Portals", StatKind.Multiplier),
        new("void_portal_multi", "Normal Void Portal multiplier", "Portals", StatKind.Multiplier),
        new("golden_void_portal_chance", "Golden Void Portal Chance", "Portals", StatKind.Percent),
        new("golden_void_portal_multi", "Golden Void Portal multiplier", "Portals", StatKind.Multiplier),
        new("rainbow_void_portal_chance", "Rainbow Void Portal Chance", "Portals", StatKind.Percent),
        new("rainbow_void_portal_multi", "Rainbow Void Portal multiplier", "Portals", StatKind.Multiplier),
        new("galactic_void_portal_chance", "Galactic Void Portal Chance", "Portals", StatKind.Percent),
        new("galactic_void_portal_multi", "Galactic Void Portal multiplier", "Portals", StatKind.Multiplier),
        new("game_speed_multi", "Game speed", "Progress", StatKind.Multiplier),
        new("version", "Game Version", "Progress", StatKind.Version),
        new("fishing_notices_array", "World 3 speed unlocked", "Progress", StatKind.Flag, 14),
        new("current_floor", "Current floor", "Progress", StatKind.Count),
        new("worlds_unlocked", "Worlds unlocked", "Progress", StatKind.Count),
        new("steak_eaten", "Golden steaks eaten", "Progress", StatKind.Count),
        new("world_4_quest_progress", "World 4 quests completed", "Progress", StatKind.Count),
        new("item_uptime_array", "Golden steak time remaining", "Progress", StatKind.Number, 25),
        new("golden_floor_chance", "Golden Floor Chance", "Ore & floors", StatKind.Percent),
        new("golden_floor_multi", "Golden Floor multiplier", "Ore & floors", StatKind.Multiplier),
        new("rainbow_floor_chance", "Rainbow Floor Chance", "Ore & floors", StatKind.Percent),
        new("rainbow_floor_multi", "Rainbow Floor multiplier", "Ore & floors", StatKind.Multiplier),
        new("galactic_floor_chance", "Galactic Floor Chance", "Ore & floors", StatKind.Percent),
        new("galactic_floor_multi", "Galactic Floor multiplier", "Ore & floors", StatKind.Multiplier),
        new("prismatic_floor_chance", "Prismatic Floor Chance", "Ore & floors", StatKind.Percent),
        new("prismatic_floor_multi", "Prismatic Floor multiplier", "Ore & floors", StatKind.Multiplier),
        new("golden_ore_chance", "Golden Ore Chance", "Ore & floors", StatKind.Percent),
        new("golden_ore_multi", "Golden Ore multiplier", "Ore & floors", StatKind.Multiplier),
        new("rainbow_ore_chance", "Rainbow Ore Chance", "Ore & floors", StatKind.Percent),
        new("rainbow_ore_multi", "Rainbow Ore multiplier", "Ore & floors", StatKind.Multiplier),
        new("ore_income_multi", "Ore Income multiplier", "Ore & floors", StatKind.Multiplier),
        new("ores_per_screen", "Ores per screen", "Progress", StatKind.Number),
        new("free_craft_chance", "Free Craft Chance", "Crafting", StatKind.Percent),
        new("double_craft_chance", "2x Craft Chance", "Crafting", StatKind.Percent),
        new("triple_craft_chance", "3x Craft Chance", "Crafting", StatKind.Percent),
        new("craft_5x_chance", "5x Craft Chance", "Crafting", StatKind.Percent),
        new("craft_10x_chance", "10x Craft Chance", "Crafting", StatKind.Percent),
        new("craft_20x_chance", "20x Craft Chance", "Crafting", StatKind.Percent),
        new("craft_100x_chance", "100x Craft Chance", "Crafting", StatKind.Percent),
        new("bomb_of_plenty_make_gold_chance", "BoP Golden Ore Chance", "Crafting", StatKind.Percent),
        new("bomb_of_plenty_multi", "BoP Multiplier", "Crafting", StatKind.Multiplier),
        new("bomb_transmuter_multi", "Trans. Bomb multiplier", "Crafting", StatKind.Multiplier),
        new("bomb_trans_apply_bop_chance", "Trans. Bomb BoP chance", "Crafting", StatKind.Percent),
        new("bar_craft_cost_multi", "Bar Craft Cost multiplier", "Crafting", StatKind.Multiplier),
        new("drones_suit_owned_array", "Void Drone Owned", "Drones", StatKind.Flag, 7),
        new("drones_suit_level_array", "Void Drone Suit level", "Drones", StatKind.Count, 7),
        new("is_drone_void_equipped", "Void Drone equipped", "Drones", StatKind.Flag),
        new("is_drone_void_equipped_and_fueled", "Void Drone fueled", "Drones", StatKind.Flag),
        new("void_fuel_grade", "Void Drone Fuel Grade", "Drones", StatKind.Number),
        new("drones_suit_owned_array", "Minotaur Drone Owned", "Drones", StatKind.Flag, 10),
        new("drones_suit_level_array", "Minotaur Drone Suit level", "Drones", StatKind.Count, 10),
        new("is_drone_minotaur_equipped", "Minotaur Drone equipped", "Drones", StatKind.Flag),
        new("is_drone_minotaur_equipped_and_fueled", "Minotaur Drone fueled", "Drones", StatKind.Flag),
        new("minotaur_fuel_grade", "Minotaur Drone Fuel Grade", "Drones", StatKind.Number),
        new("drones_suit_owned_array", "Veinseeker Drone Owned", "Drones", StatKind.Flag, 4),
        new("drones_suit_level_array", "Veinseeker Drone Suit level", "Drones", StatKind.Count, 4),
        new("is_drone_veinseeker_equipped", "Veinseeker Drone equipped", "Drones", StatKind.Flag),
        new("is_drone_veinseeker_equipped_and_fueled", "Veinseeker Drone fueled", "Drones", StatKind.Flag),
        new("veinseeker_fuel_grade", "Veinseeker Fuel Grade", "Drones", StatKind.Number),
        new("vein_spawn_rate_multi", "Vein Spawn Rate multiplier", "Veins", StatKind.Multiplier),
        new("vein_income_multi", "Vein Income multiplier", "Veins", StatKind.Multiplier),
        new("golden_vein_chance", "Golden Vein Chance", "Veins", StatKind.Percent),
        new("golden_vein_multi", "Golden Vein multiplier", "Veins", StatKind.Multiplier),
        new("rainbow_vein_chance", "Rainbow Vein Chance", "Veins", StatKind.Percent),
        new("rainbow_vein_multi", "Rainbow Vein multiplier", "Veins", StatKind.Multiplier),
        new("gleaming_vein_chance", "Gleaming Vein Chance", "Veins", StatKind.Percent),
        new("gleaming_vein_multi", "Gleaming Vein multiplier", "Veins", StatKind.Multiplier),
        new("vein_researched_array", "Veins researched", "Veins", StatKind.Count),
        new("vein_2x_spawn_array", "Double spawn research", "Veins", StatKind.Count),
        new("bomb_damage", "Bomb Damage", "Bombs", StatKind.Number),
        new("bomb_crit_chance", "Bomb Crit Chance", "Bombs", StatKind.Percent),
        new("bomb_crit_damage", "Bomb Crit multiplier", "Bombs", StatKind.Multiplier),
        new("bomb_super_crit_chance", "Bomb Super Crit Chance", "Bombs", StatKind.Percent),
        new("bomb_super_crit_damage", "Bomb Super Crit multiplier", "Bombs", StatKind.Multiplier),
        new("bomb_ultra_crit_chance", "Bomb Ultra Crit Chance", "Bombs", StatKind.Percent),
        new("bomb_ultra_crit_damage", "Bomb Ultra Crit multiplier", "Bombs", StatKind.Multiplier),
        new("bomb_omega_crit_chance", "Bomb Omega Crit Chance", "Bombs", StatKind.Percent),
        new("bomb_omega_crit_damage", "Bomb Omega Crit multiplier", "Bombs", StatKind.Multiplier),
        new("bomb_additional_multiplier", "Bomb Additional multiplier", "Bombs", StatKind.Number),
    ];

    public static readonly Stat[] Fields =
    [
        .. ExportFields,
        new("fishing_bar", "Bar · Drone base power (max 50)", "Fishing bonuses", StatKind.Count),
        new("fishing_relic", "Relic · 5× tick (max 21)", "Fishing bonuses", StatKind.Count),
        new("fishing_bundle", "Fish bundle", "Fishing bonuses", StatKind.Flag),
        new("fishing_workshop", "Workshop · Drone power (max 52)", "Fishing bonuses", StatKind.Count),
        new("fishing_challenge", "Challenge · Shiny multiplier", "Fishing bonuses", StatKind.Flag),
        new("fishing_nibbles", "Mr Nibbles (max 25)", "Fishing bonuses", StatKind.Count),
        new("fishing_cool", "Dr Cool skin", "Fishing bonuses", StatKind.Flag),
        new("fishing_quest", "Mr Nibbles quest (blank if inactive) (max 11)", "Fishing bonuses", StatKind.Count),
        new("fishing_gild", "Gilded crafting statue", "Fishing bonuses", StatKind.Flag),
        new("fishing_platinum", "Platinum crafting statue", "Fishing bonuses", StatKind.Flag),
        new("fishing_cetus", "Cetus (max 32)", "Fishing bonuses", StatKind.Count),
        new("fishing_star", "Super Star · Fish multiplier (max 15)", "Fishing bonuses", StatKind.Count),
        new("fishing_hole", "Black Hole 10", "Fishing bonuses", StatKind.Flag),
        new("fishing_astra", "Astraueus (max 1100)", "Fishing bonuses", StatKind.Count),
        new("fishing_poseidon", "Poseidon (max 20)", "Fishing bonuses", StatKind.Count),
        new("fishing_tethys", "Tethys (max 860)", "Fishing bonuses", StatKind.Count),
        new("fishing_ares", "Ares (max 5000)", "Fishing bonuses", StatKind.Count),
        new("fishing_hauler", "Legendary Hauler bundle", "Fishing bonuses", StatKind.Flag),
        new("fishing_half", "Halfway package", "Fishing bonuses", StatKind.Flag),
        new("fishing_angler", "Infernal angler bonus (max 10000)", "Fishing bonuses", StatKind.Percent),
        new("fishing_pet", "Infernal Mr Nibbles bonus (max 100)", "Fishing bonuses", StatKind.Percent),
        new("fishing_infernal", "Infernal rod bonus (max 10000)", "Fishing bonuses", StatKind.Percent),
        new("fishing_rod_card", "Rod card (max 4)", "Fishing bonuses", StatKind.Count),
        new("fishing_friends", "Fishing With Friends (max 3)", "Fishing bonuses", StatKind.Count),
        new("fishing_pace", "Let's Pick Up The Pace (max 3)", "Fishing bonuses", StatKind.Count),
        new("fishing_school", "With This Fish (max 3)", "Fishing bonuses", StatKind.Count),
        new("fishing_gate", "Completionist Gatekeeper (max 3)", "Fishing bonuses", StatKind.Count),
        new("fishing_motley", "Motley School (0–3)", "Fishing enhancements", StatKind.Count),
        new("fishing_tick_factor", "Tick speed boost (1 or 3)", "Fishing enhancements", StatKind.Count),
        new("fishing_poly_factor", "Poly bundle (1 or 1.15)", "Fishing enhancements", StatKind.Number),
        new("manual_coal", "Coal generator portal level", "Portals", StatKind.Count),
        new("manual_upgrade", "World 4 upgrade 400 level", "Portals", StatKind.Count),
        new("manual_omni", "Omniportal bundle purchased", "Portals", StatKind.Flag),
        new("manual_contract", "Contract Ob71+ level", "Portals", StatKind.Count),
        new("manual_exchange", "Arcanist exchange level", "Portals", StatKind.Count),
        new("manual_hydra", "Hydra star level", "Portals", StatKind.Count),
        new("manual_w4_reduction", "World 4 speed reduction", "Progress", StatKind.Percent),
        new("manual_vein_morph", "Morph all ores to veins", "Veins", StatKind.Percent),
        new("manual_vein_gold", "Make all veins golden", "Veins", StatKind.Percent)
    ];

    public static readonly Dictionary<string, Stat> ById = Fields.ToDictionary(s => s.Id);

    public static Dictionary<string, string> Defaults() => new()
    {
        ["manual_w4_reduction"] = "80",
        ["worlds_unlocked"] = "1",
        ["current_floor"] = "1",
        ["game_speed_multi"] = "1",
        ["ores_per_screen"] = "10",
        ["ore_income_multi"] = "1",
        ["vein_spawn_rate_multi"] = "1",
        ["vein_income_multi"] = "1"
    };
}
