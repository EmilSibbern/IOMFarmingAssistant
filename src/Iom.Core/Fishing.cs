using System.Globalization;

namespace Iom.Core;

public record FishingUpgrade(string Name, int Level, double Cost, int Fish, double Growth, double Hours)
{
    public int Dock => Fish / 4;
    public double PerHour => Growth / Hours;
    // The source score is singular at exactly one hour. Use the limiting rank.
    public double Score => Growth <= 0 ? 0 : Hours == 1 ? double.PositiveInfinity :
        Math.Pow(PerHour, 1.5) / Math.Abs(Math.Log(Hours));
    public string Duration
    {
        get
        {
            var seconds = Math.Round(Hours * 3600);
            return $"{Math.Floor(seconds / 3600):N0}h {Math.Floor(seconds / 60) % 60:00}m {seconds % 60:00}s";
        }
    }
}

public record FishingDock(string Name, int Ticks, int Spent, int Total);

public class Fishing
{
    public static readonly string[] Names =
        ["Lake", "Desert", "Tundra", "Ocean", "Nuclear", "Abyss", "Cave", "Volcano", "Sky", "Solaris", "Galaxy"];

    private static readonly int[] BaseTicks = [5, 8, 12, 16, 22, 30, 40, 50, 60, 70, 80];
    private static readonly int[] Boat = [0, 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 4, 5, 5, 5, 5, 5, 5];
    private static readonly int[] TierTwo = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4, 5];
    private static readonly int[] Ratings =
    [
        100, 170, 290, 490, 240, 410, 690, 1170, 570, 970, 1650, 2800,
        1360, 2310, 3930, 6680, 3240, 5510, 9370, 15930, 7740, 13150, 22360, 38020,
        27700, 47090, 80060, 136080, 66090, 112360, 191030, 324740, 157720, 268140, 455830,
        774930, 376390, 639870, 1090000, 1850000, 898180, 1530000, 2600000, 4410000
    ];

    private readonly double rodPower;
    private readonly double dronePower;
    private readonly double tierPower;
    private readonly double fishYield;
    private readonly double polyMultiplier;
    public double DroneCapacity { get; }
    public double TickMultiplier { get; }
    public double ClockTicks { get; }
    public IReadOnlyList<int> RegularCards { get; }

    internal double CatchFactor(int fish, bool fisherman, double drones)
    {
        var assignedPower = (fisherman ? rodPower : 0) + drones * dronePower;
        return Math.Min(9.99, assignedPower * (fish >= 24 ? tierPower : 1) / Ratings[fish]);
    }

    internal double YieldPerSuccess(int fish, double factor)
    {
        var card = RegularCards[fish] switch { 0 => 1, 1 => 1.5, 2 => 2, _ => polyMultiplier };
        return factor * fishYield * card;
    }

    public LegendaryFishing Legendary { get; }
    public FishingDock[] Docks { get; }
    public FishingUpgrade[] Options { get; }
    public FishingUpgrade? Best => Options.FirstOrDefault(x => x.Growth > 0);
    public int Missing { get; }
    public int Unlocked { get; }

    public Fishing(IReadOnlyDictionary<string, string> stats, int dock = 0)
    {
        double Read(string key, double fallback = 0) => stats.TryGetValue("fishing_" + key, out var value)
            ? double.Parse(value, CultureInfo.InvariantCulture) : fallback;

        int Level(string key, int index) => (int)Read($"{key}_array[{index}]");
        int Enhance(int i) => Level("enhance", i);
        int Card(int i) => Level("regular_card", i);
        Legendary = new LegendaryFishing(stats);
        int Tribute(int i) => Legendary.Entries[i].Stage;
        var levels = Enumerable.Range(0, 18).Select(i => Level("upgrades", i)).ToArray();
        Missing = Enumerable.Range(0, 18).Count(i => !stats.ContainsKey($"fishing_upgrades_array[{i}]"));
        Unlocked = 1 + levels[2] + (levels[2] == 5 ? levels[12] : 0);
        dock = Math.Clamp(dock, 0, Unlocked - 1);

        FishingDock CalculateDock(int i)
        {
            var ticks = BaseTicks[i] - (i >= 6 ? Enhance(10) : 0)
                - (i == 5 ? 2 : i >= 6 ? 1 : 0) * Read("motley");
            var spent = 0;
            var total = 0;
            void Add(int price, bool purchased)
            {
                total += price;
                if (purchased) spent += price;
            }

            for (var j = 0; j < 4; j++)
                Add(1000 * (i + 1) + 250 * j, Card(4 * i + j) >= 2);
            var entry = Legendary.Entries[i];
            spent += entry.Total - entry.Remaining;
            total += entry.Total;
            return new(Names[i], (int)(ticks * (Tribute(5) >= 2 ? .9 : 1)), spent, total);
        }

        Docks = Enumerable.Range(0, Names.Length).Select(CalculateDock).ToArray();
        int CardLevel(int i) => Legendary.Entries[i].Card;
        var legendaryCount = Enumerable.Range(0, 11).Count(i => CardLevel(i) > 0);
        var cards = Enumerable.Range(0, 44).Sum(Card) + Enumerable.Range(0, 11).Sum(CardLevel);
        var gate = Read("gate") * legendaryCount;
        var tethys = CardLevel(0) >= 2 ? 1 + .0005 * Read("tethys") : 1;
        var ares = CardLevel(10) > 0 ? Read("ares") : 0;
        var rodCard = Read("rod_card") switch
        {
            1 => 1.02,
            2 => 1.05,
            3 => 1.1,
            4 => 1 + Read("infernal") / 100,
            _ => 1
        };
        var rod = Read("rod_power", Math.Round(10 * Math.Pow(1.16, levels[0])) * (1 + .04 * levels[5])
            * (1 + .05 * Enhance(2)) * (1 + .1 * Read("motley")) * rodCard * (1 + .1 * Read("half")));
        var drone = Read("drone_power", 3 + .25 * levels[10] + .1 * Read("bar")
            + (Card(0) >= 3 ? .25 * Read("poseidon") : 0));
        var multiplier = Read("drone_multiplier", (1 + .06 * levels[6]) * (1 + .08 * Enhance(4))
            * (1 + .1 * Read("friends")) * (1 + .02 * Read("workshop")) * (1 + .02 * gate)
            * tethys * (1 + .0001 * ares));
        var clone = 1 + .05 * levels[17];
        var baseCount = levels[1] + 2 * levels[8] + Enhance(1) + 3 * Enhance(9) + 5 * (Read("motley") + Read("friends")) + (ares > 0 ? 50 : 0);
        var capacity = Read("drone_capacity", Math.Floor(baseCount * clone));
        // Exported capacity includes extra drones from other systems.
        if (stats.ContainsKey("fishing_drone_capacity"))
            baseCount = Math.Ceiling(capacity / clone);
        var power = rod + capacity * drone * multiplier;
        var quest = stats.ContainsKey("fishing_quest") ? 1.05 + .05 * Read("quest") : 1;
        var tier = Read("tier2_dock_multi", (1 + .05 * (levels[14] + Enhance(13))) * (1 + .03 * gate)
            * tethys * quest * (1 + .25 * Read("hole")) * (1 + .1 * Read("hauler")) * (1 + Read("angler") / 100));
        var baseSeconds = 60 - .5 * (levels[3] + Enhance(3)) - 2 * Read("pace");
        var seconds = stats.ContainsKey("fishing_tick_reduction_seconds")
            ? 60 - Read("tick_reduction_seconds")
            : baseSeconds / Read("tick_factor", 1);
        var tickFactor = Read("tick_factor", seconds <= 20 ? 3 : 1);
        var twice = Read("double_tick_chance", .5 * (levels[7] + Enhance(6)) + 2 * Read("pace") + .03 * Read("astra")) / 100;
        var triple = Read("triple_tick_chance", .35 * levels[11] + .4 * Enhance(11)
            + 10 * Read("bundle") + Read("pace") + Read("nibbles")) / 100;
        var five = Read("5x_tick_chance", 2 * Read("relic") + 3 * Read("hauler") + Read("pet")) / 100;
        ClockTicks = 3600 / seconds;
        TickMultiplier = (1 + twice) * (1 + 2 * triple) * (1 + 4 * five);
        var ticksPerHour = ClockTicks * TickMultiplier;
        var shiny = Read("shiny_chance", .5 * levels[9] + .1 * Read("school") * cards + 2 * Read("cool")) / 100;
        var bonus = Read("shiny_multi", 5 * (1 + .05 * levels[13]) * (1 + .05 * Enhance(8))
            * (1 + .03 * Read("nibbles")) * (1 + .1 * Read("challenge")));
        var rare = Read("super_shiny_chance", levels[15] + gate) / 100;
        var extra = Read("super_shiny_multi", (3 + .15 * Enhance(12) + (Tribute(5) >= 2 ? 3 : 0)) * tethys);
        var shinyYield = bonus * (1 + rare * (extra - 1));
        var expectedMultiplier = 1 + shiny * (shinyYield - 1);
        var statue = Read("platinum") > 0 ? 1.4 : Read("gild") > 0 ? 1.25 : 1;
        var income = Read("income_multi", (1 + .03 * levels[4]) * (1 + .05 * Enhance(0))
            * statue * (1 + .02 * Read("cetus")) * (1 + .03 * Read("friends") + .01 * Read("school") * cards)
            * (1 + .0125 * Read("star")) * (1 + .1 * Read("hauler")));
        var poly = 4 + .08 * levels[16] + .1 * Enhance(14);

        rodPower = rod;
        dronePower = drone * multiplier;
        tierPower = tier;
        DroneCapacity = capacity;
        fishYield = income * expectedMultiplier;
        polyMultiplier = poly * Read("poly_factor", 1);
        RegularCards = Enumerable.Range(0, 44).Select(Card).ToArray();

        // Relative changes keep external bonuses in the exported totals intact.
        double Growth(int i) => i switch
        {
            0 => rod / power * (Math.Round(10 * Math.Pow(1.16, levels[0] + 1)) /
                Math.Round(10 * Math.Pow(1.16, levels[0])) - 1),
            1 or 8 => ((baseCount * clone % 1) +
                       (i == 1 ? 1 : 2) * clone) * drone * multiplier / power,
            3 => .5 / (seconds * tickFactor - .5),
            4 => .03 / (1 + .03 * levels[4]),
            5 => rod / power * .04 / (1 + .04 * levels[5]),
            6 => capacity * drone * multiplier / power * .06 / (1 + .06 * levels[6]),
            7 => .005 / (1 + twice),
            9 => .005 * (shinyYield - 1) / expectedMultiplier,
            10 => capacity * .25 * multiplier / power,
            11 => .007 / (1 + 2 * triple),
            13 => shiny * shinyYield / expectedMultiplier * .05 / (1 + .05 * levels[13]),
            14 when dock >= 6 => .05 / (1 + .05 * (levels[14] + Enhance(13))),
            15 => shiny * bonus * .01 * (extra - 1) / expectedMultiplier,
            16 when Enumerable.Range(4 * dock, 4).Sum(Card) >= 12 => .08 / poly,
            17 => (Math.Floor(baseCount * (clone + .05)) - capacity)
                * drone * multiplier / power,
            _ => 0
        };

        var options = new List<FishingUpgrade>();
        for (var i = 0; i < levels.Length; i++)
        {
            var level = levels[i];
            if (level >= FishingData.Prices[i].Length || levels[2] < Boat[i] || levels[12] < TierTwo[i])
                continue;
            var (cost, fish) = FishingData.Prices[i][level];
            var target = fish / 4;
            if (target >= Unlocked) continue;
            var chance = CatchFactor(fish, true, capacity);
            var rate = YieldPerSuccess(fish, chance) * ticksPerHour / Docks[target].Ticks;

            options.Add(new(FishingData.Names[i], level, cost, fish, Math.Max(0, Growth(i)), cost / rate));
        }

        Options = options.OrderByDescending(x => x.Score).ThenBy(x => x.Hours).ToArray();
    }
}
