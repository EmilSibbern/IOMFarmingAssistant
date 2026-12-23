namespace Iom.Core;

public class CardSettings
{
    public bool Automatic { get; set; } = true;
    public int Fisherman { get; set; }
    public long[] Drones { get; } = new long[Fishing.Names.Length];
    public double GameSpeed { get; set; } = 2;
    public double SpawnRate { get; set; } = 2.77;
    public double TriplePercent { get; set; } = 70;
    public double LootMultiplier { get; set; } = 1.1;
    public double ActiveHours { get; set; }
    public bool Angler { get; set; }
    public int SuitLevel { get; set; }
    public int FuelGrade { get; set; }
    public int SushiTicks { get; set; } = 90;

    public string? Validate(Fishing fishing)
    {
        if (!Automatic)
        {
            if (Fisherman < -1 || Fisherman >= fishing.Unlocked || Drones.Skip(fishing.Unlocked).Any(x => x != 0))
                return "Assign the fisherman and drones to unlocked docks only.";
            if (Drones.Any(x => x < 0 || x > fishing.DroneCapacity) || Drones.Sum() > fishing.DroneCapacity)
                return $"Assign between zero and {fishing.DroneCapacity} drones in total.";
        }

        if (!(GameSpeed > 0 && SpawnRate > 0 && LootMultiplier >= 0)
            || !double.IsFinite(GameSpeed * SpawnRate * (1 + LootMultiplier)))
            return "Enter positive game speed and spawn rate and a nonnegative Lootbug multiplier.";
        if (!(ActiveHours >= 0 && ActiveHours <= 24 && TriplePercent >= 0 && TriplePercent <= 100))
            return "Use 0–24 active hours and 0–100% triple chance.";
        if (Angler && (SuitLevel is < 0 or > 28 || FuelGrade < 0))
            return "Use suit levels 0–28 for a positive cooldown and a nonnegative fuel grade.";
        if (SushiTicks < 1) return "Enter at least one tick per Sushi.";
        return null;
    }
}

public record CardResult(string Name, int Dock, bool Legendary, int Level, double? FishPerHour,
    double Chance, double Hourly, double Hours, double Sushi, string? Reason)
{
    public string Tier => FishCards.Tiers[Level];
    public string Target => Level switch { 0 => "Base", 1 => "Gilded", 2 => "Polychrome", 3 => "Infernal", _ => "Done" };
    public bool Available => Reason == null;
    public string Duration => Hours switch
    {
        >= 24 => $"{Hours / 24:N1} days",
        >= 1 => $"{Hours:N2} h",
        >= 1d / 60 => $"{Hours * 60:N1} min",
        < 1d / 3600 => "<1 s",
        _ => $"{Hours * 3600:N0} s"
    };
}

public class FishCards
{
    public static readonly string[] Tiers = ["None", "Base", "Gilded", "Polychrome", "Infernal"];
    public static readonly string[] Names =
    [
        "Guppy", "Bass", "Catfish", "Golden Trout",
        "Sandscale Carp", "Armored Roller", "Spiny Puffer", "Scarabshoe Crab",
        "Snow-bellied Swarmer", "Frostshell Crab", "Frostdrip Spearfish", "Auroreel",
        "Coralstar", "Anchorfin Stingray", "Pearlescent Tetra", "Gem Whale",
        "Ionizing Eel", "Gammangler Fish", "Elephant's Blob", "Wastefish",
        "Hadal Crusher", "Live Sea Mine", "Ventilator Remora", "Wreckshell Pilferer",
        "Stonescale Carp", "Sturgem", "Conductive Eel", "Arapaim-al",
        "Molten Archerfish", "Lava Snail", "Obsidian-Tooth Barracuda", "Basalturtle",
        "Sunglazed Flying Fish", "Cloudcutter Manta", "Shocksailfish", "Lunar Sunfish",
        "Lanternfish Comet", "UFO", "Sub-Solar Squid", "Planetary Jellyfish",
        "Heliocentric Clam", "Gamma Rayburst Shrimp", "Galaxia Whale", "Dark Matter Blackdragon"
    ];

    public CardResult[] Rows { get; } = [];
    public CardResult? Best => Rows.FirstOrDefault(x => x.Available);
    public string? Error { get; }
    public double TicksPerHour { get; }
    public double LootTicks { get; }
    public double SuitTicks { get; }

    // Preserve very small Infernal chances when subtracting from one loses precision.
    private static double Probability(double chance, double trials)
    {
        if (chance >= 1) return 1;
        var exponent = trials * (chance < 1e-8 ? -chance * (1 + chance / 2) : Math.Log(1 - chance));
        return exponent > -1e-8 ? -exponent * (1 + exponent / 2) : 1 - Math.Exp(exponent);
    }

    public FishCards(Fishing fishing, CardSettings settings)
    {
        Error = settings.Validate(fishing);
        if (Error != null) return;

        LootTicks = 3 * settings.GameSpeed * settings.SpawnRate * (3 * settings.TriplePercent / 100)
            * (11d / 140) * (12 * settings.LootMultiplier) * (settings.ActiveHours / 24);
        SuitTicks = settings.Angler
            ? (2.04 + .04 * settings.FuelGrade) * 3600 * settings.GameSpeed / (1140 - 40 * settings.SuitLevel) : 0;
        TicksPerHour = (fishing.ClockTicks + LootTicks + SuitTicks) * fishing.TickMultiplier;
        if (!double.IsFinite(TicksPerHour))
        {
            Error = "Tick rate is too large. Reduce the advanced settings.";
            return;
        }

        var rows = new List<CardResult>();
        for (var dock = 0; dock < fishing.Docks.Length; dock++)
        {
            var unlocked = dock < fishing.Unlocked;
            var fisherman = settings.Automatic || settings.Fisherman == dock;
            var drones = settings.Automatic ? fishing.DroneCapacity : settings.Drones[dock];
            var ticks = fishing.Docks[dock].Ticks;
            var successes = TicksPerHour / ticks;
            var poly = true;
            var factor = 0d;

            void Add(string name, bool legendary, int level, double? rate, double chance)
            {
                var reason = level == 4 ? "Done" :
                    !unlocked ? dock < 6 ? $"Requires Boat {dock}" : $"Requires Tier 2 Boat {dock - 5}" :
                    level == 1 ? "Gild this card first" :
                    level == 3 && fishing.Legendary.Entries[7].Tributes < 2 ? "Requires Volcano Tribute II" :
                    legendary && !poly ? "Get all four dock cards to Polychrome" :
                    factor == 0 ? "Assign a fisherman or drones" :
                    chance <= 0 ? $"Increase power for {Names[dock * 4 + 3]} to 100%" : null;
                if (reason != null) chance = 0;
                chance = Math.Min(1, chance);
                var hourly = Probability(chance, successes);
                var hours = chance > 0 ? 1 / (chance * successes) : double.PositiveInfinity;
                var sushi = chance > 0
                    ? 100 / Probability(chance, settings.SushiTicks * 100d * fishing.TickMultiplier / ticks)
                    : double.PositiveInfinity;
                rows.Add(new(name, dock, legendary, level, unlocked ? rate : null, chance, hourly, hours, sushi, reason));
            }

            for (var id = dock * 4; id < dock * 4 + 4; id++)
            {
                var level = fishing.RegularCards[id];
                poly &= level >= 3;
                factor = fishing.CatchFactor(id, fisherman, drones);
                var yield = fishing.YieldPerSuccess(id, factor);
                var threshold = level == 3 ? (dock < 6 ? 1e11 : 2e11)
                    : (dock < 6 ? 1500 : 150000) * Math.Pow(1.1, id) * (level == 2 ? 10 : 1);
                Add(Names[id], false, level, yield * successes, yield / threshold);
            }

            var entry = fishing.Legendary.Entries[dock];
            var legendaryChance = Math.Floor(Math.Round(factor, 2, MidpointRounding.AwayFromZero))
                * (settings.Angler ? 1.02 + .02 * settings.FuelGrade : 1) / 150000;
            Add(entry.Fish.Name, true, entry.Card, null, legendaryChance / (entry.Card == 3 ? 3 : 1));
        }

        Rows = rows.OrderBy(x => x.Hours).ToArray();
    }
}
