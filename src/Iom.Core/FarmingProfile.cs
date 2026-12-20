using System.Globalization;

namespace Iom.Core;

public sealed class FarmingProfile(PlayerSettings settings)
{
    public bool Imported => settings.UseImport;
    public int World => (int)Value("worlds_unlocked", 1);
    public bool Has(string key) => settings.Active.ContainsKey(key);

    public double Value(string key, double fallback = 0) =>
        settings.Active.TryGetValue(key, out var raw)
            ? double.Parse(raw, CultureInfo.InvariantCulture)
            : fallback;

    public bool Enabled(string key) => Value(key) == 1;

    public double Chance(string key, int manualWorld = 1) =>
        !Imported && World < manualWorld ? 0 : Math.Min(1, Value(key) / 100);

    public double WorldFourReduction => Imported
        ? Value("world_4_quest_progress") switch
        {
            >= 23 => 0.2,
            >= 15 => 0.3,
            >= 12 => 0.4,
            >= 7 => 0.5,
            >= 4 => 0.6,
            >= 1 => 0.7,
            _ => 0.8
        }
        : Math.Round(Value("manual_w4_reduction", 80) / 10, MidpointRounding.AwayFromZero) / 10;

    private double SpeedFactor(Floor floor) => FloorEffects.For(floor).Speed * (floor.World switch
    {
        3 when !Enabled("fishing_notices_array[14]") => 0.7,
        4 => 1 - WorldFourReduction,
        _ => 1
    });

    public double BaseScreensPerHour
    {
        get
        {
            var current = (int)Value("current_floor", 1);
            // Imported speed already includes the source floor and world penalties.
            var source = Imported ? SpeedFactor(GameData.Floors[current - 1]) : 1;
            return 2880 * Value("game_speed_multi", 1) / source;
        }
    }

    public double ScreensPerHour(Floor floor) => BaseScreensPerHour * SpeedFactor(floor);

    public bool? OneShot(Ore ore)
    {
        if (!Has("bomb_damage")) return null;

        var damage = Value("bomb_damage") * Math.Min(1 + Value("bomb_additional_multiplier"), 99999);
        damage *= 1 - ore.Reduction;
        if (ore.Crit != null && Chance($"bomb_{ore.Crit.ToLowerInvariant()}_crit_chance") < 1)
            return false;

        if (damage > ore.Health) return true;
        foreach (var tier in new[] { "crit", "super_crit", "ultra_crit", "omega_crit" })
        {
            damage *= Value($"bomb_{tier}_damage", 1);
            if (Chance($"bomb_{tier}_chance") == 1 && damage > ore.Health) return true;
        }

        return false;
    }

    public bool? OneShot(Floor floor) =>
        OneShot(GameData.Ores[floor.Primary - 1]) & OneShot(GameData.Ores[floor.Secondary - 1]);
}

public record FloorEffects(double? Golden, double Rainbow, double GoldenOre, double Prismatic,
    double Portal, double Speed)
{
    private static readonly FloorEffects[] All = GameData.Floors.Select(Build).ToArray();

    public static FloorEffects For(Floor floor) => All[floor.Id - 1];

    private static FloorEffects Build(Floor floor)
    {
        var ranges = GameData.Modifiers.Where(m => m.Start <= floor.Id && floor.Id <= m.End).ToArray();
        IEnumerable<double> Values(string kind) => ranges.Where(m => m.Kind == kind).Select(m => m.Value);
        double Product(string kind) => Values(kind).Aggregate(1.0, (a, b) => a * b);

        return new FloorEffects(Values("GoldenFloor").Select(x => (double?)x).Max(),
            Product("Rainbow"), Product("GoldenOre"), Values("Prismatic").Sum(), Product("Portal"), Product("Speed"));
    }
}
